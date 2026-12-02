using KeyManager.Core;
using KeyManager.Core.Pgp;
using KeyManager.Core.Ssh;
using Xunit;

namespace KeyManager.Core.Tests;

public class PassphraseTestTests
{
    [Fact]
    public void Pgp_CorrectWrongAndNoPassphrase()
    {
        var protectedKey = PgpService.GenerateKeyPair("P", "p@example.com", 2048, "s3cret-pass");
        Assert.Equal(PassphraseTestResult.Correct, PgpService.TestPassphrase(protectedKey.PrivateArmored, "s3cret-pass"));
        Assert.Equal(PassphraseTestResult.Incorrect, PgpService.TestPassphrase(protectedKey.PrivateArmored, "nope"));
        Assert.Equal(PassphraseTestResult.Incorrect, PgpService.TestPassphrase(protectedKey.PrivateArmored, ""));

        var open = PgpService.GenerateKeyPair("O", "o@example.com", 2048);
        Assert.Equal(PassphraseTestResult.NotProtected, PgpService.TestPassphrase(open.PrivateArmored, "anything"));
    }

    [Fact]
    public void Ssh_UnprotectedKey_IsNotProtected()
    {
        var key = SshService.GenerateKeyPair(SshAlgorithm.Ed25519, "t@host");
        Assert.Equal(PassphraseTestResult.NotProtected, SshService.TestPassphrase(key.PrivateOpenSsh, "x"));
    }
}
