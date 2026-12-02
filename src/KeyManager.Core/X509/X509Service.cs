using System.Security.Cryptography;
using System.Text;
using Org.BouncyCastle.Asn1.X9;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Generators;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Pkcs;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.X509;

namespace KeyManager.Core.X509;

public enum X509KeyType
{
    Rsa2048,
    Rsa3072,
    Rsa4096,
    EcP256,
}

public sealed class X509GenResult
{
    public required string CertificatePem { get; init; }
    public required string PfxBase64 { get; init; }
    public required string PfxPassword { get; init; }
    public required string Subject { get; init; }
    public required string SerialHex { get; init; }
    public required DateTime NotAfterUtc { get; init; }
    public required string Fingerprint { get; init; }
    public required int KeySizeBits { get; init; }
}

public sealed class X509ImportResult
{
    public required string CertificatePem { get; init; }
    public required string Subject { get; init; }
    public required string Issuer { get; init; }
    public required string SerialHex { get; init; }
    public required DateTime NotAfterUtc { get; init; }
    public required string Fingerprint { get; init; }

    /// <summary>Base64 of the .pfx/.p12 bytes when the import included the private key; otherwise null.</summary>
    public required string? PfxBase64 { get; init; }
    public required string? PfxPassword { get; init; }
}

/// <summary>Self-signed certificate generation and import via BouncyCastle (no external processes).</summary>
public sealed class X509Service
{
    public static X509GenResult GenerateSelfSigned(string commonName, X509KeyType keyType, int validYears, string? pfxPassword = null, IEnumerable<string>? alternativeNames = null)
    {
        if (string.IsNullOrWhiteSpace(commonName)) throw new ArgumentException("Common name is required.", nameof(commonName));
        var random = new SecureRandom();

        AsymmetricCipherKeyPair keyPair;
        string signatureAlgorithm;
        int keyBits;
        switch (keyType)
        {
            case X509KeyType.Rsa2048:
            case X509KeyType.Rsa3072:
            case X509KeyType.Rsa4096:
            {
                keyBits = keyType switch { X509KeyType.Rsa2048 => 2048, X509KeyType.Rsa3072 => 3072, _ => 4096 };
                var generator = new RsaKeyPairGenerator();
                generator.Init(new RsaKeyGenerationParameters(BigInteger.ValueOf(0x10001), random, keyBits, 24));
                keyPair = generator.GenerateKeyPair();
                signatureAlgorithm = "SHA256withRSA";
                break;
            }
            case X509KeyType.EcP256:
            {
                var curve = ECNamedCurveTable.GetByName("P-256")
                    ?? throw new InvalidOperationException("P-256 curve unavailable.");
                var domain = new ECDomainParameters(curve.Curve, curve.G, curve.N);
                var generator = new ECKeyPairGenerator();
                generator.Init(new ECKeyGenerationParameters(domain, random));
                keyPair = generator.GenerateKeyPair();
                signatureAlgorithm = "SHA256withECDSA";
                keyBits = 256;
                break;
            }
            default:
                throw new ArgumentOutOfRangeException(nameof(keyType), keyType, null);
        }

        var serial = BigInteger.ProbablePrime(120, random);
        var dnName = new Org.BouncyCastle.Asn1.X509.X509Name("CN=" + commonName);
        var generatorCert = new X509V3CertificateGenerator();
        generatorCert.SetSerialNumber(serial);
        generatorCert.SetIssuerDN(dnName);
        generatorCert.SetSubjectDN(dnName);
        generatorCert.SetNotBefore(DateTime.UtcNow.AddDays(-1));
        generatorCert.SetNotAfter(DateTime.UtcNow.AddYears(validYears));
        generatorCert.SetPublicKey(keyPair.Public);

        // Modern TLS clients require a Subject Alternative Name; add usage extensions so the certificate is usable
        // for HTTPS servers and client authentication out of the box.
        var names = new List<string> { commonName.Trim() };
        if (alternativeNames is not null) names.AddRange(alternativeNames.Select(n => n.Trim()).Where(n => n.Length > 0));
        var generalNames = names
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Select(n => System.Net.IPAddress.TryParse(n, out _)
                ? new Org.BouncyCastle.Asn1.X509.GeneralName(Org.BouncyCastle.Asn1.X509.GeneralName.IPAddress, n)
                : new Org.BouncyCastle.Asn1.X509.GeneralName(Org.BouncyCastle.Asn1.X509.GeneralName.DnsName, n))
            .ToArray();
        generatorCert.AddExtension(Org.BouncyCastle.Asn1.X509.X509Extensions.SubjectAlternativeName, false,
            new Org.BouncyCastle.Asn1.X509.GeneralNames(generalNames));
        generatorCert.AddExtension(Org.BouncyCastle.Asn1.X509.X509Extensions.BasicConstraints, true,
            new Org.BouncyCastle.Asn1.X509.BasicConstraints(false));
        var usage = Org.BouncyCastle.Asn1.X509.KeyUsage.DigitalSignature
            | (keyType == X509KeyType.EcP256 ? 0 : Org.BouncyCastle.Asn1.X509.KeyUsage.KeyEncipherment);
        generatorCert.AddExtension(Org.BouncyCastle.Asn1.X509.X509Extensions.KeyUsage, true,
            new Org.BouncyCastle.Asn1.X509.KeyUsage(usage));
        generatorCert.AddExtension(Org.BouncyCastle.Asn1.X509.X509Extensions.ExtendedKeyUsage, false,
            new Org.BouncyCastle.Asn1.X509.ExtendedKeyUsage(
                Org.BouncyCastle.Asn1.X509.KeyPurposeID.id_kp_serverAuth,
                Org.BouncyCastle.Asn1.X509.KeyPurposeID.id_kp_clientAuth));
        generatorCert.AddExtension(Org.BouncyCastle.Asn1.X509.X509Extensions.SubjectKeyIdentifier, false,
            new Org.BouncyCastle.Asn1.X509.SubjectKeyIdentifier(
                Org.BouncyCastle.X509.SubjectPublicKeyInfoFactory.CreateSubjectPublicKeyInfo(keyPair.Public)));
        var signatureFactory = new Org.BouncyCastle.Crypto.Operators.Asn1SignatureFactory(signatureAlgorithm, keyPair.Private);
        var cert = generatorCert.Generate(signatureFactory);

        var password = string.IsNullOrEmpty(pfxPassword) ? GenerateRandomPfxPassword() : pfxPassword;
        var store = new Pkcs12StoreBuilder().Build();
        var chain = new[] { new X509CertificateEntry(cert) };
        store.SetCertificateEntry("certificate", chain[0]);
        store.SetKeyEntry("privatekey", new AsymmetricKeyEntry(keyPair.Private), chain);
        using var pfxStream = new MemoryStream();
        store.Save(pfxStream, password.ToCharArray(), random);

        return new X509GenResult
        {
            CertificatePem = PemEncode(cert.GetEncoded(), "CERTIFICATE"),
            PfxBase64 = Convert.ToBase64String(pfxStream.ToArray()),
            PfxPassword = password,
            Subject = cert.SubjectDN.ToString(),
            SerialHex = cert.SerialNumber.ToString(16),
            NotAfterUtc = cert.NotAfter.ToUniversalTime(),
            Fingerprint = Sha256Hex(cert.GetEncoded()),
            KeySizeBits = keyBits,
        };
    }

