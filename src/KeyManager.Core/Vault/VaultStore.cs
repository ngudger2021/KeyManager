using System.Text.Json;

namespace KeyManager.Core.Vault;

/// <summary>
/// In-memory view of a vault plus persistence. The master password is held in memory
/// (needed to persist future changes); vault files are encrypted with VaultCrypto.
/// </summary>
public sealed class VaultStore
{
    public const int CurrentSchemaVersion = 1;

    private string _password;
    private KeyVaultDocument _document;

    private VaultStore(string password, KeyVaultDocument document)
    {
        _password = password;
        _document = document;
    }

    public IReadOnlyList<KeyEntry> Entries => _document.Entries;
    public string MasterPassword => _password;

    public static VaultStore CreateNew(string masterPassword)
    {
        if (string.IsNullOrEmpty(masterPassword)) throw new VaultException("Master password must not be empty.");
        return new VaultStore(masterPassword, new KeyVaultDocument { SchemaVersion = CurrentSchemaVersion });
    }

    public static VaultStore Load(string path, string masterPassword)
    {
        byte[] blob;
        try
        {
            blob = File.ReadAllBytes(path);
        }
        catch (IOException ex)
        {
            throw new VaultFormatException($"Cannot read vault file: {ex.Message}");
        }
        byte[] plaintext;
        try
        {
            plaintext = VaultCrypto.OpenBlob(blob, masterPassword);
        }
        catch (VaultFormatException)
        {
            throw;
        }
        catch (VaultException)
        {
            throw;
        }
        KeyVaultDocument? document;
        try
        {
            document = JsonSerializer.Deserialize<KeyVaultDocument>(plaintext);
        }
        catch (JsonException ex)
        {
            throw new VaultFormatException("The vault decrypted but its contents are damaged: " + ex.Message);
        }
        document = document
            ?? throw new VaultFormatException("Vault payload is not a valid KeyManager document.");
        if (document.SchemaVersion != CurrentSchemaVersion)
            throw new VaultFormatException($"Unsupported vault schema version {document.SchemaVersion}.");
        return new VaultStore(masterPassword, document);
    }

    public void Save(string path)
    {
        var plaintext = JsonSerializer.SerializeToUtf8Bytes(_document);
        var blob = VaultCrypto.CreateBlob(plaintext, _password);

        // Crash-safe save: write a temp file next to the vault, then swap it in. The previous
        // version is kept as "<vault>.bak" so a failed write can never destroy the only copy.
        var full = Path.GetFullPath(path);
        var directory = Path.GetDirectoryName(full)!;
        Directory.CreateDirectory(directory);
        var temp = full + ".tmp";
        File.WriteAllBytes(temp, blob);
        if (File.Exists(full))
        {
            File.Replace(temp, full, full + ".bak");
        }
        else
        {
            File.Move(temp, full);
        }
    }

    /// <summary>Writes a copy of the current vault (same master password) to another location.</summary>
    public void SaveCopy(string path) => Save(path);

    public void ChangeMasterPassword(string newPassword)
    {
        if (string.IsNullOrEmpty(newPassword)) throw new VaultException("Master password must not be empty.");
        _password = newPassword;
    }

    public void Add(KeyEntry entry) => _document.Entries.Add(entry);

    public bool Remove(string id)
    {
        var entry = _document.Entries.FirstOrDefault(e => e.Id == id);
        if (entry is null) return false;
        return _document.Entries.Remove(entry);
    }
}
