using System.Text;
using System.Text.RegularExpressions;
using KeyManager.Core.Pgp;
using KeyManager.Core.Ssh;
using KeyManager.Core.Vault;
using KeyManager.Core.X509;

namespace KeyManager.App;

/// <summary>One importable item found in a dropped file (a file can hold several keys).</summary>
public sealed class ImportCandidate
{
    public string Source { get; init; } = "";

    /// <summary>The key text (armored block, PEM block or public-key line); null for binary files.</summary>
    public string? Text { get; init; }

    /// <summary>Path of a binary certificate container (.pfx/.p12/.der); null for text keys.</summary>
    public string? BinaryPath { get; init; }

    public KeyEntryType? Type { get; set; }
    public string Name { get; set; } = "";
    public string Fingerprint { get; set; } = "";
    public bool HasPrivate { get; set; }
    public bool NeedsPassphrase { get; set; }
    public string? Passphrase { get; set; }
    public string? Error { get; set; }

    /// <summary>Full details, shown in the preview pane.</summary>
    public List<(string Label, string Value)> Details { get; } = new();

    /// <summary>Why the item is flagged (duplicate etc.); null when it is a plain new key.</summary>
    public string? Note { get; set; }

    public bool Duplicate { get; set; }
    public bool CanImport => Error is null && !NeedsPassphrase && Type is not null;

    public string Status =>
        Error is not null ? "Cannot import" :
        NeedsPassphrase ? "Passphrase needed" :
        Note ?? "New";

    public void Add(string label, string? value)
    {
        if (!string.IsNullOrWhiteSpace(value)) Details.Add((label, value!));
    }
}

/// <summary>Reads dropped key files and describes what is in them, without touching the vault.</summary>
public static class ImportAnalyzer
{
    private static readonly Regex PgpBlock = new(@"-----BEGIN PGP (PUBLIC|PRIVATE) KEY BLOCK-----.*?-----END PGP \1 KEY BLOCK-----", RegexOptions.Singleline | RegexOptions.Compiled);
    private static readonly Regex PemPrivate = new(@"-----BEGIN [A-Z ]*PRIVATE KEY-----.*?-----END [A-Z ]*PRIVATE KEY-----", RegexOptions.Singleline | RegexOptions.Compiled);
    private static readonly Regex PemCertificate = new(@"-----BEGIN CERTIFICATE-----.*?-----END CERTIFICATE-----", RegexOptions.Singleline | RegexOptions.Compiled);

    public static List<ImportCandidate> Analyze(string path, IEnumerable<KeyEntry> existing)
    {
        var existingList = existing.ToList();
        var source = Path.GetFileName(path);
        var result = new List<ImportCandidate>();
        try
        {
            var extension = Path.GetExtension(path).ToLowerInvariant();
            if (extension is ".pfx" or ".p12")
            {
                result.Add(AnalyzeCertificateFile(new ImportCandidate { Source = source, BinaryPath = path }, path, null));
            }
            else
            {
                var info = new FileInfo(path);
                if (info.Length > 2_000_000) throw new InvalidDataException("file is too large to be a key");
                var bytes = File.ReadAllBytes(path);
                if (bytes.Contains((byte)0))
                {
                    // binary: first try an OpenPGP key file (.pgp/.gpg), then a DER certificate
                    var pgpBlocks = PgpService.ArmorBinaryKeys(bytes);
                    if (pgpBlocks.Count > 0)
                        foreach (var block in pgpBlocks) result.Add(AnalyzePgp(source, block));
                    else
                        result.Add(AnalyzeCertificateFile(new ImportCandidate { Source = source, BinaryPath = path }, path, null));
                }
                else
                {
                    var text = Encoding.UTF8.GetString(bytes);
                    foreach (Match m in PgpBlock.Matches(text)) result.Add(AnalyzePgp(source, m.Value));
                    foreach (Match m in PemPrivate.Matches(text)) result.Add(AnalyzeSshPrivate(new ImportCandidate { Source = source, Text = m.Value }, null));
                    foreach (Match m in PemCertificate.Matches(text)) result.Add(AnalyzePemCertificate(source, m.Value));
                    foreach (var line in text.Split('\n').Select(l => l.Trim()).Where(l => l.StartsWith("ssh-") || l.StartsWith("ecdsa-sha2-")))
                        result.Add(AnalyzeSshPublic(source, line));
                }
            }
        }
        catch (Exception ex)
        {
            result.Add(new ImportCandidate { Source = source, Name = source, Error = ex.Message });
        }

        if (result.Count == 0)
        {
            result.Add(new ImportCandidate { Source = source, Name = source, Error = "Not recognized as PGP, SSH or certificate key material." });
        }
        foreach (var candidate in result) MarkDuplicate(candidate, existingList);
        return result;
    }

