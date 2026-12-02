namespace KeyManager.App;

using KeyManager.Core.Ssh;

/// <summary>Asks the user whether to trust an SSH server's identity, and remembers the answer (like known_hosts).</summary>
public static class HostTrust
{
    /// <summary>Safe to call from any thread: the prompt is shown on the owner's UI thread.</summary>
    public static bool Confirm(Form owner, HostKeyInfo info)
    {
        if (owner.InvokeRequired) return (bool)owner.Invoke(new Func<bool>(() => Confirm(owner, info)));

        var key = $"{info.Host}:{info.Port}";
        var settings = AppSettings.Current;
        if (settings.KnownHosts.TryGetValue(key, out var known))
        {
            if (known == info.FingerprintSha256) return true;
            Msg.Show(owner,
                "WARNING: the identity of " + key + " has CHANGED." + Environment.NewLine + Environment.NewLine
                + "Remembered: " + known + Environment.NewLine + "Now presented: " + info.FingerprintSha256 + Environment.NewLine + Environment.NewLine
                + "This can mean the server was rebuilt — or that someone is intercepting the connection. The connection was refused.",
                "Server identity changed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return false;
        }
        var answer = Msg.Show(owner,
            $"First connection to {key}." + Environment.NewLine + Environment.NewLine
            + $"Server key: {info.KeyType} ({info.KeyBits} bit)" + Environment.NewLine
            + $"Fingerprint: {info.FingerprintSha256}" + Environment.NewLine + Environment.NewLine
            + "Check this fingerprint with the server's owner if you can. Trust this server and continue?",
            "Trust this server?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
        if (answer != DialogResult.Yes) return false;
        settings.KnownHosts[key] = info.FingerprintSha256;
        settings.Save();
        return true;
    }
}
