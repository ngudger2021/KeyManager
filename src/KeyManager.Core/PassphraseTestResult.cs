namespace KeyManager.Core;

public enum PassphraseTestResult
{
    /// <summary>The passphrase unlocks the key.</summary>
    Correct,

    /// <summary>The key is passphrase-protected and this is not its passphrase.</summary>
    Incorrect,

    /// <summary>The key has no passphrase at all.</summary>
    NotProtected,
}