    public static X509ImportResult ImportCertificateFile(string path, string? pfxPassword = null)
    {
        var bytes = File.ReadAllBytes(path);
        var extension = Path.GetExtension(path).ToLowerInvariant();

        if (extension is ".pfx" or ".p12")
        {
            var store = new Pkcs12StoreBuilder().Build();
            try
            {
                using var ms = new MemoryStream(bytes);
                store.Load(ms, (pfxPassword ?? "").ToCharArray());
            }
            catch (Exception ex)
            {
                throw new InvalidDataException($"Could not open .pfx (wrong password or corrupt file): {ex.Message}");
            }

            string? certPem = null;
            var subject = "";
            var issuer = "";
            string serialHex = "";
            var notAfter = DateTime.MinValue;
            byte[] encoded = Array.Empty<byte>();
            foreach (var alias in store.Aliases)
            {
                var chain = store.GetCertificateChain(alias);
                if (chain is not null && chain.Length > 0)
                {
                    var cert = chain[0].Certificate;
                    certPem = PemEncode(cert.GetEncoded(), "CERTIFICATE");
                    subject = cert.SubjectDN.ToString();
                    issuer = cert.IssuerDN.ToString();
                    serialHex = cert.SerialNumber.ToString(16);
                    notAfter = cert.NotAfter.ToUniversalTime();
                    encoded = cert.GetEncoded();
                    break;
                }
            }
            if (certPem is null)
                throw new InvalidDataException("No certificate found in the .pfx file.");

            return new X509ImportResult
            {
                CertificatePem = certPem,
                Subject = subject,
                Issuer = issuer,
                SerialHex = serialHex,
                NotAfterUtc = notAfter,
                Fingerprint = Sha256Hex(encoded),
                PfxBase64 = Convert.ToBase64String(bytes),
                PfxPassword = pfxPassword,
            };
        }

        // Public certificate: .cer/.crt/.pem/.der (PEM or DER both parsed).
        Org.BouncyCastle.X509.X509Certificate certPublic;
        try
        {
            certPublic = new X509CertificateParser().ReadCertificate(bytes);
        }
        catch (Exception ex)
        {
            throw new InvalidDataException($"Not a readable X.509 certificate: {ex.Message}");
        }
        return new X509ImportResult
        {
            CertificatePem = PemEncode(certPublic.GetEncoded(), "CERTIFICATE"),
            Subject = certPublic.SubjectDN.ToString(),
            Issuer = certPublic.IssuerDN.ToString(),
            SerialHex = certPublic.SerialNumber.ToString(16),
            NotAfterUtc = certPublic.NotAfter.ToUniversalTime(),
            Fingerprint = Sha256Hex(certPublic.GetEncoded()),
            PfxBase64 = null,
            PfxPassword = null,
        };
    }

    private static string PemEncode(byte[] der, string label)
    {
        var base64 = Convert.ToBase64String(der);
        var sb = new StringBuilder("-----BEGIN ").Append(label).Append("-----\n");
        for (var i = 0; i < base64.Length; i += 64)
        {
            sb.AppendLine(base64.Substring(i, Math.Min(64, base64.Length - i)));
        }
        sb.Append("-----END ").Append(label).Append("-----");
        return sb.ToString();
    }

    private static string Sha256Hex(byte[] data)
    {
        var hash = System.Security.Cryptography.SHA256.HashData(data);
        return string.Join(":", hash.Select(b => b.ToString("X2")));
    }

    private static string GenerateRandomPfxPassword()
    {
        return Convert.ToBase64String(System.Security.Cryptography.RandomNumberGenerator.GetBytes(18)).Replace('+', 'a').Replace('/', 'b');
    }
}
