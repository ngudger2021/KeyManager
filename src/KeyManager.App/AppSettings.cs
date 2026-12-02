using System.Text.Json;

namespace KeyManager.App;

/// <summary>Per-user preferences stored beside the remembered vault path in %APPDATA%\KeyManager.</summary>
public sealed class AppSettings
{
    private static readonly string Dir =
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "KeyManager");

    private static readonly string FilePath = Path.Combine(Dir, "settings.json");

    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };

    public static AppSettings Current { get; private set; } = Load();

    /// <summary>Lock the vault after this many idle minutes (0 = never).</summary>
    public int AutoLockMinutes { get; set; } = 10;

    /// <summary>Lock the vault when the window is minimized.</summary>
    public bool LockOnMinimize { get; set; }

    /// <summary>Clear copied secrets from the clipboard after this many seconds (0 = never).</summary>
    public int ClipboardClearSeconds { get; set; } = 30;

    /// <summary>Hide generated secret values until "Reveal" is clicked.</summary>
    public bool MaskSecrets { get; set; } = true;

    public int WindowWidth { get; set; }
    public int WindowHeight { get; set; }
    public bool WindowMaximized { get; set; }
    public int ListWidth { get; set; }

    public List<string> RecentVaults { get; set; } = new();

    /// <summary>Servers previously used for "Install on Server", as user@host:port.</summary>
    public List<string> RecentServers { get; set; } = new();

    /// <summary>Trusted SSH server identities: "host:port" -> SHA256 host-key fingerprint.</summary>
    public Dictionary<string, string> KnownHosts { get; set; } = new(StringComparer.OrdinalIgnoreCase);

    public void AddRecentServer(string entry)
    {
        RecentServers.RemoveAll(x => string.Equals(x, entry, StringComparison.OrdinalIgnoreCase));
        RecentServers.Insert(0, entry);
        if (RecentServers.Count > 10) RecentServers.RemoveRange(10, RecentServers.Count - 10);
        Save();
    }

    private static AppSettings Load()
    {
        try
        {
            if (File.Exists(FilePath))
            {
                return JsonSerializer.Deserialize<AppSettings>(File.ReadAllText(FilePath)) ?? new AppSettings();
            }
        }
        catch
        {
            // corrupt settings file — fall back to defaults
        }
        return new AppSettings();
    }

    public void Save()
    {
        try
        {
            Directory.CreateDirectory(Dir);
            File.WriteAllText(FilePath, JsonSerializer.Serialize(this, JsonOptions));
        }
        catch
        {
            // settings are a convenience; never fail the app over them
        }
    }

    public void AddRecentVault(string path)
    {
        RecentVaults.RemoveAll(p => string.Equals(p, path, StringComparison.OrdinalIgnoreCase));
        RecentVaults.Insert(0, path);
        if (RecentVaults.Count > 8) RecentVaults.RemoveRange(8, RecentVaults.Count - 8);
        Save();
    }
}
