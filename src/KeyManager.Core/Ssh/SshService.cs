using System.Text;
using Org.BouncyCastle.Crypto.Generators;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Security;
using Renci.SshNet;

namespace KeyManager.Core.Ssh;

public enum SshAlgorithm
{
    Ed25519,
    Rsa2048,
    Rsa3072,
    Rsa4096,
}

public sealed class SshKeyPairResult
{
    public required string PublicLine { get; init; }
    public required string PrivateOpenSsh { get; init; }
    public required string Comment { get; init; }
    public required string Fingerprint { get; init; }
    public required int KeySizeBits { get; init; }
}

public enum SshImportKind
{
    PublicLine,
    PrivateKey,
}

public sealed class SshImportResult
{
    public required SshImportKind Kind { get; init; }
    public required string Algorithm { get; init; }
    public required int KeySizeBits { get; init; }
    public required string Comment { get; init; }
    public required string PublicLine { get; init; }
    public required string? PrivateText { get; init; }
    public required string Fingerprint { get; init; }
    public required bool PassphraseProtected { get; init; }
}

/// <summary>All managed SSH key operations (BouncyCastle + SSH.NET under the hood — no external processes).</summary>
public sealed class SshService
{
    private static readonly string[] KnownPublicLineAlgorithms =
    {
        "ssh-ed25519", "ssh-rsa", "ecdsa-sha2-nistp256", "ecdsa-sha2-nistp384", "ecdsa-sha2-nistp521",
    };

    private static readonly string[] PrivatePemMarkers =
    {
        "BEGIN OPENSSH PRIVATE KEY",
        "BEGIN RSA PRIVATE KEY",
        "BEGIN EC PRIVATE KEY",
        "BEGIN PRIVATE KEY",
        "BEGIN ENCRYPTED PRIVATE KEY",
        "BEGIN DSA PRIVATE KEY",
    };

    public static SshKeyPairResult GenerateKeyPair(SshAlgorithm algorithm, string comment)
    {
        switch (algorithm)
        {
            case SshAlgorithm.Ed25519:
            {
                var generator = new Ed25519KeyPairGenerator();
                generator.Init(new Ed25519KeyGenerationParameters(new SecureRandom()));
                var keyPair = generator.GenerateKeyPair();
                var privateKey = (Ed25519PrivateKeyParameters)keyPair.Private;
                var publicKey = (Ed25519PublicKeyParameters)keyPair.Public;

                var pub = publicKey.GetEncoded();           // 32 bytes
                var seed = privateKey.GetEncoded();         // 32 bytes
                var blob = OpenSshKeyFormat.BuildEd25519PublicBlob(pub);
                var privateText = OpenSshKeyFormat.WriteUnencryptedPrivateContainer(
                    "ssh-ed25519", blob, seed, pub, null, null, null, null, null, null, comment);
                return new SshKeyPairResult
                {
                    PublicLine = OpenSshKeyFormat.BuildPublicKeyLine("ssh-ed25519", blob, comment),
                    PrivateOpenSsh = privateText,
                    Comment = comment,
                    Fingerprint = OpenSshKeyFormat.Fingerprint(blob),
                    KeySizeBits = 256,
                };
            }
            case SshAlgorithm.Rsa2048:
            case SshAlgorithm.Rsa3072:
            case SshAlgorithm.Rsa4096:
            {
                var bits = algorithm switch
                {
                    SshAlgorithm.Rsa2048 => 2048,
                    SshAlgorithm.Rsa3072 => 3072,
                    _ => 4096,
                };
                var generator = new RsaKeyPairGenerator();
                generator.Init(new RsaKeyGenerationParameters(
                    BigInteger.ValueOf(0x10001), new SecureRandom(), bits, 24));
                var keyPair = generator.GenerateKeyPair();
                var priv = (RsaPrivateCrtKeyParameters)keyPair.Private;

                var blob = OpenSshKeyFormat.BuildRsaPublicBlob(priv.PublicExponent, priv.Modulus);
                var privateText = OpenSshKeyFormat.WriteUnencryptedPrivateContainer(
                    "ssh-rsa", blob, null, null,
                    priv.Modulus, priv.PublicExponent, priv.Exponent, priv.QInv, priv.P, priv.Q, comment);
                return new SshKeyPairResult
                {
                    PublicLine = OpenSshKeyFormat.BuildPublicKeyLine("ssh-rsa", blob, comment),
                    PrivateOpenSsh = privateText,
                    Comment = comment,
                    Fingerprint = OpenSshKeyFormat.Fingerprint(blob),
                    KeySizeBits = bits,
                };
            }
            default:
                throw new ArgumentOutOfRangeException(nameof(algorithm), algorithm, null);
        }
    }

