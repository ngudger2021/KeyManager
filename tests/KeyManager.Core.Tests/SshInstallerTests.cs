using KeyManager.Core.Ssh;
using Xunit;

namespace KeyManager.Core.Tests;

public class SshInstallerTests
{
    [Fact]
    public void GeneratedPublicKeys_AreInstallable()
    {
        var key = SshService.GenerateKeyPair(SshAlgorithm.Ed25519, "me@laptop");
        Assert.True(SshInstaller.IsInstallableLine(key.PublicLine));
    }

    [Theory]
    [InlineData("ssh-ed25519 AAAAC3Nza evil'; rm -rf / #")]
    [InlineData("ssh-ed25519 AAAAC3Nza comment$(whoami)")]
    [InlineData("ssh-ed25519 AAAAC3Nza comment`id`")]
    [InlineData("ssh-ed25519 AAAAC3Nza \"quoted\"")]
    [InlineData("not-a-key AAAA")]
    [InlineData("")]
    public void UnsafeOrInvalidLines_AreRejected(string line)
    {
        Assert.False(SshInstaller.IsInstallableLine(line));
    }

    [Fact]
    public void InstallPublicKey_UnreachableServer_ThrowsInsteadOfHanging()
    {
        var key = SshService.GenerateKeyPair(SshAlgorithm.Ed25519, "me@laptop");
        var options = new SshInstallOptions
        {
            Host = "127.0.0.1",
            Port = 1,
            Username = "nobody",
            Password = "x",
            PublicKeyLine = key.PublicLine,
            TrustHostKey = _ => true,
        };
        Assert.ThrowsAny<Exception>(() => SshInstaller.InstallPublicKey(options));
    }
}
