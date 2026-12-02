namespace KeyManager.App;

using KeyManager.Core;
using KeyManager.Core.Ssh;
using KeyManager.Core.Vault;

/// <summary>An SSH terminal window (like PuTTY): connect with a vault key or a password and use the remote shell.</summary>
public sealed class SshTerminalForm : Form
{
    private readonly List<KeyEntry> _keys;
    private readonly TerminalControl _terminal = new() { Dock = DockStyle.Fill };
    private readonly Panel _bar = new() { Dock = DockStyle.Top, Height = 128 };
    private readonly TextBox _host = new() { Width = 260 };
    private readonly NumericUpDown _port = new() { Minimum = 1, Maximum = 65535, Value = 22, Width = 70 };
    private readonly TextBox _user = new() { Width = 170 };
    private readonly RadioButton _rbKey = new() { Text = "Vault key", AutoSize = true, Checked = true };
    private readonly ComboBox _keyCombo = new() { Width = 300, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly RadioButton _rbPassword = new() { Text = "Password", AutoSize = true };
    private readonly TextBox _password = new() { Width = 220, UseSystemPasswordChar = true, Enabled = false };
    private readonly Button _connect = new() { Text = "Connect", Size = new Size(110, 32) };
    private readonly Label _hint = new() { AutoSize = true, ForeColor = UiTheme.TextMuted };
    private readonly StatusStrip _status = new();
    private readonly ToolStripStatusLabel _statusLabel = new() { Text = "Not connected" };
    private readonly ToolStripStatusLabel _spring = new() { Spring = true };
    private readonly ToolStripStatusLabel _shortcuts = new() { Text = "Copy: Ctrl+Shift+C   Paste: Ctrl+Shift+V   Zoom: Ctrl+wheel   Scrollback: Shift+PageUp" };
    private readonly ToolStripButton _disconnect = new() { Text = "Disconnect", Visible = false };
    private SshShellSession? _session;
    private string _title = "";
    private bool _closing;

    public SshTerminalForm(KeyEntry? preselected, IEnumerable<KeyEntry> vaultKeys)
    {
        _keys = vaultKeys.Where(k => k.Type == KeyEntryType.Ssh && k.PrivateData is not null).ToList();

        Text = "SSH Terminal — KeyManager";
        StartPosition = FormStartPosition.CenterParent;
        AutoScaleMode = AutoScaleMode.Font;
        AutoScaleDimensions = new SizeF(7F, 15F);
        ClientSize = new Size(1000, 640);
        MinimumSize = new Size(640, 420);

        BuildBar();
        _status.Items.AddRange(new ToolStripItem[] { _statusLabel, _spring, _shortcuts, _disconnect });
        _status.SizingGrip = false;
        Controls.Add(_terminal);
        Controls.Add(_bar);
        Controls.Add(_status);

        UiTheme.Apply(this);
        UiTheme.StyleButton(_connect, primary: true);
        _status.ForeColor = UiTheme.TextDim;
        foreach (ToolStripItem item in _status.Items) item.ForeColor = UiTheme.TextDim;
        _bar.BackColor = UiTheme.Surface;
        foreach (var textBox in new[] { _host, _user, _password }) UiTheme.StyleInput(textBox);
        UiTheme.StyleCombo(_keyCombo);
        _terminal.BackColor = Color.FromArgb(18, 19, 22);
        AcceptButton = _connect;

        foreach (var key in _keys) _keyCombo.Items.Add(key.Name);
        if (_keys.Count == 0) { _rbKey.Enabled = false; _rbPassword.Checked = true; }
        else _keyCombo.SelectedIndex = Math.Max(0, preselected is null ? 0 : _keys.FindIndex(k => k.Id == preselected.Id));

        var recents = new AutoCompleteStringCollection();
        recents.AddRange(AppSettings.Current.RecentServers.ToArray());
        _host.AutoCompleteCustomSource = recents;
        _host.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
        _host.AutoCompleteSource = AutoCompleteSource.CustomSource;
        _host.PlaceholderText = "address, or pick a recent user@host:port";
        _host.Leave += (_, _) => ApplyRecent();

        _rbKey.CheckedChanged += (_, _) => UpdateAuthMode();
        _connect.Click += OnConnect;
        _disconnect.Click += (_, _) => EndSession("Disconnected.");
        _terminal.UserInput += data => { try { _session?.Send(data); } catch { /* connection is closing */ } };
        _terminal.GridResized += (cols, rows) => _session?.Resize(cols, rows);
        _terminal.TitleChanged += title => { if (_session is not null) Text = title + " — " + _title; };
        UpdateAuthMode();
        Shown += (_, _) => _host.Focus();
    }

    private void BuildBar()
    {
        var row1 = new FlowLayoutPanel { Location = new Point(16, 14), AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, WrapContents = false };
        row1.Controls.Add(MakeLabel("Server"));
        row1.Controls.Add(_host);
        row1.Controls.Add(MakeLabel("Port"));
        row1.Controls.Add(_port);
        row1.Controls.Add(MakeLabel("User"));
        row1.Controls.Add(_user);

        var row2 = new FlowLayoutPanel { Location = new Point(16, 56), AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, WrapContents = false };
        row2.Controls.Add(MakeLabel("Sign in with"));
        row2.Controls.Add(_rbKey);
        row2.Controls.Add(_keyCombo);
        _rbPassword.Margin = new Padding(18, 3, 3, 3);
        row2.Controls.Add(_rbPassword);
        row2.Controls.Add(_password);

        _connect.Location = new Point(16, 90);
        _hint.Location = new Point(140, 97);
        _hint.Text = "The first connection to a server shows its fingerprint for you to confirm. Passwords are never stored.";

        _bar.Controls.AddRange(new Control[] { row1, row2, _connect, _hint });
    }

    private static Label MakeLabel(string text) => new() { Text = text, AutoSize = true, Margin = new Padding(10, 7, 6, 0) };

    private void UpdateAuthMode()
    {
        _keyCombo.Enabled = _rbKey.Checked;
        _password.Enabled = !_rbKey.Checked;
    }

    private void ApplyRecent()
    {
        var text = _host.Text;
        var at = text.IndexOf('@');
        if (at < 0) return;
        var colon = text.LastIndexOf(':');
        _user.Text = text[..at];
        if (colon > at && int.TryParse(text[(colon + 1)..], out var port)) _port.Value = Math.Clamp(port, 1, 65535);
        _host.Text = colon > at ? text[(at + 1)..colon] : text[(at + 1)..];
    }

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

    private async void OnConnect(object? sender, EventArgs e)
    {
        ApplyRecent();
        var host = _host.Text.Trim();
        var user = _user.Text.Trim();
        if (host.Length == 0 || user.Length == 0)
        {
            Msg.Show(this, "Enter the server address and the user name.", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        string? privateKey = null, keyPass = null, password = null;
        if (_rbKey.Checked)
        {
            var entry = _keys[_keyCombo.SelectedIndex];
            keyPass = PassphraseFor(entry);
            if (keyPass is null && SshService.TestPassphrase(entry.PrivateData!, null) == PassphraseTestResult.Incorrect) return;
            privateKey = entry.PrivateData;
        }
        else
        {
            if (_password.Text.Length == 0)
            {
                Msg.Show(this, "Enter the account password (it is used for this connection only and is not stored).", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            password = _password.Text;
        }

        var port = (int)_port.Value;
        var options = new SshConnectOptions
        {
            Host = host,
            Port = port,
            Username = user,
            Password = password,
            PrivateKey = privateKey,
            PrivateKeyPassphrase = keyPass,
            TrustHostKey = info => HostTrust.Confirm(this, info),
        };

        _connect.Enabled = false;
        UseWaitCursor = true;
        _statusLabel.Text = $"Connecting to {host}:{port}…";
        try
        {
            var (cols, rows) = _terminal.GridSize;
            var session = await Task.Run(() => SshShellSession.Open(options, cols, rows));
            _terminal.Reset();
            session.DataReceived += data => { if (!IsDisposed) BeginInvoke(() => _terminal.Feed(data)); };
            session.Closed += reason => { if (!IsDisposed && !_closing) BeginInvoke(() => OnSessionClosed(session, reason)); };
            _session = session;
            _title = $"{user}@{host}";
            Text = _title + " — SSH Terminal";
            AppSettings.Current.AddRecentServer($"{user}@{host}:{port}");
            _password.Clear();
            _bar.Visible = false;
            _disconnect.Visible = true;
            _statusLabel.Text = $"Connected to {user}@{host}:{port}";
            _terminal.Focus();
            // the bar just collapsed, so the grid may have grown: tell the server the final size
            var (c2, r2) = _terminal.GridSize;
            session.Resize(c2, r2);
        }
        catch (Exception ex)
        {
            _statusLabel.Text = "Connection failed.";
            Msg.Show(this, ex.Message, "SSH connection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        finally
        {
            _connect.Enabled = true;
            UseWaitCursor = false;
        }
    }

    private void OnSessionClosed(SshShellSession session, string? reason)
    {
        if (!ReferenceEquals(session, _session)) return;
        EndSession(reason is null ? "Connection closed by the server." : "Connection lost: " + reason);
    }

    private void EndSession(string message)
    {
        var session = _session;
        _session = null;
        session?.Dispose();
        _terminal.Feed(System.Text.Encoding.UTF8.GetBytes("\r\n\u001b[2m[" + message + "]\u001b[0m\r\n"));
        _statusLabel.Text = message;
        _disconnect.Visible = false;
        _bar.Visible = true;
        Text = "SSH Terminal — KeyManager";
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        if (_session is not null && e.CloseReason == CloseReason.UserClosing)
        {
            var answer = Msg.Show(this, "Close this terminal and end the SSH session?", "SSH Terminal", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer != DialogResult.Yes) { e.Cancel = true; return; }
        }
        _closing = true;
        _session?.Dispose();
        _session = null;
        base.OnFormClosing(e);
    }
}
