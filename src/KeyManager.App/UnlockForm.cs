namespace KeyManager.App;

using KeyManager.Core.Vault;

public enum UnlockMode
{
    /// <summary>First run: choose a master password for a new vault.</summary>
    Create,

    /// <summary>Enter the master password of an existing vault.</summary>
    Unlock,

    /// <summary>Choose a replacement master password.</summary>
    NewPassword,
}

/// <summary>Create (first run), unlock (existing vault) or change master-password dialog.</summary>
public partial class UnlockForm : Form
{
    private readonly UnlockMode _mode;

    public string? MasterPassword { get; private set; }

    /// <summary>True when a brand-new vault is being created (as opposed to unlocking or re-keying).</summary>
    public bool CreateMode => _mode == UnlockMode.Create;

    /// <summary>Designer entry point.</summary>
    public UnlockForm() : this("", vaultExists: false)
    {
    }

    public UnlockForm(string vaultPath, bool vaultExists)
        : this(vaultPath, vaultExists ? UnlockMode.Unlock : UnlockMode.Create)
    {
    }

    public UnlockForm(string vaultPath, UnlockMode mode)
    {
        InitializeComponent();
        UiTheme.Apply(this);
        pictureBoxLogo.Image = AppIcon.Render(96);
        labelBrand.ForeColor = UiTheme.Text;
        labelInfo.ForeColor = UiTheme.TextDim;
        labelHint.ForeColor = UiTheme.Warning;
        labelStrength.ForeColor = UiTheme.TextDim;
        panelBrand.BackColor = UiTheme.Surface;
        panelBrand.Paint += (_, e) =>
        {
            using var pen = new Pen(UiTheme.Border);
            e.Graphics.DrawLine(pen, 0, panelBrand.Height - 1, panelBrand.Width, panelBrand.Height - 1);
        };

        _mode = mode;
        var confirm = mode != UnlockMode.Unlock;
        switch (mode)
        {
            case UnlockMode.Create:
                buttonGo.Text = "Create vault";
                labelInfo.Text = "No vault was found at:\n" + vaultPath + "\nChoose a master password — it encrypts every key stored in this vault.";
                break;
            case UnlockMode.NewPassword:
                Text = "KeyManager — New Master Password";
                buttonGo.Text = "Change password";
                labelPassword.Text = "New master password";
                labelConfirm.Text = "Confirm new password";
                labelInfo.Text = "Choose a new master password. The vault is re-encrypted with it immediately.";
                break;
            default:
                buttonGo.Text = "Unlock";
                Text = "KeyManager — Unlock Vault";
                labelInfo.Text = "Unlock vault:\n" + vaultPath;
                break;
        }

        if (!confirm)
        {
            // Unlock: password only — collapse strength meter, confirmation and warning rows.
            foreach (var index in new[] { 3, 4, 5, 7 })
            {
                tableLayoutMain.RowStyles[index].Height = 0F;
            }
            panelStrength.Visible = false;
            labelConfirm.Visible = false;
            textBoxConfirm.Visible = false;
            labelHint.Visible = false;
            ClientSize = new Size(480, 88 + 16 + 44 + 22 + 34 + 28 + 48 + 8 + 4);
        }

        UiTheme.StyleButton(buttonGo, primary: true);
        AcceptButton = buttonGo;
        CancelButton = buttonCancel;
        Shown += (_, _) => textBoxPassword.Focus();
    }

    /// <summary>The master password the user typed (valid after ShowDialog == OK).</summary>
    public string? GetMasterPassword() => MasterPassword;

    private void OnPasswordChanged(object? sender, EventArgs e)
    {
        var rating = PasswordStrength.Rate(textBoxPassword.Text);
        strengthBar.Rating = rating;
        labelStrength.Text = StrengthBar.LabelFor(rating);
        labelStrength.ForeColor = rating == PasswordRating.Empty ? UiTheme.TextDim : StrengthBar.ColorFor(rating);
    }

    private void OnShowChanged(object? sender, EventArgs e)
    {
        textBoxPassword.UseSystemPasswordChar = !checkBoxShow.Checked;
        textBoxConfirm.UseSystemPasswordChar = !checkBoxShow.Checked;
    }

    private void OnGo(object? sender, EventArgs e)
    {
        if (textBoxPassword.Text.Length == 0)
        {
            Msg.Show(this, "Enter a master password.", "KeyManager", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (_mode != UnlockMode.Unlock)
        {
            if (textBoxConfirm.Text != textBoxPassword.Text)
            {
                Msg.Show(this, "The two passwords do not match.", "KeyManager", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (PasswordStrength.Rate(textBoxPassword.Text) <= PasswordRating.VeryWeak)
            {
                var answer = Msg.Show(this,
                    "This password is very weak and could be guessed quickly. Anyone who obtains the vault file could then open it.\n\nUse it anyway?",
                    "Weak master password", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
                if (answer != DialogResult.Yes) return;
            }
        }
        MasterPassword = textBoxPassword.Text;
        DialogResult = DialogResult.OK;
        Close();
    }
}
