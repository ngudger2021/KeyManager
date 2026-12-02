namespace KeyManager.App;

using KeyManager.Core;
using KeyManager.Core.Ssh;
using KeyManager.Core.Vault;

/// <summary>Installs an SSH public key into a remote server's authorized_keys (like ssh-copy-id).</summary>
public sealed class InstallKeyForm : Form
{
    private readonly KeyEntry _key;
    private readonly List<KeyEntry> _authKeys;
    private readonly TextBox _host = new() { Dock = DockStyle.Fill };
    private readonly NumericUpDown _port = new() { Minimum = 1, Maximum = 65535, Value = 22, Width = 80 };
    private readonly TextBox _user = new() { Dock = DockStyle.Fill };
    private readonly RadioButton _rbPassword = new() { Text = "Password", AutoSize = true, Checked = true, Margin = new Padding(0, 4, 24, 0) };
    private readonly RadioButton _rbKey = new() { Text = "Another key from the vault", AutoSize = true, Margin = new Padding(0, 4, 0, 0) };
    private readonly TextBox _password = new() { Dock = DockStyle.Fill, UseSystemPasswordChar = true };
    private readonly ComboBox _authKey = new() { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList, Enabled = false };
    private readonly CheckBox _show = new() { Text = "Show password", AutoSize = true };
    private readonly CheckBox _verify = new() { Text = "Afterwards, log in with the new key to confirm it works", AutoSize = true, Checked = true };
    private readonly Button _install = new() { Text = "Install key", Size = new Size(130, 34) };
    private readonly Button _close = new() { Text = "Close", Size = new Size(92, 34), DialogResult = DialogResult.Cancel };
    private readonly TextBox _log = new() { Multiline = true, ReadOnly = true, Dock = DockStyle.Fill, ScrollBars = ScrollBars.Vertical };

