using System.Text;
using KeyManager.Core.Vault;

namespace KeyManager.App;

/// <summary>Shows everything found in dropped key files so the user can choose what to import.</summary>
public sealed class ImportPreviewForm : Form
{
    private readonly List<ImportCandidate> _items;
    private readonly List<KeyEntry> _existing;
    private readonly HashSet<ImportCandidate> _chosen = new();
    private readonly ListView _list = new()
    {
        View = View.Details,
        FullRowSelect = true,
        MultiSelect = false,
        HideSelection = false,
        HeaderStyle = ColumnHeaderStyle.Nonclickable,
        Dock = DockStyle.Fill,
        Tag = "custom",
        BorderStyle = BorderStyle.None,
    };
    private readonly TextBox _details = new()
    {
        Multiline = true,
        ReadOnly = true,
        Dock = DockStyle.Fill,
        ScrollBars = ScrollBars.Vertical,
        WordWrap = true,
    };
    private readonly Label _intro = new() { Dock = DockStyle.Top, Height = 46, UseMnemonic = false };
    private readonly Label _detailsTitle = new() { Dock = DockStyle.Top, Height = 28, Text = "DETAILS OF THE SELECTED ITEM", TextAlign = ContentAlignment.BottomLeft };
    private readonly Button _selectAll = new() { Text = "Select all new", Size = new Size(120, 32) };
    private readonly Button _selectNone = new() { Text = "Select none", Size = new Size(106, 32) };
    private readonly Button _passphrase = new() { Text = "Enter passphrase…", Size = new Size(150, 32), Enabled = false };
    private readonly CheckBox _remember = new() { Text = "Remember passphrases in the vault", AutoSize = true, Margin = new Padding(12, 8, 0, 0) };
    private readonly Button _import = new() { Size = new Size(170, 36) };
    private readonly Button _cancel = new() { Text = "Cancel", Size = new Size(92, 36), DialogResult = DialogResult.Cancel };
    private readonly ImageList _rowSizer = new() { ImageSize = new Size(1, 38) };

    public List<ImportCandidate> Chosen => _items.Where(_chosen.Contains).ToList();
    public bool RememberPassphrases => _remember.Checked;

