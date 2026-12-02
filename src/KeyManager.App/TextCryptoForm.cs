namespace KeyManager.App;

using KeyManager.Core.Pgp;
using KeyManager.Core.Vault;

/// <summary>PGP text crypto (encrypt / decrypt / clear-sign / verify) in a single dialog.</summary>
public partial class TextCryptoForm : Form
{
    private readonly MainForm? _owner;
    private readonly string _mode;
    private readonly List<KeyEntry> _listed;

    /// <summary>Designer entry point.</summary>
    public TextCryptoForm() : this(null, "Encrypt text", new List<KeyEntry>())
    {
    }

    public TextCryptoForm(MainForm? owner, string mode, IReadOnlyList<KeyEntry> pgpEntries)
    {
        _owner = owner;
        _mode = mode;
        InitializeComponent();
        UiTheme.Apply(this);
        UiTheme.StyleButton(buttonGo, primary: true);
        textBoxInput.Font = UiTheme.MonoFont;
        textBoxOutput.Font = UiTheme.MonoFont;
        UiTheme.StyleDarkScrollbars(textBoxInput);
        UiTheme.StyleDarkScrollbars(textBoxOutput);

        bool needsPrivate = mode is "Decrypt text" or "Sign text";
        _listed = pgpEntries.Where(e => !needsPrivate || e.PrivateData is not null).ToList();
        labelTarget.Text = mode.StartsWith("Encrypt", StringComparison.Ordinal) ? "Encrypt to:" : "Use key:";
        labelNoKeys.Text = needsPrivate ? "No private key in the vault - Import your private key first" : "(no PGP keys in the vault)";
        labelNoKeys.Visible = _listed.Count == 0;
        foreach (var entry in _listed)
        {
            var expiry = entry.PublicData is null ? null : PgpService.GetExpiryUtc(entry.PublicData);
            comboBoxTarget.Items.Add(entry.Name
                + (entry.PrivateData is null ? "   [public only]" : "")
                + (expiry is { } e && e < DateTime.UtcNow ? $"   [expired {e:yyyy-MM-dd}]" : ""));
        }
        if (comboBoxTarget.Items.Count > 0) comboBoxTarget.SelectedIndex = 0;

        buttonGo.Text = mode;
        Text = mode + " (PGP) — KeyManager";
        buttonGo.Click += OnRun;
        buttonCopyResult.Click += OnCopyResult;
        buttonSaveResult.Click += OnSaveResult;
        buttonLoadInput.Click += OnLoadInput;
        buttonClear.Click += OnClear;
        if (mode == "Decrypt text") textBoxInput.TextChanged += (_, _) => AutoSelectKey();
        Shown += (_, _) => { Activate(); textBoxInput.Focus(); };
    }

    private KeyEntry? SelectedEntry => comboBoxTarget.SelectedIndex >= 0 && comboBoxTarget.SelectedIndex < _listed.Count
        ? _listed[comboBoxTarget.SelectedIndex]
        : null;

    /// <summary>Decrypt: finds the vault key the pasted message was encrypted to and selects it.</summary>
    private bool AutoSelectKey()
    {
        if (_mode != "Decrypt text") return true;
        var ids = PgpService.GetRecipientKeyIds(textBoxInput.Text);
        if (ids.Count == 0)
        {
            labelNoKeys.Visible = _listed.Count == 0;
            return true; // unreadable or hidden recipients: fall back to the selected key
        }
        var matches = KeyMatch.FindDecryptionKeys(_listed, ids);
        if (matches.Count == 0)
        {
            labelNoKeys.ForeColor = UiTheme.Danger;
            labelNoKeys.Text = "No key in the vault matches this message";
            labelNoKeys.Visible = true;
            return false;
        }
        var index = _listed.IndexOf(matches[0]);
        if (index >= 0 && comboBoxTarget.SelectedIndex != index) comboBoxTarget.SelectedIndex = index;
        labelNoKeys.ForeColor = UiTheme.Success;
        labelNoKeys.Text = "Matching key found";
        labelNoKeys.Visible = true;
        return true;
    }