    /// <summary>Auto-detects and validates an OpenSSH private key, PEM private key, or an authorized_keys-style public line.</summary>
    /// <summary>Checks whether a passphrase unlocks a stored SSH private key.</summary>
    public static PassphraseTestResult TestPassphrase(string privateText, string? passphrase)
    {
        try
        {
            return ParseImport(privateText, passphrase).PassphraseProtected
                ? PassphraseTestResult.Correct
                : PassphraseTestResult.NotProtected;
        }
        catch (InvalidDataException ex) when (ex.Message.Contains("passphrase", StringComparison.OrdinalIgnoreCase))
        {
            return PassphraseTestResult.Incorrect;
        }
    }

    public static SshImportResult ParseImport(string text, string? passphrase = null)
    {
        var trimmed = text.Trim();
        if (IsPrivatePem(trimmed))
        {
            return ParsePrivate(trimmed, passphrase);
        }
        if (LooksLikePublicLine(trimmed))
        {
            return ParsePublicLine(trimmed);
        }
        throw new InvalidDataException("Input is not a recognizable SSH private key or public key line.");
    }

    private static bool IsPrivatePem(string text)
    {
        return PrivatePemMarkers.Any(m => text.Contains(m, StringComparison.Ordinal));
    }

    private static bool LooksLikePublicLine(string text)
    {
        var first = text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries).FirstOrDefault() ?? "";
        return KnownPublicLineAlgorithms.Any(a => a.Equals(first, StringComparison.Ordinal));
    }

    private static SshImportResult ParsePublicLine(string text)
    {
        var (algorithm, blob, comment, fingerprint, bits) = OpenSshKeyFormat.ParsePublicLine(text);
        return new SshImportResult
        {
            Kind = SshImportKind.PublicLine,
            Algorithm = algorithm,
            KeySizeBits = bits,
            Comment = comment,
            PublicLine = OpenSshKeyFormat.BuildPublicKeyLine(algorithm, blob, comment),
            PrivateText = null,
            Fingerprint = fingerprint,
            PassphraseProtected = false,
        };
    }

    private static SshImportResult ParsePrivate(string text, string? passphrase)
    {
        if (text.Contains("BEGIN OPENSSH PRIVATE KEY"))
        {
            try
            {
                var raw = OpenSshKeyFormat.ParseUnencryptedPrivate(text);
                ValidateWithSshDotNet(text);
                return new SshImportResult
                {
                    Kind = SshImportKind.PrivateKey,
                    Algorithm = raw.Algorithm,
                    KeySizeBits = raw.Algorithm == "ssh-ed25519" ? 256 : (int)raw.N!.BitLength,
                    Comment = raw.Comment,
                    PublicLine = BuildLineFromRaw(raw),
                    PrivateText = text,
                    Fingerprint = OpenSshKeyFormat.Fingerprint(raw.PublicBlob),
                    PassphraseProtected = false,
                };
            }
            catch (OpenSshKeyFormat.SshEncryptedException)
            {
                // fall through to the SSH.NET (bcrypt KDF) path below
            }
        }

        return ParsePrivateViaSshDotNet(text, passphrase);
    }

    private static SshImportResult ParsePrivateViaSshDotNet(string text, string? passphrase)
    {
        if (string.IsNullOrEmpty(passphrase))
        {
            using var probeStream = new MemoryStream(Encoding.UTF8.GetBytes(text));
            try
            {
                using var probe = new PrivateKeyFile(probeStream);
            }
            catch (Exception)
            {
                throw new InvalidDataException("This SSH private key is passphrase-protected — enter the key passphrase to import it.");
            }
        }

        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(text));
        Renci.SshNet.Security.Key key;
        try
        {
            var pkFile = string.IsNullOrEmpty(passphrase) ? new PrivateKeyFile(stream) : new PrivateKeyFile(stream, passphrase);
            key = pkFile.Key;
        }
        catch (Exception ex) when (passphrase is not null)
        {
            throw new InvalidDataException($"Wrong or unreadable SSH key passphrase: {ex.Message}");
        }
        catch (Exception ex)
        {
            throw new InvalidDataException($"Could not read SSH private key: {ex.Message}");
        }

        var (algorithm, blob, comment, fingerprint, bits) = DescribeKey(key)
            ?? throw new NotSupportedException("This SSH key type is not supported for import (only Ed25519 and RSA are).");

        return new SshImportResult
        {
            Kind = SshImportKind.PrivateKey,
            Algorithm = algorithm,
            KeySizeBits = bits,
            Comment = comment,
            PublicLine = OpenSshKeyFormat.BuildPublicKeyLine(algorithm, blob, comment),
            PrivateText = text,
            Fingerprint = fingerprint,
            PassphraseProtected = true,
        };
    }

    private static (string Algorithm, byte[] Blob, string Comment, string Fingerprint, int Bits)? DescribeKey(Renci.SshNet.Security.Key key)
    {
        switch (key)
        {
            case Renci.SshNet.Security.ED25519Key ed:
            {
                var blob = OpenSshKeyFormat.BuildEd25519PublicBlob(ed.PublicKey);
                return ("ssh-ed25519", blob, ed.Comment ?? "", OpenSshKeyFormat.Fingerprint(blob), 256);
            }
            case Renci.SshNet.Security.RsaKey rsa:
            {
                var blob = OpenSshKeyFormat.BuildRsaPublicBlob(ToBcBigInteger(rsa.Exponent), ToBcBigInteger(rsa.Modulus));
                return ("ssh-rsa", blob, rsa.Comment ?? "", OpenSshKeyFormat.Fingerprint(blob), rsa.KeyLength);
            }
            default:
                return null;
        }
    }

    private static Org.BouncyCastle.Math.BigInteger ToBcBigInteger(System.Numerics.BigInteger value)
    {
        if (value.Sign < 0) throw new InvalidDataException("Unexpected negative SSH key component.");
        var littleEndian = value.ToByteArray(); // little-endian two's complement; positive values get a redundant 0x00 at the end
        if (littleEndian.Length > 1 && littleEndian[^1] == 0)
        {
            Array.Resize(ref littleEndian, littleEndian.Length - 1);
        }
        Array.Reverse(littleEndian);
        return new Org.BouncyCastle.Math.BigInteger(littleEndian);
    }

    private static string BuildLineFromRaw(OpenSshKeyFormat.RawPrivateKey raw)
    {
        if (raw.Algorithm == "ssh-ed25519" && raw.EdPublicKey is not null)
        {
            var blob = OpenSshKeyFormat.BuildEd25519PublicBlob(raw.EdPublicKey);
            return OpenSshKeyFormat.BuildPublicKeyLine("ssh-ed25519", blob, raw.Comment);
        }
        if (raw.Algorithm == "ssh-rsa" && raw.N is not null && raw.E is not null)
        {
            var blob = OpenSshKeyFormat.BuildRsaPublicBlob(raw.E!, raw.N!);
            return OpenSshKeyFormat.BuildPublicKeyLine("ssh-rsa", blob, raw.Comment);
        }
        return OpenSshKeyFormat.BuildPublicKeyLine(raw.Algorithm, raw.PublicBlob, raw.Comment);
    }

    private static void ValidateWithSshDotNet(string privateText)
    {
        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(privateText));
        using var pkFile = new PrivateKeyFile(stream);
    }
}
