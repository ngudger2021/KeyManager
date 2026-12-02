using KeyManager.Core.Vault;

namespace KeyManager.App;

static class Program
{
    internal static string DefaultVaultPath =>
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "KeyManager", "vault.kmv");

    /// <summary>The last-opened-by-this-machine vault, so the app opens the same vault next time.</summary>
    internal static string? LastVaultPath
    {
        get
        {
            var markerFile = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "KeyManager", "last-vault.txt");
            return File.Exists(markerFile) ? File.ReadAllText(markerFile).Trim() : null;
        }
        set
        {
            var dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "KeyManager");
            Directory.CreateDirectory(dir);
            File.WriteAllText(Path.Combine(dir, "last-vault.txt"), value ?? "");
        }
    }

    [STAThread]
    static void Main(string[] args)
    {
        ApplicationConfiguration.Initialize();
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        Application.ThreadException += (_, e) =>
        {
            Msg.Show(e.Exception.Message, "KeyManager error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        };
        ToolStripManager.Renderer = new ToolStripProfessionalRenderer(new DarkColorTable()) { RoundedEdges = false };

        // `--vault <path>` (or passing a *.kmv file) opens a specific vault — useful for portable
        // usage and shortcuts; it does not change the remembered last-vault setting.
        string? nextVault = args.Select(a => a.Trim()).FirstOrDefault(a => a.EndsWith(".kmv", StringComparison.OrdinalIgnoreCase));

        while (true)
        {
            var fromArgument = nextVault is not null;
            var vaultPath = nextVault ??
                (LastVaultPath is { Length: > 0 } last && File.Exists(last) ? last : DefaultVaultPath);
            vaultPath = Path.GetFullPath(vaultPath);

            VaultStore store;
            try
            {
                store = RunUnlockFlow(vaultPath);
            }
            catch (OperationCanceledException)
            {
                return; // user closed the unlock dialog
            }
            if (!fromArgument)
            {
                LastVaultPath = vaultPath;
            }

            try
            {
                // MainForm may request switching to a different vault (File > New/Open Vault).
                Application.Run(new MainForm(store, vaultPath));
            }
            catch (VaultException ex)
            {
                Msg.Show(ex.Message, "KeyManager error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            nextVault = OpenVaultRequest.PendingPath;
            OpenVaultRequest.Reset();
            if (nextVault is null)
            {
                return;
            }
        }
    }

    /// <summary>Shows the create/open vault dialog. Returns a loaded vault store.</summary>
    static VaultStore RunUnlockFlow(string vaultPath)
    {
        while (true)
        {
            using var form = new UnlockForm(vaultPath, File.Exists(vaultPath));
            if (form.ShowDialog() != DialogResult.OK)
                throw new OperationCanceledException();

            try
            {
                if (form.CreateMode)
                {
                    var store = VaultStore.CreateNew(form.MasterPassword!);
                    Directory.CreateDirectory(Path.GetDirectoryName(vaultPath)!);
                    store.Save(vaultPath);
                    return store;
                }
                return VaultStore.Load(vaultPath, form.MasterPassword!);
            }
            catch (VaultFormatException ex)
            {
                Msg.Show(ex.Message, "Vault error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                throw new OperationCanceledException();
            }
            catch (VaultException ex)
            {
                Msg.Show(ex.Message, "Vault error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}

/// <summary>Channel for MainForm to request reopening another vault file on exit.</summary>
internal static class OpenVaultRequest
{
    public static string? PendingPath { get; private set; }

    public static void Request(string path) => PendingPath = path;

    public static void Reset() => PendingPath = null;
}