    public InstallKeyForm(KeyEntry key, IEnumerable<KeyEntry> vaultKeys)
    {
        _key = key;
        _authKeys = vaultKeys.Where(k => k.Type == KeyEntryType.Ssh && k.PrivateData is not null && k.Id != key.Id).ToList();

        Text = "Install key on server — " + key.Name;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterParent;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        AutoScaleMode = AutoScaleMode.Font;
        AutoScaleDimensions = new SizeF(7F, 15F);
        ClientSize = new Size(620, 560);

        var table = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, Padding = new Padding(22, 16, 22, 12) };
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120F));
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        foreach (var h in new float[] { 52, 36, 36, 34, 36, 26, 34, 48 }) table.RowStyles.Add(new RowStyle(SizeType.Absolute, h));
        table.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        table.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));

        var intro = new Label
        {
            Dock = DockStyle.Fill,
            ForeColor = UiTheme.TextDim,
            UseMnemonic = false,
            Text = "Adds this key's PUBLIC part to ~/.ssh/authorized_keys on the server, so you can log in with the key from then on. "
                + "The private key never leaves the vault.",
        };
        table.Controls.Add(intro, 0, 0);
        table.SetColumnSpan(intro, 2);

        var hostRow = new FlowLayoutPanel { Dock = DockStyle.Fill, Margin = Padding.Empty, WrapContents = false };
        _host.Width = 330;
        hostRow.Controls.Add(_host);
        hostRow.Controls.Add(new Label { Text = "Port", AutoSize = true, Margin = new Padding(14, 7, 6, 0) });
        hostRow.Controls.Add(_port);
        table.Controls.Add(new Label { Text = "Server", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft }, 0, 1);
        table.Controls.Add(hostRow, 1, 1);

        table.Controls.Add(new Label { Text = "User name", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft }, 0, 2);
        table.Controls.Add(_user, 1, 2);

        var authRow = new FlowLayoutPanel { Dock = DockStyle.Fill, Margin = Padding.Empty };
        authRow.Controls.Add(_rbPassword);
        authRow.Controls.Add(_rbKey);
        table.Controls.Add(new Label { Text = "Sign in with", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft }, 0, 3);
        table.Controls.Add(authRow, 1, 3);

        table.Controls.Add(new Label { Text = "Password", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft }, 0, 4);
        table.Controls.Add(_password, 1, 4);
        table.Controls.Add(_show, 1, 5);

        table.Controls.Add(new Label { Text = "Vault key", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft }, 0, 6);
        table.Controls.Add(_authKey, 1, 6);

        table.Controls.Add(_verify, 1, 7);
        table.Controls.Add(_log, 0, 8);
        table.SetColumnSpan(_log, 2);

        var footer = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft, Margin = Padding.Empty };
        footer.Controls.Add(_close);
        footer.Controls.Add(_install);
        table.Controls.Add(footer, 0, 9);
        table.SetColumnSpan(footer, 2);
        Controls.Add(table);

        UiTheme.Apply(this);
        UiTheme.StyleButton(_install, primary: true);
        UiTheme.StyleButton(_close);
        _log.BackColor = UiTheme.InputBack;
        _log.ForeColor = UiTheme.Text;
        _log.Font = UiTheme.MonoFont;
        CancelButton = _close;
        AcceptButton = _install;

        foreach (var k in _authKeys) _authKey.Items.Add(k.Name);
        if (_authKeys.Count > 0) _authKey.SelectedIndex = 0; else _rbKey.Enabled = false;
        _verify.Enabled = key.PrivateData is not null;
        _verify.Checked = key.PrivateData is not null;

        var recents = new AutoCompleteStringCollection();
        recents.AddRange(AppSettings.Current.RecentServers.ToArray());
        _host.AutoCompleteCustomSource = recents;
        _host.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
        _host.AutoCompleteSource = AutoCompleteSource.CustomSource;
        _host.PlaceholderText = "address, or pick a recent user@host:port";
        _host.Leave += (_, _) => ApplyRecent();
        _rbPassword.CheckedChanged += (_, _) => UpdateAuthMode();
        _show.CheckedChanged += (_, _) => _password.UseSystemPasswordChar = !_show.Checked;
        _install.Click += OnInstall;
        FormClosed += (_, _) => _password.Clear();
        Shown += (_, _) => _host.Focus();
        AppendLog("Public key to install:" + Environment.NewLine + _key.PublicData);
    }

    private void UpdateAuthMode()
    {
        _password.Enabled = _rbPassword.Checked;
        _show.Enabled = _rbPassword.Checked;
        _authKey.Enabled = !_rbPassword.Checked;
    }

    /// <summary>Recent entries look like user@host:port — split them into the fields.</summary>
    private void ApplyRecent()
    {
        var text = _host.Text;
        var at = text.IndexOf('@');
        var colon = text.LastIndexOf(':');
        if (at < 0) return;
        _user.Text = text[..at];
        var hostPart = colon > at ? text[(at + 1)..colon] : text[(at + 1)..];
        if (colon > at && int.TryParse(text[(colon + 1)..], out var port)) _port.Value = Math.Clamp(port, 1, 65535);
        _host.Text = hostPart;
    }

    private void AppendLog(string line)
    {
        if (InvokeRequired) { BeginInvoke(() => AppendLog(line)); return; }
        _log.AppendText(line + Environment.NewLine);
    }

    /// <summary>Runs on the worker thread; asks the user on the UI thread whether to trust a server identity.</summary>
    private bool TrustHost(HostKeyInfo info)
    {
        return (bool)Invoke(new Func<bool>(() =>
        {
            var key = $"{info.Host}:{info.Port}";
            var settings = AppSettings.Current;
            if (settings.KnownHosts.TryGetValue(key, out var known))
            {
                if (known == info.FingerprintSha256) return true;
                Msg.Show(this,
                    "WARNING: the identity of " + key + " has CHANGED." + Environment.NewLine + Environment.NewLine
                    + "Remembered: " + known + Environment.NewLine + "Now presented: " + info.FingerprintSha256 + Environment.NewLine + Environment.NewLine
                    + "This can mean the server was rebuilt — or that someone is intercepting the connection. The connection was refused.",
                    "Server identity changed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            var answer = Msg.Show(this,
                $"First connection to {key}." + Environment.NewLine + Environment.NewLine
                + $"Server key: {info.KeyType} ({info.KeyBits} bit)" + Environment.NewLine
                + $"Fingerprint: {info.FingerprintSha256}" + Environment.NewLine + Environment.NewLine
                + "Check this fingerprint with the server's owner if you can. Trust this server and continue?",
                "Trust this server?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
            if (answer != DialogResult.Yes) return false;
            settings.KnownHosts[key] = info.FingerprintSha256;
            settings.Save();
            return true;
        }));
    }

    /// <summary>Gets the passphrase for a vault key (stored one, or asks), verifying it. Null = cancelled.</summary>
    private string? PassphraseFor(KeyEntry entry)
    {
        var pass = entry.SecretData;
        for (var attempt = 0; attempt < 3; attempt++)
        {
            if (SshService.TestPassphrase(entry.PrivateData!, pass) != PassphraseTestResult.Incorrect) return pass;
            pass = PassphrasePromptForm.Ask(this, (attempt > 0 ? "That passphrase was incorrect. Try again." + Environment.NewLine + Environment.NewLine : "")
                + "Passphrase for SSH key:" + Environment.NewLine + entry.Name);
            if (pass is null) return null;
        }
        return null;
    }

    private async void OnInstall(object? sender, EventArgs e)
    {
        ApplyRecent();
        var host = _host.Text.Trim();
        var user = _user.Text.Trim();
        if (host.Length == 0 || user.Length == 0)
        {
            Msg.Show(this, "Enter the server address and the user name.", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (_key.PublicData is not { Length: > 0 } publicLine || !SshInstaller.IsInstallableLine(publicLine))
        {
            Msg.Show(this, "This key's public line can't be installed (unsupported key type or unusual characters).", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        string? authKeyText = null, authPass = null;
        if (_rbKey.Checked)
        {
            var authEntry = _authKeys[_authKey.SelectedIndex];
            authPass = PassphraseFor(authEntry);
            if (authPass is null && SshService.TestPassphrase(authEntry.PrivateData!, null) == PassphraseTestResult.Incorrect) return;
            authKeyText = authEntry.PrivateData;
        }
        else if (_password.Text.Length == 0)
        {
            Msg.Show(this, "Enter the account password (it is used once to sign in and is not stored).", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        string? verifyPass = null;
        var verify = _verify.Checked && _key.PrivateData is not null;
        if (verify)
        {
            verifyPass = PassphraseFor(_key);
            if (verifyPass is null && SshService.TestPassphrase(_key.PrivateData!, null) == PassphraseTestResult.Incorrect) verify = false;
        }

        var port = (int)_port.Value;
        var options = new SshInstallOptions
        {
            Host = host,
            Port = port,
            Username = user,
            Password = _rbPassword.Checked ? _password.Text : null,
            AuthPrivateKey = authKeyText,
            AuthPrivateKeyPassphrase = authPass,
            PublicKeyLine = publicLine,
            TrustHostKey = TrustHost,
            Log = AppendLog,
        };

        _install.Enabled = false;
        UseWaitCursor = true;
        try
        {
            var outcome = await Task.Run(() => SshInstaller.InstallPublicKey(options));
            AppendLog(outcome == InstallOutcome.Added
                ? "OK: the key was added to ~/.ssh/authorized_keys."
                : "OK: this key was already authorized on the server — nothing changed.");
            AppSettings.Current.AddRecentServer($"{user}@{host}:{port}");

            if (verify)
            {
                AppendLog("Logging in with the key to confirm…");
                var privateText = _key.PrivateData!;
                var ok = await Task.Run(() => SshInstaller.TestKeyLogin(host, port, user, privateText, verifyPass, TrustHost));
                AppendLog(ok
                    ? "SUCCESS: login with the new key works."
                    : "The key was installed, but logging in with it did not work. The server may disallow key logins (PubkeyAuthentication) or use a different account home.");
            }
        }
        catch (Exception ex)
        {
            AppendLog("FAILED: " + ex.Message);
        }
        finally
        {
            _install.Enabled = true;
            UseWaitCursor = false;
        }
    }
}
