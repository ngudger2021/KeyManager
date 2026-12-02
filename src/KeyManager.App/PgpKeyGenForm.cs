namespace KeyManager.App;

using KeyManager.Core.Pgp;

/// <summary>Generate a new PGP key pair (RSA, optional passphrase).</summary>
public partial class PgpKeyGenForm : Form
{
    public string PersonName => textBoxName.Text.Trim();
    public string Email => textBoxEmail.Text.Trim();
    public int KeySizeBits => (int)comboBoxSize.SelectedItem!;
    public string? Passphrase => textBoxPassphrase.Text.Length > 0 ? textBoxPassphrase.Text : null;

    /// <summary>Designer entry point.</summary>
    public PgpKeyGenForm()
    {
        InitializeComponent();
        UiTheme.Apply(this);
        UiTheme.StyleButton(buttonGenerate, primary: true);
        comboBoxSize.Items.AddRange(new object[] { 2048, 3072, 4096 });
        comboBoxSize.SelectedIndex = 1;
        AcceptButton = buttonGenerate;
        CancelButton = buttonCancel;
    }

    private void OnGenerate(object? sender, EventArgs e)
    {
        DialogResult = DialogResult.OK;
        Close();
    }

    private void OnCancel(object? sender, EventArgs e)
    {
        DialogResult = DialogResult.Cancel;
        Close();
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        if (DialogResult == DialogResult.OK)
        {
            if (string.IsNullOrWhiteSpace(textBoxName.Text))
            {
                Msg.Show(this, "Name is required.", "New PGP key", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                e.Cancel = true;
                return;
            }
            if (textBoxPassphrase.Text != textBoxPassphraseConfirm.Text)
            {
                Msg.Show(this, "Passphrases do not match.", "New PGP key", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                e.Cancel = true;
                return;
            }
        }
        base.OnFormClosing(e);
    }
}