    /// <summary>Re-reads a candidate that needed a passphrase / password.</summary>
    public static ImportCandidate Retry(ImportCandidate candidate, string passphrase, IEnumerable<KeyEntry> existing)
    {
        ImportCandidate fresh;
        if (candidate.BinaryPath is not null)
            fresh = AnalyzeCertificateFile(new ImportCandidate { Source = candidate.Source, BinaryPath = candidate.BinaryPath }, candidate.BinaryPath, passphrase);
        else
            fresh = AnalyzeSshPrivate(new ImportCandidate { Source = candidate.Source, Text = candidate.Text }, passphrase);
        MarkDuplicate(fresh, existing.ToList());
        return fresh;
    }

    private static void MarkDuplicate(ImportCandidate c, List<KeyEntry> existing)
    {
        if (c.Error is not null || c.Type is null || string.IsNullOrEmpty(c.Fingerprint)) return;
        var match = existing.FirstOrDefault(e => e.Type == c.Type && e.Fingerprint == c.Fingerprint);
        if (match is null) return;
        if (c.Type == KeyEntryType.Pgp && c.HasPrivate && match.PrivateData is null)
        {
            c.Note = "Adds private key to existing";
        }
        else
        {
            c.Duplicate = true;
            c.Note = "Already in vault";
        }
        c.Add("Existing entry", match.Name);
    }

    private static ImportCandidate AnalyzePgp(string source, string block)
    {
        var c = new ImportCandidate { Source = source, Text = block, Type = KeyEntryType.Pgp };
        try
        {
            var d = PgpService.GetKeyDetails(block);
            c.Name = d.UserIds.FirstOrDefault() ?? d.Fingerprint;
            c.Fingerprint = d.Fingerprint;
            c.HasPrivate = d.HasPrivate;
            c.Add("Type", d.HasPrivate ? "PGP key pair (includes PRIVATE key)" : "PGP public key");
            foreach (var (id, i) in d.UserIds.Select((u, i) => (u, i))) c.Add(i == 0 ? "Identity" : "", id);
            c.Add("Fingerprint", d.Fingerprint);
            c.Add("Algorithm", $"{d.Algorithm} {d.Bits}-bit");
            c.Add("Created", d.CreatedUtc.ToLocalTime().ToString("yyyy-MM-dd"));
            c.Add("Expires", d.ExpiresUtc is { } e
                ? e.ToLocalTime().ToString("yyyy-MM-dd") + (e < DateTime.UtcNow ? "  (EXPIRED — cannot be used to encrypt)" : "")
                : "Never");
            c.Add("Subkeys", d.SubkeyCount.ToString());
            if (d.HasPrivate) c.Add("Passphrase", d.PassphraseProtected ? "Protected — you will be asked for it when decrypting or signing" : "None");
            c.Add("Source file", source);
        }
        catch (Exception ex)
        {
            c.Type = null;
            c.Name = source;
            c.Error = ex.Message;
        }
        return c;
    }

