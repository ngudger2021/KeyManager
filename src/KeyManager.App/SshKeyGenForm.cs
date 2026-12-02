namespace KeyManager.App;

using KeyManager.Core.Ssh;

/// <summary>Generate a new SSH key (Ed25519 or RSA, OpenSSH format).</summary>
public partial class SshKeyGenForm : Form
{
    public SshAlgorithm Algorithm => comboBoxAlgorithm.SelectedIndex switch
    {
        1 => SshAlgorithm.Rsa2048,
        2 => SshAlgorithm.Rsa3072,
        3 => SshAlgorithm.Rsa4096,
        _ => SshAlgorithm.Ed25519,
    };

    public string Comment => textBoxComment.Text.Trim();

    /// <summary>Designer entry point.</summary>
    public SshKeyGenForm()
    {
        InitializeComponent();
        UiTheme.Apply(this);
        UiTheme.StyleButton(buttonGenerate, primary: true);
        comboBoxAlgorithm.Items.AddRange(new object[] { "Ed25519 (recommended)", "RSA 2048", "RSA 3072", "RSA 4096" });
        comboBoxAlgorithm.SelectedIndex = 0;
        AcceptButton = buttonGenerate;
        CancelButton = buttonCancel;
    }

    private void OnGenerate(object? sender, EventArgs e)
    {
        DialogResult = DialogResult.OK;
        Close();
    }
}