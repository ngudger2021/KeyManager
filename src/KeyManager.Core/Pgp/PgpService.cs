using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using KeyManager.Core;
using Org.BouncyCastle.Bcpg;
using Org.BouncyCastle.Bcpg.OpenPgp;
using PgpCore;

namespace KeyManager.Core.Pgp;

public sealed class PgpKeyPairResult
{
    public required string PublicArmored { get; init; }
    public required string PrivateArmored { get; init; }
    public required string Fingerprint { get; init; }
    public required string[] UserIds { get; init; }
}

public enum PgpArmoredKind
{
    PublicKey,
    PrivateKey,
}

public sealed class PgpImportResult
{
    public required PgpArmoredKind Kind { get; init; }
    public required string Fingerprint { get; init; }
    public required string[] UserIds { get; init; }
    public required bool HasPrivate { get; init; }

    /// <summary>Armored public key (derived from the private key when only private was provided).</summary>
    public required string PublicArmored { get; init; }

    /// <summary>Armored secret keyring, or null for public-only imports.</summary>
    public required string? PrivateArmored { get; init; }
}

public sealed record PgpKeyDetails(
    string Fingerprint,
    string[] UserIds,
    string Algorithm,
    int Bits,
    DateTime CreatedUtc,
    DateTime? ExpiresUtc,
    bool HasPrivate,
    bool PassphraseProtected,
    int SubkeyCount);

/// <summary>All managed PGP operations (PgpCore/BouncyCastle under the hood — no external processes).</summary>
public sealed class PgpService
{
    public const string NoUsableKeyMessage =
        "This PGP key has no usable encryption key — its encryption subkey is expired or revoked. Choose a different key, or extend/renew the key in the tool that created it and import the updated public key.";

    private const string PublicHeader = "-----BEGIN PGP PUBLIC KEY BLOCK-----";
    private const string PrivateHeader = "-----BEGIN PGP PRIVATE KEY BLOCK-----";

    public static PgpKeyPairResult GenerateKeyPair(string name, string? email, int keySizeBits, string? passphrase = null)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Name is required.", nameof(name));
        var userId = string.IsNullOrWhiteSpace(email) ? name : $"{name} <{email}>";

        var pgp = new PGP();
        using var pubStream = new MemoryStream();
        using var privStream = new MemoryStream();
        pgp.GenerateKey(pubStream, privStream, username: userId, password: passphrase, strength: keySizeBits, certainty: 24, armor: true);

        pubStream.Position = 0;
        privStream.Position = 0;
        var publicArmored = new StreamReader(pubStream, Encoding.UTF8).ReadToEnd().Trim();
        var privateArmored = new StreamReader(privStream, Encoding.UTF8).ReadToEnd().Trim();

