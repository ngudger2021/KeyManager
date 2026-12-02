using System.Text.Json.Serialization;

namespace KeyManager.Core.Vault;

public enum KeyEntryType
{
    Pgp,
    Ssh,
    X509,
    Secret,
}

/// <summary>One managed key/secret record inside the vault.</summary>
public sealed class KeyEntry
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    public KeyEntryType Type { get; set; }
    public string Name { get; set; } = "";
    public DateTime CreatedUtc { get; set; } = DateTime.UtcNow;
    public string Algorithm { get; set; } = "";
    public int? KeySizeBits { get; set; }

    /// <summary>PGP armored public key / SSH authorized_keys line / X.509 PEM cert / null for secrets.</summary>
    public string? PublicData { get; set; }

    /// <summary>PGP armored secret keyring / OpenSSH private key / null for X.509 (PfxBase64 used) and secrets.</summary>
    public string? PrivateData { get; set; }

    /// <summary>X.509: base64 of the .pfx/.p12 file containing cert + private key.</summary>
    public string? PfxBase64 { get; set; }

    /// <summary>X.509: password protecting the stored .pfx.</summary>
    public string? PfxPassword { get; set; }

    /// <summary>Generated one-off secret values (passwords, raw AES keys, ...) or the PGP passphrase when the user chose "remember".</summary>
    public string? SecretData { get; set; }

    public string? Fingerprint { get; set; }
    public string? Comment { get; set; }
    public string? Notes { get; set; }

    /// <summary>Expiry of the key/certificate when known (X.509 NotAfter, PGP expiry).</summary>
    public DateTime? ExpiresUtc { get; set; }

    /// <summary>Pinned to the top of the list.</summary>
    public bool Favorite { get; set; }
}

public sealed class KeyVaultDocument
{
    public int SchemaVersion { get; set; } = 1;
    public List<KeyEntry> Entries { get; set; } = new();
}
