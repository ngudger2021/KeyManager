using System.Runtime.InteropServices;
using KeyManager.Core.Vault;

namespace KeyManager.App;

/// <summary>
/// Central dark theme. Layout lives in each form's Designer.cs (standard VS designer code);
/// colors, fonts, dark title bars, flat controls and the ToolStrip renderer live here so every
/// window shares one consistent, native-feeling look.
/// </summary>
public static class UiTheme
{
    // Neutral charcoal palette with a single blue accent.
    public static readonly Color Sidebar = Color.FromArgb(24, 25, 28);         // #18191C navigation rail
    public static readonly Color WindowBack = Color.FromArgb(31, 32, 36);      // #1F2024 app background
    public static readonly Color Surface = Color.FromArgb(38, 39, 44);         // #26272C bars, cards
    public static readonly Color SurfaceHigh = Color.FromArgb(48, 50, 56);     // #303238 hover / elevated
    public static readonly Color InputBack = Color.FromArgb(43, 45, 50);       // #2B2D32 text boxes
    public static readonly Color Border = Color.FromArgb(58, 60, 67);          // #3A3C43
    public static readonly Color Text = Color.FromArgb(230, 231, 235);         // #E6E7EB
    public static readonly Color TextDim = Color.FromArgb(152, 155, 164);      // #989BA4
    public static readonly Color TextMuted = Color.FromArgb(112, 115, 125);    // #70737D
    public static readonly Color Accent = Color.FromArgb(52, 120, 246);        // #3478F6 primary action
    public static readonly Color AccentHover = Color.FromArgb(84, 143, 255);   // #548FFF
    public static readonly Color AccentPressed = Color.FromArgb(36, 98, 216);
    public static readonly Color SelectionBack = Color.FromArgb(40, 62, 106);  // list selection
    public static readonly Color SelectionInactive = Color.FromArgb(48, 52, 64);
    public static readonly Color Danger = Color.FromArgb(224, 90, 96);         // #E05A60
    public static readonly Color DangerHover = Color.FromArgb(240, 108, 114);
    public static readonly Color Success = Color.FromArgb(76, 193, 142);       // #4CC18E
    public static readonly Color Warning = Color.FromArgb(235, 176, 64);       // #EBB040

    public static readonly Color BadgePgp = Color.FromArgb(52, 120, 246);
    public static readonly Color BadgeSsh = Color.FromArgb(38, 166, 108);
    public static readonly Color BadgeX509 = Color.FromArgb(226, 124, 62);
    public static readonly Color BadgeSecret = Color.FromArgb(170, 110, 230);

    public static Font MonoFont
    {
        get
        {
            using var installed = new System.Drawing.Text.InstalledFontCollection();
            return installed.Families.Any(f => f.Name == "Cascadia Mono") ? new Font("Cascadia Mono", 9.5F) : new Font("Consolas", 10F);
        }
    }

    public static Font UiFont(float size = 9F, FontStyle style = FontStyle.Regular) => new("Segoe UI", size, style);

    public static Color TypeColor(KeyEntryType type) => type switch
    {
        KeyEntryType.Pgp => BadgePgp,
        KeyEntryType.Ssh => BadgeSsh,
        KeyEntryType.X509 => BadgeX509,
        _ => BadgeSecret,
    };

    public static char TypeGlyph(KeyEntryType type) => type switch
    {
        KeyEntryType.Pgp => Icons.Pgp,
        KeyEntryType.Ssh => Icons.Ssh,
        KeyEntryType.X509 => Icons.X509,
        _ => Icons.Secret,
    };

    public static string TypeName(KeyEntryType type) => type switch
    {
        KeyEntryType.Pgp => "PGP",
        KeyEntryType.Ssh => "SSH",
        KeyEntryType.X509 => "X.509",
        _ => "Secret",
    };

    /// <summary>Applies the base dark look to a form after InitializeComponent.</summary>
    public static void Apply(Form form)
    {
        form.Font = UiFont();
        form.BackColor = WindowBack;
        form.ForeColor = Text;
        form.Icon ??= AppIcon.Get();
        EnableDarkTitleBar(form);
        foreach (Control control in form.Controls)
        {
            StyleControl(control);
        }
    }