    private async void OnRun(object? sender, EventArgs e)
    {
        if (!AutoSelectKey())
        {
            var ids = PgpService.GetRecipientKeyIds(textBoxInput.Text);
            Msg.Show(this, "None of the private keys in the vault can decrypt this message." + Environment.NewLine + Environment.NewLine
                + "It was encrypted to key ID(s): " + KeyMatch.Describe(ids) + Environment.NewLine
                + "Import the matching private key and try again.", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        var entry = SelectedEntry;
        if (entry is null)
        {
            Msg.Show(this, "No matching PGP key is available (add or import one first).", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        try
        {
            UseWaitCursor = true;
            var input = textBoxInput.Text;
            var needsPrivate = _mode is "Decrypt text" or "Sign text";
            var passphrase = needsPrivate ? PassphraseFor(entry) : null;
            string? result;
            while (true)
            {
                try
                {
                    var pass = passphrase;
                    // The passphrase failure is caught inside the worker so it is an ordinary "ask again" path
                    // (and never surfaces as an unhandled exception in the debugger).
                    var outcome = await Task.Run(() =>
                    {
                        try
                        {
                            return (Text: _mode switch
                            {
                                "Encrypt text" => PgpService.EncryptText(new[] { entry.PublicData! }, input),
                                "Decrypt text" => PgpService.DecryptText(entry.PrivateData!, pass, input),
                                "Sign text" => PgpService.ClearSignText(entry.PrivateData!, pass, input),
                                "Verify text" => PgpService.VerifyClearText(entry.PublicData!, input)
                                    ? "Signature is VALID for: " + entry.Name
                                    : "Signature is INVALID (or not signed by the selected key).",
                                _ => null,
                            }, NeedPassphrase: false);
                        }
                        catch (PgpCore.IncorrectPassphraseException)
                        {
                            return (Text: (string?)null, NeedPassphrase: true);
                        }
                    });
                    if (outcome.NeedPassphrase)
                    {
                        passphrase = _owner?.AskPgpPassphrase(entry, wasWrong: !string.IsNullOrEmpty(passphrase));
                        if (passphrase is null) return;
                        continue;
                    }
                    result = outcome.Text;
                    if (needsPrivate && !string.IsNullOrEmpty(pass)) _owner?.MarkPassphraseProtected(entry);
                    break;
                }
                catch (PgpCore.IncorrectPassphraseException)
                {
                    // missing or wrong passphrase: ask (again) instead of failing
                    passphrase = _owner?.AskPgpPassphrase(entry, wasWrong: !string.IsNullOrEmpty(passphrase));
                    if (passphrase is null) return;
                }
            }
            textBoxOutput.Text = result ?? "";
            _owner?.UpdateStatus("Done.");
        }
        catch (Exception ex)
        {
            Msg.Show(this, ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            UseWaitCursor = false;
        }
    }

    private string? PassphraseFor(KeyEntry entry)
    {
        if (_owner is null) return entry.SecretData;
        return _owner.GetPgpPassphrase(entry);
    }

    private void OnCopyResult(object? sender, EventArgs e)
    {
        if (textBoxOutput.Text.Length == 0) return;
        Clipboard.SetText(textBoxOutput.Text);
        _owner?.UpdateStatus("Result copied to clipboard.");
    }

    private void OnSaveResult(object? sender, EventArgs e)
    {
        if (textBoxOutput.Text.Length == 0) return;
        using var sfd = new SaveFileDialog { Title = "Save result" };
        if (sfd.ShowDialog(this) == DialogResult.OK)
        {
            File.WriteAllText(sfd.FileName, textBoxOutput.Text);
        }
    }

    private void OnLoadInput(object? sender, EventArgs e)
    {
        using var ofd = new OpenFileDialog { Title = "Load text input" };
        if (ofd.ShowDialog(this) == DialogResult.OK)
        {
            textBoxInput.Text = File.ReadAllText(ofd.FileName);
        }
    }

    private void OnClear(object? sender, EventArgs e)
    {
        textBoxInput.Clear();
        textBoxOutput.Clear();
    }
}