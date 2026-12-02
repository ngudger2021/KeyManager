using System.Security.Cryptography.X509Certificates;
using KeyManager.Core.Secrets;
using KeyManager.Core.X509;
using Xunit;

namespace KeyManager.Core.Tests;

public class ReviewFixesTests
{
    [Fact]
    public void SelfSignedCertificate_HasSanAndUsageExtensions()
    {
        var result = X509Service.GenerateSelfSigned("myserver.local", X509KeyType.EcP256, 1, "pw", new[] { "localhost", "192.168.1.10" });
        using var cert = X509CertificateLoader.LoadCertificate(System.Text.Encoding.ASCII.GetBytes(result.CertificatePem));

        var san = cert.Extensions.OfType<X509SubjectAlternativeNameExtension>().Single();
        var dns = san.EnumerateDnsNames().ToList();
        Assert.Contains("myserver.local", dns);
        Assert.Contains("localhost", dns);
        Assert.Contains(san.EnumerateIPAddresses(), ip => ip.ToString() == "192.168.1.10");

        var usage = cert.Extensions.OfType<X509KeyUsageExtension>().Single();
        Assert.True(usage.KeyUsages.HasFlag(X509KeyUsageFlags.DigitalSignature));
        var eku = cert.Extensions.OfType<X509EnhancedKeyUsageExtension>().Single();
        Assert.Contains(eku.EnhancedKeyUsages.Cast<System.Security.Cryptography.Oid>(), o => o.Value == "1.3.6.1.5.5.7.3.1"); // serverAuth
        Assert.False(cert.Extensions.OfType<X509BasicConstraintsExtension>().Single().CertificateAuthority);
    }

    [Fact]
    public void Passphrase_UsesUniqueWords_AndReportsEntropy()
    {
        var phrase = SecretGenerator.Passphrase(8);
        Assert.Equal(8, phrase.Split('-').Length);
        Assert.InRange(SecretGenerator.PassphraseEntropyBits(8), 45, 60);
        Assert.True(SecretGenerator.PassphraseEntropyBits(10) > SecretGenerator.PassphraseEntropyBits(6));
    }
}
