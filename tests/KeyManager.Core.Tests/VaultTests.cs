using System.Text;
using KeyManager.Core.Vault;
using Xunit;

namespace KeyManager.Core.Tests;

public class VaultTests
{
    [Fact]
    public void CreateBlob_OpenBlob_RoundTrips()
    {
        var plaintext = Encoding.UTF8.GetBytes("vault payload 123 ~!@# ünïcode");
        var blob = VaultCrypto.CreateBlob(plaintext, "correct horse battery staple");
        var opened = VaultCrypto.OpenBlob(blob, "correct horse battery staple");
        Assert.Equal(plaintext, opened);
    }

    [Fact]
    public void OpenBlob_WrongPassword_ThrowsVaultException()
    {
        var blob = VaultCrypto.CreateBlob(Encoding.UTF8.GetBytes("secret"), "pw1");
        Assert.Throws<VaultException>(() => VaultCrypto.OpenBlob(blob, "pw2"));
    }

    [Fact]
    public void OpenBlob_NonVaultBlob_ThrowsVaultFormatException()
    {
        Assert.Throws<VaultFormatException>(() => VaultCrypto.OpenBlob(Encoding.UTF8.GetBytes("just some text file"), "pw"));
    }

    [Fact]
    public void VaultStore_AddSaveLoad_RoundTripsEntry()
    {
        var path = Path.Combine(Path.GetTempPath(), "km-test-" + Guid.NewGuid().ToString("N") + ".kmv");
        try
        {
            var store = VaultStore.CreateNew("master-pw");
            var entry = new KeyEntry
            {
                Type = KeyEntryType.Pgp,
                Name = "Test Key <t@e.st>",
                Algorithm = "RSA",
                KeySizeBits = 3072,
                PublicData = "-----BEGIN PGP PUBLIC KEY BLOCK-----\nfake\n-----END PGP PUBLIC KEY BLOCK-----",
                PrivateData = "-----BEGIN PGP PRIVATE KEY BLOCK-----\nfake\n-----END PGP PRIVATE KEY BLOCK-----",
                Fingerprint = "AB12 CD34 EF56 0789 90AB  CDEF 0123 4567 89AB CDEF",
            };
            store.Add(entry);
            store.Save(path);

            var loaded = VaultStore.Load(path, "master-pw");
            Assert.Single(loaded.Entries);
            var e = loaded.Entries[0];
            Assert.Equal(entry.Id, e.Id);
            Assert.Equal(KeyEntryType.Pgp, e.Type);
            Assert.Equal(entry.Name, e.Name);
            Assert.Equal(entry.PublicData, e.PublicData);
            Assert.Equal(entry.PrivateData, e.PrivateData);
            Assert.Equal(entry.Fingerprint, e.Fingerprint);
            Assert.Equal(entry.KeySizeBits, e.KeySizeBits);
        }
        finally
        {
            if (File.Exists(path)) File.Delete(path);
        }
    }

    [Fact]
    public void VaultStore_Load_WrongMasterPassword_Throws()
    {
        var path = Path.Combine(Path.GetTempPath(), "km-test-" + Guid.NewGuid().ToString("N") + ".kmv");
        try
        {
            var store = VaultStore.CreateNew("correct");
            store.Add(new KeyEntry { Name = "x", Type = KeyEntryType.Secret });
            store.Save(path);
            Assert.Throws<VaultException>(() => VaultStore.Load(path, "incorrect"));
        }
        finally
        {
            if (File.Exists(path)) File.Delete(path);
        }
    }

    [Fact]
    public void VaultStore_ChangeMasterPassword_ReEncryptsUnderNewPassword()
    {
        var path = Path.Combine(Path.GetTempPath(), "km-test-" + Guid.NewGuid().ToString("N") + ".kmv");
        try
        {
            var store = VaultStore.CreateNew("old-pw");
            store.Add(new KeyEntry { Name = "n", Type = KeyEntryType.Secret, SecretData = "s3cr3t" });
            store.ChangeMasterPassword("new-pw");
            store.Save(path);

            Assert.Throws<VaultException>(() => VaultStore.Load(path, "old-pw"));
            var reloaded = VaultStore.Load(path, "new-pw");
            Assert.Equal("s3cr3t", reloaded.Entries[0].SecretData);
        }
        finally
        {
            if (File.Exists(path)) File.Delete(path);
        }
    }

    [Fact]
    public void VaultStore_Remove_DeletesEntry()
    {
        var store = VaultStore.CreateNew("pw");
        var entry = new KeyEntry { Name = "kill me", Type = KeyEntryType.Ssh };
        store.Add(entry);
        Assert.True(store.Remove(entry.Id));
        Assert.False(store.Remove(entry.Id));
        Assert.Empty(store.Entries);
    }
}
