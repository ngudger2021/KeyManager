using KeyManager.Core.Pgp;
using Xunit;

namespace KeyManager.Core.Tests;

public class PgpTests
{
    private static PgpKeyPairResult GenKey(int bits = 2048, string? pass = null, string? name = null)
        => PgpService.GenerateKeyPair(name ?? "Alice Tester", "alice@example.com", bits, pass);

    [Fact]
    public void Generate_ReturnsValidArmoredPairWithMetadata()
    {
        var key = GenKey();
        Assert.StartsWith("-----BEGIN PGP PUBLIC KEY BLOCK-----", key.PublicArmored);
        Assert.StartsWith("-----BEGIN PGP PRIVATE KEY BLOCK-----", key.PrivateArmored);
        Assert.Equal(40, key.Fingerprint.Replace(" ", "").Length);
        Assert.Contains("Alice Tester", key.UserIds[0]);
        Assert.Contains("alice@example.com", key.UserIds[0]);
    }

    [Fact]
    public void Text_RoundTrips()
    {
        var key = GenKey();
        var cipher = PgpService.EncryptText(new[] { key.PublicArmored }, "attack at dawn çéü ☃");
        Assert.StartsWith("-----BEGIN PGP MESSAGE-----", cipher);
        var plain = PgpService.DecryptText(key.PrivateArmored, null, cipher);
        Assert.Equal("attack at dawn çéü ☃", plain);
    }

    [Fact]
    public void Text_MultiRecipient_DecryptableByEitherKey()
    {
        var a = GenKey(name: "A B");
        var b = GenKey(name: "C D");
        var cipher = PgpService.EncryptText(new[] { a.PublicArmored, b.PublicArmored }, "shared secret");
        Assert.Equal("shared secret", PgpService.DecryptText(a.PrivateArmored, null, cipher));
        Assert.Equal("shared secret", PgpService.DecryptText(b.PrivateArmored, null, cipher));
    }

    [Fact]
    public void Decrypt_WrongKey_Throws()
    {
        var a = GenKey(name: "E F");
        var b = GenKey(name: "G H");
        var cipher = PgpService.EncryptText(new[] { a.PublicArmored }, "for A only");
        Assert.ThrowsAny<Exception>(() => PgpService.DecryptText(b.PrivateArmored, null, cipher));
    }

    [Fact]
    public void PassphraseProtected_RoundTrip_WrongPassphraseFails()
    {
        var key = GenKey(pass: "pp1");
        var cipher = PgpService.EncryptText(new[] { key.PublicArmored }, "locked");
        Assert.Equal("locked", PgpService.DecryptText(key.PrivateArmored, "pp1", cipher));
        Assert.ThrowsAny<Exception>(() => PgpService.DecryptText(key.PrivateArmored, null, cipher));
    }

    [Fact]
    public void File_RoundTrips_ArmoredAndBinary()
    {
        var key = GenKey(name: "File T");
        var tmp = Path.Combine(Path.GetTempPath(), "kmpgp-" + Guid.NewGuid().ToString("N"));
        try
        {
            Directory.CreateDirectory(tmp);
            var src = Path.Combine(tmp, "report.txt");
            var enc = Path.Combine(tmp, "report.txt.pgp");
            var dec = Path.Combine(tmp, "report-clear.txt");
            File.WriteAllText(src, "file content body 42");

            PgpService.EncryptFile(new[] { key.PublicArmored }, src, enc, armor: true);
            var armoredText = File.ReadAllText(enc);
            Assert.StartsWith("-----BEGIN PGP MESSAGE-----", armoredText);

            PgpService.DecryptFile(key.PrivateArmored, null, enc, dec);
            Assert.Equal("file content body 42", File.ReadAllText(dec));

            PgpService.EncryptFile(new[] { key.PublicArmored }, src, enc, armor: false);
            Assert.False(File.ReadAllText(enc).StartsWith("-----BEGIN"), "binary output expected when armor=false");
            PgpService.DecryptFile(key.PrivateArmored, null, enc, dec);
            Assert.Equal("file content body 42", File.ReadAllText(dec));
        }
        finally
        {
            if (Directory.Exists(tmp)) Directory.Delete(tmp, recursive: true);
        }
    }

    [Fact]
    public void Import_ForeignArmoredKeys_WorkForEncryption()
    {
        var a = GenKey(name: "Import A");
        var privOnly = a.PrivateArmored;
        var parsed = PgpService.ParseArmored(privOnly);
        Assert.True(parsed.HasPrivate);
        Assert.NotNull(parsed.PrivateArmored);
        Assert.StartsWith("-----BEGIN PGP PUBLIC KEY BLOCK-----", parsed.PublicArmored);
        Assert.Equal(a.Fingerprint, parsed.Fingerprint);

        // Public-only import:
        var pubParsed = PgpService.ParseArmored(a.PublicArmored);
        Assert.False(pubParsed.HasPrivate);
        Assert.Null(pubParsed.PrivateArmored);

        // Imported public key from ParseArmored works to encrypt/decrypt.
        var cipher = PgpService.EncryptText(new[] { parsed.PublicArmored }, "hello import");
        Assert.Equal("hello import", PgpService.DecryptText(parsed.PrivateArmored!, null, cipher));
    }

    [Fact]
    public void ClearSign_Verifies()
    {
        var key = GenKey(name: "Signer S");
        var signed = PgpService.ClearSignText(key.PrivateArmored, null, "sign me");
        Assert.Contains("-----BEGIN PGP SIGNED MESSAGE-----", signed);
        Assert.True(PgpService.VerifyClearText(key.PublicArmored, signed));

        var tampered = signed.Replace("sign me", "sign me!");
        Assert.False(PgpService.VerifyClearText(key.PublicArmored, tampered));
    }

    [Fact]
    public void ParseArmored_GarbageInput_Throws()
    {
        Assert.ThrowsAny<Exception>(() => PgpService.ParseArmored("hello world, not a key at all"));
    }
}
