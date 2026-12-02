using System.Text.RegularExpressions;
using Renci.SshNet;

namespace KeyManager.Core.Ssh;

/// <summary>What the server presented as its identity (shown to the user before trusting it).</summary>
public sealed record HostKeyInfo(string Host, int Port, string KeyType, int KeyBits, string FingerprintSha256);

public enum InstallOutcome
{
    /// <summary>The key was appended to authorized_keys.</summary>
    Added,

    /// <summary>The key was already authorized on the server; nothing changed.</summary>
    AlreadyPresent,
}

public sealed class SshInstallOptions
{
    public required string Host { get; init; }
    public int Port { get; init; } = 22;
    public required string Username { get; init; }

    /// <summary>Login password (used when no <see cref="AuthPrivateKey"/> is given).</summary>
    public string? Password { get; init; }

    /// <summary>An existing authorized private key (OpenSSH/PEM text) used to log in instead of a password.</summary>
    public string? AuthPrivateKey { get; init; }
    public string? AuthPrivateKeyPassphrase { get; init; }

    /// <summary>The public key line (authorized_keys format) to install.</summary>
    public required string PublicKeyLine { get; init; }

    /// <summary>Asked for every server identity; return true only if the user trusts it.</summary>
    public required Func<HostKeyInfo, bool> TrustHostKey { get; init; }

    public Action<string>? Log { get; init; }
}

/// <summary>Installs SSH public keys on remote servers (like ssh-copy-id) using the managed SSH.NET client.</summary>
public static class SshInstaller
{
    // Only characters that cannot break out of the quoted shell command are accepted.
    private static readonly Regex SafeLine = new(@"^(ssh-ed25519|ssh-rsa|ecdsa-sha2-nistp(256|384|521)) [A-Za-z0-9+/=]+( [A-Za-z0-9@._+=/:,\- ]*)?$", RegexOptions.Compiled);

    public static bool IsInstallableLine(string line) => SafeLine.IsMatch(line.Trim());

    public static InstallOutcome InstallPublicKey(SshInstallOptions options)
    {
        var line = options.PublicKeyLine.Trim().Replace("\r", "").Replace("\n", "");
        if (!SafeLine.IsMatch(line))
            throw new ArgumentException("The public key line contains characters that are not safe to send to a server.");
        if (string.IsNullOrWhiteSpace(options.Host)) throw new ArgumentException("Enter the server address.");
        if (string.IsNullOrWhiteSpace(options.Username)) throw new ArgumentException("Enter the user name.");

        using var client = new SshClient(BuildConnection(options));
        var rejected = false;
        client.HostKeyReceived += (_, e) =>
        {
            var info = new HostKeyInfo(options.Host, options.Port, e.HostKeyName, e.KeyLength, "SHA256:" + e.FingerPrintSHA256);
            e.CanTrust = options.TrustHostKey(info);
            if (!e.CanTrust) rejected = true;
        };

        options.Log?.Invoke($"Connecting to {options.Host}:{options.Port} as {options.Username}…");
        try
        {
            client.Connect();
        }
        catch (Exception ex) when (rejected)
        {
            throw new InvalidOperationException("Cancelled: the server's identity was not trusted.", ex);
        }
        options.Log?.Invoke("Connected and signed in.");

        var script = "umask 077; mkdir -p \"$HOME/.ssh\" && chmod 700 \"$HOME/.ssh\" && touch \"$HOME/.ssh/authorized_keys\" "
            + "&& chmod 600 \"$HOME/.ssh/authorized_keys\" && KEY=\"" + line + "\"; "
            + "if grep -qxF \"$KEY\" \"$HOME/.ssh/authorized_keys\"; then echo KM_ALREADY; "
            + "else echo \"$KEY\" >> \"$HOME/.ssh/authorized_keys\" && echo KM_ADDED; fi";
        var command = client.RunCommand("sh -c '" + script + "'");
        var output = command.Result;

        if (output.Contains("KM_ADDED")) return InstallOutcome.Added;
        if (output.Contains("KM_ALREADY")) return InstallOutcome.AlreadyPresent;
        throw new InvalidOperationException("The server did not accept the install command"
            + (string.IsNullOrWhiteSpace(command.Error) ? "." : ": " + command.Error.Trim())
            + " (Windows servers are not supported by this tool; the server needs a Unix-style shell.)");
    }

    /// <summary>Logs in using only the given private key — proves the installed key really works.</summary>
    public static bool TestKeyLogin(string host, int port, string username, string privateKeyText, string? passphrase, Func<HostKeyInfo, bool> trustHostKey)
    {
        using var keyStream = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(privateKeyText));
        var keyFile = string.IsNullOrEmpty(passphrase) ? new PrivateKeyFile(keyStream) : new PrivateKeyFile(keyStream, passphrase);
        var info = new ConnectionInfo(host, port, username, new PrivateKeyAuthenticationMethod(username, keyFile)) { Timeout = TimeSpan.FromSeconds(15) };
        using var client = new SshClient(info);
        client.HostKeyReceived += (_, e) =>
            e.CanTrust = trustHostKey(new HostKeyInfo(host, port, e.HostKeyName, e.KeyLength, "SHA256:" + e.FingerPrintSHA256));
        try
        {
            client.Connect();
            return client.RunCommand("echo KM_OK").Result.Contains("KM_OK");
        }
        catch (Renci.SshNet.Common.SshAuthenticationException)
        {
            return false;
        }
    }

    private static ConnectionInfo BuildConnection(SshInstallOptions o) =>
        BuildConnection(o.Host, o.Port, o.Username, o.Password, o.AuthPrivateKey, o.AuthPrivateKeyPassphrase);

    /// <summary>Connection settings using a private key when given, otherwise the password (plus keyboard-interactive).</summary>
    internal static ConnectionInfo BuildConnection(string host, int port, string username, string? password, string? privateKey, string? privateKeyPassphrase)
    {
        var methods = new List<AuthenticationMethod>();
        if (!string.IsNullOrEmpty(privateKey))
        {
            var stream = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(privateKey));
            var keyFile = string.IsNullOrEmpty(privateKeyPassphrase) ? new PrivateKeyFile(stream) : new PrivateKeyFile(stream, privateKeyPassphrase);
            methods.Add(new PrivateKeyAuthenticationMethod(username, keyFile));
        }
        else
        {
            var pass = password ?? "";
            methods.Add(new PasswordAuthenticationMethod(username, pass));
            // many servers offer "keyboard-interactive" for password logins instead of plain "password"
            var interactive = new KeyboardInteractiveAuthenticationMethod(username);
            interactive.AuthenticationPrompt += (_, e) =>
            {
                foreach (var prompt in e.Prompts)
                    prompt.Response = pass;
            };
            methods.Add(interactive);
        }
        return new ConnectionInfo(host.Trim(), port, username.Trim(), methods.ToArray()) { Timeout = TimeSpan.FromSeconds(15) };
    }
}