    private static ImportCandidate AnalyzeSshPrivate(ImportCandidate c, string? passphrase)
    {
        c.Type = KeyEntryType.Ssh;
        c.Passphrase = passphrase;
        try
        {
            var parsed = SshService.ParseImport(c.Text!, passphrase);
            c.Name = parsed.Comment.Length > 0 ? parsed.Comment : parsed.Fingerprint;
            c.Fingerprint = parsed.Fingerprint;
            c.HasPrivate = true;
            c.Add("Type", "SSH private key");
            c.Add("Name / comment", parsed.Comment);
            c.Add("Fingerprint", parsed.Fingerprint);
            c.Add("Algorithm", parsed.KeySizeBits is { } bits ? $"{parsed.Algorithm} {bits}-bit" : parsed.Algorithm);
            c.Add("Passphrase", parsed.PassphraseProtected ? "Protected (unlocked with the passphrase you entered)" : "None");
            c.Add("Public key", parsed.PublicLine);
            c.Add("Source file", c.Source);
        }
        catch (InvalidDataException ex) when (ex.Message.Contains("passphrase", StringComparison.OrdinalIgnoreCase))
        {
            c.Name = "Encrypted SSH private key";
            c.NeedsPassphrase = true;
            c.Add("Type", "SSH private key (encrypted)");
            c.Add("Details", passphrase is null
                ? "This key is passphrase-protected. Choose \"Enter passphrase…\" to read its details."
                : "That passphrase did not unlock the key.");
            c.Add("Source file", c.Source);
        }
        catch (Exception ex)
        {
            c.Type = null;
            c.Name = c.Source;
            c.Error = ex.Message;
        }
        return c;
    }

    private static ImportCandidate AnalyzeSshPublic(string source, string line)
    {
        var c = new ImportCandidate { Source = source, Text = line, Type = KeyEntryType.Ssh };
        try
        {
            var parsed = SshService.ParseImport(line);
            c.Name = parsed.Comment.Length > 0 ? parsed.Comment : parsed.Fingerprint;
            c.Fingerprint = parsed.Fingerprint;
            c.Add("Type", "SSH public key");
            c.Add("Name / comment", parsed.Comment);
            c.Add("Fingerprint", parsed.Fingerprint);
            c.Add("Algorithm", parsed.KeySizeBits is { } bits ? $"{parsed.Algorithm} {bits}-bit" : parsed.Algorithm);
            c.Add("Public key", parsed.PublicLine);
            c.Add("Source file", source);
        }
        catch (Exception ex)
        {
            c.Type = null;
            c.Name = source;
            c.Error = ex.Message;
        }
        return c;
    }

    private static ImportCandidate AnalyzePemCertificate(string source, string pem)
    {
        var temp = Path.Combine(Path.GetTempPath(), "km-preview-" + Guid.NewGuid().ToString("N") + ".cer");
        File.WriteAllText(temp, pem);
        try
        {
            return AnalyzeCertificateFile(new ImportCandidate { Source = source, Text = pem }, temp, null);
        }
        finally
        {
            File.Delete(temp);
        }
    }

    private static ImportCandidate AnalyzeCertificateFile(ImportCandidate c, string path, string? password)
    {
        c.Type = KeyEntryType.X509;
        c.Passphrase = password;
        try
        {
            var r = X509Service.ImportCertificateFile(path, password);
            c.Name = r.Subject;
            c.Fingerprint = r.Fingerprint;
            c.HasPrivate = r.PfxBase64 is not null;
            c.Add("Type", c.HasPrivate ? "X.509 certificate with PRIVATE key (.pfx)" : "X.509 certificate (public)");
            c.Add("Subject", r.Subject);
            c.Add("Issuer", r.Issuer);
            c.Add("Serial", r.SerialHex);
            c.Add("Fingerprint", r.Fingerprint);
            c.Add("Expires", r.NotAfterUtc.ToLocalTime().ToString("yyyy-MM-dd") + (r.NotAfterUtc < DateTime.UtcNow ? "  (EXPIRED)" : ""));
            c.Add("Source file", c.Source);
        }
        catch (InvalidDataException ex) when (c.BinaryPath is not null && Path.GetExtension(path).ToLowerInvariant() is ".pfx" or ".p12" && ex.Message.Contains("password", StringComparison.OrdinalIgnoreCase))
        {
            c.Name = "Password-protected .pfx";
            c.NeedsPassphrase = true;
            c.Add("Type", ".pfx / .p12 certificate container");
            c.Add("Details", password is null
                ? "This file is password-protected. Choose \"Enter passphrase…\" to read it."
                : "That password did not open the file.");
            c.Add("Source file", c.Source);
        }
        catch (Exception ex)
        {
            c.Type = null;
            c.Name = c.Source;
            c.Error = ex.Message;
        }
        return c;
    }
}
