using System.Buffers.Binary;
using System.Text;
using Org.BouncyCastle.Math;

namespace KeyManager.Core.Ssh;

/// <summary>
/// Managed implementation of the OpenSSH private key container format ("openssh-key-v1"),
/// SSH public-key wire format (RFC 4253) and ssh-keygen's SHA256 fingerprint convention.
/// Only unencrypted ("none" cipher/KDF) containers are (de)serialized here; encrypted containers
/// are validated through SSH.NET which implements the bcrypt KDF.
/// </summary>
internal static class OpenSshKeyFormat
{
    private static readonly byte[] Magic = Encoding.ASCII.GetBytes("openssh-key-v1\0");

    internal sealed record RawPrivateKey
    {
        public string Algorithm { get; init; } = "";
        public byte[]? EdPublicKey { get; init; }
        public byte[]? EdSeed { get; init; }
        public BigInteger? N { get; init; }
        public BigInteger? E { get; init; }
        public BigInteger? D { get; init; }
        public BigInteger? Iqmp { get; init; }
        public BigInteger? P { get; init; }
        public BigInteger? Q { get; init; }
        public string Comment { get; init; } = "";
        public byte[] PublicBlob { get; init; } = Array.Empty<byte>();
    }

    internal sealed class SshEncryptedException : Exception
    {
        public SshEncryptedException(string message) : base(message) { }
    }

    private static void WriteString(List<byte> buffer, ReadOnlySpan<byte> data)
    {
        Span<byte> len = stackalloc byte[4];
        BinaryPrimitives.WriteUInt32BigEndian(len, (uint)data.Length);
        buffer.AddRange(len);
        buffer.AddRange(data);
    }

    private static void WriteString(List<byte> buffer, string value) => WriteString(buffer, Encoding.UTF8.GetBytes(value));

    /// <summary>MPINT per RFC 4251: two's complement, no redundant zero byte, 0x00 prefix when the high bit is set.</summary>
    private static void WriteMpint(List<byte> buffer, BigInteger value)
    {
        var bytes = value.ToByteArrayUnsigned();
        if (bytes.Length == 0)
        {
            WriteString(buffer, Array.Empty<byte>());
            return;
        }
        if ((bytes[0] & 0x80) != 0)
        {
            var padded = new byte[bytes.Length + 1];
            bytes.CopyTo(padded, 1);
            WriteString(buffer, padded);
        }
        else
        {
            WriteString(buffer, bytes);
        }
    }

    private static void WriteUInt32(List<byte> buffer, uint value)
    {
        Span<byte> len = stackalloc byte[4];
        BinaryPrimitives.WriteUInt32BigEndian(len, value);
        buffer.AddRange(len);
    }

    public static byte[] BuildEd25519PublicBlob(byte[] publicKey)
    {
        var buffer = new List<byte>();
        WriteString(buffer, "ssh-ed25519");
        WriteString(buffer, publicKey);
        return buffer.ToArray();
    }

    public static byte[] BuildRsaPublicBlob(BigInteger exponent, BigInteger modulus)
    {
        var buffer = new List<byte>();
        WriteString(buffer, "ssh-rsa");
        WriteMpint(buffer, exponent);
        WriteMpint(buffer, modulus);
        return buffer.ToArray();
    }

    public static string BuildPublicKeyLine(string algorithm, byte[] publicBlob, string comment)
    {
        var line = algorithm + " " + Convert.ToBase64String(publicBlob);
        return string.IsNullOrWhiteSpace(comment) ? line : line + " " + comment;
    }

    public static string Fingerprint(byte[] publicBlob)
    {
        using var sha = System.Security.Cryptography.SHA256.Create();
        var hash = sha.ComputeHash(publicBlob);
        return "SHA256:" + Convert.ToBase64String(hash).TrimEnd('=');
    }

