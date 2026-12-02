namespace KeyManager.Core.Vault;

/// <summary>Thrown when the master password is wrong or the vault payload is corrupted.</summary>
public class VaultException : Exception
{
    public VaultException(string message) : base(message) { }
}

/// <summary>Thrown when a file is not a KeyManager vault at all.</summary>
public sealed class VaultFormatException : VaultException
{
    public VaultFormatException(string message) : base(message) { }
}

/// <summary>
/// Encrypts/decrypts vault payloads with AES-256-GCM under an Argon2id-derived key.
/// Blob layout: magic "KMGV" | version byte | 16B salt | 12B nonce | ciphertext+16B tag.
/// </summary>
public static class VaultCrypto
{
    // OWASP-recommended Argon2id parameters: m=19 MiB, t=2, p=1 (single lane).
    private const int Argon2MemoryKiB = 19456;
    private const int Argon2Iterations = 2;
    private const int Argon2Parallelism = 1;

    private static readonly byte[] Magic = "KMGV"u8.ToArray();
    private const byte Version = 1;
    private const int SaltSize = 16;
    private const int NonceSize = 12;
    private const int TagSize = 16;

    public static byte[] CreateBlob(byte[] plaintext, string password)
    {
        ArgumentNullException.ThrowIfNull(plaintext);
        ArgumentNullException.ThrowIfNull(password);

        var salt = System.Security.Cryptography.RandomNumberGenerator.GetBytes(SaltSize);
        var nonce = System.Security.Cryptography.RandomNumberGenerator.GetBytes(NonceSize);
        var key = DeriveKey(password, salt);

        var cipher = new byte[plaintext.Length];
        var tag = new byte[TagSize];
        var noAssociated = Array.Empty<byte>();
        using (var aes = new System.Security.Cryptography.AesGcm(key, TagSize))
        {
            aes.Encrypt(nonce, plaintext, cipher, tag, noAssociated);
        }

        var blob = new byte[Magic.Length + 1 + SaltSize + NonceSize + cipher.Length + TagSize];
        var offset = 0;
        Magic.AsSpan().CopyTo(blob);
        offset += Magic.Length;
        blob[offset++] = Version;
        salt.AsSpan().CopyTo(blob.AsSpan(offset));
        offset += SaltSize;
        nonce.AsSpan().CopyTo(blob.AsSpan(offset));
        offset += NonceSize;
        cipher.AsSpan().CopyTo(blob.AsSpan(offset));
        offset += cipher.Length;
        tag.AsSpan().CopyTo(blob.AsSpan(offset));
        return blob;
    }

    public static byte[] OpenBlob(byte[] blob, string password)
    {
        ArgumentNullException.ThrowIfNull(blob);
        ArgumentNullException.ThrowIfNull(password);

        var minLen = Magic.Length + 1 + SaltSize + NonceSize + TagSize;
        if (blob.Length < minLen || !blob.AsSpan(0, Magic.Length).SequenceEqual(Magic))
            throw new VaultFormatException("This file is not a KeyManager vault (unexpected format).");
        if (blob[Magic.Length] != Version)
            throw new VaultFormatException($"Unsupported vault version {blob[Magic.Length]}.");

        var offset = Magic.Length + 1;
        var salt = blob[offset..(offset += SaltSize)];
        var nonce = blob[offset..(offset += NonceSize)];
        var cipherLen = blob.Length - offset - TagSize;
        if (cipherLen < 0)
            throw new VaultFormatException("Vault payload is truncated.");
        var cipher = blob[offset..(offset += cipherLen)];
        var tag = blob[offset..];

        var key = DeriveKey(password, salt);
        var plaintext = new byte[cipher.Length];
        try
        {
            using var aes = new System.Security.Cryptography.AesGcm(key, TagSize);
            aes.Decrypt(nonce, cipher, tag, plaintext, Array.Empty<byte>());
        }
        catch (System.Security.Cryptography.CryptographicException)
        {
            throw new VaultException("Invalid master password, or the vault file is corrupted.");
        }
        return plaintext;
    }

    private static byte[] DeriveKey(string password, byte[] salt)
    {
        var parameters = new Org.BouncyCastle.Crypto.Parameters.Argon2Parameters.Builder(
            Org.BouncyCastle.Crypto.Parameters.Argon2Parameters.Argon2id)
            .WithSalt(salt)
            .WithParallelism(Argon2Parallelism)
            .WithMemoryAsKB(Argon2MemoryKiB)
            .WithIterations(Argon2Iterations)
            .Build();
        var generator = new Org.BouncyCastle.Crypto.Generators.Argon2BytesGenerator();
        generator.Init(parameters);
        var key = new byte[32];
        generator.GenerateBytes(System.Text.Encoding.UTF8.GetBytes(password), key, 0, key.Length);
        return key;
    }
}
