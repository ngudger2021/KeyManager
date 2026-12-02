namespace KeyManager.App;

using KeyManager.Core;
using KeyManager.Core.Pgp;
using KeyManager.Core.Ssh;
using KeyManager.Core.Vault;

/// <summary>Tests a typed passphrase against the selected key, or every PGP/SSH private key in the vault.</summary>
public sealed class PassphraseTestForm : Form
{
    private readonly List<KeyEntry> _all;
    private readonly KeyEntry? _selected;
    private readonly TextBox _pass = new() { UseSystemPasswordChar = true, Dock = DockStyle.Fill, Font = UiTheme.UiFont(10.5F), Margin = new Padding(0, 4, 0, 4) };
    private readonly CheckBox _show = new() { Text = "Show passphrase", AutoSize = true };
    private readonly RadioButton _rbSelected = new() { AutoSize = true, Margin = new Padding(0, 4, 24, 0) };
    private readonly RadioButton _rbAll = new() { AutoSize = true, Margin = new Padding(0, 4, 0, 0) };
    private readonly Button _test = new() { Text = "Test passphrase", Size = new Size(150, 34) };
    private readonly Button _close = new() { Text = "Close", Size = new Size(92, 34), DialogResult = DialogResult.Cancel };
    private readonly ListView _list = new() { View = View.Details, FullRowSelect = true, BorderStyle = BorderStyle.FixedSingle, Dock = DockStyle.Fill, HeaderStyle = ColumnHeaderStyle.Nonclickable };
    private readonly Label _summary = new() { Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, UseMnemonic = false };

    public PassphraseTestForm(IEnumerable<KeyEntry> candidates, KeyEntry? selected)
    {
        _all = candidates.Where(e => e.Type is KeyEntryType.Pgp or KeyEntryType.Ssh && e.PrivateData is not null).ToList();
        _selected = selected is not null && _all.Contains(selected) ? selected : null;

        Text = "Test passphrase";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterParent;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        AutoScaleMode = AutoScaleMode.Font;
        AutoScaleDimensions = new SizeF(7F, 15F);
        ClientSize = new Size(580, 500);

        var table = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, Padding = new Padding(22, 16, 22, 10) };
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        foreach (var height in new float[] { 42, 38, 28, 34, 46 }) table.RowStyles.Add(new RowStyle(SizeType.Absolute, height));
        table.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        table.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
        table.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));

        var intro = new Label
        {
            Dock = DockStyle.Fill,
            Text = "Type a passphrase to see which keys it unlocks. Nothing is saved or changed in the vault.",
            ForeColor = UiTheme.TextDim,
        };

        _rbSelected.Text = _selected is null ? "Selected key (none)" : "Selected key only";
        _rbSelected.Enabled = _selected is not null;
        _rbAll.Text = $"All {_all.Count} PGP/SSH key(s) in the vault";
        var scope = new FlowLayoutPanel { Dock = DockStyle.Fill, Margin = Padding.Empty };
        scope.Controls.Add(_rbSelected);
        scope.Controls.Add(_rbAll);
        (_selected is null ? _rbAll : _rbSelected).Checked = true;

        var testRow = new FlowLayoutPanel { Dock = DockStyle.Fill, Margin = Padding.Empty };
        testRow.Controls.Add(_test);

        _list.Columns.Add("Key", 270);
        _list.Columns.Add("Type", 60);
        _list.Columns.Add("Result", 190);
        _list.SizeChanged += (_, _) => _list.Columns[2].Width = Math.Max(120, _list.ClientSize.Width - _list.Columns[0].Width - _list.Columns[1].Width);

        var footer = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft, Margin = Padding.Empty };
        footer.Controls.Add(_close);

        table.Controls.Add(intro, 0, 0);
        table.Controls.Add(_pass, 0, 1);
        table.Controls.Add(_show, 0, 2);
        table.Controls.Add(scope, 0, 3);
        table.Controls.Add(testRow, 0, 4);
        table.Controls.Add(_list, 0, 5);
        table.Controls.Add(_summary, 0, 6);
        table.Controls.Add(footer, 0, 7);
        Controls.Add(table);

        UiTheme.Apply(this);
        UiTheme.StyleButton(_test, primary: true);
        UiTheme.StyleButton(_close);
        _list.BackColor = UiTheme.Surface;
        _summary.ForeColor = UiTheme.TextDim;
        CancelButton = _close;
        AcceptButton = _test;

        _show.CheckedChanged += (_, _) => _pass.UseSystemPasswordChar = !_show.Checked;
        _test.Click += OnTest;
        FormClosed += (_, _) => _pass.Clear();
        Shown += (_, _) => _pass.Focus();
    }

    private static PassphraseTestResult Run(KeyEntry entry, string passphrase) =>
        entry.Type == KeyEntryType.Pgp
            ? PgpService.TestPassphrase(entry.PrivateData!, passphrase)
            : SshService.TestPassphrase(entry.PrivateData!, passphrase);

    private async void OnTest(object? sender, EventArgs e)
    {
        if (_pass.Text.Length == 0)
        {
            Msg.Show(this, "Type the passphrase you want to test.", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        var targets = _rbSelected.Checked && _selected is not null ? new List<KeyEntry> { _selected } : _all;
        if (targets.Count == 0)
        {
            Msg.Show(this, "There are no PGP or SSH private keys in the vault to test.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var passphrase = _pass.Text;
        _list.Items.Clear();
        _test.Enabled = false;
        UseWaitCursor = true;
        int unlocked = 0, protectedCount = 0;
        try
        {
            foreach (var entry in targets)
            {
                string text;
                Color color;
                try
                {
                    var result = await Task.Run(() => Run(entry, passphrase));
                    switch (result)
                    {
                        case PassphraseTestResult.Correct:
                            text = "Passphrase is correct"; color = UiTheme.Success; unlocked++; protectedCount++;
                            break;
                        case PassphraseTestResult.Incorrect:
                            text = "Does not match"; color = UiTheme.Danger; protectedCount++;
                            break;
                        default:
                            text = "No passphrase on this key"; color = UiTheme.TextDim;
                            break;
                    }
                }
                catch (Exception ex)
                {
                    text = "Could not read key: " + ex.Message; color = UiTheme.Warning;
                }
                var item = new ListViewItem(entry.Name) { ForeColor = UiTheme.Text, UseItemStyleForSubItems = false };
                item.SubItems.Add(UiTheme.TypeName(entry.Type)).ForeColor = UiTheme.TextDim;
                item.SubItems.Add(text).ForeColor = color;
                _list.Items.Add(item);
            }
        }
        finally
        {
            _test.Enabled = true;
            UseWaitCursor = false;
        }

        _summary.ForeColor = unlocked > 0 ? UiTheme.Success : UiTheme.Danger;
        _summary.Text = unlocked > 0
            ? $"This passphrase unlocks {unlocked} of {protectedCount} protected key(s)."
            : protectedCount > 0 ? "This passphrase does not unlock any of the tested keys." : "None of the tested keys have a passphrase.";
    }
}