    private static void StyleControl(Control control)
    {
        switch (control)
        {
            case ToolStrip toolStrip:
                StyleToolStrip(toolStrip);
                return;
            case Button button:
                StyleButton(button);
                break;
            case TextBox textBox:
                StyleInput(textBox);
                break;
            case ListView listView:
                if (listView.Tag as string != "custom") StyleList(listView);
                break;
            case ComboBox comboBox:
                StyleCombo(comboBox);
                break;
            case NumericUpDown numeric:
                numeric.BackColor = InputBack;
                numeric.ForeColor = Text;
                numeric.BorderStyle = BorderStyle.FixedSingle;
                break;
            case DateTimePicker picker:
                picker.CalendarMonthBackground = InputBack;
                picker.CalendarForeColor = Text;
                picker.CalendarTitleBackColor = Surface;
                picker.CalendarTitleForeColor = Text;
                break;
            case CheckBox checkBox:
                if (checkBox.ForeColor == SystemColors.ControlText) checkBox.ForeColor = Text;
                checkBox.FlatStyle = FlatStyle.Standard;
                break;
            case RadioButton radio:
                if (radio.ForeColor == SystemColors.ControlText) radio.ForeColor = Text;
                break;
            case Label label:
                if (label.ForeColor == SystemColors.ControlText) label.ForeColor = Text;
                break;
            case CheckedListBox checkedList:
                checkedList.BackColor = Surface;
                checkedList.ForeColor = Text;
                checkedList.BorderStyle = BorderStyle.None;
                StyleDarkScrollbars(checkedList);
                break;
            case SplitContainer split:
                split.BackColor = Border;
                split.Panel1.BackColor = WindowBack;
                split.Panel2.BackColor = WindowBack;
                break;
            case TableLayoutPanel:
            case FlowLayoutPanel:
            case Panel:
                if (control.BackColor == SystemColors.Control) control.BackColor = WindowBack;
                control.ForeColor = Text;
                break;
        }

        foreach (Control child in control.Controls)
        {
            StyleControl(child);
        }
    }

    // ---------- buttons / inputs ----------

    public static void StyleButton(Button button, bool primary = false, bool danger = false, bool subtle = false)
    {
        button.FlatStyle = FlatStyle.Flat;
        button.FlatAppearance.BorderColor = Border;
        button.FlatAppearance.BorderSize = 1;
        button.UseVisualStyleBackColor = false;
        button.Cursor = Cursors.Hand;
        button.Height = Math.Max(button.Height, 30);

        if (primary)
        {
            button.BackColor = Accent;
            button.ForeColor = Color.White;
            button.FlatAppearance.BorderColor = Accent;
            button.FlatAppearance.MouseOverBackColor = AccentHover;
            button.FlatAppearance.MouseDownBackColor = AccentPressed;
        }
        else if (danger)
        {
            button.BackColor = Surface;
            button.ForeColor = Danger;
            button.FlatAppearance.BorderColor = Color.FromArgb(110, 56, 60);
            button.FlatAppearance.MouseOverBackColor = Color.FromArgb(78, 42, 46);
            button.FlatAppearance.MouseDownBackColor = Color.FromArgb(96, 48, 52);
        }
        else if (subtle)
        {
            button.BackColor = Surface;
            button.ForeColor = TextDim;
            button.FlatAppearance.MouseOverBackColor = SurfaceHigh;
            button.FlatAppearance.MouseDownBackColor = SurfaceHigh;
        }
        else
        {
            button.BackColor = Surface;
            button.ForeColor = Text;
            button.FlatAppearance.MouseOverBackColor = SurfaceHigh;
            button.FlatAppearance.MouseDownBackColor = Border;
        }
    }

    /// <summary>Gives a button a leading glyph icon in the button's own text color.</summary>
    public static void SetButtonIcon(Button button, char glyph, bool primary = false, bool danger = false)
    {
        var color = primary ? Color.White : danger ? Danger : TextDim;
        button.Image = Icons.Glyph(glyph, 16, color);
        button.ImageAlign = ContentAlignment.MiddleLeft;
        button.TextImageRelation = TextImageRelation.ImageBeforeText;
        button.Padding = new Padding(8, 0, 8, 0);
    }

    public static void StyleInput(TextBox textBox)
    {
        textBox.BackColor = InputBack;
        textBox.ForeColor = Text;
        textBox.BorderStyle = BorderStyle.FixedSingle;
        if (textBox.Multiline) StyleDarkScrollbars(textBox);
    }

