namespace KeyManager.App;

using KeyManager.Core.Secrets;

/// <summary>Generate one-off secrets: passwords, passphrases, AES keys, UUIDs.</summary>
public partial class SecretGenForm : Form
{
    public string Value => textBoxValue.Text;
    public string ResultName => textBoxName.Text.Length > 0 ? textBoxName.Text.Trim() : comboBoxKind.Text;

    /// <summary>Designer entry point.</summary>
    public SecretGenForm()
    {
        InitializeComponent();
        UiTheme.Apply(this);
        UiTheme.StyleButton(buttonGenerate, primary: true);
        UiTheme.StyleButton(buttonRegenerate, subtle: true);
        textBoxValue.Font = UiTheme.MonoFont;
        UiTheme.StyleDarkScrollbars(textBoxValue);
        comboBoxKind.Items.AddRange(new object[]
        {
            "Password (24 chars, symbols)",
            "Password (32 chars, symbols)",
            "Passphrase (6 words, ~39 bits)",
            "Passphrase (8 words, ~52 bits)",
            "Passphrase (10 words, ~65 bits)",
            "AES-256 key (Base64)",
            "AES-256 key (hex)",
            "UUID",
        });
        comboBoxKind.SelectedIndex = 0;
        Regenerate();
        comboBoxKind.SelectedIndexChanged += (_, _) => Regenerate();
        buttonRegenerate.Click += (_, _) => Regenerate();
        AcceptButton = buttonGenerate;
        CancelButton = buttonCancel;
    }

    private void Regenerate()
    {
        textBoxValue.Text = comboBoxKind.SelectedIndex switch
        {
            1 => SecretGenerator.Password(32),
            2 => SecretGenerator.Passphrase(6),
            3 => SecretGenerator.Passphrase(8),
            4 => SecretGenerator.Passphrase(10),
            5 => SecretGenerator.Aes256KeyBase64(),
            6 => SecretGenerator.Aes256KeyHex(),
            7 => SecretGenerator.Uuid(),
            _ => SecretGenerator.Password(24),
        };
    }
}