namespace KeyManager.App;

using KeyManager.Core.X509;

/// <summary>Generate a self-signed X.509 certificate (.pfx + .cer).</summary>
public partial class X509KeyGenForm : Form
{
    private IEnumerable<string> Names => textBoxCommonName.Text
        .Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

    /// <summary>The certificate's main name (first entry of the list).</summary>
    public string CommonName => Names.FirstOrDefault() ?? "";

    /// <summary>Every name typed (the main name plus extras); all become Subject Alternative Names.</summary>
    public IReadOnlyList<string> AlternativeNames => Names.ToList();
    public X509KeyType KeyType => comboBoxKeyType.SelectedIndex switch
    {
        1 => X509KeyType.Rsa3072,
        2 => X509KeyType.Rsa4096,
        3 => X509KeyType.EcP256,
        _ => X509KeyType.Rsa2048,
    };
    public int ValidYears => (int)numericUpDownYears.Value;
    public string? PfxPassword => textBoxPassword.Text.Length > 0 ? textBoxPassword.Text : null;

    /// <summary>Designer entry point.</summary>
    public X509KeyGenForm()
    {
        InitializeComponent();
        UiTheme.Apply(this);
        UiTheme.StyleButton(buttonGenerate, primary: true);
        comboBoxKeyType.Items.AddRange(new object[] { "RSA 2048", "RSA 3072", "RSA 4096", "EC P-256" });
        comboBoxKeyType.SelectedIndex = 0;
        labelCommonName.Text = "Name(s):";
        textBoxCommonName.PlaceholderText = "e.g. myserver.local, localhost, 192.168.1.10";
        labelNote.Text = "The first name is the certificate's name; add more host names or IP addresses separated by commas — "
            + "browsers and servers check these. Empty password = a random one is generated and stored in the vault.";
        AcceptButton = buttonGenerate;
        CancelButton = buttonCancel;
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        if (DialogResult == DialogResult.OK && string.IsNullOrWhiteSpace(textBoxCommonName.Text))
        {
            Msg.Show(this, "Common name is required.", "New X.509 certificate", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            e.Cancel = true;
            return;
        }
        base.OnFormClosing(e);
    }

    private void OnGenerate(object? sender, EventArgs e)
    {
        DialogResult = DialogResult.OK;
        Close();
    }
}