    public static void StyleCombo(ComboBox comboBox)
    {
        comboBox.FlatStyle = FlatStyle.Standard;
        comboBox.BackColor = InputBack;
        comboBox.ForeColor = Text;
        comboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        comboBox.HandleCreated += (_, _) => SetTheme(comboBox, "DarkMode_CFD");
        if (comboBox.IsHandleCreated) SetTheme(comboBox, "DarkMode_CFD");
    }

    // ---------- list view ----------

    public static void StyleList(ListView listView)
    {
        listView.BackColor = WindowBack;
        listView.ForeColor = Text;
        listView.BorderStyle = BorderStyle.None;
        listView.FullRowSelect = true;
        listView.HideSelection = false;
        EnableDoubleBuffer(listView);
        listView.OwnerDraw = true;
        listView.DrawColumnHeader += DrawHeader;
        listView.DrawItem += (_, e) => { };
        listView.DrawSubItem += (_, e) => e.DrawDefault = true;
    }

    /// <summary>Column header with a flat dark background, hairline separator and optional sort arrow.</summary>
    public static void DrawHeader(object? sender, DrawListViewColumnHeaderEventArgs e)
    {
        if (e.Header is null) return;
        using (var background = new SolidBrush(WindowBack))
        {
            e.Graphics.FillRectangle(background, e.Bounds);
        }
        using (var line = new Pen(Border))
        {
            e.Graphics.DrawLine(line, e.Bounds.Left, e.Bounds.Bottom - 1, e.Bounds.Right, e.Bounds.Bottom - 1);
        }

        var lv = sender as ListView;
        var sorted = lv?.Tag is SortState state && state.Column == e.ColumnIndex ? state : null;
        var firstOffset = (lv?.SmallImageList?.ImageSize.Width ?? 44) + 8;
        var textWidth = e.Bounds.Width - 18 - (sorted is null ? 0 : 14);
        TextRenderer.DrawText(e.Graphics, e.Header.Text.ToUpperInvariant(), UiFont(7.5F, FontStyle.Bold),
            new Rectangle(e.Bounds.X + (e.ColumnIndex == 0 ? firstOffset : 8), e.Bounds.Y, Math.Max(0, textWidth), e.Bounds.Height),
            sorted is null ? TextMuted : Text,
            TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);

        if (sorted is not null)
        {
            var size = TextRenderer.MeasureText(e.Header.Text.ToUpperInvariant(), UiFont(7.5F, FontStyle.Bold));
            var x = Math.Min(e.Bounds.Right - 16, e.Bounds.X + (e.ColumnIndex == 0 ? firstOffset : 8) + size.Width + 2);
            var cy = e.Bounds.Y + e.Bounds.Height / 2;
            Point[] arrow = sorted.Ascending
                ? new[] { new Point(x, cy + 2), new Point(x + 8, cy + 2), new Point(x + 4, cy - 3) }
                : new[] { new Point(x, cy - 2), new Point(x + 8, cy - 2), new Point(x + 4, cy + 3) };
            using var brush = new SolidBrush(Accent);
            e.Graphics.FillPolygon(brush, arrow);
        }
    }

    public sealed record SortState(int Column, bool Ascending);

    private static void EnableDoubleBuffer(Control control)
    {
        typeof(Control).GetProperty("DoubleBuffered", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)
            ?.SetValue(control, true);
    }

    /// <summary>Applies the dark shell theme (dark scrollbars on Win10/11).</summary>
    public static void StyleDarkScrollbars(Control control, string theme = "DarkMode_Explorer")
    {
        control.HandleCreated += (_, _) => SetTheme(control, theme);
        if (control.IsHandleCreated) SetTheme(control, theme);
    }

    private static void SetTheme(Control control, string theme)
    {
        try
        {
            SetWindowTheme(control.Handle, theme, null);
        }
        catch
        {
            // older OS without dark shell themes — default colors are fine
        }
    }

    // ---------- toolstrips / menus ----------

    public static void StyleToolStrip(ToolStrip strip)
    {
        strip.Renderer = new DarkRenderer();
        strip.BackColor = strip is StatusStrip ? Sidebar : Surface;
        strip.ForeColor = Text;
        foreach (ToolStripItem item in strip.Items) StyleItem(item);
    }