    public static string WriteUnencryptedPrivateContainer(
        string algorithm, byte[] publicBlob, byte[]? edSeed, byte[]? edPublicKey,
        BigInteger? n, BigInteger? e, BigInteger? d, BigInteger? iqmp, BigInteger? p, BigInteger? q,
        string comment)
    {
        // Secret section
        var secret = new List<byte>();
        var check = System.Security.Cryptography.RandomNumberGenerator.GetBytes(4);
        secret.AddRange(check);
        secret.AddRange(check);
        WriteString(secret, algorithm);
        if (algorithm == "ssh-ed25519")
        {
            WriteString(secret, edPublicKey!);
            WriteString(secret, edSeed!.Concat(edPublicKey!).ToArray());
        }
        else if (algorithm == "ssh-rsa")
        {
            WriteMpint(secret, n!);
            WriteMpint(secret, e!);
            WriteMpint(secret, d!);
            WriteMpint(secret, iqmp!);
            WriteMpint(secret, p!);
            WriteMpint(secret, q!);
        }
        else
        {
            throw new NotSupportedException($"Unknown algorithm {algorithm}");
        }
        WriteString(secret, comment);
        var padLength = (8 - (secret.Count % 8)) % 8;
        for (var padByte = 1; padByte <= padLength; padByte++)
        {
            secret.Add((byte)padByte);
        }

        var container = new List<byte>();
        container.AddRange(Magic);
        WriteString(container, "none");       // ciphername
        WriteString(container, "none");       // kdf name
        WriteString(container, "");           // kdf options (empty)
        WriteUInt32(container, 1);            // number of keys
        WriteString(container, publicBlob);
        WriteString(container, secret.ToArray());

        var b64 = Convert.ToBase64String(container.ToArray());
        var wrapped = new StringBuilder("-----BEGIN OPENSSH PRIVATE KEY-----\n");
        for (var i = 0; i < b64.Length; i += 70)
        {
            wrapped.AppendLine(b64.Substring(i, Math.Min(70, b64.Length - i)));
        }
        wrapped.AppendLine("-----END OPENSSH PRIVATE KEY-----");
        return wrapped.ToString();
    }

    /// <summary>Parses an unencrypted openssh-key-v1 container. Throws SshEncryptedException when the KDF is active.</summary>
    public static RawPrivateKey ParseUnencryptedPrivate(string privateText)
    {
        var b64 = ExtractBlock(privateText, "-----BEGIN OPENSSH PRIVATE KEY-----", "-----END OPENSSH PRIVATE KEY-----");
        var bytes = Convert.FromBase64String(b64);
        var span = bytes.AsSpan();
        var pos = 0;

        if (span.Length < Magic.Length || !span[..Magic.Length].SequenceEqual(Magic))
            throw new InvalidDataException("Not an openssh-key-v1 private key container.");
        pos += Magic.Length;

        var cipher = ReadString(span, ref pos);
        var kdf = ReadString(span, ref pos);
        ReadString(span, ref pos); // kdf options
        var numKeys = ReadUInt32(span, ref pos);
        if (numKeys != 1)
            throw new InvalidDataException("Only single-key OpenSSH containers are supported.");
        var publicBlob = ReadString(span, ref pos).ToArray();
        var cipherName = Encoding.ASCII.GetString(cipher);
        var kdfName = Encoding.ASCII.GetString(kdf);
        if (cipherName != "none" || kdfName != "none")
            throw new SshEncryptedException($"OpenSSH key is encrypted (cipher={cipherName}, kdf={kdfName}).");

        var secret = ReadString(span, ref pos).ToArray();
        var spos = 0;
        var check1 = BinaryPrimitives.ReadUInt32BigEndian(secret.AsSpan(spos, 4));
        spos += 4;
        var check2 = BinaryPrimitives.ReadUInt32BigEndian(secret.AsSpan(spos, 4));
        spos += 4;
        if (check1 != check2)
            throw new InvalidDataException("OpenSSH key container failed the checkint validation.");

        var algorithm = Encoding.ASCII.GetString(ReadString(secret.AsSpan(), ref spos));
        var raw = new RawPrivateKey { Algorithm = algorithm, PublicBlob = publicBlob };
        if (algorithm == "ssh-ed25519")
        {
            raw = raw with { EdPublicKey = ReadString(secret.AsSpan(), ref spos).ToArray() };
            var priv64 = ReadString(secret.AsSpan(), ref spos).ToArray();
            if (priv64.Length != 64)
                throw new InvalidDataException("Ed25519 private key data has an unexpected length.");
            raw = raw with { EdSeed = priv64[..32] };
        }
        else if (algorithm == "ssh-rsa")
        {
            var n = ReadMpint(secret.AsSpan(), ref spos);
            var e = ReadMpint(secret.AsSpan(), ref spos);
            var d = ReadMpint(secret.AsSpan(), ref spos);
            var iqmp = ReadMpint(secret.AsSpan(), ref spos);
            var p = ReadMpint(secret.AsSpan(), ref spos);
            var q = ReadMpint(secret.AsSpan(), ref spos);
            raw = raw with { N = n, E = e, D = d, Iqmp = iqmp, P = p, Q = q };
        }
        else
        {
            throw new NotSupportedException($"Unsupported key algorithm {algorithm} in OpenSSH container.");
        }

        raw = raw with { Comment = Encoding.UTF8.GetString(ReadString(secret.AsSpan(), ref spos)) };

        // Remaining bytes must be incrementing padding (1, 2, 3, ...) per the openssh-key-v1 spec.
        var padStart = spos;
        while (spos < secret.Length)
        {
            if (secret[spos] != (byte)(spos - padStart + 1))
                throw new InvalidDataException("Invalid padding in OpenSSH key container.");
            spos++;
        }
        return raw;
    }

