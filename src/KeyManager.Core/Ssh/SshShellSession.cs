using Renci.SshNet;

namespace KeyManager.Core.Ssh;

public sealed class SshConnectOptions
{
    public required string Host { get; init; }
    public int Port { get; init; } = 22;
    public required string Username { get; init; }
    public string? Password { get; init; }
    public string? PrivateKey { get; init; }
    public string? PrivateKeyPassphrase { get; init; }
    public required Func<HostKeyInfo, bool> TrustHostKey { get; init; }
}

/// <summary>An interactive SSH shell (with a pseudo-terminal) running on a background reader thread.</summary>
public sealed class SshShellSession : IDisposable
{
    private readonly SshClient _client;
    private readonly ShellStream _stream;
    private readonly object _writeLock = new();
    private volatile bool _disposed;

    /// <summary>Raised on a background thread for every chunk of output from the server.</summary>
    public event Action<byte[]>? DataReceived;

    /// <summary>Raised once when the session ends; the argument is an error message or null for a normal close.</summary>
    public event Action<string?>? Closed;

    private SshShellSession(SshClient client, ShellStream stream)
    {
        _client = client;
        _stream = stream;
    }

    /// <summary>Connects, authenticates and opens a shell. Blocks until ready; throws on failure.</summary>
    public static SshShellSession Open(SshConnectOptions options, int columns, int rows)
    {
        var info = SshInstaller.BuildConnection(options.Host, options.Port, options.Username, options.Password, options.PrivateKey, options.PrivateKeyPassphrase);
        var client = new SshClient(info) { KeepAliveInterval = TimeSpan.FromSeconds(30) };
        var rejected = false;
        client.HostKeyReceived += (_, e) =>
        {
            var host = new HostKeyInfo(options.Host, options.Port, e.HostKeyName, e.KeyLength, "SHA256:" + e.FingerPrintSHA256);
            e.CanTrust = options.TrustHostKey(host);
            if (!e.CanTrust) rejected = true;
        };
        try
        {
            client.Connect();
        }
        catch (Exception ex) when (rejected)
        {
            client.Dispose();
            throw new InvalidOperationException("Cancelled: the server's identity was not trusted.", ex);
        }
        catch
        {
            client.Dispose();
            throw;
        }

        var stream = client.CreateShellStream("xterm-256color", (uint)Math.Max(2, columns), (uint)Math.Max(1, rows), 0, 0, 4096);
        var session = new SshShellSession(client, stream);
        Task.Factory.StartNew(session.ReadLoop, TaskCreationOptions.LongRunning);
        return session;
    }

    private void ReadLoop()
    {
        string? reason = null;
        try
        {
            var buffer = new byte[8192];
            int read;
            while (!_disposed && (read = _stream.Read(buffer, 0, buffer.Length)) > 0)
            {
                DataReceived?.Invoke(buffer.AsSpan(0, read).ToArray());
            }
        }
        catch (Exception ex) when (!_disposed)
        {
            reason = ex.Message;
        }
        catch
        {
            // disposed while reading: not an error
        }
        if (!_disposed) Closed?.Invoke(reason);
    }

    public void Send(byte[] data)
    {
        if (_disposed || data.Length == 0) return;
        lock (_writeLock)
        {
            _stream.Write(data, 0, data.Length);
            _stream.Flush();
        }
    }

    public void Resize(int columns, int rows)
    {
        if (_disposed) return;
        try
        {
            _stream.ChangeWindowSize((uint)Math.Max(2, columns), (uint)Math.Max(1, rows), 0, 0);
        }
        catch
        {
            // the channel may be closing
        }
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        try { _stream.Dispose(); } catch { /* ignore */ }
        try { _client.Dispose(); } catch { /* ignore */ }
    }
}
