using KeyManager.Core.Pgp;
using Xunit;

namespace KeyManager.Core.Tests;

public class PgpRecipientTests
{
    [Fact]
    public void RecipientKeyIds_MatchTheKeyTheMessageWasEncryptedTo()
    {
        var alice = PgpService.GenerateKeyPair("Alice", "a@example.com", 2048);
        var bob = PgpService.GenerateKeyPair("Bob", "b@example.com", 2048);
        var message = PgpService.EncryptText(new[] { alice.PublicArmored }, "hello");

        var recipients = PgpService.GetRecipientKeyIds(message);
        Assert.NotEmpty(recipients);
        Assert.True(recipients.Any(id => PgpService.GetKeyIds(alice.PrivateArmored).Contains(id)));
        Assert.False(recipients.Any(id => PgpService.GetKeyIds(bob.PrivateArmored).Contains(id)));
    }
}

public class PgpBinaryKeyTests
{
    [Fact]
    public void ArmorBinaryKeys_ConvertsBinarySecretKeyFile()
    {
        var key = PgpService.GenerateKeyPair("Rachel", "r@example.com", 2048, "pw");
        // dearmor to the binary form a ".pgp" key export would have
        using var armoredIn = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(key.PrivateArmored));
        using var decoder = Org.BouncyCastle.Bcpg.OpenPgp.PgpUtilities.GetDecoderStream(armoredIn);
        using var binary = new MemoryStream();
        decoder.CopyTo(binary);

        var blocks = PgpService.ArmorBinaryKeys(binary.ToArray());
        var block = Assert.Single(blocks);
        Assert.Contains("BEGIN PGP PRIVATE KEY BLOCK", block);
        Assert.Equal(key.Fingerprint, PgpService.ParseArmored(block).Fingerprint);
        Assert.True(PgpService.ParseArmored(block).HasPrivate);
    }

    [Fact]
    public void ArmorBinaryKeys_NonKeyData_ReturnsEmpty()
    {
        Assert.Empty(PgpService.ArmorBinaryKeys(new byte[] { 0, 1, 2, 3, 4, 5 }));
    }
}
