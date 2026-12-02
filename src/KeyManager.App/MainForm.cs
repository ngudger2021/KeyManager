namespace KeyManager.App;

using System.Text.RegularExpressions;
using KeyManager.Core.Pgp;
using KeyManager.Core.Ssh;
using KeyManager.Core.Vault;
using KeyManager.Core.X509;

/// <summary>Main key-vault window: navigation, searchable key list, details pane, and all key operations.</summary>
public partial class MainForm : Form
{
    private enum NavFilter { All, Favorites, Pgp, Ssh, X509, Secret }

    private sealed record NavItem(string Text, char Glyph, NavFilter Filter);

    private static readonly Font MonoCached = UiTheme.MonoFont;

    private readonly List<NavItem> _nav = new()
    {
        new("All items", Icons.List, NavFilter.All),
        new("Favorites", Icons.Star, NavFilter.Favorites),
        new("PGP keys", Icons.Pgp, NavFilter.Pgp),
        new("SSH keys", Icons.Ssh, NavFilter.Ssh),
        new("Certificates", Icons.X509, NavFilter.X509),
        new("Secrets", Icons.Secret, NavFilter.Secret),
    };

    private readonly Dictionary<string, Bitmap> _iconCache = new();
    private readonly System.Windows.Forms.Timer _clipboardTimer = new();
    private VaultStore? _vault;
    private string _vaultPath = "";
    private NavFilter _filter = NavFilter.All;
    private UiTheme.SortState _sort = new(3, false);
    private int _hoverIndex = -1;
    private bool _revealed;
    private bool _locking;
    private string? _clipboardToken;
    private DateTime _lastActivity = DateTime.UtcNow;
    private ActivityFilter? _activityFilter;
    private int _rowHeight = 44;
    private ToolStripMenuItem? _menuInstall;
    private ToolStripMenuItem? _contextInstall;
    private ToolStripMenuItem? _contextTerminal;

    /// <summary>Designer entry point.</summary>
    public MainForm()
    {
        InitializeComponent();
        UiTheme.Apply(this);
        StyleChrome();
    }

    public MainForm(VaultStore vault, string vaultPath) : this()
    {
        _vault = vault;
        _vaultPath = vaultPath;

        Text = "KeyManager — " + Path.GetFileName(vaultPath);
        toolStripStatusLabelVault.Text = ShortPath(vaultPath, 52);
        toolStripStatusLabelVault.ToolTipText = vaultPath;
        AppSettings.Current.AddRecentVault(vaultPath);
        RebuildRecentMenu();

        listBoxNav.Items.AddRange(_nav.Cast<object>().ToArray());
        listBoxNav.SelectedIndex = 0;

        _clipboardTimer.Tick += (_, _) =>
        {
            _clipboardTimer.Stop();
            ClearClipboardIfOurs();
            UpdateStatus("Clipboard cleared.");
        };
        timerIdle.Start();
        RefreshList();
    }

    // ---------- styling ----------

    private int S(int value) => LogicalToDeviceUnits(value);


    private Bitmap GlyphIcon(char glyph, int size, Color color)
    {
        var key = $"{(int)glyph}-{size}-{color.ToArgb()}";
        if (!_iconCache.TryGetValue(key, out var bitmap))
        {
            bitmap = Icons.Glyph(glyph, size, color);
            _iconCache[key] = bitmap;
        }
        return bitmap;
    }

    private void StyleChrome()
    {
        _rowHeight = S(44);

        // "Test Passphrase" lives in Operations and the key context menu
        var testItem = new ToolStripMenuItem("Test Passphrase…", null, OnTestPassphrase) { ShortcutKeys = Keys.Control | Keys.T };
        menuOperations.DropDownItems.Add(new ToolStripSeparator());
        menuOperations.DropDownItems.Add(testItem);
        UiTheme.StyleItem(menuOperations);

        // SSH terminal: toolbar button + Keys menu + key context menu
        var terminalButton = new ToolStripButton("Terminal", null, OpenTerminal) { DisplayStyle = ToolStripItemDisplayStyle.ImageAndText, ToolTipText = "Open an SSH terminal (Ctrl+Shift+T)", Padding = new Padding(4, 0, 4, 0) };
        terminalButton.Image = GlyphIcon(Icons.Ssh, 18, UiTheme.BadgeSsh);
        toolStripMain.Items.Insert(toolStripMain.Items.IndexOf(toolStripVerifyText) + 1, terminalButton);
        UiTheme.StyleItem(terminalButton);
        menuKeys.DropDownItems.Add(new ToolStripSeparator());
        menuKeys.DropDownItems.Add(new ToolStripMenuItem("Open SSH Terminal…", null, OpenTerminal) { ShortcutKeys = Keys.Control | Keys.Shift | Keys.T });
        menuKeys.DropDownItems.Add(new ToolStripSeparator());
        menuFile.DropDownItems.Insert(menuFile.DropDownItems.IndexOf(menuFileBackup) + 1, new ToolStripMenuItem("Show Vault in Folder", null, OnShowVaultFolder));
        menuFile.DropDownItems.Insert(menuFile.DropDownItems.IndexOf(menuFileBackup) + 2, new ToolStripMenuItem("Copy Vault Path", null, (_, _) => CopyText(_vaultPath, false, "Vault path copied")));
        UiTheme.StyleItem(menuFile);
        _menuInstall = new ToolStripMenuItem("Install on Server…", null, OnInstallOnServer) { ShortcutKeys = Keys.Control | Keys.Shift | Keys.I };
        menuKeys.DropDownItems.Insert(menuKeys.DropDownItems.IndexOf(menuKeysExportPrivate) + 1, _menuInstall);
        menuKeys.DropDownItems.Add(new ToolStripMenuItem("Remove Duplicate Keys…", null, OnRemoveDuplicates));
        UiTheme.StyleItem(menuKeys);
        contextMenuKeys.Items.Insert(contextMenuKeys.Items.IndexOf(contextEdit) + 2, new ToolStripMenuItem("Test passphrase…", null, OnTestPassphrase));
        _contextTerminal = new ToolStripMenuItem("Open terminal…", null, OpenTerminal);
        contextMenuKeys.Items.Insert(contextMenuKeys.Items.IndexOf(contextExportPrivate) + 1, _contextTerminal);
        _contextInstall = new ToolStripMenuItem("Install on server…", null, OnInstallOnServer);
        contextMenuKeys.Items.Insert(contextMenuKeys.Items.IndexOf(contextExportPrivate) + 1, _contextInstall);
        listBoxNav.BackColor = UiTheme.Sidebar;
        listBoxNav.ItemHeight = S(38);
        UiTheme.StyleDarkScrollbars(listBoxNav);
        UiTheme.StyleContextMenu(contextMenuKeys);
        toolStripMain.ImageScalingSize = new Size(S(18), S(18));

        foreach (var label in new[] { toolStripStatusLabelStatus, toolStripStatusLabelCount, toolStripStatusLabelVault })
            label.ForeColor = UiTheme.TextDim;
        toolStripStatusLabelExpiry.ForeColor = UiTheme.Warning;
        toolStripStatusLabelVault.AutoSize = false;
        toolStripStatusLabelVault.Size = new Size(S(360), toolStripStatusLabelVault.Height);

        // toolbar icons
        toolStripNew.Image = GlyphIcon(Icons.Add, 18, UiTheme.AccentHover);
        toolStripImport.Image = GlyphIcon(Icons.Import, 18, UiTheme.Text);
        toolStripEncrypt.Image = GlyphIcon(Icons.Lock, 18, UiTheme.Text);
        toolStripDecrypt.Image = GlyphIcon(Icons.Unlock, 18, UiTheme.Text);
        toolStripSignText.Image = GlyphIcon(Icons.Edit, 18, UiTheme.Text);
        toolStripVerifyText.Image = GlyphIcon(Icons.Check, 18, UiTheme.Text);
        toolStripSettings.Image = GlyphIcon(Icons.Settings, 18, UiTheme.Text);
        toolStripLock.Image = GlyphIcon(Icons.Lock, 18, UiTheme.Warning);
        toolStripNewPgp.Image = GlyphIcon(Icons.Pgp, 16, UiTheme.BadgePgp);
        toolStripNewSsh.Image = GlyphIcon(Icons.Ssh, 16, UiTheme.BadgeSsh);
        toolStripNewX509.Image = GlyphIcon(Icons.X509, 16, UiTheme.BadgeX509);
        toolStripNewSecret.Image = GlyphIcon(Icons.Secret, 16, UiTheme.BadgeSecret);
        contextCopyPublic.Image = GlyphIcon(Icons.Copy, 16, UiTheme.TextDim);
        contextEdit.Image = GlyphIcon(Icons.Edit, 16, UiTheme.TextDim);
        contextFavorite.Image = GlyphIcon(Icons.Star, 16, UiTheme.TextDim);
        contextExportPublic.Image = GlyphIcon(Icons.Export, 16, UiTheme.TextDim);
        contextExportPrivate.Image = GlyphIcon(Icons.Export, 16, UiTheme.Warning);
        contextDelete.Image = GlyphIcon(Icons.Delete, 16, UiTheme.Danger);

        // detail buttons
        UiTheme.SetButtonIcon(buttonCopyPublic, Icons.Copy);
        UiTheme.SetButtonIcon(buttonExportPublic, Icons.Export);
        UiTheme.SetButtonIcon(buttonExportPrivate, Icons.Export);
        UiTheme.StyleButton(buttonStar, subtle: true);
        UiTheme.StyleButton(buttonEdit, subtle: true);
        UiTheme.StyleButton(buttonDelete, subtle: true);
        buttonEdit.Image = GlyphIcon(Icons.Edit, 18, UiTheme.TextDim);
        buttonDelete.Image = GlyphIcon(Icons.Delete, 18, UiTheme.Danger);
        foreach (var iconButton in new[] { buttonStar, buttonEdit, buttonDelete })
        {
            iconButton.Padding = Padding.Empty;
            iconButton.ImageAlign = ContentAlignment.MiddleCenter;
            iconButton.TextImageRelation = TextImageRelation.Overlay;
            iconButton.FlatAppearance.BorderSize = 0;
            iconButton.BackColor = UiTheme.WindowBack;
        }
        toolTipMain.SetToolTip(buttonEdit, "Edit name, comment, notes and expiry (F2)");
        toolTipMain.SetToolTip(buttonDelete, "Delete from vault");
        UiTheme.StyleButton(buttonReveal, subtle: true);
        UiTheme.SetButtonIcon(buttonReveal, Icons.Eye);
        UiTheme.StyleButton(buttonEmptyNew, primary: true);
        UiTheme.SetButtonIcon(buttonEmptyNew, Icons.Add, primary: true);
        UiTheme.SetButtonIcon(buttonEmptyImport, Icons.Import);
        labelEmptyTitle.ForeColor = UiTheme.Text;
        labelTitle.ForeColor = UiTheme.Text;
        pictureBoxEmpty.Image = GlyphIcon(Icons.Secret, 48, UiTheme.TextMuted);
        textBoxDetails.Font = MonoCached;
        panelEmpty.Resize += (_, _) => LayoutEmpty();
        panelHeader.Resize += (_, _) =>
        {
            var width = Math.Max(S(80), buttonStar.Left - labelTitle.Left - S(10));
            labelTitle.Width = width;
            labelSubtitle.Width = width;
        };
        toolTipMain.SetToolTip(buttonStar, "Toggle favorite (Ctrl+D)");
        toolTipMain.SetToolTip(buttonReveal, "Show or hide the secret value");

        // list view (owner-drawn rows)
        listViewKeys.Tag = _sort;
        listViewKeys.BackColor = UiTheme.WindowBack;
        listViewKeys.ForeColor = UiTheme.Text;
        listViewKeys.BorderStyle = BorderStyle.None;
        listViewKeys.OwnerDraw = true;
        listViewKeys.SmallImageList = UiTheme.CreateTypeBadges(_rowHeight);
        typeof(Control).GetProperty("DoubleBuffered", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)
            ?.SetValue(listViewKeys, true);
        listViewKeys.DrawColumnHeader += UiTheme.DrawHeader;
        listViewKeys.DrawItem += (_, _) => { };
        listViewKeys.DrawSubItem += OnDrawSubItem;
        listViewKeys.ColumnWidthChanging += (_, e) => { e.Cancel = true; e.NewWidth = listViewKeys.Columns[e.ColumnIndex].Width; };
        listViewKeys.SizeChanged += (_, _) => FitColumns();
        listViewKeys.MouseMove += OnListMouseMove;
        listViewKeys.MouseLeave += (_, _) => SetHover(-1);
        listViewKeys.GotFocus += (_, _) => listViewKeys.Invalidate();
        listViewKeys.LostFocus += (_, _) => listViewKeys.Invalidate();
        FitColumns();
    }