        var info = InspectKeyInfos(privateArmored).First(i => i.IsMasterKey);
        return new PgpKeyPairResult
        {
            PublicArmored = publicArmored,
            PrivateArmored = privateArmored,
            Fingerprint = FormatFingerprint(info.PrimaryFingerprint ?? info.Fingerprint),
            UserIds = info.UserIds ?? Array.Empty<string>(),
        };
    }

    /// <summary>
    /// Converts a binary (non-armored) OpenPGP key file (.pgp/.gpg) into armored key blocks, one per key.
    /// Returns an empty list when the data is not an OpenPGP public/secret key.
    /// </summary>
    public static List<string> ArmorBinaryKeys(byte[] data)
    {
        var blocks = new List<string>();
        try
        {
            using var input = new MemoryStream(data);
            using var decoder = PgpUtilities.GetDecoderStream(input);
            var factory = new PgpObjectFactory(decoder);
            object? obj;
            while ((obj = factory.NextPgpObject()) is not null)
            {
                if (obj is not PgpSecretKeyRing && obj is not PgpPublicKeyRing) continue;
                using var output = new MemoryStream();
                using (var armored = new ArmoredOutputStream(output))
                {
                    if (obj is PgpSecretKeyRing secretRing) secretRing.Encode(armored);
                    else ((PgpPublicKeyRing)obj).Encode(armored);
                }
                blocks.Add(Encoding.UTF8.GetString(output.ToArray()).Replace("\r\n", "\n").Trim());
            }
        }
        catch
        {
            // not an OpenPGP key file
        }
        return blocks;
    }

    /// <summary>Describes an armored public or private key block without needing its passphrase.</summary>
    public static PgpKeyDetails GetKeyDetails(string armored)
    {
        var parsed = ParseArmored(armored);
        using var input = new MemoryStream(Encoding.UTF8.GetBytes(armored));
        using var decoder = PgpUtilities.GetDecoderStream(input);
        var factory = new PgpObjectFactory(decoder);
        object? obj;
        while ((obj = factory.NextPgpObject()) is not null)
        {
            PgpPublicKey? master = null;
            var count = 0;
            if (obj is PgpSecretKeyRing secretRing)
            {
                master = secretRing.GetSecretKey().PublicKey;
                count = secretRing.GetPublicKeys().Cast<PgpPublicKey>().Count() - 1;
            }
            else if (obj is PgpPublicKeyRing publicRing)
            {
                master = publicRing.GetPublicKeys().Cast<PgpPublicKey>().FirstOrDefault(k => k.IsMasterKey);
                count = publicRing.GetPublicKeys().Cast<PgpPublicKey>().Count() - 1;
            }
            if (master is null) continue;

            var algorithm = master.Algorithm switch
            {
                PublicKeyAlgorithmTag.RsaGeneral or PublicKeyAlgorithmTag.RsaEncrypt or PublicKeyAlgorithmTag.RsaSign => "RSA",
                PublicKeyAlgorithmTag.Dsa => "DSA",
                PublicKeyAlgorithmTag.ECDsa => "ECDSA",
                PublicKeyAlgorithmTag.EdDsa => "EdDSA",
                var other => other.ToString(),
            };
            var protectedKey = parsed.HasPrivate && TestPassphrase(armored, "") == PassphraseTestResult.Incorrect;
            return new PgpKeyDetails(parsed.Fingerprint, parsed.UserIds, algorithm, master.BitStrength,
                master.CreationTime.ToUniversalTime(), GetExpiryUtc(armored), parsed.HasPrivate, protectedKey, Math.Max(0, count));
        }
        throw new InvalidDataException("No key found in the PGP block.");
    }

    /// <summary>Checks whether a passphrase unlocks the (master) secret key of an armored private key block.</summary>
    public static PassphraseTestResult TestPassphrase(string privateArmored, string? passphrase)
    {
        using var input = new MemoryStream(Encoding.UTF8.GetBytes(privateArmored));
        using var decoder = PgpUtilities.GetDecoderStream(input);
        var factory = new PgpObjectFactory(decoder);
        object? obj;
        while ((obj = factory.NextPgpObject()) is not null)
        {
            if (obj is not PgpSecretKeyRing ring) continue;
            var key = ring.GetSecretKey();
            if (key.KeyEncryptionAlgorithm == SymmetricKeyAlgorithmTag.Null) return PassphraseTestResult.NotProtected;
            try
            {
                key.ExtractPrivateKey((passphrase ?? "").ToCharArray());
                return PassphraseTestResult.Correct;
            }
            catch (PgpException)
            {
                return PassphraseTestResult.Incorrect;
            }
        }
        throw new InvalidDataException("No private key found in the stored key block.");
    }

    /// <summary>Key IDs a PGP message was encrypted to (armored text or binary). Empty if unreadable or hidden recipients.</summary>
    public static IReadOnlyList<long> GetRecipientKeyIds(Stream input)
    {
        try
        {
            using var decoder = PgpUtilities.GetDecoderStream(input);
            var factory = new PgpObjectFactory(decoder);
            object? obj;
            while ((obj = factory.NextPgpObject()) is not null)
            {
                if (obj is PgpEncryptedDataList list)
                {
                    return list.GetEncryptedDataObjects().Cast<PgpEncryptedData>()
                        .OfType<PgpPublicKeyEncryptedData>().Select(d => d.KeyId).Where(id => id != 0).ToList();
                }
            }
        }
        catch
        {
            // not a readable PGP message
        }
        return Array.Empty<long>();
    }

    public static IReadOnlyList<long> GetRecipientKeyIds(string armoredMessage) =>
        GetRecipientKeyIds(new MemoryStream(Encoding.UTF8.GetBytes(armoredMessage)));

    public static IReadOnlyList<long> GetRecipientKeyIdsFromFile(string path)
    {
        using var stream = File.OpenRead(path);
        return GetRecipientKeyIds(stream);
    }

    /// <summary>All key IDs (master and subkeys) contained in an armored public or private key block.</summary>
    public static HashSet<long> GetKeyIds(string armoredKey)
    {
        var ids = new HashSet<long>();
        try
        {
            using var input = new MemoryStream(Encoding.UTF8.GetBytes(armoredKey));
            using var decoder = PgpUtilities.GetDecoderStream(input);
            var factory = new PgpObjectFactory(decoder);
            object? obj;
            while ((obj = factory.NextPgpObject()) is not null)
            {
                if (obj is PgpSecretKeyRing secretRing)
                    foreach (var key in secretRing.GetSecretKeys().Cast<PgpSecretKey>()) ids.Add(key.KeyId);
                else if (obj is PgpPublicKeyRing publicRing)
                    foreach (var key in publicRing.GetPublicKeys().Cast<PgpPublicKey>()) ids.Add(key.KeyId);
            }
        }
        catch
        {
            // unreadable key block: no ids
        }
        return ids;
    }

    /// <summary>
    /// Returns the date after which the key can no longer be used to encrypt (the master key's expiry, or the point
    /// where every encryption subkey has expired), or null if it never expires.
    /// </summary>
    public static DateTime? GetExpiryUtc(string armored)
    {
        try
        {
            using var input = new MemoryStream(Encoding.UTF8.GetBytes(armored));
            using var decoder = PgpUtilities.GetDecoderStream(input);
            var factory = new PgpObjectFactory(decoder);
            object? obj;
            while ((obj = factory.NextPgpObject()) is not null)
            {
                IEnumerable<PgpPublicKey>? keys = obj switch
                {
                    PgpPublicKeyRing publicRing => publicRing.GetPublicKeys().Cast<PgpPublicKey>(),
                    PgpSecretKeyRing secretRing => secretRing.GetPublicKeys().Cast<PgpPublicKey>(),
                    _ => null,
                };
                if (keys is null) continue;
                var list = keys.ToList();
                var master = list.FirstOrDefault(k => k.IsMasterKey);
                if (master is null) continue;

                DateTime? Expiry(PgpPublicKey k)
                {
                    var seconds = k.GetValidSeconds();
                    return seconds > 0 ? k.CreationTime.ToUniversalTime().AddSeconds(seconds) : null;
                }

                var masterExpiry = Expiry(master);
                var encryptionKeys = list.Where(k => !k.IsMasterKey && k.IsEncryptionKey).ToList();
                DateTime? encryptionExpiry = null;
                if (encryptionKeys.Count > 0 && encryptionKeys.All(k => Expiry(k) is not null))
                {
                    encryptionExpiry = encryptionKeys.Max(k => Expiry(k));
                }
                var candidates = new[] { masterExpiry, encryptionExpiry }.Where(d => d is not null).Select(d => d!.Value).ToList();
                return candidates.Count == 0 ? null : candidates.Min();
            }
        }
        catch
        {
            // unreadable key block: treat as "no expiry information"
        }
        return null;
    }

    /// <summary>Validates an armored public/private key block and extracts identity metadata.</summary>
    public static PgpImportResult ParseArmored(string armored, string? passphrase = null)
    {
        if (armored.Contains(PrivateHeader))
        {
            var infos = InspectKeyInfos(armored);
            var master = infos.FirstOrDefault(i => i.IsMasterKey)
                ?? throw new InvalidDataException("Could not find a master key in the private key block.");
            var publicArmored = ExtractPublicFromPrivate(armored, passphrase);
            return new PgpImportResult
            {
                Kind = PgpArmoredKind.PrivateKey,
                Fingerprint = FormatFingerprint(master.PrimaryFingerprint ?? master.Fingerprint),
                UserIds = master.UserIds ?? Array.Empty<string>(),
                HasPrivate = true,
                PublicArmored = publicArmored,
                PrivateArmored = armored.Trim(),
            };
        }

        if (armored.Contains(PublicHeader))
        {
            var infos = InspectKeyInfos(armored);
            var master = infos.FirstOrDefault(i => i.IsMasterKey)
                ?? throw new InvalidDataException("Could not find a master key in the public key block.");
            return new PgpImportResult
            {
                Kind = PgpArmoredKind.PublicKey,
                Fingerprint = FormatFingerprint(master.PrimaryFingerprint ?? master.Fingerprint),
                UserIds = master.UserIds ?? Array.Empty<string>(),
                HasPrivate = false,
                PublicArmored = armored.Trim(),
                PrivateArmored = null,
            };
        }

        throw new InvalidDataException("No PGP public or private key block found in the provided text.");
    }

    public static string ExtractPublicFromPrivate(string privateArmored, string? passphrase = null)
    {
        using var inStream = new MemoryStream(Encoding.UTF8.GetBytes(privateArmored));
        using var outStream = new MemoryStream();
        try
        {
            PGP.ExportPublicKeys(inStream, outStream, armor: true);
            return Encoding.UTF8.GetString(outStream.ToArray()).Trim();
        }
        catch (Exception)
        {
            // PgpCore cannot open passphrase-protected key rings without the passphrase; fall back to
            // BouncyCastle, which reads the public parts of a secret keyring directly.
        }

        inStream.Position = 0;
        var bundle = new PgpSecretKeyRingBundle(PgpUtilities.GetDecoderStream(inStream));
        var ring = bundle.GetKeyRings().Cast<PgpSecretKeyRing>().First();
        var keys = new List<PgpPublicKey>();
        foreach (PgpSecretKey secretKey in ring.GetSecretKeys())
        {
            keys.Add(secretKey.PublicKey
                ?? throw new InvalidDataException("Secret key has no public part."));
        }
        return AsciiArmorKeys(keys);
    }

    public static string EncryptText(IEnumerable<string> publicArmoredKeys, string text)
    {
        var keys = publicArmoredKeys.ToList();
        if (keys.Count == 0) throw new ArgumentException("At least one public key is required.", nameof(publicArmoredKeys));
        var pgp = new PGP(new EncryptionKeys(keys));
        try
        {
            return pgp.Encrypt(text);
        }
        catch (NoEncryptionKeyException)
        {
            throw new InvalidOperationException(NoUsableKeyMessage);
        }
    }

    public static string DecryptText(string privateArmored, string? passphrase, string armoredInput)
    {
        var pgp = new PGP(new EncryptionKeys(privateArmored, passphrase ?? ""));
        return pgp.DecryptArmoredString(armoredInput);
    }

    public static void EncryptFile(IEnumerable<string> publicArmoredKeys, string inputPath, string outputPath, bool armor)
    {
        var keys = publicArmoredKeys.ToList();
        if (keys.Count == 0) throw new ArgumentException("At least one public key is required.", nameof(publicArmoredKeys));
        try
        {
            var pgp = new PGP(new EncryptionKeys(keys));
            if (File.Exists(outputPath)) File.Delete(outputPath);
            pgp.EncryptFile(new FileInfo(inputPath), new FileInfo(outputPath), armor: armor);
        }
        catch (NoEncryptionKeyException)
        {
            throw new InvalidOperationException(NoUsableKeyMessage);
        }
    }

    public static void DecryptFile(string privateArmored, string? passphrase, string inputPath, string outputPath)
    {
        var pgp = new PGP(new EncryptionKeys(privateArmored, passphrase ?? ""));
        if (File.Exists(outputPath)) File.Delete(outputPath);
        pgp.DecryptFile(new FileInfo(inputPath), new FileInfo(outputPath));
    }

    public static string ClearSignText(string privateArmored, string? passphrase, string text)
    {
        var pgp = new PGP(new EncryptionKeys(privateArmored, passphrase ?? ""));
        return pgp.ClearSign(text);
    }

    /// <summary>Returns true when the clear-signed text verifies against the given keys.</summary>
    public static bool VerifyClearText(string publicArmored, string signedText)
    {
        var pgp = new PGP(new EncryptionKeys(publicArmored));
        try
        {
            return pgp.VerifyClear(signedText);
        }
        catch (Exception)
        {
            return false;
        }
    }

    private static IReadOnlyList<PgpCore.Models.PgpKeyInfo> InspectKeyInfos(string armored)
    {
        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(armored));
        return PGP.InspectKeys(stream);
    }

    private static string AsciiArmorKeys(List<PgpPublicKey> keys)
    {
        using var outStream = new MemoryStream();
        using (var armored = new ArmoredOutputStream(outStream))
        {
            foreach (var key in keys)
            {
                key.Encode(armored);
            }
        }
        outStream.Position = 0;
        return new StreamReader(outStream, Encoding.UTF8).ReadToEnd().Trim();
    }

    private static string FormatFingerprint(string? fingerprint)
    {
        if (string.IsNullOrEmpty(fingerprint)) return "";
        var hex = new string(fingerprint.Where(char.IsLetterOrDigit).ToArray()).ToUpperInvariant();
        var parts = new List<string>();
        for (var i = 0; i < hex.Length; i += 4) parts.Add(hex.Substring(i, Math.Min(4, hex.Length - i)));
        return string.Join(" ", parts);
    }
}
