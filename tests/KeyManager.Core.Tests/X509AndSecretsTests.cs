using KeyManager.Core.Secrets;
using KeyManager.Core.X509;
using Xunit;

namespace KeyManager.Core.Tests;

public class X509AndSecretsTests
{
    [Fact]
    public void GenerateSelfSigned_Rsa2048_PfxRoundTripsWithPrivateKey()
    {
        var result = X509Service.GenerateSelfSigned("km selftest", X509KeyType.Rsa2048, 3, "pfx-pass-1");
        Assert.StartsWith("-----BEGIN CERTIFICATE-----", result.CertificatePem);
        Assert.Equal(2048, result.KeySizeBits);

        using var ms = new MemoryStream(Convert.FromBase64String(result.PfxBase64));
        var store = new Org.BouncyCastle.Pkcs.Pkcs12StoreBuilder().Build();
        store.Load(ms, "pfx-pass-1".ToCharArray());
        var keyAliases = new List<string>();
        foreach (var alias in store.Aliases)
        {
            if (store.IsKeyEntry(alias)) keyAliases.Add(alias);
        }
        Assert.NotEmpty(keyAliases);
    }

    [Fact]
    public void GenerateSelfSigned_EcP256_Works()
    {
        var result = X509Service.GenerateSelfSigned("ec test", X509KeyType.EcP256, 1, "pw");
        Assert.Equal(256, result.KeySizeBits);
    }

    [Fact]
    public void ImportCertificateFile_Pfx_KeepsPrivateKey()
    {
        var gen = X509Service.GenerateSelfSigned("import me", X509KeyType.Rsa2048, 2, "pp");
        var path = Path.Combine(Path.GetTempPath(), "kmx-" + Guid.NewGuid().ToString("N") + ".pfx");
        try
        {
            File.WriteAllBytes(path, Convert.FromBase64String(gen.PfxBase64));
            var imported = X509Service.ImportCertificateFile(path, "pp");
            Assert.NotNull(imported.PfxBase64);
            Assert.Equal("pp", imported.PfxPassword);
            Assert.Contains("CN=import me", imported.Subject);
            Assert.Equal(gen.SerialHex, imported.SerialHex);
        }
        finally
        {
            if (File.Exists(path)) File.Delete(path);
        }
    }

    [Fact]
    public void ImportCertificateFile_PemPublicOnly()
    {
        var gen = X509Service.GenerateSelfSigned("pem only", X509KeyType.Rsa2048, 2, "pp");
        var path = Path.Combine(Path.GetTempPath(), "kmx-" + Guid.NewGuid().ToString("N") + ".cer");
        try
        {
            File.WriteAllText(path, gen.CertificatePem);
            var imported = X509Service.ImportCertificateFile(path);
            Assert.Null(imported.PfxBase64);
            Assert.Contains("CN=pem only", imported.Subject);
            Assert.StartsWith("-----BEGIN CERTIFICATE-----", imported.CertificatePem);
        }
        finally
        {
            if (File.Exists(path)) File.Delete(path);
        }
    }

    [Fact]
    public void Password_GuaranteedCharacterClasses()
    {
        for (var i = 0; i < 25; i++)
        {
            var pw = SecretGenerator.Password(16);
            Assert.Equal(16, pw.Length);
            Assert.Contains(pw, c => char.IsLower(c));
            Assert.Contains(pw, c => char.IsUpper(c));
            Assert.Contains(pw, c => char.IsDigit(c));
        }
        var pwSym = SecretGenerator.Password(24, includeSymbols: true);
        Assert.Contains(pwSym, c => PasswordAndSecretTestHelpers.IsSymbol(c));
    }

    [Fact]
    public void Aes256Key_Is32BytesEncoded()
    {
        var b64 = SecretGenerator.Aes256KeyBase64();
        Assert.Equal(32, Convert.FromBase64String(b64).Length);
        var hex = SecretGenerator.Aes256KeyHex();
        Assert.Equal(64, hex.Length);
        Assert.All(hex, c => Assert.True(Uri.IsHexDigit(c)));
        Assert.NotEqual(b64, SecretGenerator.Aes256KeyBase64());
    }

    [Fact]
    public void Passphrase_HasRequestedWords()
    {
        var phrase = SecretGenerator.Passphrase(5);
        Assert.Equal(5, phrase.Split('-').Length);
        Assert.All(phrase.Split('-'), w => Assert.False(string.IsNullOrWhiteSpace(w)));
    }

    [Fact]
    public void Uuid_ParsesAndDiffers()
    {
        var a = SecretGenerator.Uuid();
        var b = SecretGenerator.Uuid();
        Assert.NotEqual(a, b);
        Assert.True(Guid.TryParse(a, out _));
    }
}

public static class PasswordAndSecretTestHelpers
{
    public static bool IsSymbol(char c) => !char.IsLetterOrDigit(c);
}
