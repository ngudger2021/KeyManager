using System.Text;
using KeyManager.Core.Ssh;
using Renci.SshNet;
using Xunit;

namespace KeyManager.Core.Tests;

public class SshTests
{
    [Fact]
    public void GenerateEd25519_ProducesOpenSshFormat()
    {
        var key = SshService.GenerateKeyPair(SshAlgorithm.Ed25519, "user@host");
        Assert.StartsWith("-----BEGIN OPENSSH PRIVATE KEY-----", key.PrivateOpenSsh);
        Assert.StartsWith("ssh-ed25519 ", key.PublicLine);
        Assert.EndsWith(" user@host", key.PublicLine);
        Assert.Equal(256, key.KeySizeBits);
    }

    [Fact]
    public void ParseImport_Ed25519Private_RoundTripsFingerprintAndComment()
    {
        var key = SshService.GenerateKeyPair(SshAlgorithm.Ed25519, "round@trip");
        var parsed = SshService.ParseImport(key.PrivateOpenSsh);
        Assert.Equal(SshImportKind.PrivateKey, parsed.Kind);
        Assert.Equal("ssh-ed25519", parsed.Algorithm);
        Assert.Equal("round@trip", parsed.Comment);
        Assert.True(parsed.PrivateText is not null, "must expose PrivateText");
        Assert.Equal(key.PublicLine, parsed.PublicLine);
        Assert.Equal(key.Fingerprint, parsed.Fingerprint);
        Assert.False(parsed.PassphraseProtected);
    }

    [Fact]
    public void SshDotNet_IsCompatibleWithGeneratedEd25519()
    {
        var key = SshService.GenerateKeyPair(SshAlgorithm.Ed25519, "interop@test");
        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(key.PrivateOpenSsh));
        using var pkFile = new PrivateKeyFile(stream);
        var edKey = Assert.IsType<Renci.SshNet.Security.ED25519Key>(pkFile.Key);
        Assert.Equal(32, edKey.PublicKey.Length);
        Assert.Equal("interop@test", edKey.Comment);
    }

    [Fact]
    public void GenerateRsa2048_ParseImport_RoundTripsAndSshDotNetLoads()
    {
        var key = SshService.GenerateKeyPair(SshAlgorithm.Rsa2048, "rsa@test");
        Assert.StartsWith("ssh-rsa ", key.PublicLine);
        var parsed = SshService.ParseImport(key.PrivateOpenSsh);
        Assert.Equal("ssh-rsa", parsed.Algorithm);
        Assert.Equal(2048, parsed.KeySizeBits);
        Assert.Equal(key.Fingerprint, parsed.Fingerprint);

        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(key.PrivateOpenSsh));
        using var pkFile = new PrivateKeyFile(stream);
        var rsaKey = Assert.IsType<Renci.SshNet.Security.RsaKey>(pkFile.Key);
        Assert.Equal(2048, rsaKey.KeyLength);
    }

    [Fact]
    public void ParseImport_PublicLine_AcceptsAndFingerprints()
    {
        var key = SshService.GenerateKeyPair(SshAlgorithm.Ed25519, "pub@only");
        var parsed = SshService.ParseImport(key.PublicLine);
        Assert.Equal(SshImportKind.PublicLine, parsed.Kind);
        Assert.Null(parsed.PrivateText);
        Assert.Equal("ssh-ed25519", parsed.Algorithm);
        Assert.Equal(key.Fingerprint, parsed.Fingerprint);
        Assert.Equal("pub@only", parsed.Comment);
    }

    [Fact]
    public void ParseImport_Garbage_Throws()
    {
        Assert.ThrowsAny<Exception>(() => SshService.ParseImport("not a key not at all"));
    }

    [Fact]
    public void Fingerprint_IsSha256Base64()
    {
        var key = SshService.GenerateKeyPair(SshAlgorithm.Ed25519, "fp@check");
        Assert.StartsWith("SHA256:", key.Fingerprint);
        Assert.Equal(43, key.Fingerprint.Length - "SHA256:".Length);
    }

    [Fact]
    public void EncryptedForeignEd25519_ImportsWithPassphrase()
    {
        var sshKeygen = @"C:\Windows\System32\OpenSSH\ssh-keygen.exe";
        if (!File.Exists(sshKeygen)) return; // local ssh-keygen not installed — skip silently

        var tmp = Path.Combine(Path.GetTempPath(), "kmssh-" + Guid.NewGuid().ToString("N"));
        try
        {
            var run = System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
            {
                FileName = sshKeygen,
                Arguments = $"-t ed25519 -N km-test-pass -f {tmp} -C foreign@comment",
                CreateNoWindow = true,
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
            });
            run!.WaitForExit(30000);
            Assert.Equal(0, run.ExitCode);

            var privateText = File.ReadAllText(tmp);
            var parsed = SshService.ParseImport(privateText, "km-test-pass");
            Assert.Equal(SshImportKind.PrivateKey, parsed.Kind);
            Assert.Equal("ssh-ed25519", parsed.Algorithm);
            Assert.Equal("foreign@comment", parsed.Comment);
            Assert.Equal("foreign@comment", parsed.Comment);
            Assert.True(parsed.PassphraseProtected);
            Assert.ThrowsAny<Exception>(() => SshService.ParseImport(privateText, "wrong-pass"));
        }
        finally
        {
            if (File.Exists(tmp)) File.Delete(tmp);
        }
    }
}