    public static void StyleItem(ToolStripItem item)
    {
        item.ForeColor = Text;
        if (item is ToolStripDropDownItem dropDown)
        {
            dropDown.DropDown.BackColor = Surface;
            dropDown.DropDown.ForeColor = Text;
            if (dropDown.DropDown is ToolStripDropDownMenu menu)
            {
                menu.ShowCheckMargin = false;
                menu.Padding = new Padding(0, 4, 0, 4);
            }
            foreach (ToolStripItem child in dropDown.DropDownItems) StyleItem(child);
        }
    }

    public static void StyleContextMenu(ContextMenuStrip menu)
    {
        menu.Renderer = new DarkRenderer();
        menu.BackColor = Surface;
        menu.ForeColor = Text;
        menu.ShowImageMargin = true;
        foreach (ToolStripItem item in menu.Items) StyleItem(item);
    }

    // ---------- window chrome ----------

    public static void EnableDarkTitleBar(Form form)
    {
        void Apply()
        {
            try
            {
                var on = 1;
                DwmSetWindowAttribute(form.Handle, 20, ref on, sizeof(int));
                var caption = ColorRef(Surface);
                DwmSetWindowAttribute(form.Handle, 35, ref caption, sizeof(int));
                var captionText = ColorRef(Text);
                DwmSetWindowAttribute(form.Handle, 36, ref captionText, sizeof(int));
                var border = ColorRef(Border);
                DwmSetWindowAttribute(form.Handle, 34, ref border, sizeof(int));
            }
            catch
            {
                // pre-Win11: dark caption attribute alone is enough, or the OS ignores it
            }
        }

        form.HandleCreated += (_, _) => Apply();
        if (form.IsHandleCreated) Apply();
    }

    private static int ColorRef(Color c) => c.R | (c.G << 8) | (c.B << 16);

    public static ImageList CreateTypeBadges(int rowHeight)
    {
        var images = new ImageList
        {
            ImageSize = new Size(rowHeight, rowHeight),
            ColorDepth = ColorDepth.Depth32Bit,
        };
        foreach (KeyEntryType type in Enum.GetValues<KeyEntryType>())
        {
            images.Images.Add(type.ToString(), Icons.Badge(TypeGlyph(type), TypeColor(type), rowHeight, rowHeight, rowHeight - 12));
        }
        return images;
    }

    [DllImport("uxtheme.dll", CharSet = CharSet.Unicode)]
    private static extern int SetWindowTheme(IntPtr hWnd, string? subAppName, string? subIdList);

    [DllImport("dwmapi.dll")]
    private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attribute, ref int value, int size);
}

/// <summary>Dark renderer for MenuStrip / ToolStrip / StatusStrip / drop-down menus.</summary>
public sealed class DarkRenderer : ToolStripProfessionalRenderer
{
    public DarkRenderer() : base(new DarkColorTable())
    {
        RoundedEdges = false;
    }

    protected override void OnRenderArrow(ToolStripArrowRenderEventArgs e)
    {
        e.ArrowColor = e.Item.Enabled ? UiTheme.TextDim : UiTheme.TextMuted;
        base.OnRenderArrow(e);
    }

    protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
    {
        e.TextColor = e.Item.Enabled ? UiTheme.Text : UiTheme.TextMuted;
        base.OnRenderItemText(e);
    }

    protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e)
    {
        if (e.ToolStrip is ToolStripDropDown)
        {
            using var pen = new Pen(UiTheme.Border);
            e.Graphics.DrawRectangle(pen, 0, 0, e.ToolStrip.Width - 1, e.ToolStrip.Height - 1);
            return;
        }
        // Top-level strips: just a hairline under the bar.
        using var line = new Pen(UiTheme.Border);
        if (e.ToolStrip is StatusStrip)
        {
            e.Graphics.DrawLine(line, 0, 0, e.ToolStrip.Width, 0);
        }
        else if (e.ToolStrip is not MenuStrip)
        {
            e.Graphics.DrawLine(line, 0, e.ToolStrip.Height - 1, e.ToolStrip.Width, e.ToolStrip.Height - 1);
        }
    }

    protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e)
    {
        if (!e.Item.Selected && !e.Item.Pressed) return;
        var rect = new Rectangle(3, 1, e.Item.Width - 6, e.Item.Height - 2);
        if (!e.Item.IsOnDropDown) rect = new Rectangle(0, 1, e.Item.Width, e.Item.Height - 2);
        using var brush = new SolidBrush(e.Item.Pressed && !e.Item.IsOnDropDown ? UiTheme.SurfaceHigh : UiTheme.SurfaceHigh);
        e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        using var path = Icons.RoundedRect(rect, 4);
        e.Graphics.FillPath(brush, path);
    }

    protected override void OnRenderButtonBackground(ToolStripItemRenderEventArgs e)
    {
        if (!e.Item.Selected && !e.Item.Pressed) return;
        var rect = new Rectangle(0, 0, e.Item.Width - 1, e.Item.Height - 1);
        e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        using var brush = new SolidBrush(e.Item.Pressed ? UiTheme.Border : UiTheme.SurfaceHigh);
        using var path = Icons.RoundedRect(rect, 4);
        e.Graphics.FillPath(brush, path);
    }

    protected override void OnRenderDropDownButtonBackground(ToolStripItemRenderEventArgs e)
    {
        OnRenderButtonBackground(e);
    }

    protected override void OnRenderSeparator(ToolStripSeparatorRenderEventArgs e)
    {
        using var pen = new Pen(UiTheme.Border);
        if (e.Vertical)
        {
            var x = e.Item.Width / 2;
            e.Graphics.DrawLine(pen, x, 5, x, e.Item.Height - 5);
        }
        else
        {
            var y = e.Item.Height / 2;
            e.Graphics.DrawLine(pen, 8, y, e.Item.Width - 8, y);
        }
    }

    protected override void OnRenderImageMargin(ToolStripRenderEventArgs e)
    {
        using var brush = new SolidBrush(UiTheme.Surface);
        e.Graphics.FillRectangle(brush, e.AffectedBounds);
    }
}

public sealed class DarkColorTable : ProfessionalColorTable
{
    private static readonly Color Back = UiTheme.Surface;
    private static readonly Color Hover = UiTheme.SurfaceHigh;

    public DarkColorTable()
    {
        UseSystemColors = false;
    }

    public override Color ToolStripDropDownBackground => Back;
    public override Color ImageMarginGradientBegin => Back;
    public override Color ImageMarginGradientMiddle => Back;
    public override Color ImageMarginGradientEnd => Back;
    public override Color MenuBorder => UiTheme.Border;
    public override Color MenuItemBorder => Hover;
    public override Color MenuItemSelected => Hover;
    public override Color MenuItemSelectedGradientBegin => Hover;
    public override Color MenuItemSelectedGradientEnd => Hover;
    public override Color MenuItemPressedGradientBegin => Hover;
    public override Color MenuItemPressedGradientMiddle => Hover;
    public override Color MenuItemPressedGradientEnd => Hover;
    public override Color ToolStripBorder => Back;
    public override Color SeparatorDark => UiTheme.Border;
    public override Color SeparatorLight => UiTheme.Border;
    public override Color ButtonSelectedHighlight => Hover;
    public override Color ButtonSelectedGradientBegin => Hover;
    public override Color ButtonSelectedGradientMiddle => Hover;
    public override Color ButtonSelectedGradientEnd => Hover;
    public override Color ButtonPressedGradientBegin => UiTheme.Border;
    public override Color ButtonPressedGradientMiddle => UiTheme.Border;
    public override Color ButtonPressedGradientEnd => UiTheme.Border;
    public override Color ButtonSelectedBorder => Hover;
    public override Color ButtonPressedBorder => UiTheme.Border;
    public override Color CheckBackground => UiTheme.Accent;
    public override Color CheckSelectedBackground => UiTheme.Accent;
    public override Color CheckPressedBackground => UiTheme.Accent;
    public override Color GripDark => Back;
    public override Color GripLight => Back;
    public override Color StatusStripGradientBegin => UiTheme.Sidebar;
    public override Color StatusStripGradientEnd => UiTheme.Sidebar;
    public override Color MenuStripGradientBegin => Back;
    public override Color MenuStripGradientEnd => Back;
    public override Color ToolStripGradientBegin => Back;
    public override Color ToolStripGradientMiddle => Back;
    public override Color ToolStripGradientEnd => Back;
    public override Color ToolStripContentPanelGradientBegin => Back;
    public override Color ToolStripContentPanelGradientEnd => Back;
    public override Color OverflowButtonGradientBegin => Back;
    public override Color OverflowButtonGradientMiddle => Back;
    public override Color OverflowButtonGradientEnd => Back;
}
