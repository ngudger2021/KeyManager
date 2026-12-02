using KeyManager.Core.Pgp;
using KeyManager.Core.Vault;

namespace KeyManager.App;

/// <summary>Finds which vault private keys can decrypt a given PGP message.</summary>
public static class KeyMatch
{
    public static List<KeyEntry> FindDecryptionKeys(IEnumerable<KeyEntry> candidates, IReadOnlyList<long> recipientIds) =>
        candidates
            .Where(e => e.PrivateData is not null && recipientIds.Any(PgpService.GetKeyIds(e.PrivateData).Contains))
            .OrderByDescending(e => e.SecretData is { Length: > 0 }) // prefer entries whose passphrase is remembered
            .ToList();

    /// <summary>True when every match is a copy of the same key (same fingerprint), so no choice is needed.</summary>
    public static bool AllSameKey(IReadOnlyList<KeyEntry> matches) =>
        matches.Count > 0 && matches.Select(m => m.Fingerprint ?? m.Id).Distinct().Count() == 1;

    public static string Describe(IReadOnlyList<long> ids) => string.Join(", ", ids.Select(i => i.ToString("X16")));
}