    /// <summary>Parses an authorized_keys-style public key line.</summary>
    public static (string Algorithm, byte[] Blob, string Comment, string Fingerprint, int Bits) ParsePublicLine(string line)
    {
        var tokens = line.Trim().Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        if (tokens.Length < 2)
            throw new InvalidDataException("SSH public key line must contain an algorithm name and a base64 blob.");
        var algorithm = tokens[0];
        byte[] blob;
        try
        {
            blob = Convert.FromBase64String(tokens[1]);
        }
        catch (FormatException)
        {
            throw new InvalidDataException("SSH public key blob is not valid base64.");
        }

        var span = blob.AsSpan();
        var pos = 0;
        var typeInBlob = Encoding.ASCII.GetString(ReadString(span, ref pos));
        if (typeInBlob != algorithm)
            throw new InvalidDataException($"Public key blob declares {typeInBlob} but the line says {algorithm}.");

        int bits;
        if (algorithm == "ssh-ed25519")
        {
            var pub = ReadString(span, ref pos);
            bits = 256;
        }
        else if (algorithm == "ssh-rsa")
        {
            var e = ReadMpint(span, ref pos);
            var n = ReadMpint(span, ref pos);
            bits = n.BitLength;
        }
        else if (algorithm.StartsWith("ecdsa-sha2-", StringComparison.Ordinal))
        {
            var curve = Encoding.ASCII.GetString(ReadString(span, ref pos));
            var point = ReadString(span, ref pos);
            bits = curve switch
            {
                "nistp256" => 256,
                "nistp384" => 384,
                "nistp521" => 521,
                _ => 0,
            };
        }
        else if (algorithm.StartsWith("sk-", StringComparison.Ordinal))
        {
            throw new NotSupportedException("Hardware security key (FIDO/sk-*) SSH keys are not supported for import.");
        }
        else
        {
            throw new NotSupportedException($"Unsupported SSH public key algorithm: {algorithm}");
        }

        var comment = tokens.Length > 2 ? string.Join(" ", tokens.Skip(2)) : "";
        return (algorithm, blob, comment, Fingerprint(blob), bits);
    }

    private static string ExtractBlock(string text, string begin, string end)
    {
        var start = text.IndexOf(begin, StringComparison.Ordinal);
        if (start < 0) throw new InvalidDataException($"Expected block containing {begin}.");
        // Simpler approach: take lines between markers strictly.
        var beginIdx = text.IndexOf(begin, StringComparison.Ordinal) + begin.Length;
        var endIdx = text.IndexOf(end, beginIdx, StringComparison.Ordinal);
        if (endIdx < 0) throw new InvalidDataException("Malformed PEM block (missing end marker).");
        var body = text[beginIdx..endIdx];
        return string.Concat(body.Split('\n', StringSplitOptions.RemoveEmptyEntries).Select(l => l.Trim()));
    }

    private static ReadOnlySpan<byte> ReadString(ReadOnlySpan<byte> data, ref int pos)
    {
        if (pos + 4 > data.Length) throw new InvalidDataException("Truncated SSH key data.");
        var len = BinaryPrimitives.ReadUInt32BigEndian(data.Slice(pos, 4));
        pos += 4;
        if (pos + len > data.Length) throw new InvalidDataException("Truncated SSH key data.");
        var result = data.Slice(pos, (int)len);
        pos += (int)len;
        return result;
    }

    private static uint ReadUInt32(ReadOnlySpan<byte> data, ref int pos)
    {
        if (pos + 4 > data.Length) throw new InvalidDataException("Truncated SSH key data.");
        var v = BinaryPrimitives.ReadUInt32BigEndian(data.Slice(pos, 4));
        pos += 4;
        return v;
    }

    private static BigInteger ReadMpint(ReadOnlySpan<byte> data, ref int pos)
    {
        var bytes = ReadString(data, ref pos).ToArray();
        if (bytes.Length == 0) return BigInteger.Zero;
        // RFC 4251 MPINT: a 0x00 prefix may exist when the high bit is set.
        return new BigInteger(1, bytes);
    }
}
