namespace KeyManager.App;

/// <summary>Ask for a passphrase (e.g. for a PGP/SSH key whose passphrase is not remembered).</summary>
public partial class PassphrasePromptForm : Form
{
    /// <summary>The passphrase the user typed (valid after ShowDialog == OK).</summary>
    public string Passphrase => textBoxPassphrase.Text;

    /// <summary>Designer entry point.</summary>
    public PassphrasePromptForm() : this("Enter the key passphrase:", "Key passphrase")
    {
    }

    public PassphrasePromptForm(string promptText, string title)
    {
        InitializeComponent();
        UiTheme.Apply(this);
        UiTheme.StyleButton(buttonOk, primary: true);
        labelPrompt.Text = promptText;
        Text = title;
    }

    /// <summary>Returns null when the user cancelled.</summary>
    public static string? Ask(IWin32Window owner, string promptText, string title = "Key passphrase")
    {
        using var form = new PassphrasePromptForm(promptText, title);
        return form.ShowDialog(owner) == DialogResult.OK ? form.Passphrase : null;
    }

    private void OnOk(object? sender, EventArgs e)
    {
        DialogResult = DialogResult.OK;
        Close();
    }
}