    public ImportPreviewForm(IEnumerable<ImportCandidate> items, IEnumerable<KeyEntry> existing)
    {
        _items = items.ToList();
        _existing = existing.ToList();

        Text = "Import keys — review before importing";
        StartPosition = FormStartPosition.CenterParent;
        ShowInTaskbar = false;
        MinimumSize = new Size(760, 520);
        AutoScaleMode = AutoScaleMode.Font;
        AutoScaleDimensions = new SizeF(7F, 15F);
        ClientSize = new Size(920, 660);

        var split = new SplitContainer { Dock = DockStyle.Fill, Orientation = Orientation.Horizontal, SplitterWidth = 1, Panel1MinSize = 140, Panel2MinSize = 120 };
        var listPanel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(16, 0, 16, 8) };
        listPanel.Controls.Add(_list);
        split.Panel1.Controls.Add(listPanel);
        var detailPanel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(16, 0, 16, 10) };
        detailPanel.Controls.Add(_details);
        detailPanel.Controls.Add(_detailsTitle);
        split.Panel2.Controls.Add(detailPanel);

        var topPanel = new Panel { Dock = DockStyle.Top, Height = 54, Padding = new Padding(16, 10, 16, 0) };
        topPanel.Controls.Add(_intro);

        var footer = new Panel { Dock = DockStyle.Bottom, Height = 62 };
        var left = new FlowLayoutPanel { Dock = DockStyle.Left, Width = 560, Padding = new Padding(16, 13, 0, 0), WrapContents = false };
        left.Controls.AddRange(new Control[] { _selectAll, _selectNone, _passphrase });
        var right = new FlowLayoutPanel { Dock = DockStyle.Right, Width = 290, FlowDirection = FlowDirection.RightToLeft, Padding = new Padding(0, 13, 16, 0), WrapContents = false };
        right.Controls.AddRange(new Control[] { _cancel, _import });
        var rememberRow = new Panel { Dock = DockStyle.Bottom, Height = 28, Padding = new Padding(16, 0, 0, 0) };
        _remember.Location = new Point(16, 2);
        rememberRow.Controls.Add(_remember);
        footer.Controls.Add(right);
        footer.Controls.Add(left);

        Controls.Add(split);
        Controls.Add(rememberRow);
        Controls.Add(footer);
        Controls.Add(topPanel);

        UiTheme.Apply(this);
        _list.BackColor = UiTheme.WindowBack;
        _list.ForeColor = UiTheme.Text;
        _list.OwnerDraw = true;
        UiTheme.StyleDarkScrollbars(_list);
        _list.SmallImageList = _rowSizer;
        _list.Columns.Add("Key", 360);
        _list.Columns.Add("Type", 70);
        _list.Columns.Add("Status", 170);
        _list.Columns.Add("File", 200);
        _list.DrawColumnHeader += OnDrawHeader;
        _list.DrawItem += (_, _) => { };
        _list.DrawSubItem += OnDrawSubItem;
        _list.ColumnWidthChanging += (_, e) => { e.Cancel = true; e.NewWidth = _list.Columns[e.ColumnIndex].Width; };
        _list.SizeChanged += (_, _) => FitColumns();
        _list.MouseDown += OnListMouseDown;
        _list.KeyDown += (_, e) => { if (e.KeyCode == Keys.Space) { ToggleSelected(); e.Handled = true; } };
        _list.DoubleClick += (_, _) => ToggleSelected();
        _list.SelectedIndexChanged += (_, _) => ShowDetails();
        typeof(Control).GetProperty("DoubleBuffered", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)?.SetValue(_list, true);

        _details.BackColor = UiTheme.InputBack;
        _details.ForeColor = UiTheme.Text;
        _details.Font = UiTheme.MonoFont;
        _detailsTitle.Font = UiTheme.UiFont(7.5F, FontStyle.Bold);
        _detailsTitle.ForeColor = UiTheme.TextMuted;
        _intro.ForeColor = UiTheme.TextDim;
        UiTheme.StyleButton(_import, primary: true);
        UiTheme.StyleButton(_selectAll);
        UiTheme.StyleButton(_selectNone);
        UiTheme.StyleButton(_passphrase);
        UiTheme.StyleButton(_cancel);
        CancelButton = _cancel;

        _selectAll.Click += (_, _) => { _chosen.Clear(); foreach (var c in _items.Where(c => c.CanImport && !c.Duplicate)) _chosen.Add(c); Refresh_(); };
        _selectNone.Click += (_, _) => { _chosen.Clear(); Refresh_(); };
        _passphrase.Click += OnPassphrase;
        _import.Click += (_, _) => { if (_chosen.Count > 0) { DialogResult = DialogResult.OK; Close(); } };

        foreach (var c in _items.Where(c => c.CanImport && !c.Duplicate)) _chosen.Add(c);
        Populate();
        Shown += (_, _) => { split.SplitterDistance = Math.Max(split.Panel1MinSize, split.Height * 45 / 100); FitColumns(); if (_list.Items.Count > 0) _list.Items[0].Selected = true; _list.Focus(); };
    }

    private void FitColumns()
    {
        var others = _list.Columns[1].Width + _list.Columns[2].Width + _list.Columns[3].Width;
        var width = _list.ClientSize.Width - others;
        if (width > 160) _list.Columns[0].Width = width;
    }

    private void Populate(ImportCandidate? select = null)
    {
        _list.BeginUpdate();
        _list.Items.Clear();
        foreach (var c in _items)
        {
            var item = new ListViewItem(c.Name) { Tag = c };
            item.SubItems.Add(c.Type is { } t ? UiTheme.TypeName(t) : "?");
            item.SubItems.Add(c.Status);
            item.SubItems.Add(c.Source);
            _list.Items.Add(item);
            if (c == select) item.Selected = true;
        }
        _list.EndUpdate();
        UpdateSummary();
        ShowDetails();
    }

    private void Refresh_()
    {
        _list.Invalidate();
        UpdateSummary();
    }

    private void UpdateSummary()
    {
        var total = _items.Count;
        var ready = _items.Count(c => c.CanImport && !c.Duplicate);
        var dupes = _items.Count(c => c.Duplicate);
        var problems = _items.Count(c => !c.CanImport && !c.NeedsPassphrase);
        var needs = _items.Count(c => c.NeedsPassphrase);
        var parts = new List<string> { $"Found {total} item(s)." };
        if (dupes > 0) parts.Add($"{dupes} already in the vault.");
        if (needs > 0) parts.Add($"{needs} need a passphrase to be read.");
        if (problems > 0) parts.Add($"{problems} cannot be imported.");
        _intro.Text = string.Join(" ", parts) + "  Tick the ones to import, then press Import. Nothing is added until you do.";
        _import.Text = _chosen.Count == 0 ? "Import" : $"Import {_chosen.Count} selected";
        _import.Enabled = _chosen.Count > 0;
    }

    private ImportCandidate? Current => _list.SelectedItems.Count > 0 ? _list.SelectedItems[0].Tag as ImportCandidate : null;

    private void ShowDetails()
    {
        var c = Current;
        _passphrase.Enabled = c is { NeedsPassphrase: true };
        if (c is null)
        {
            _details.Text = "";
            return;
        }
        var sb = new StringBuilder();
        if (c.Error is not null)
        {
            sb.AppendLine("Cannot import this item:");
            sb.AppendLine(c.Error);
            sb.AppendLine();
            sb.AppendLine("Source file:  " + c.Source);
        }
        else
        {
            if (c.Note is not null) { sb.AppendLine("** " + c.Note.ToUpperInvariant() + " **"); sb.AppendLine(); }
            foreach (var (label, value) in c.Details)
            {
                sb.Append(label.Length > 0 ? (label + ":").PadRight(16) : new string(' ', 16));
                sb.AppendLine(value);
            }
        }
        _details.Text = sb.ToString().TrimEnd().Replace("\r\n", "\n").Replace("\n", "\r\n");
        _details.SelectionStart = 0;
        _details.SelectionLength = 0;
    }

    private void ToggleSelected()
    {
        if (Current is not { } c || !c.CanImport) return;
        if (!_chosen.Remove(c)) _chosen.Add(c);
        Refresh_();
    }

    private void OnListMouseDown(object? sender, MouseEventArgs e)
    {
        var hit = _list.HitTest(e.Location);
        if (hit.Item?.Tag is ImportCandidate c && e.X < LogicalToDeviceUnits(34) && c.CanImport)
        {
            hit.Item.Selected = true;
            if (!_chosen.Remove(c)) _chosen.Add(c);
            Refresh_();
        }
    }

    private void OnPassphrase(object? sender, EventArgs e)
    {
        var current = Current;
        if (current is not { NeedsPassphrase: true }) return;
        var pass = PassphrasePromptForm.Ask(this, $"Passphrase / password for:{Environment.NewLine}{current.Source}", "Read protected key");
        if (pass is null) return;
        var fresh = ImportAnalyzer.Retry(current, pass, _existing);
        var index = _items.IndexOf(current);
        _chosen.Remove(current);
        _items[index] = fresh;
        if (fresh.CanImport && !fresh.Duplicate) _chosen.Add(fresh);
        Populate(fresh);
    }

    // ---------- drawing ----------

    private void OnDrawHeader(object? sender, DrawListViewColumnHeaderEventArgs e)
    {
        using (var back = new SolidBrush(UiTheme.WindowBack)) e.Graphics.FillRectangle(back, e.Bounds);
        using (var line = new Pen(UiTheme.Border)) e.Graphics.DrawLine(line, e.Bounds.Left, e.Bounds.Bottom - 1, e.Bounds.Right, e.Bounds.Bottom - 1);
        var x = e.Bounds.X + (e.ColumnIndex == 0 ? LogicalToDeviceUnits(38) : LogicalToDeviceUnits(8));
        TextRenderer.DrawText(e.Graphics, e.Header!.Text.ToUpperInvariant(), UiTheme.UiFont(7.5F, FontStyle.Bold),
            new Rectangle(x, e.Bounds.Y, Math.Max(0, e.Bounds.Right - x), e.Bounds.Height), UiTheme.TextMuted,
            TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
    }

    private void OnDrawSubItem(object? sender, DrawListViewSubItemEventArgs e)
    {
        if (e.Item?.Tag is not ImportCandidate c) return;
        var g = e.Graphics;
        var bounds = e.ColumnIndex == 0 ? new Rectangle(0, e.Bounds.Y, _list.Columns[0].Width, e.Bounds.Height) : e.Bounds;
        var back = e.Item.Selected ? (_list.Focused ? UiTheme.SelectionBack : UiTheme.SelectionInactive) : UiTheme.WindowBack;
        using (var brush = new SolidBrush(back)) g.FillRectangle(brush, bounds);
        using (var line = new Pen(Color.FromArgb(40, 42, 47))) g.DrawLine(line, bounds.Left, bounds.Bottom - 1, bounds.Right, bounds.Bottom - 1);
        const TextFormatFlags flags = TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine;

        switch (e.ColumnIndex)
        {
            case 0:
            {
                var box = new Rectangle(bounds.X + LogicalToDeviceUnits(10), bounds.Y + (bounds.Height - LogicalToDeviceUnits(16)) / 2, LogicalToDeviceUnits(16), LogicalToDeviceUnits(16));
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                var checkedNow = _chosen.Contains(c);
                using (var path = Icons.RoundedRect(box, 3))
                {
                    using var fill = new SolidBrush(checkedNow ? UiTheme.Accent : c.CanImport ? UiTheme.InputBack : UiTheme.Sidebar);
                    g.FillPath(fill, path);
                    using var pen = new Pen(checkedNow ? UiTheme.Accent : UiTheme.Border);
                    g.DrawPath(pen, path);
                }
                if (checkedNow)
                {
                    using var pen = new Pen(Color.White, 2f);
                    g.DrawLines(pen, new[] { new Point(box.X + 3, box.Y + box.Height / 2), new Point(box.X + box.Width / 2 - 1, box.Bottom - 5), new Point(box.Right - 3, box.Y + 4) });
                }
                var typeColor = c.Type is { } t ? UiTheme.TypeColor(t) : UiTheme.TextMuted;
                using (var dot = new SolidBrush(typeColor)) g.FillEllipse(dot, box.Right + LogicalToDeviceUnits(10), bounds.Y + bounds.Height / 2 - 4, 8, 8);
                var textX = box.Right + LogicalToDeviceUnits(26);
                TextRenderer.DrawText(g, c.Name, UiTheme.UiFont(9.5F, FontStyle.Bold),
                    new Rectangle(textX, bounds.Y, Math.Max(0, bounds.Right - textX - 6), bounds.Height), c.CanImport ? UiTheme.Text : UiTheme.TextDim, flags);
                break;
            }
            case 1:
                TextRenderer.DrawText(g, e.SubItem!.Text, UiTheme.UiFont(8.5F, FontStyle.Bold),
                    new Rectangle(bounds.X + 8, bounds.Y, bounds.Width - 10, bounds.Height),
                    c.Type is { } tt ? Icons.Lighten(UiTheme.TypeColor(tt), 0.3f) : UiTheme.TextMuted, flags);
                break;
            case 2:
            {
                var color = c.Error is not null ? UiTheme.Danger
                    : c.NeedsPassphrase || c.Duplicate ? UiTheme.Warning
                    : c.Note is not null ? UiTheme.AccentHover : UiTheme.Success;
                TextRenderer.DrawText(g, e.SubItem!.Text, UiTheme.UiFont(9F), new Rectangle(bounds.X + 8, bounds.Y, bounds.Width - 10, bounds.Height), color, flags);
                break;
            }
            default:
                TextRenderer.DrawText(g, e.SubItem!.Text, UiTheme.UiFont(9F), new Rectangle(bounds.X + 8, bounds.Y, bounds.Width - 10, bounds.Height), UiTheme.TextDim, flags);
                break;
        }
    }
}