    private void FitColumns()
    {
        var others = 0;
        for (var i = 1; i < listViewKeys.Columns.Count; i++) others += listViewKeys.Columns[i].Width;
        var width = listViewKeys.ClientSize.Width - others;
        if (width > S(100)) listViewKeys.Columns[0].Width = width;
    }

    // ---------- lifecycle ----------

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        var s = AppSettings.Current;
        var area = Screen.FromControl(this).WorkingArea;
        if (s.WindowWidth >= MinimumSize.Width && s.WindowHeight >= MinimumSize.Height)
        {
            Size = new Size(Math.Min(s.WindowWidth, area.Width), Math.Min(s.WindowHeight, area.Height));
            CenterToScreen();
        }
        if (s.WindowMaximized) WindowState = FormWindowState.Maximized;
        if (s.ListWidth >= splitContainerMain.Panel1MinSize && s.ListWidth < splitContainerMain.Width - splitContainerMain.Panel2MinSize)
            splitContainerMain.SplitterDistance = s.ListWidth;
        else
            splitContainerMain.SplitterDistance = Math.Max(splitContainerMain.Panel1MinSize,
                Math.Min(S(580), splitContainerMain.Width - splitContainerMain.Panel2MinSize));

        _lastActivity = DateTime.UtcNow;
        _activityFilter = new ActivityFilter(() => _lastActivity = DateTime.UtcNow);
        Application.AddMessageFilter(_activityFilter);
        FitColumns();
        LayoutEmpty();
    }

    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);
        if (listViewKeys.Items.Count > 0 && listViewKeys.SelectedItems.Count == 0) listViewKeys.Items[0].Selected = true;
        listViewKeys.Focus();
    }

    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);
        if (WindowState == FormWindowState.Minimized && AppSettings.Current.LockOnMinimize && _vault is not null)
        {
            BeginInvoke(LockVault);
        }
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        base.OnFormClosing(e);
        var s = AppSettings.Current;
        s.WindowMaximized = WindowState == FormWindowState.Maximized;
        var size = WindowState == FormWindowState.Normal ? Size : RestoreBounds.Size;
        if (size.Width > 0) { s.WindowWidth = size.Width; s.WindowHeight = size.Height; }
        s.ListWidth = splitContainerMain.SplitterDistance;
        s.Save();
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        if (_activityFilter is not null) Application.RemoveMessageFilter(_activityFilter);
        timerIdle.Stop();
        _clipboardTimer.Stop();
        ClearClipboardIfOurs();
        textBoxDetails.Text = "";
        base.OnFormClosed(e);
    }

    private sealed class ActivityFilter : IMessageFilter
    {
        private readonly Action _onActivity;
        public ActivityFilter(Action onActivity) => _onActivity = onActivity;

        public bool PreFilterMessage(ref Message m)
        {
            // key down, mouse move, button down, wheel
            if (m.Msg is 0x0100 or 0x0200 or 0x0201 or 0x0204 or 0x020A) _onActivity();
            return false;
        }
    }

    private void OnIdleTick(object? sender, EventArgs e)
    {
        var minutes = AppSettings.Current.AutoLockMinutes;
        if (minutes > 0 && !UseWaitCursor && DateTime.UtcNow - _lastActivity >= TimeSpan.FromMinutes(minutes))
        {
            LockVault();
        }
    }

    private void OnLockVault(object? sender, EventArgs e) => LockVault();

    private void LockVault()
    {
        if (_locking || _vault is null) return;
        _locking = true;
        ClearClipboardIfOurs();
        OpenVaultRequest.Request(_vaultPath); // Program.Main shows the unlock dialog again
        foreach (var form in Application.OpenForms.Cast<Form>().Where(f => f != this).ToList())
        {
            form.DialogResult = DialogResult.Cancel;
            form.Close();
        }
        Close();
    }

    // ---------- data / filtering ----------

    private IEnumerable<KeyEntry> AllEntries => _vault?.Entries ?? Array.Empty<KeyEntry>();

    private List<KeyEntry> PgpEntries => AllEntries
        .Where(e => e.Type == KeyEntryType.Pgp && e.PublicData is not null)
        .ToList();

    private KeyEntry? Selected => listViewKeys.SelectedItems.Count > 0 && listViewKeys.SelectedItems[0].Tag is KeyEntry entry
        ? entry
        : null;

    private static bool Matches(KeyEntry e, NavFilter f) => f switch
    {
        NavFilter.All => true,
        NavFilter.Favorites => e.Favorite,
        NavFilter.Pgp => e.Type == KeyEntryType.Pgp,
        NavFilter.Ssh => e.Type == KeyEntryType.Ssh,
        NavFilter.X509 => e.Type == KeyEntryType.X509,
        _ => e.Type == KeyEntryType.Secret,
    };

    private bool MatchesSearch(KeyEntry e)
    {
        var term = textBoxSearch.Text.Trim();
        if (term.Length == 0) return true;
        return new[] { e.Name, e.Algorithm, UiTheme.TypeName(e.Type), e.Fingerprint, e.Comment, e.Notes }
            .Any(v => v is not null && v.Contains(term, StringComparison.OrdinalIgnoreCase));
    }

    private static readonly Regex LegacyExpiry = new(@"valid until (\d{4}-\d{2}-\d{2})", RegexOptions.Compiled);

    private static readonly Dictionary<string, DateTime?> PgpExpiryCache = new();

    private static DateTime? GetExpiry(KeyEntry e)
    {
        if (e.ExpiresUtc is { } d) return d;
        if (e.Type == KeyEntryType.Pgp && e.PublicData is not null)
        {
            if (!PgpExpiryCache.TryGetValue(e.Id, out var pgpExpiry))
            {
                pgpExpiry = PgpService.GetExpiryUtc(e.PublicData);
                PgpExpiryCache[e.Id] = pgpExpiry;
            }
            return pgpExpiry;
        }
        if (e.Type == KeyEntryType.X509 && e.Comment is not null && LegacyExpiry.Match(e.Comment) is { Success: true } m
            && DateTime.TryParse(m.Groups[1].Value, out var parsed))
            return DateTime.SpecifyKind(parsed, DateTimeKind.Utc);
        return null;
    }

    private static bool HasPrivateMaterial(KeyEntry e) =>
        e.Type switch
        {
            KeyEntryType.Pgp => e.PrivateData is not null,
            KeyEntryType.Ssh => e.PrivateData is not null,
            KeyEntryType.X509 => e.PfxBase64 is not null,
            KeyEntryType.Secret => e.SecretData is not null,
            _ => false,
        };

    private IEnumerable<KeyEntry> Sorted(IEnumerable<KeyEntry> entries)
    {
        Func<KeyEntry, object> key = _sort.Column switch
        {
            0 => e => e.Name.ToLowerInvariant(),
            1 => e => (int)e.Type,
            2 => e => e.Algorithm.ToLowerInvariant(),
            4 => e => GetExpiry(e) ?? DateTime.MaxValue,
            5 => e => HasPrivateMaterial(e) ? 1 : 0,
            _ => e => e.CreatedUtc,
        };
        var ordered = entries.OrderByDescending(e => e.Favorite);
        return _sort.Ascending ? ordered.ThenBy(key) : ordered.ThenByDescending(key);
    }

    private void RefreshList(string? selectId = null)
    {
        var keepId = selectId ?? Selected?.Id;
        var visible = Sorted(AllEntries.Where(e => Matches(e, _filter)).Where(MatchesSearch)).ToList();

        listViewKeys.BeginUpdate();
        listViewKeys.Items.Clear();
        ListViewItem? toSelect = null;
        foreach (var entry in visible)
        {
            var item = new ListViewItem(entry.Name) { Tag = entry };
            item.SubItems.Add(UiTheme.TypeName(entry.Type));
            item.SubItems.Add(entry.Algorithm);
            item.SubItems.Add(entry.CreatedUtc.ToLocalTime().ToString("yyyy-MM-dd"));
            item.SubItems.Add(GetExpiry(entry)?.ToLocalTime().ToString("yyyy-MM-dd") ?? "");
            item.SubItems.Add(HasPrivateMaterial(entry) ? "Private" : "Public");
            listViewKeys.Items.Add(item);
            if (entry.Id == keepId) toSelect = item;
        }
        listViewKeys.EndUpdate();
        if (toSelect is not null)
        {
            toSelect.Selected = true;
            toSelect.EnsureVisible();
        }

        var total = AllEntries.Count();
        labelNoResults.Visible = visible.Count == 0 && total > 0;
        labelNoResults.BringToFront();
        listBoxNav.Invalidate();

        var expiring = AllEntries.Count(e => GetExpiry(e) is { } d && d < DateTime.UtcNow.AddDays(30));
        toolStripStatusLabelExpiry.Visible = expiring > 0;
        toolStripStatusLabelExpiry.Text = expiring == 1 ? "1 item expired or expiring soon" : expiring + " items expired or expiring soon";
        toolStripStatusLabelCount.Text = visible.Count == total ? $"{total} item(s)" : $"{visible.Count} of {total} shown";
        ShowDetails();
    }

    internal void UpdateStatus(string message)
    {
        if (InvokeRequired)
        {
            BeginInvoke(() => UpdateStatus(message));
            return;
        }
        toolStripStatusLabelStatus.Text = message;
    }

    private void SelectNewest()
    {
        var newest = AllEntries.OrderByDescending(e => e.CreatedUtc).FirstOrDefault();
        if (newest is null) return;
        // make sure the new entry is not hidden by the current filter
        if (!Matches(newest, _filter) || !MatchesSearch(newest))
        {
            textBoxSearch.Text = "";
            listBoxNav.SelectedIndex = 0;
        }
        RefreshList(newest.Id);
    }

    // ---------- navigation / search / sorting ----------

    private void OnDrawNavItem(object? sender, DrawItemEventArgs e)
    {
        if (e.Index < 0 || e.Index >= _nav.Count) return;
        var item = _nav[e.Index];
        var g = e.Graphics;
        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        using (var back = new SolidBrush(UiTheme.Sidebar)) g.FillRectangle(back, e.Bounds);

        var selected = (e.State & DrawItemState.Selected) != 0;
        var rect = Rectangle.Inflate(e.Bounds, -S(10), -S(2));
        if (selected)
        {
            using var path = Icons.RoundedRect(rect, S(6));
            using var fill = new SolidBrush(UiTheme.SurfaceHigh);
            g.FillPath(fill, path);
            using var bar = new SolidBrush(UiTheme.Accent);
            g.FillRectangle(bar, rect.X, rect.Y + S(9), S(3), rect.Height - S(18));
        }

        var icon = GlyphIcon(item.Glyph, S(16), selected ? UiTheme.AccentHover : UiTheme.TextDim);
        g.DrawImage(icon, rect.X + S(14), rect.Y + (rect.Height - icon.Height) / 2);

        var count = AllEntries.Count(x => Matches(x, item.Filter)).ToString();
        var textRect = new Rectangle(rect.X + S(42), rect.Y, rect.Width - S(42) - S(44), rect.Height);
        TextRenderer.DrawText(g, item.Text, UiTheme.UiFont(9.5F), textRect, selected ? UiTheme.Text : UiTheme.TextDim,
            TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine);
        TextRenderer.DrawText(g, count, UiTheme.UiFont(8.5F), new Rectangle(rect.Right - S(44), rect.Y, S(34), rect.Height),
            UiTheme.TextMuted, TextFormatFlags.VerticalCenter | TextFormatFlags.Right | TextFormatFlags.NoPrefix);
    }

    private void OnNavChanged(object? sender, EventArgs e)
    {
        if (listBoxNav.SelectedIndex < 0 || listBoxNav.SelectedIndex >= _nav.Count) return;
        _filter = _nav[listBoxNav.SelectedIndex].Filter;
        RefreshList();
    }

    private void OnSearchChanged(object? sender, EventArgs e) => RefreshList();

    private void OnSearchKeyDown(object? sender, KeyEventArgs e)
    {
        switch (e.KeyCode)
        {
            case Keys.Escape:
                textBoxSearch.Clear();
                e.SuppressKeyPress = true;
                break;
            case Keys.Down or Keys.Enter:
                listViewKeys.Focus();
                if (listViewKeys.Items.Count > 0 && listViewKeys.SelectedItems.Count == 0) listViewKeys.Items[0].Selected = true;
                e.SuppressKeyPress = true;
                break;
        }
    }

    private void OnFocusSearch(object? sender, EventArgs e)
    {
        textBoxSearch.Focus();
        textBoxSearch.SelectAll();
    }

    private void OnRefresh(object? sender, EventArgs e) => RefreshList();

    private void OnColumnClick(object? sender, ColumnClickEventArgs e)
    {
        _sort = _sort.Column == e.Column ? _sort with { Ascending = !_sort.Ascending } : new UiTheme.SortState(e.Column, e.Column is 0 or 1 or 2);
        listViewKeys.Tag = _sort;
        listViewKeys.Invalidate();
        RefreshList();
    }

    private void OnListKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Delete) { OnDeleteSelected(sender, e); e.Handled = true; }
        else if (e.KeyCode == Keys.Enter) { OnCopySelectedField(sender, e); e.Handled = true; }
    }

    // ---------- list drawing ----------

    private void OnListMouseMove(object? sender, MouseEventArgs e)
    {
        SetHover(listViewKeys.HitTest(e.Location).Item?.Index ?? -1);
    }

    private void SetHover(int index)
    {
        if (index == _hoverIndex) return;
        var old = _hoverIndex;
        _hoverIndex = index;
        foreach (var i in new[] { old, index })
        {
            if (i >= 0 && i < listViewKeys.Items.Count) listViewKeys.RedrawItems(i, i, false);
        }
    }

    private void OnDrawSubItem(object? sender, DrawListViewSubItemEventArgs e)
    {
        if (e.Item?.Tag is not KeyEntry entry) return;
        var g = e.Graphics;
        var bounds = e.ColumnIndex == 0
            ? new Rectangle(0, e.Bounds.Y, listViewKeys.Columns[0].Width, e.Bounds.Height)
            : e.Bounds;
        var selected = e.Item.Selected;
        var back = selected ? (listViewKeys.Focused ? UiTheme.SelectionBack : UiTheme.SelectionInactive)
            : e.ItemIndex == _hoverIndex ? UiTheme.Surface : UiTheme.WindowBack;
        using (var brush = new SolidBrush(back)) g.FillRectangle(brush, bounds);
        using (var line = new Pen(Color.FromArgb(40, 42, 47))) g.DrawLine(line, bounds.Left, bounds.Bottom - 1, bounds.Right, bounds.Bottom - 1);

        const TextFormatFlags flags = TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine;
        var cell = new Rectangle(bounds.X + S(8), bounds.Y, Math.Max(0, bounds.Width - S(12)), bounds.Height);

        switch (e.ColumnIndex)
        {
            case 0:
            {
                if (selected)
                {
                    using var bar = new SolidBrush(UiTheme.Accent);
                    g.FillRectangle(bar, bounds.X, bounds.Y, S(3), bounds.Height - 1);
                }
                var badge = listViewKeys.SmallImageList!.Images[entry.Type.ToString()]!;
                g.DrawImage(badge, bounds.X + S(6), bounds.Y + (bounds.Height - badge.Height) / 2, badge.Width, badge.Height);
                var textX = bounds.X + S(6) + badge.Width + S(2);
                var right = bounds.Right - S(entry.Favorite ? 30 : 10);
                var half = bounds.Height / 2;
                TextRenderer.DrawText(g, entry.Name, UiTheme.UiFont(9.5F, FontStyle.Bold),
                    new Rectangle(textX, bounds.Y + S(4), right - textX, half - S(2)), UiTheme.Text,
                    TextFormatFlags.Bottom | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine);
                TextRenderer.DrawText(g, Subtitle(entry), UiTheme.UiFont(8F),
                    new Rectangle(textX, bounds.Y + half + S(1), right - textX, half - S(5)), UiTheme.TextMuted,
                    TextFormatFlags.Top | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine);
                if (entry.Favorite)
                {
                    var star = GlyphIcon(Icons.StarFilled, S(14), UiTheme.Warning);
                    g.DrawImage(star, bounds.Right - S(26), bounds.Y + (bounds.Height - star.Height) / 2);
                }
                break;
            }
            case 1:
                TextRenderer.DrawText(g, UiTheme.TypeName(entry.Type), UiTheme.UiFont(8.5F, FontStyle.Bold), cell,
                    Icons.Lighten(UiTheme.TypeColor(entry.Type), 0.3f), flags);
                break;
            case 4:
            {
                var expiry = GetExpiry(entry);
                if (expiry is null)
                {
                    TextRenderer.DrawText(g, "—", UiTheme.UiFont(9F), cell, UiTheme.TextMuted, flags);
                    break;
                }
                var days = (expiry.Value - DateTime.UtcNow).TotalDays;
                var color = days < 0 ? UiTheme.Danger : days < 30 ? UiTheme.Warning : UiTheme.TextDim;
                var text = days < 0 ? "Expired" : expiry.Value.ToLocalTime().ToString("yyyy-MM-dd");
                TextRenderer.DrawText(g, text, UiTheme.UiFont(9F), cell, color, flags);
                break;
            }
            case 5:
            {
                var isPrivate = HasPrivateMaterial(entry);
                var icon = GlyphIcon(isPrivate ? Icons.Lock : Icons.Unlock, S(14), isPrivate ? UiTheme.Success : UiTheme.TextMuted);
                g.DrawImage(icon, cell.X, bounds.Y + (bounds.Height - icon.Height) / 2);
                TextRenderer.DrawText(g, isPrivate ? "Private" : "Public", UiTheme.UiFont(9F),
                    new Rectangle(cell.X + S(20), cell.Y, Math.Max(0, cell.Width - S(20)), cell.Height),
                    isPrivate ? UiTheme.TextDim : UiTheme.TextMuted, flags);
                break;
            }
            default:
                TextRenderer.DrawText(g, e.SubItem?.Text ?? "", UiTheme.UiFont(9F), cell, UiTheme.TextDim, flags);
                break;
        }
    }

    private static string Subtitle(KeyEntry e)
    {
        var parts = new List<string>();
        if (!string.IsNullOrWhiteSpace(e.Comment) && e.Comment != e.Name) parts.Add(e.Comment!);
        if (!string.IsNullOrEmpty(e.Fingerprint)) parts.Add(e.Fingerprint!.Replace(":", ""));
        return string.Join("  ·  ", parts);
    }

    // ---------- details pane ----------

    private void OnSelectedKeyChanged(object? sender, EventArgs e)
    {
        _revealed = false;
        ShowDetails();
    }

    private void LayoutEmpty()
    {
        var visibleButtons = flowEmptyButtons.Visible;
        var total = S(72) + S(8) + S(30) + S(4) + S(48) + (visibleButtons ? S(16) + S(42) : 0);
        var top = Math.Max(S(20), (panelEmpty.ClientSize.Height - total) / 2 - S(20));
        var cx = panelEmpty.ClientSize.Width / 2;
        pictureBoxEmpty.Location = new Point(cx - pictureBoxEmpty.Width / 2, top);
        labelEmptyTitle.Location = new Point(cx - labelEmptyTitle.Width / 2, pictureBoxEmpty.Bottom + S(8));
        labelEmptyText.Location = new Point(cx - labelEmptyText.Width / 2, labelEmptyTitle.Bottom + S(4));
        flowEmptyButtons.Width = S(300);
        flowEmptyButtons.Location = new Point(cx - S(150) + S(5), labelEmptyText.Bottom + S(16));
    }

    private void UpdateCommandStates()
    {
        var entry = Selected;
        var has = entry is not null;
        foreach (var item in new[] { menuKeysEdit, menuKeysFavorite, menuKeysCopy, menuKeysCopyFingerprint, menuKeysExportPublic, menuKeysDelete })
            item.Enabled = has;
        menuKeysExportPrivate.Enabled = has && HasPrivateMaterial(entry!);
        menuKeysCopyFingerprint.Enabled = has && !string.IsNullOrEmpty(entry!.Fingerprint);

        if (_menuInstall is not null) _menuInstall.Enabled = entry is { Type: KeyEntryType.Ssh, PublicData: not null };
    }

    private void ShowDetails()
    {
        UpdateCommandStates();
        var entry = Selected;
        if (entry is null)
        {
            var vaultEmpty = !AllEntries.Any();
            panelContent.Visible = false;
            panelEmpty.Visible = true;
            labelEmptyTitle.Text = vaultEmpty ? "Your vault is empty" : "No key selected";
            labelEmptyText.Text = vaultEmpty
                ? "Create your first key or import an existing one. You can also drag one or more key files onto this window."
                : "Select a key on the left to see its details.";
            flowEmptyButtons.Visible = vaultEmpty;
            LayoutEmpty();
            textBoxDetails.Text = "";
            return;
        }

        panelEmpty.Visible = false;
        panelContent.Visible = true;
        var isSecret = entry.Type == KeyEntryType.Secret;
        var typeColor = UiTheme.TypeColor(entry.Type);

        pictureBoxBadge.Image = Icons.Badge(UiTheme.TypeGlyph(entry.Type), typeColor, S(56), S(56), S(52));
        labelTitle.Text = entry.Name;
        labelSubtitle.Text = $"{UiTheme.TypeName(entry.Type)}  ·  {entry.Algorithm}";
        buttonStar.Image = GlyphIcon(entry.Favorite ? Icons.StarFilled : Icons.Star, 18, entry.Favorite ? UiTheme.Warning : UiTheme.TextDim);

        buttonCopyPublic.Text = isSecret ? "Copy value" : "Copy public";
        buttonExportPublic.Text = isSecret ? "Export…" : "Export public";
        buttonExportPrivate.Visible = !isSecret;
        buttonExportPrivate.Enabled = HasPrivateMaterial(entry);

        var rows = new List<(string, string, Color?, bool)>();
        if (entry.KeySizeBits is { } bits && !entry.Algorithm.Contains(bits.ToString())) rows.Add(("Key size", bits + " bit", null, false));
        if (!string.IsNullOrEmpty(entry.Fingerprint)) rows.Add(("Fingerprint", FormatFingerprint(entry.Fingerprint!), null, true));
        rows.Add(("Created", entry.CreatedUtc.ToLocalTime().ToString("yyyy-MM-dd HH:mm"), null, false));
        if (GetExpiry(entry) is { } expiry)
        {
            var days = (int)Math.Floor((expiry - DateTime.UtcNow).TotalDays);
            var date = expiry.ToLocalTime().ToString("yyyy-MM-dd");
            rows.Add(days < 0 ? ("Expires", $"{date}  (expired {-days} day(s) ago)", UiTheme.Danger, false)
                : days < 30 ? ("Expires", $"{date}  (in {days} day(s))", UiTheme.Warning, false)
                : ("Expires", date, null, false));
        }
        else
        {
            rows.Add(("Expires", "No expiry set  (use Edit to add a reminder date)", UiTheme.TextMuted, false));
        }
        if (!isSecret)
        {
            rows.Add(("Private key", HasPrivateMaterial(entry) ? "Stored in vault" : "Not stored (public only)",
                HasPrivateMaterial(entry) ? UiTheme.Success : UiTheme.TextDim, false));
            if (entry.Type != KeyEntryType.X509 && HasPrivateMaterial(entry))
            {
                var protectedKey = entry.Notes?.Contains("passphrase-protected", StringComparison.OrdinalIgnoreCase) ?? false;
                var text = entry.SecretData is { Length: > 0 } ? "Protected — remembered in vault"
                    : protectedKey ? "Protected — prompted when used" : "None";
                rows.Add(("Passphrase", text, null, false));
            }
        }
        if (!string.IsNullOrWhiteSpace(entry.Comment)) rows.Add(("Comment", entry.Comment!, null, false));
        if (!string.IsNullOrWhiteSpace(entry.Notes)) rows.Add(("Notes", entry.Notes!.Replace("\r", "").Replace("\n", "  ·  "), null, false));
        SetProps(rows);

        labelMaterial.Text = entry.Type switch
        {
            KeyEntryType.Pgp => "PUBLIC KEY (ARMORED)",
            KeyEntryType.Ssh => "PUBLIC KEY (AUTHORIZED_KEYS FORMAT)",
            KeyEntryType.X509 => "CERTIFICATE (PEM)",
            _ => "SECRET VALUE",
        };
        textBoxDetails.WordWrap = isSecret;
        textBoxDetails.ScrollBars = isSecret ? ScrollBars.Vertical : ScrollBars.Both;
        var mask = isSecret && AppSettings.Current.MaskSecrets && !_revealed;
        buttonReveal.Visible = isSecret && AppSettings.Current.MaskSecrets;
        buttonReveal.Text = _revealed ? "Hide" : "Reveal";
        var value = isSecret ? entry.SecretData ?? "" : entry.PublicData ?? "";
        textBoxDetails.Text = mask ? new string('•', Math.Clamp(value.Length, 8, 48)) : value.Replace("\r\n", "\n").Replace("\n", "\r\n");
        textBoxDetails.SelectionStart = 0;
        textBoxDetails.SelectionLength = 0;
    }

    private void OnToggleReveal(object? sender, EventArgs e)
    {
        _revealed = !_revealed;
        ShowDetails();
    }

    private static string FormatFingerprint(string fp)
    {
        if (fp.Contains(':') || fp.Contains(' ') || fp.Contains('/') || !Regex.IsMatch(fp, "^[0-9A-Fa-f]+$")) return fp;
        return string.Join(" ", Enumerable.Range(0, (fp.Length + 3) / 4).Select(i => fp.Substring(i * 4, Math.Min(4, fp.Length - i * 4))));
    }

    private void SetProps(List<(string Key, string Value, Color? Color, bool Mono)> rows)
    {
        tableProps.SuspendLayout();
        foreach (var control in tableProps.Controls.Cast<Control>().ToList()) control.Dispose();
        tableProps.Controls.Clear();
        tableProps.RowStyles.Clear();
        tableProps.RowCount = rows.Count;
        for (var i = 0; i < rows.Count; i++)
        {
            var (key, value, color, mono) = rows[i];
            tableProps.RowStyles.Add(new RowStyle(SizeType.Absolute, S(26)));
            var keyLabel = new Label { Text = key, ForeColor = UiTheme.TextDim, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, Margin = Padding.Empty };
            var valueLabel = new Label
            {
                Text = value,
                ForeColor = color ?? UiTheme.Text,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                AutoEllipsis = true,
                UseMnemonic = false,
                Margin = Padding.Empty,
                Font = mono ? MonoCached : Font,
                Cursor = Cursors.Hand,
            };
            valueLabel.DoubleClick += (_, _) => CopyText(value, false, key + " copied");
            toolTipMain.SetToolTip(valueLabel, value + "\n(double-click to copy)");
            tableProps.Controls.Add(keyLabel, 0, i);
            tableProps.Controls.Add(valueLabel, 1, i);
        }
        tableProps.ResumeLayout(true);
    }

    private void OnContextMenuOpening(object? sender, System.ComponentModel.CancelEventArgs e)
    {
        var entry = Selected;
        if (entry is null) { e.Cancel = true; return; }
        contextCopyPublic.Text = entry.Type == KeyEntryType.Secret ? "Copy value" : "Copy public key";
        contextFavorite.Text = entry.Favorite ? "Remove from favorites" : "Add to favorites";
        contextExportPrivate.Enabled = HasPrivateMaterial(entry);
        contextExportPrivate.Visible = entry.Type != KeyEntryType.Secret;
        contextCopyFingerprint.Enabled = !string.IsNullOrEmpty(entry.Fingerprint);
        if (_contextInstall is not null) _contextInstall.Visible = entry.Type == KeyEntryType.Ssh && entry.PublicData is not null;
        if (_contextTerminal is not null) _contextTerminal.Visible = entry.Type == KeyEntryType.Ssh && entry.PrivateData is not null;
    }

    // ---------- passphrase handling ----------

    /// <summary>
    /// Passphrase needed? Only prompts when the entry is known to be passphrase-protected
    /// (imported that way). In-vault generated keys are protected by the master password alone.
    /// </summary>
    internal string? GetPgpPassphrase(KeyEntry entry)
    {
        if (entry.SecretData is { Length: > 0 })
        {
            return entry.SecretData;
        }
        if (entry.Notes is not null && entry.Notes.Contains("passphrase-protected", StringComparison.OrdinalIgnoreCase))
        {
            return PassphrasePromptForm.Ask(this, $"Passphrase for PGP key:\n{entry.Name}");
        }
        return null;
    }

    /// <summary>Asks for a PGP key's passphrase (used when the stored/empty one was missing or wrong).</summary>
    internal string? AskPgpPassphrase(KeyEntry entry, bool wasWrong)
    {
        var prefix = wasWrong ? "That passphrase was incorrect. Try again.\n\n" : "";
        return PassphrasePromptForm.Ask(this, $"{prefix}Passphrase for PGP key:\n{entry.Name}");
    }

    /// <summary>Remembers that a key needs a passphrase so future uses prompt straight away.</summary>
    internal void MarkPassphraseProtected(KeyEntry entry)
    {
        if (entry.Notes?.Contains("passphrase-protected", StringComparison.OrdinalIgnoreCase) == true || entry.SecretData is { Length: > 0 }) return;
        entry.Notes = string.IsNullOrWhiteSpace(entry.Notes) ? "passphrase-protected" : entry.Notes + "; passphrase-protected";
        Persist();
    }

    /// <summary>Shortens a long path for display, keeping the drive and the last two folders.</summary>
    private static string ShortPath(string path, int max)
    {
        if (path.Length <= max) return path;
        var root = Path.GetPathRoot(path) ?? "";
        var tail = string.Join(Path.DirectorySeparatorChar, path[root.Length..].Split(Path.DirectorySeparatorChar).TakeLast(2));
        return root + "…" + Path.DirectorySeparatorChar + tail;
    }

    private void OnShowVaultFolder(object? sender, EventArgs e)
    {
        try
        {
            var arguments = "/select,\"" + _vaultPath + "\"";
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo("explorer.exe", arguments) { UseShellExecute = true });
        }
        catch (Exception ex)
        {
            Msg.Show(this, "Could not open the folder: " + ex.Message, "Vault location", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void OpenTerminal(object? sender, EventArgs e)
    {
        var form = new SshTerminalForm(Selected is { Type: KeyEntryType.Ssh } k ? k : null, AllEntries);
        form.Show(this);
    }

    private void OnInstallOnServer(object? sender, EventArgs e)
    {
        if (Selected is not { Type: KeyEntryType.Ssh } entry || entry.PublicData is null)
        {
            Msg.Show(this, "Select an SSH key first.", "Install on server", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        using var form = new InstallKeyForm(entry, AllEntries);
        form.ShowDialog(this);
    }

    private void OnTestPassphrase(object? sender, EventArgs e)
    {
        using var form = new PassphraseTestForm(AllEntries, Selected);
        form.ShowDialog(this);
    }

    // ---------- creation ----------

    private async void OnNewPgpKey(object? sender, EventArgs e)
    {
        using var form = new PgpKeyGenForm();
        if (form.ShowDialog(this) != DialogResult.OK) return;

        try
        {
            UseWaitCursor = true;
            UpdateStatus($"Generating RSA-{form.KeySizeBits} PGP key (this can take a moment)…");
            var result = await Task.Run(() => PgpService.GenerateKeyPair(form.PersonName, form.Email, form.KeySizeBits, form.Passphrase));
            _vault!.Add(new KeyEntry
            {
                Type = KeyEntryType.Pgp,
                Name = result.UserIds.FirstOrDefault() ?? form.PersonName,
                Algorithm = $"RSA-{form.KeySizeBits}",
                KeySizeBits = form.KeySizeBits,
                PublicData = result.PublicArmored,
                PrivateData = result.PrivateArmored,
                Fingerprint = result.Fingerprint,
                SecretData = form.Passphrase,
                Comment = form.Passphrase is not null ? "passphrase-protected; passphrase remembered in vault" : null,
            });
            Persist();
            SelectNewest();
            UpdateStatus("PGP key created: " + result.Fingerprint);
        }
        catch (Exception ex)
        {
            Msg.Show(this, ex.Message, "New PGP key", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            UseWaitCursor = false;
        }
    }

    private void OnNewSshKey(object? sender, EventArgs e)
    {
        using var form = new SshKeyGenForm();
        if (form.ShowDialog(this) != DialogResult.OK) return;
        try
        {
            UseWaitCursor = true;
            UpdateStatus("Generating SSH key…");
            var result = SshService.GenerateKeyPair(form.Algorithm, form.Comment);
            _vault!.Add(new KeyEntry
            {
                Type = KeyEntryType.Ssh,
                Name = string.IsNullOrEmpty(form.Comment) ? result.Fingerprint : form.Comment,
                Algorithm = form.Algorithm == SshAlgorithm.Ed25519 ? "Ed25519" : $"RSA-{result.KeySizeBits}",
                KeySizeBits = result.KeySizeBits,
                PublicData = result.PublicLine,
                PrivateData = result.PrivateOpenSsh,
                Fingerprint = result.Fingerprint,
                Comment = form.Comment,
            });
            Persist();
            SelectNewest();
            UpdateStatus("SSH key generated.");
        }
        catch (Exception ex)
        {
            Msg.Show(this, ex.Message, "New SSH key", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            UseWaitCursor = false;
        }
    }

    private void OnNewX509Cert(object? sender, EventArgs e)
    {
        using var form = new X509KeyGenForm();
        if (form.ShowDialog(this) != DialogResult.OK) return;
        try
        {
            UseWaitCursor = true;
            UpdateStatus("Generating self-signed certificate…");
            var result = X509Service.GenerateSelfSigned(form.CommonName, form.KeyType, form.ValidYears, form.PfxPassword, form.AlternativeNames);
            _vault!.Add(new KeyEntry
            {
                Type = KeyEntryType.X509,
                Name = result.Subject,
                Algorithm = form.KeyType == X509KeyType.EcP256 ? "X.509 EC P-256" : "X.509 RSA-" + result.KeySizeBits,
                KeySizeBits = result.KeySizeBits,
                PublicData = result.CertificatePem,
                PfxBase64 = result.PfxBase64,
                PfxPassword = result.PfxPassword,
                Fingerprint = result.Fingerprint,
                ExpiresUtc = result.NotAfterUtc,
            });
            Persist();
            SelectNewest();
            if (form.PfxPassword is null)
            {
                UpdateStatus("Certificate created. .pfx password stored in the vault.");
                Msg.Show(this, "Generated .pfx password (stored in the vault):\n\n" + result.PfxPassword,
                    "New certificate", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                UpdateStatus("Certificate created.");
            }
        }
        catch (Exception ex)
        {
            Msg.Show(this, ex.Message, "New X.509 certificate", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            UseWaitCursor = false;
        }
    }

    private void OnNewSecret(object? sender, EventArgs e)
    {
        using var form = new SecretGenForm();
        if (form.ShowDialog(this) != DialogResult.OK || form.Value is null) return;
        _vault!.Add(new KeyEntry
        {
            Type = KeyEntryType.Secret,
            Name = form.ResultName ?? "Secret " + DateTime.Now.ToString("yyyy-MM-dd HH:mm"),
            Algorithm = "Generated secret",
            SecretData = form.Value,
            Notes = "generated " + DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss 'UTC'"),
        });
        Persist();
        SelectNewest();
        UpdateStatus("Secret saved to vault.");
    }

    // ---------- import ----------

    private void OnImportKey(object? sender, EventArgs e) => RunImport(null);

    private void OnFormDragEnter(object? sender, DragEventArgs e)
    {
        e.Effect = e.Data?.GetDataPresent(DataFormats.FileDrop) == true ? DragDropEffects.Copy : DragDropEffects.None;
    }

    private void OnFormDragDrop(object? sender, DragEventArgs e)
    {
        if (e.Data?.GetData(DataFormats.FileDrop) is not string[] { Length: > 0 } dropped) return;
        var files = dropped
            .SelectMany(path => Directory.Exists(path) ? Directory.EnumerateFiles(path) : new[] { path })
            .Where(File.Exists)
            .ToList();
        if (files.Count == 0) return;
        BeginInvoke(() => ReviewAndImport(files));
    }

    /// <summary>Reads the dropped files, shows every key's details, and imports only what the user ticks.</summary>
    private void ReviewAndImport(List<string> files)
    {
        List<ImportCandidate> candidates;
        try
        {
            UseWaitCursor = true;
            candidates = files.SelectMany(f => ImportAnalyzer.Analyze(f, AllEntries)).ToList();
        }
        finally
        {
            UseWaitCursor = false;
        }

        using var preview = new ImportPreviewForm(candidates, AllEntries);
        if (preview.ShowDialog(this) != DialogResult.OK) return;

        var imported = 0;
        var failures = new List<string>();
        foreach (var candidate in preview.Chosen)
        {
            try
            {
                ImportOne(candidate.Text ?? "", candidate.BinaryPath, null, candidate.Passphrase, preview.RememberPassphrases);
                imported++;
            }
            catch (Exception ex)
            {
                failures.Add($"{candidate.Name}: {ex.Message}");
            }
        }
        if (imported > 0)
        {
            Persist();
            SelectNewest();
        }
        UpdateStatus($"Imported {imported} of {preview.Chosen.Count} selected key(s).");
        if (failures.Count > 0)
        {
            Msg.Show(this, "Some selected items could not be imported:" + Environment.NewLine + string.Join(Environment.NewLine, failures.Take(10)),
                "Import", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    /// <summary>Detects the key type and adds it to the vault (does not save). Throws on failure.</summary>
    private void ImportOne(string text, string? binaryPath, string? name, string? passphrase, bool remember)
    {
        text = text.Trim();
        if (binaryPath is not null)
        {
            ImportCertificateFile(binaryPath, name, passphrase);
        }
        else if (text.Contains("BEGIN PGP"))
        {
            ImportPgp(text, name, passphrase, remember);
        }
        else if (text.Contains("BEGIN ") && text.Contains("PRIVATE KEY"))
        {
            ImportSsh(text, name, passphrase, remember);
        }
        else if (text.Contains("BEGIN CERTIFICATE"))
        {
            ImportCertificateText(text, name);
        }
        else if (LooksLikeSshPublicLine(text))
        {
            var parsed = SshService.ParseImport(text);
            ThrowIfDuplicate(KeyEntryType.Ssh, parsed.Fingerprint);
            _vault!.Add(new KeyEntry
            {
                Type = KeyEntryType.Ssh,
                Name = name ?? (parsed.Comment.Length > 0 ? parsed.Comment : parsed.Fingerprint),
                Algorithm = parsed.Algorithm,
                KeySizeBits = parsed.KeySizeBits,
                PublicData = parsed.PublicLine,
                Fingerprint = parsed.Fingerprint,
                Comment = parsed.Comment,
            });
        }
        else
        {
            throw new InvalidDataException("Could not recognize the key material (tried PGP, SSH private, SSH public line, X.509 certificate).");
        }
    }

    private void RunImport(string? preloadPath)
    {
        using var form = new ImportKeyForm();
        if (preloadPath is not null) form.LoadFile(preloadPath);
        if (form.ShowDialog(this) != DialogResult.OK || form.ImportedContent is null) return;

        try
        {
            ImportOne(form.ImportedContent, form.BinaryFilePath, form.PreferredName, form.KeyPassphrase, form.RememberPassphrase);
            Persist();
            SelectNewest();
            UpdateStatus("Imported successfully.");
        }
        catch (Exception ex)
        {
            Msg.Show(this, ex.Message, "Import", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private static bool LooksLikeSshPublicLine(string text)
    {
        var first = text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries).FirstOrDefault() ?? "";
        return first.StartsWith("ssh-") || first.StartsWith("ecdsa-sha2-");
    }

    private void ThrowIfDuplicate(KeyEntryType type, string? fingerprint)
    {
        if (string.IsNullOrEmpty(fingerprint)) return;
        var existing = AllEntries.FirstOrDefault(e => e.Type == type && e.Fingerprint == fingerprint);
        if (existing is not null) throw new InvalidOperationException($"Already in the vault as \"{existing.Name}\".");
    }

    private void OnRemoveDuplicates(object? sender, EventArgs e)
    {
        var groups = AllEntries
            .Where(x => !string.IsNullOrEmpty(x.Fingerprint))
            .GroupBy(x => (x.Type, x.Fingerprint))
            .Where(g => g.Count() > 1)
            .ToList();
        if (groups.Count == 0)
        {
            Msg.Show(this, "No duplicate keys found.", "Remove duplicates", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        var extra = groups.Sum(g => g.Count() - 1);
        var list = string.Join(Environment.NewLine, groups.Take(8).Select(g => $"•  {g.First().Name}  (x{g.Count()})"));
        var confirm = Msg.Show(this,
            $"Found {groups.Count} key(s) stored more than once ({extra} extra cop{(extra == 1 ? "y" : "ies")}):{Environment.NewLine}{Environment.NewLine}{list}"
            + $"{Environment.NewLine}{Environment.NewLine}Keep the best copy of each (the one with the private key and remembered passphrase) and delete the others?",
            "Remove duplicates", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
        if (confirm != DialogResult.Yes) return;

        foreach (var group in groups)
        {
            var ordered = group
                .OrderByDescending(x => HasPrivateMaterial(x))
                .ThenByDescending(x => x.SecretData is { Length: > 0 })
                .ThenByDescending(x => x.Favorite)
                .ThenBy(x => x.CreatedUtc)
                .ToList();
            var keeper = ordered[0];
            foreach (var other in ordered.Skip(1))
            {
                if (keeper.PrivateData is null && other.PrivateData is not null)
                {
                    keeper.PrivateData = other.PrivateData;
                    keeper.SecretData ??= other.SecretData;
                    keeper.Notes ??= other.Notes;
                }
                keeper.Favorite |= other.Favorite;
                keeper.ExpiresUtc ??= other.ExpiresUtc;
                _vault!.Remove(other.Id);
            }
        }
        Persist();
        Persist(); // also scrubs the removed copies from the .bak
        RefreshList();
        UpdateStatus($"Removed {extra} duplicate cop{(extra == 1 ? "y" : "ies")}.");
    }

    private static bool IsPgpProtected(PgpImportResult parsed) =>
        parsed.HasPrivate && parsed.PrivateArmored is not null
        && PgpService.TestPassphrase(parsed.PrivateArmored, "") == KeyManager.Core.PassphraseTestResult.Incorrect;

    private void ImportPgp(string armored, string? preferredName, string? passphrase, bool remember)
    {
        var parsed = PgpService.ParseArmored(armored, passphrase);

        // Importing the private half of a key we already hold as public-only: upgrade that entry in place.
        var existing = parsed.HasPrivate
            ? AllEntries.FirstOrDefault(x => x.Type == KeyEntryType.Pgp && x.PrivateData is null && x.Fingerprint == parsed.Fingerprint)
            : null;
        if (existing is not null)
        {
            existing.PrivateData = parsed.PrivateArmored;
            existing.SecretData = remember ? passphrase : null;
            existing.Notes = (passphrase is not null || IsPgpProtected(parsed))
                ? "includes private key; passphrase-protected" + (remember ? "; passphrase remembered in vault" : "; passphrase required at use")
                : "includes private key";
            return;
        }

        ThrowIfDuplicate(KeyEntryType.Pgp, parsed.Fingerprint);
        _vault!.Add(new KeyEntry
        {
            Type = KeyEntryType.Pgp,
            Name = preferredName ?? (parsed.UserIds.FirstOrDefault() ?? parsed.Fingerprint),
            Algorithm = "PGP imported",
            PublicData = parsed.PublicArmored,
            PrivateData = parsed.PrivateArmored,
            Fingerprint = parsed.Fingerprint,
            SecretData = parsed.HasPrivate && remember ? passphrase : null,
            Notes = parsed.HasPrivate ? "includes private key" + (IsPgpProtected(parsed) ? "; passphrase-protected" : "") : "public key only",
        });
    }

    private void ImportSsh(string privateText, string? preferredName, string? passphrase, bool remember)
    {
        var parsed = SshService.ParseImport(privateText, passphrase);
        if (parsed.PassphraseProtected && passphrase is null)
        {
            throw new InvalidOperationException("Key is passphrase-protected — provide the key passphrase and try again.");
        }
        ThrowIfDuplicate(KeyEntryType.Ssh, parsed.Fingerprint);
        _vault!.Add(new KeyEntry
        {
            Type = KeyEntryType.Ssh,
            Name = preferredName ?? (parsed.Comment.Length > 0 ? parsed.Comment : parsed.Fingerprint),
            Algorithm = parsed.Algorithm,
            KeySizeBits = parsed.KeySizeBits,
            PublicData = parsed.PublicLine,
            PrivateData = parsed.PrivateText,
            Fingerprint = parsed.Fingerprint,
            Comment = parsed.Comment,
            SecretData = parsed.PassphraseProtected && remember ? passphrase : null,
            Notes = parsed.PassphraseProtected ? "passphrase-protected" + (remember ? "; passphrase remembered in vault" : "; passphrase required at use") : null,
        });
    }

    private void ImportCertificateText(string pemText, string? preferredName)
    {
        var tmp = Path.Combine(Path.GetTempPath(), "km-import-" + Guid.NewGuid().ToString("N") + ".cer");
        File.WriteAllText(tmp, pemText);
        try
        {
            ImportCertificateFile(tmp, preferredName, null);
        }
        finally
        {
            File.Delete(tmp);
        }
    }

    private void ImportCertificateFile(string path, string? preferredName, string? password)
    {
        var imported = X509Service.ImportCertificateFile(path, password);
        ThrowIfDuplicate(KeyEntryType.X509, imported.Fingerprint);
        _vault!.Add(new KeyEntry
        {
            Type = KeyEntryType.X509,
            Name = preferredName ?? imported.Subject,
            Algorithm = "X.509 certificate",
            PublicData = imported.CertificatePem,
            PfxBase64 = imported.PfxBase64,
            PfxPassword = imported.PfxPassword,
            Fingerprint = imported.Fingerprint,
            ExpiresUtc = imported.NotAfterUtc,
        });
    }

    // ---------- edit / favorite / delete ----------

    private void OnEditEntry(object? sender, EventArgs e)
    {
        var entry = Selected;
        if (entry is null) return;
        using var form = new EditEntryForm(entry, GetExpiry(entry));
        if (form.ShowDialog(this) != DialogResult.OK) return;
        entry.Name = form.EntryName;
        entry.Comment = form.EntryComment;
        entry.Notes = form.EntryNotes;
        entry.Favorite = form.IsFavorite;
        entry.ExpiresUtc = form.ExpiresUtc;
        Persist();
        RefreshList(entry.Id);
        UpdateStatus("Updated: " + entry.Name);
    }

    private void OnToggleFavorite(object? sender, EventArgs e)
    {
        var entry = Selected;
        if (entry is null) return;
        entry.Favorite = !entry.Favorite;
        Persist();
        RefreshList(entry.Id);
        UpdateStatus(entry.Favorite ? "Added to favorites." : "Removed from favorites.");
    }

    private void OnDeleteSelected(object? sender, EventArgs e)
    {
        var entry = Selected;
        if (entry is null) return;
        var confirm = Msg.Show(this,
            $"Delete '{entry.Name}' from the vault?\n\nThis permanently removes its private material from the vault. Files you exported earlier keep working.",
            "Delete key", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
        if (confirm != DialogResult.Yes) return;
        _vault!.Remove(entry.Id);
        Persist();
        Persist(); // second save replaces the .bak so the deleted key does not linger in it
        RefreshList();
        UpdateStatus("Deleted: " + entry.Name);
    }

    // ---------- file crypto ----------

    private async void OnEncryptFile(object? sender, EventArgs e)
    {
        var candidates = PgpEntries;
        if (candidates.Count == 0)
        {
            Msg.Show(this, "Add or import a PGP key first (New key / Import…).", "Encrypt file", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        using var chooser = new RecipientPickForm(candidates);
        if (chooser.ShowDialog(this) != DialogResult.OK) return;
        var recipients = chooser.Selected;
        if (recipients.Count == 0) return;

        using var ofd = new OpenFileDialog { Title = "Select file to encrypt", CheckFileExists = true };
        if (ofd.ShowDialog(this) != DialogResult.OK) return;

        using var sfd = new SaveFileDialog
        {
            Title = "Save encrypted file as",
            FileName = Path.GetFileName(ofd.FileName) + ".pgp",
            InitialDirectory = Path.GetDirectoryName(ofd.FileName),
        };
        if (sfd.ShowDialog(this) != DialogResult.OK) return;

        try
        {
            UseWaitCursor = true;
            UpdateStatus("Encrypting " + ofd.FileName + "…");
            var input = ofd.FileName;
            var output = sfd.FileName;
            var armor = chooser.ArmoredOutput;
            var pubs = recipients.Select(r => r.PublicData!).ToList();
            await Task.Run(() => PgpService.EncryptFile(pubs, input, output, armor));
            UpdateStatus("Encrypted → " + output);
            Msg.Show(this, "Encrypted file written:\n" + output + (armor ? "\n\n(ASCII armored)" : "\n\n(binary .pgp)"),
                "Encrypt file", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            Msg.Show(this, ex.Message, "Encrypt file", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            UseWaitCursor = false;
        }
    }

    private async void OnDecryptFile(object? sender, EventArgs e)
    {
        var privates = PgpEntries.Where(x => x.PrivateData is not null).ToList();
        if (privates.Count == 0)
        {
            Msg.Show(this, "No PGP private keys in the vault — the PGP keys here are public-only. Import the matching private key (a block starting \"BEGIN PGP PRIVATE KEY BLOCK\") with Import… to decrypt.", "Decrypt file", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        using var ofd = new OpenFileDialog
        {
            Title = "Select encrypted file",
            Filter = "PGP files (*.pgp;*.asc;*.gpg)|*.pgp;*.asc;*.gpg|All files (*.*)|*.*",
        };
        if (ofd.ShowDialog(this) != DialogResult.OK) return;

        // Find the right key from the file itself; only ask when it genuinely can't be decided.
        var recipientIds = PgpService.GetRecipientKeyIdsFromFile(ofd.FileName);
        var matches = recipientIds.Count > 0 ? KeyMatch.FindDecryptionKeys(privates, recipientIds) : privates;
        if (recipientIds.Count > 0 && matches.Count == 0)
        {
            Msg.Show(this, "None of the private keys in the vault can decrypt this file." + Environment.NewLine + Environment.NewLine
                + "It was encrypted to key ID(s): " + KeyMatch.Describe(recipientIds) + Environment.NewLine
                + "Import the matching private key and try again.", "Decrypt file", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        KeyEntry me;
        if (matches.Count == 1 || (recipientIds.Count > 0 && KeyMatch.AllSameKey(matches)))
        {
            me = matches[0];
        }
        else
        {
            using var chooser = new RecipientPickForm(matches, pickMode: false, title: "Choose YOUR private key to decrypt with");
            if (chooser.ShowDialog(this) != DialogResult.OK) return;
            me = chooser.Selected.FirstOrDefault() ?? matches[0];
        }

        var suggested = Path.GetFileName(ofd.FileName);
        foreach (var suffix in new[] { ".pgp", ".asc", ".gpg" })
        {
            if (suggested.EndsWith(suffix, StringComparison.OrdinalIgnoreCase))
            {
                suggested = suggested[..^suffix.Length];
                break;
            }
        }
        using var sfd = new SaveFileDialog
        {
            Title = "Save decrypted output as",
            FileName = suggested,
            InitialDirectory = Path.GetDirectoryName(ofd.FileName),
        };
        if (sfd.ShowDialog(this) != DialogResult.OK) return;

        try
        {
            UseWaitCursor = true;
            UpdateStatus("Decrypting " + ofd.FileName + "…");
            var pass = GetPgpPassphrase(me);
            var input = ofd.FileName;
            var output = sfd.FileName;
            var priv = me.PrivateData!;
            while (true)
            {
                try
                {
                    var attempt = pass;
                    var needPassphrase = await Task.Run(() =>
                    {
                        try
                        {
                            PgpService.DecryptFile(priv, attempt, input, output);
                            return false;
                        }
                        catch (PgpCore.IncorrectPassphraseException)
                        {
                            return true;
                        }
                    });
                    if (needPassphrase)
                    {
                        pass = AskPgpPassphrase(me, wasWrong: !string.IsNullOrEmpty(pass));
                        if (pass is null)
                        {
                            UpdateStatus("Decrypt cancelled — key passphrase is required.");
                            return;
                        }
                        continue;
                    }
                    if (!string.IsNullOrEmpty(attempt)) MarkPassphraseProtected(me);
                    break;
                }
                catch (PgpCore.IncorrectPassphraseException)
                {
                    pass = AskPgpPassphrase(me, wasWrong: !string.IsNullOrEmpty(pass));
                    if (pass is null)
                    {
                        UpdateStatus("Decrypt cancelled — key passphrase is required.");
                        return;
                    }
                }
            }
            UpdateStatus("Decrypted → " + output);
            Msg.Show(this, "Decrypted file written:\n" + output, "Decrypt file", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            Msg.Show(this, ex.Message, "Decrypt file", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            UseWaitCursor = false;
        }
    }

    private void ShowTextCrypto(string mode)
    {
        using var form = new TextCryptoForm(this, mode, PgpEntries);
        form.ShowDialog(this);
    }

    private void OnEncryptText(object? sender, EventArgs e) => ShowTextCrypto("Encrypt text");
    private void OnDecryptText(object? sender, EventArgs e) => ShowTextCrypto("Decrypt text");
    private void OnSignText(object? sender, EventArgs e) => ShowTextCrypto("Sign text");
    private void OnVerifyText(object? sender, EventArgs e) => ShowTextCrypto("Verify text");

    // ---------- export / clipboard ----------

    private void CopyText(string text, bool sensitive, string message)
    {
        try
        {
            if (sensitive)
            {
                // Keep secrets out of Windows clipboard history (Win+V) and cloud clipboard sync.
                var data = new DataObject();
                data.SetText(text);
                foreach (var format in new[] { "CanIncludeInClipboardHistory", "CanUploadToCloudClipboard", "ExcludeClipboardContentFromMonitorProcessing" })
                    data.SetData(format, new MemoryStream(BitConverter.GetBytes(0)));
                Clipboard.SetDataObject(data, true);
            }
            else
            {
                Clipboard.SetText(text);
            }
        }
        catch (Exception ex)
        {
            UpdateStatus("Could not access the clipboard: " + ex.Message);
            return;
        }
        _clipboardTimer.Stop();
        _clipboardToken = null;
        var seconds = AppSettings.Current.ClipboardClearSeconds;
        if (sensitive && seconds > 0)
        {
            _clipboardToken = text;
            _clipboardTimer.Interval = seconds * 1000;
            _clipboardTimer.Start();
            UpdateStatus($"{message} — clipboard clears in {seconds}s.");
        }
        else
        {
            UpdateStatus(message + ".");
        }
    }

    private void ClearClipboardIfOurs()
    {
        if (_clipboardToken is null) return;
        try
        {
            if (Clipboard.ContainsText() && Clipboard.GetText() == _clipboardToken) Clipboard.Clear();
        }
        catch
        {
            // clipboard may be locked by another app; nothing more we can do
        }
        _clipboardToken = null;
    }

    private void OnCopySelectedField(object? sender, EventArgs e)
    {
        var entry = Selected;
        if (entry is null) return;
        var secret = entry.Type == KeyEntryType.Secret;
        var value = secret ? entry.SecretData : entry.PublicData;
        if (string.IsNullOrEmpty(value)) return;
        CopyText(value!, secret, secret ? "Secret copied" : "Public key copied");
    }

    private void OnCopyFingerprint(object? sender, EventArgs e)
    {
        var entry = Selected;
        if (entry?.Fingerprint is not { Length: > 0 } fp) return;
        CopyText(fp, false, "Fingerprint copied");
    }

    private void OnExportPublic(object? sender, EventArgs e)
    {
        var entry = Selected;
        if (entry is null) return;
        var ext = entry.Type switch
        {
            KeyEntryType.Pgp => "asc",
            KeyEntryType.Ssh => "pub",
            KeyEntryType.X509 => "cer",
            _ => "txt",
        };
        var content = entry.Type == KeyEntryType.Secret ? entry.SecretData ?? "" : entry.PublicData ?? "";
        if (string.IsNullOrEmpty(content))
        {
            Msg.Show(this, "Nothing public to export for this entry.", "Export", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        using var sfd = new SaveFileDialog { FileName = SafeFileName(entry.Name) + "." + ext, Title = "Export public material" };
        if (sfd.ShowDialog(this) != DialogResult.OK) return;
        File.WriteAllText(sfd.FileName, content);
        UpdateStatus("Exported → " + sfd.FileName);
    }

    private void OnExportPrivate(object? sender, EventArgs e)
    {
        var entry = Selected;
        if (entry is null) return;
        if (entry.Type != KeyEntryType.Secret && !HasPrivateMaterial(entry))
        {
            Msg.Show(this, "This entry has no private material (public-only import).", "Export", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (entry.Type == KeyEntryType.Secret)
        {
            SaveTextFile(entry.Name, "txt", entry.SecretData ?? "");
            return;
        }
        var confirm = Msg.Show(this,
            "Export the PRIVATE key material?\n\nKeep exported files safe — they are as good as the keys themselves. Exported PGP/SSH private keys leave the vault's protection.",
            "Export private material", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
        if (confirm != DialogResult.Yes) return;

        switch (entry.Type)
        {
            case KeyEntryType.Pgp:
                SaveTextFile(entry.Name, "asc", entry.PrivateData!);
                break;
            case KeyEntryType.Ssh:
                SaveTextFile(entry.Name, "key", entry.PrivateData!);
                break;
            case KeyEntryType.X509:
            {
                if (string.IsNullOrEmpty(entry.PfxBase64))
                {
                    Msg.Show(this, "No .pfx stored for this certificate.", "Export", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                using var sfd = new SaveFileDialog { FileName = SafeFileName(entry.Name) + ".pfx", Title = "Export .pfx" };
                if (sfd.ShowDialog(this) != DialogResult.OK) return;
                File.WriteAllBytes(sfd.FileName, Convert.FromBase64String(entry.PfxBase64));
                UpdateStatus($"Exported → {sfd.FileName}");
                if (!string.IsNullOrEmpty(entry.PfxPassword))
                {
                    CopyText(entry.PfxPassword, true, ".pfx exported; its password is on the clipboard");
                }
                break;
            }
        }
    }

    private void SaveTextFile(string baseName, string ext, string content)
    {
        using var sfd = new SaveFileDialog { FileName = SafeFileName(baseName) + "." + ext, Title = "Export" };
        if (sfd.ShowDialog(this) != DialogResult.OK) return;
        File.WriteAllText(sfd.FileName, content);
        UpdateStatus("Exported → " + sfd.FileName);
    }

    private static string SafeFileName(string name)
    {
        var invalid = Path.GetInvalidFileNameChars();
        var safe = new string(name.Where(c => !invalid.Contains(c)).ToArray()).Replace(' ', '_');
        if (safe.Length == 0) return "key";
        return safe[..Math.Min(60, safe.Length)].Trim('.');
    }

    // ---------- vault management ----------

    private void Persist()
    {
        _vault!.Save(_vaultPath);
    }

    private void RebuildRecentMenu()
    {
        menuFileRecent.DropDownItems.Clear();
        var recents = AppSettings.Current.RecentVaults
            .Where(p => !string.Equals(p, _vaultPath, StringComparison.OrdinalIgnoreCase) && File.Exists(p))
            .ToList();
        foreach (var path in recents)
        {
            var item = new ToolStripMenuItem(path) { ToolTipText = path };
            item.Click += (_, _) =>
            {
                OpenVaultRequest.Request(path);
                Close();
            };
            menuFileRecent.DropDownItems.Add(item);
        }
        menuFileRecent.Enabled = recents.Count > 0;
        UiTheme.StyleItem(menuFileRecent);
    }

    private void OnBackupVault(object? sender, EventArgs e)
    {
        using var sfd = new SaveFileDialog
        {
            Title = "Back up vault",
            FileName = $"{Path.GetFileNameWithoutExtension(_vaultPath)}-backup-{DateTime.Now:yyyyMMdd-HHmm}.kmv",
            Filter = "KeyManager vault (*.kmv)|*.kmv|All files (*.*)|*.*",
        };
        if (sfd.ShowDialog(this) != DialogResult.OK) return;
        try
        {
            _vault!.SaveCopy(sfd.FileName);
            UpdateStatus("Backup written → " + sfd.FileName);
        }
        catch (Exception ex)
        {
            Msg.Show(this, ex.Message, "Back up vault", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void OnSettings(object? sender, EventArgs e)
    {
        using var form = new SettingsForm();
        if (form.ShowDialog(this) != DialogResult.OK) return;
        _revealed = false;
        ShowDetails();
        UpdateStatus("Settings saved.");
    }

    private void OnNewVault(object? sender, EventArgs e)
    {
        var confirm = Msg.Show(this,
            "Create a NEW, EMPTY vault? The currently open vault stays untouched on disk.",
            "New vault", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
        if (confirm != DialogResult.Yes) return;
        using var sfd = new SaveFileDialog { FileName = "vault.kmv", Title = "Where to create the new vault", Filter = "KeyManager vault (*.kmv)|*.kmv" };
        if (sfd.ShowDialog(this) != DialogResult.OK) return;

        using var unlockForm = new UnlockForm(sfd.FileName, vaultExists: false);
        if (unlockForm.ShowDialog(this) != DialogResult.OK || unlockForm.GetMasterPassword() is null) return;
        try
        {
            var store = VaultStore.CreateNew(unlockForm.GetMasterPassword()!);
            store.Save(sfd.FileName);
            Program.LastVaultPath = sfd.FileName;
            OpenVaultRequest.Request(sfd.FileName);
            Close(); // Program.Main reopens with the new vault
        }
        catch (Exception ex)
        {
            Msg.Show(this, ex.Message, "New vault", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void OnOpenVault(object? sender, EventArgs e)
    {
        using var ofd = new OpenFileDialog
        {
            Title = "Open vault",
            Filter = "KeyManager vault (*.kmv)|*.kmv|All files (*.*)|*.*",
            InitialDirectory = Path.GetDirectoryName(_vaultPath),
        };
        if (ofd.ShowDialog(this) != DialogResult.OK) return;
        OpenVaultRequest.Request(ofd.FileName);
        Close();
    }

    private void OnChangePassword(object? sender, EventArgs e)
    {
        var current = PassphrasePromptForm.Ask(this, "Verify the CURRENT master password first:", "Change master password");
        if (current is null) return;
        try
        {
            VaultStore.Load(_vaultPath, current);
        }
        catch (VaultException)
        {
            Msg.Show(this, "Current master password is wrong.", "Change master password", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        using var form = new UnlockForm(_vaultPath, UnlockMode.NewPassword);
        if (form.ShowDialog(this) != DialogResult.OK || form.GetMasterPassword() is null) return;
        _vault!.ChangeMasterPassword(form.GetMasterPassword()!);
        Persist();
        try { File.Delete(_vaultPath + ".bak"); } catch { /* the backup is still encrypted with the OLD password; best effort */ }
        Msg.Show(this, "Master password changed and vault re-encrypted.", "Change master password", MessageBoxButtons.OK, MessageBoxIcon.Information);
        UpdateStatus("Master password changed.");
    }

    private void OnAbout(object? sender, EventArgs e)
    {
        var version = typeof(MainForm).Assembly.GetName().Version?.ToString(3) ?? "1.0";
        Msg.Show(this,
            $"KeyManager {version} — fully managed key vault (C# / .NET, no external tools)\n\n" +
            "PGP: create/import/delete, encrypt & decrypt files and text, clear-sign & verify\n" +
            "SSH: Ed25519 & RSA OpenSSH keys, encrypted-key import, ssh-keygen compatible\n" +
            "X.509: self-signed certificates, .pfx/.cer import, expiry tracking\n\n" +
            "All private material is stored only inside the AES-256-GCM vault file (Argon2id key derivation).",
            "About KeyManager", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void OnExit(object? sender, EventArgs e)
    {
        Close();
    }
}
