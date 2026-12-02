namespace KeyManager.App;

/// <summary>Paste or open key material; type is auto-detected on import (PGP / SSH / X.509).</summary>
public partial class ImportKeyForm : Form
{
    public string? ImportedContent { get; private set; }
    public string? KeyPassphrase { get; private set; }
    public bool RememberPassphrase { get; private set; }
    public string? PreferredName { get; private set; }

    /// <summary>Set when a binary certificate container (.pfx/.p12/.der) was chosen; imported directly from disk.</summary>
    public string? BinaryFilePath { get; private set; }

    private static bool IsBinaryContainer(string path) =>
        Path.GetExtension(path).ToLowerInvariant() is ".pfx" or ".p12" or ".der";

    /// <summary>Designer entry point.</summary>
    public ImportKeyForm()
    {
        InitializeComponent();
        UiTheme.Apply(this);
        UiTheme.StyleButton(buttonImport, primary: true);
        textBoxContent.Font = UiTheme.MonoFont;
        UiTheme.StyleDarkScrollbars(textBoxContent);
        buttonBrowse.Click += OnBrowse;
        buttonImport.Click += OnImport;
    }

    private void OnBrowse(object? sender, EventArgs e)
    {
        using var ofd = new OpenFileDialog
        {
            Title = "Select key file",
            Filter = "Key material|*.asc;*.pgp;*.gpg;*.pub;*.key;*.pem;*.crt;*.cer;*.der;*.pfx;*.p12|All files (*.*)|*.*",
        };
        if (ofd.ShowDialog(this) != DialogResult.OK) return;
        LoadFile(ofd.FileName);
    }

    /// <summary>Loads a key file (also used for drag &amp; drop onto the main window).</summary>
    public void LoadFile(string path)
    {
        textBoxPath.Text = path;
        try
        {
            if (IsBinaryContainer(path))
            {
                BinaryFilePath = path;
                textBoxContent.Text = "(binary certificate file - it will be imported directly. For .pfx/.p12 files enter the file password in the passphrase box.)";
                textBoxContent.ReadOnly = true;
            }
            else
            {
                BinaryFilePath = null;
                textBoxContent.ReadOnly = false;
                textBoxContent.Text = File.ReadAllText(path);
            }
        }
        catch (Exception ex)
        {
            Msg.Show(this, ex.Message, "KeyManager", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void OnImport(object? sender, EventArgs e)
    {
        var text = textBoxContent.Text;
        if (BinaryFilePath is not null)
        {
            ImportedContent = "";
            KeyPassphrase = textBoxKeyPassphrase.Text.Length > 0 ? textBoxKeyPassphrase.Text : null;
            RememberPassphrase = checkBoxRemember.Checked;
            PreferredName = textBoxName.Text.Length > 0 ? textBoxName.Text.Trim() : null;
            DialogResult = DialogResult.OK;
            Close();
            return;
        }
        if (File.Exists(textBoxPath.Text) && string.IsNullOrWhiteSpace(text))
        {
            try
            {
                text = File.ReadAllText(textBoxPath.Text);
            }
            catch (Exception ex)
            {
                Msg.Show(this, ex.Message, "KeyManager", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
        }
        if (string.IsNullOrWhiteSpace(text))
        {
            Msg.Show(this, "Paste or open key material first.", "Import", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        ImportedContent = text;
        KeyPassphrase = textBoxKeyPassphrase.Text.Length > 0 ? textBoxKeyPassphrase.Text : null;
        RememberPassphrase = checkBoxRemember.Checked;
        PreferredName = textBoxName.Text.Length > 0 ? textBoxName.Text.Trim() : null;
        DialogResult = DialogResult.OK;
        Close();
    }
}