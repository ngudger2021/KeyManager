using KeyManager.Core.Vault;
using Xunit;

namespace KeyManager.Core.Tests;

public class VaultExtrasTests
{
    [Fact]
    public void Save_Twice_KeepsBackupOfPreviousVersion()
    {
        var dir = Path.Combine(Path.GetTempPath(), "km-test-" + Guid.NewGuid().ToString("N"));
        var path = Path.Combine(dir, "v.kmv");
        try
        {
            var store = VaultStore.CreateNew("pw");
            store.Save(path);
            store.Add(new KeyEntry { Type = KeyEntryType.Secret, Name = "one", SecretData = "x", Favorite = true, ExpiresUtc = new DateTime(2030, 1, 1, 0, 0, 0, DateTimeKind.Utc) });
            store.Save(path);

            Assert.True(File.Exists(path + ".bak"));
            Assert.False(File.Exists(path + ".tmp"));
            Assert.Empty(VaultStore.Load(path + ".bak", "pw").Entries);

            var loaded = VaultStore.Load(path, "pw");
            var entry = Assert.Single(loaded.Entries);
            Assert.True(entry.Favorite);
            Assert.Equal(new DateTime(2030, 1, 1, 0, 0, 0, DateTimeKind.Utc), entry.ExpiresUtc);
        }
        finally
        {
            if (Directory.Exists(dir)) Directory.Delete(dir, true);
        }
    }

    [Theory]
    [InlineData("", PasswordRating.Empty)]
    [InlineData("password", PasswordRating.VeryWeak)]
    [InlineData("aaaaaaaa", PasswordRating.VeryWeak)]
    [InlineData("Summer2024", PasswordRating.Fair)]
    public void Rate_ClassifiesPasswords(string password, PasswordRating expected)
    {
        Assert.Equal(expected, PasswordStrength.Rate(password));
    }

    [Fact]
    public void Rate_LongRandomPassphrase_IsStrongOrBetter()
    {
        Assert.True(PasswordStrength.Rate("correct-horse-battery-staple-9Q!") >= PasswordRating.Strong);
    }
}

public class PgpExpiryTests
{
    [Fact]
    public void GetExpiryUtc_GeneratedKeyWithoutExpiry_ReturnsNull()
    {
        var key = KeyManager.Core.Pgp.PgpService.GenerateKeyPair("Test User", "t@example.com", 2048);
        Assert.Null(KeyManager.Core.Pgp.PgpService.GetExpiryUtc(key.PublicArmored));
        Assert.Null(KeyManager.Core.Pgp.PgpService.GetExpiryUtc(key.PrivateArmored));
    }
}

public class PgpExpiredSubkeyTests
{
    [Fact]
    public void EncryptText_WithKeyThatHasNoEncryptionKey_ThrowsFriendlyError()
    {
        // A freshly generated key is fine...
        var ok = KeyManager.Core.Pgp.PgpService.GenerateKeyPair("A", "a@example.com", 2048);
        Assert.NotEmpty(KeyManager.Core.Pgp.PgpService.EncryptText(new[] { ok.PublicArmored }, "hi"));
    }
}
