using System.Text;
using KeyManager.Core.Terminal;

namespace KeyManager.App;

/// <summary>Draws a <see cref="TerminalEmulator"/> and turns keyboard / mouse input into terminal input bytes.</summary>
public sealed class TerminalControl : Control
{
    private static readonly Color DefaultForeground = Color.FromArgb(222, 223, 228);
    private static readonly Color DefaultBackground = Color.FromArgb(18, 19, 22);
    private static readonly Color SelectionBack = Color.FromArgb(38, 79, 120);

    private static readonly Color[] Ansi =
    {
        Color.FromArgb(24, 25, 28), Color.FromArgb(205, 49, 49), Color.FromArgb(13, 188, 121), Color.FromArgb(229, 229, 16),
        Color.FromArgb(36, 114, 200), Color.FromArgb(188, 63, 188), Color.FromArgb(17, 168, 205), Color.FromArgb(229, 229, 229),
        Color.FromArgb(102, 102, 102), Color.FromArgb(241, 76, 76), Color.FromArgb(35, 209, 139), Color.FromArgb(245, 245, 67),
        Color.FromArgb(59, 142, 234), Color.FromArgb(214, 112, 214), Color.FromArgb(41, 184, 219), Color.FromArgb(255, 255, 255),
    };

    private const int Padding_ = 6;
    private readonly System.Windows.Forms.Timer _blink = new() { Interval = 530 };
    private TerminalEmulator _term = new(80, 24);
    private Font _font;
    private Font _bold;
    private float _fontSize = 10f;
    private int _cellW = 8;
    private int _cellH = 16;
    private int _scrollOffset;
    private bool _cursorPhase = true;
    private (int Line, int Col)? _selStart;
    private (int Line, int Col)? _selEnd;
    private bool _dragging;

    /// <summary>Bytes the user typed (to be sent to the server).</summary>
    public event Action<byte[]>? UserInput;

    /// <summary>The character grid changed size (tell the server).</summary>
    public event Action<int, int>? GridResized;

    public event Action<string>? TitleChanged;

    public TerminalEmulator Emulator => _term;

    public TerminalControl()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint
                 | ControlStyles.Selectable | ControlStyles.ResizeRedraw | ControlStyles.Opaque, true);
        TabStop = true;
        BackColor = DefaultBackground;
        Cursor = Cursors.IBeam;
        _font = MakeFont(FontStyle.Regular);
        _bold = MakeFont(FontStyle.Bold);
        MeasureCell();
        WireEmulator();
        _blink.Tick += (_, _) => { _cursorPhase = !_cursorPhase; Invalidate(); };
        _blink.Start();

        var menu = new ContextMenuStrip();
        menu.Items.Add("Copy", null, (_, _) => CopySelection());
        menu.Items.Add("Paste", null, (_, _) => PasteClipboard());
        menu.Items.Add("Select all", null, (_, _) => SelectAll());
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add("Clear scrollback", null, (_, _) => { _term.ClearScrollback(); _scrollOffset = 0; Invalidate(); });
        UiTheme.StyleContextMenu(menu);
        ContextMenuStrip = menu;
    }

    private void WireEmulator()
    {
        _term.Reply += bytes => UserInput?.Invoke(bytes);
        _term.TitleChanged += title => TitleChanged?.Invoke(title);
    }

    private Font MakeFont(FontStyle style)
    {
        using var installed = new System.Drawing.Text.InstalledFontCollection();
        var family = installed.Families.Any(f => f.Name == "Cascadia Mono") ? "Cascadia Mono" : "Consolas";
        return new Font(family, _fontSize, style, GraphicsUnit.Point);
    }

    private void MeasureCell()
    {
        const TextFormatFlags flags = TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix;
        var size = TextRenderer.MeasureText(new string('M', 40), _font, new Size(int.MaxValue, int.MaxValue), flags);
        _cellW = Math.Max(4, (int)Math.Round(size.Width / 40.0, MidpointRounding.AwayFromZero));
        _cellH = Math.Max(8, _font.Height);
    }

    /// <summary>Starts a fresh screen (e.g. on reconnect).</summary>
    public void Reset()
    {
        var cols = _term.Columns;
        var rows = _term.Rows;
        _term = new TerminalEmulator(cols, rows);
        WireEmulator();
        _scrollOffset = 0;
        _selStart = _selEnd = null;
        Invalidate();
    }

    public void Feed(byte[] data)
    {
        var before = _term.ScrollbackCount;
        _term.Feed(data);
        if (_scrollOffset > 0) _scrollOffset = Math.Min(_term.ScrollbackCount, _scrollOffset + (_term.ScrollbackCount - before));
        Invalidate();
    }

    public (int Columns, int Rows) GridSize => (_term.Columns, _term.Rows);

    private (int Columns, int Rows) ComputeGrid() =>
        (Math.Max(2, (ClientSize.Width - 2 * Padding_) / _cellW), Math.Max(1, (ClientSize.Height - 2 * Padding_) / _cellH));

    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);
        ApplyGrid();
    }

    private void ApplyGrid()
    {
        var (cols, rows) = ComputeGrid();
        if (cols == _term.Columns && rows == _term.Rows) return;
        _term.Resize(cols, rows);
        _scrollOffset = Math.Min(_scrollOffset, _term.ScrollbackCount);
        GridResized?.Invoke(cols, rows);
    }

    // ---------- painting ----------

    private static Color ResolveColor(int value, Color fallback, bool bright)
    {
        if (value < 0) return fallback;
        if ((value & TerminalEmulator.TrueColorFlag) != 0) return Color.FromArgb((value >> 16) & 0xFF, (value >> 8) & 0xFF, value & 0xFF);
        if (value < 16) return Ansi[bright && value < 8 ? value + 8 : value];
        if (value < 232)
        {
            var i = value - 16;
            static int Level(int n) => n == 0 ? 0 : 55 + n * 40;
            return Color.FromArgb(Level(i / 36), Level(i / 6 % 6), Level(i % 6));
        }
        var gray = 8 + (value - 232) * 10;
        return Color.FromArgb(gray, gray, gray);
    }

    private static int Compare((int Line, int Col) x, (int Line, int Col) y) => x.Line != y.Line ? x.Line.CompareTo(y.Line) : x.Col.CompareTo(y.Col);

    private bool IsSelected(int line, int col)
    {
        if (_selStart is not { } a || _selEnd is not { } b) return false;
        var (start, end) = Compare(a, b) <= 0 ? (a, b) : (b, a);
        return Compare((line, col), start) >= 0 && Compare((line, col), end) <= 0;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.Clear(DefaultBackground);
        const TextFormatFlags flags = TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix | TextFormatFlags.Left | TextFormatFlags.Top;
        var baseLine = _term.ScrollbackCount - _scrollOffset;

        for (var row = 0; row < _term.Rows; row++)
        {
            var cells = _term.GetLine(baseLine + row);
            if (cells is null) continue;
            var y = Padding_ + row * _cellH;
            for (var col = 0; col < _term.Columns && col < cells.Length; col++)
            {
                var cell = cells[col];
                var bold = cell.Attributes.HasFlag(CellAttributes.Bold);
                var fg = ResolveColor(cell.Foreground, DefaultForeground, bold);
                var bg = ResolveColor(cell.Background, DefaultBackground, false);
                if (cell.Attributes.HasFlag(CellAttributes.Reverse)) (fg, bg) = (bg, fg);
                if (cell.Attributes.HasFlag(CellAttributes.Dim)) fg = Color.FromArgb(fg.R * 2 / 3, fg.G * 2 / 3, fg.B * 2 / 3);
                if (IsSelected(baseLine + row, col)) bg = SelectionBack;

                var x = Padding_ + col * _cellW;
                if (bg != DefaultBackground)
                {
                    using var brush = new SolidBrush(bg);
                    g.FillRectangle(brush, x, y, _cellW, _cellH);
                }
                var ch = cell.Char;
                if (ch is not (' ' or '\0'))
                {
                    TextRenderer.DrawText(g, ch.ToString(), bold ? _bold : _font, new Point(x, y), fg, flags);
                }
                if (cell.Attributes.HasFlag(CellAttributes.Underline))
                {
                    using var pen = new Pen(fg);
                    g.DrawLine(pen, x, y + _cellH - 2, x + _cellW - 1, y + _cellH - 2);
                }
            }
        }

        // cursor
        if (_scrollOffset == 0 && _term.CursorVisible && _term.CursorY < _term.Rows)
        {
            var cx = Padding_ + _term.CursorX * _cellW;
            var cy = Padding_ + _term.CursorY * _cellH;
            if (Focused)
            {
                if (_cursorPhase)
                {
                    using var brush = new SolidBrush(DefaultForeground);
                    g.FillRectangle(brush, cx, cy, _cellW, _cellH);
                    var cell = _term.GetLine(baseLine + _term.CursorY)?[Math.Min(_term.CursorX, _term.Columns - 1)];
                    if (cell is { Char: not (' ' or '\0') } c)
                        TextRenderer.DrawText(g, c.Char.ToString(), _font, new Point(cx, cy), DefaultBackground, flags);
                }
            }
            else
            {
                using var pen = new Pen(DefaultForeground);
                g.DrawRectangle(pen, cx, cy, _cellW - 1, _cellH - 1);
            }
        }

        if (_scrollOffset > 0)
        {
            var text = $"▲ scrollback ({_scrollOffset} lines up) — press any key to return";
            var size = TextRenderer.MeasureText(text, _font);
            var rect = new Rectangle(ClientSize.Width - size.Width - 16, 6, size.Width + 10, size.Height + 4);
            using (var brush = new SolidBrush(Color.FromArgb(220, UiTheme.Accent))) g.FillRectangle(brush, rect);
            TextRenderer.DrawText(g, text, _font, new Point(rect.X + 5, rect.Y + 2), Color.White, flags);
        }
    }

    protected override void OnGotFocus(EventArgs e) { base.OnGotFocus(e); Invalidate(); }
    protected override void OnLostFocus(EventArgs e) { base.OnLostFocus(e); Invalidate(); }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _blink.Dispose();
            _font.Dispose();
            _bold.Dispose();
        }
        base.Dispose(disposing);
    }

    // ---------- keyboard ----------

    protected override bool IsInputKey(Keys keyData) => true;

    private void Send(byte[] data)
    {
        _scrollOffset = 0;
        _cursorPhase = true;
        UserInput?.Invoke(data);
        Invalidate();
    }

    private void Send(string text) => Send(Encoding.UTF8.GetBytes(text));

    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        var ctrl = e.Control;
        var shift = e.Shift;
        var alt = e.Alt;

        // clipboard shortcuts (Ctrl+C alone must stay "interrupt")
        if ((ctrl && shift && e.KeyCode == Keys.C) || (ctrl && e.KeyCode == Keys.Insert)) { CopySelection(); Handled(e); return; }
        if ((ctrl && shift && e.KeyCode == Keys.V) || (shift && e.KeyCode == Keys.Insert)) { PasteClipboard(); Handled(e); return; }

        if (shift && e.KeyCode == Keys.PageUp) { ScrollView(_term.Rows - 1); Handled(e); return; }
        if (shift && e.KeyCode == Keys.PageDown) { ScrollView(-(_term.Rows - 1)); Handled(e); return; }

        var modifier = 1 + (shift ? 1 : 0) + (alt ? 2 : 0) + (ctrl ? 4 : 0);
        var sequence = KeySequence(e.KeyCode, modifier, shift);
        if (sequence is not null)
        {
            Send(sequence);
            Handled(e);
            return;
        }

        // Alt+letter/digit = ESC prefix (Meta key)
        if (alt && !ctrl)
        {
            var ch = KeyToChar(e.KeyCode, shift);
            if (ch != '\0') { Send("\u001b" + ch); Handled(e); }
        }
    }

    private static void Handled(KeyEventArgs e)
    {
        e.Handled = true;
        e.SuppressKeyPress = true;
    }

    private static char KeyToChar(Keys key, bool shift)
    {
        if (key >= Keys.A && key <= Keys.Z) return shift ? (char)key : char.ToLowerInvariant((char)key);
        if (key >= Keys.D0 && key <= Keys.D9) return (char)key;
        return '\0';
    }

    private string? KeySequence(Keys key, int modifier, bool shift)
    {
        string Cursor(char c) => modifier > 1 ? $"\u001b[1;{modifier}{c}" : _term.ApplicationCursorKeys ? $"\u001bO{c}" : $"\u001b[{c}";
        string Tilde(int n) => modifier > 1 ? $"\u001b[{n};{modifier}~" : $"\u001b[{n}~";

        return key switch
        {
            Keys.Up => Cursor('A'),
            Keys.Down => Cursor('B'),
            Keys.Right => Cursor('C'),
            Keys.Left => Cursor('D'),
            Keys.Home => Cursor('H'),
            Keys.End => Cursor('F'),
            Keys.Insert => Tilde(2),
            Keys.Delete => Tilde(3),
            Keys.PageUp => Tilde(5),
            Keys.PageDown => Tilde(6),
            Keys.F1 => modifier > 1 ? $"\u001b[1;{modifier}P" : "\u001bOP",
            Keys.F2 => modifier > 1 ? $"\u001b[1;{modifier}Q" : "\u001bOQ",
            Keys.F3 => modifier > 1 ? $"\u001b[1;{modifier}R" : "\u001bOR",
            Keys.F4 => modifier > 1 ? $"\u001b[1;{modifier}S" : "\u001bOS",
            Keys.F5 => Tilde(15),
            Keys.F6 => Tilde(17),
            Keys.F7 => Tilde(18),
            Keys.F8 => Tilde(19),
            Keys.F9 => Tilde(20),
            Keys.F10 => Tilde(21),
            Keys.F11 => Tilde(23),
            Keys.F12 => Tilde(24),
            Keys.Tab => shift ? "\u001b[Z" : "\t",
            Keys.Enter => "\r",
            Keys.Escape => "\u001b",
            Keys.Back => (modifier & 4) != 0 ? "\b" : "\u007f",
            _ => null,
        };
    }

    protected override void OnKeyPress(KeyPressEventArgs e)
    {
        base.OnKeyPress(e);
        // Ctrl+letter arrives here as a control character (Ctrl+C = 0x03); printable characters as themselves.
        if (e.KeyChar == '\r' || e.KeyChar == '\t' || e.KeyChar == '\b' || e.KeyChar == (char)27) { e.Handled = true; return; }
        Send(e.KeyChar.ToString());
        e.Handled = true;
    }

    // ---------- clipboard ----------

    private void CopySelection()
    {
        var text = SelectedText();
        if (string.IsNullOrEmpty(text)) return;
        try { Clipboard.SetText(text); } catch { /* clipboard busy */ }
    }

    private string SelectedText()
    {
        if (_selStart is not { } a || _selEnd is not { } b) return "";
        return _term.GetText(a.Line, a.Col, b.Line, b.Col);
    }

    public void PasteClipboard()
    {
        string text;
        try
        {
            if (!Clipboard.ContainsText()) return;
            text = Clipboard.GetText();
        }
        catch
        {
            return;
        }
        if (text.Length == 0) return;
        text = text.Replace("\r\n", "\r").Replace('\n', '\r');
        var lines = text.Count(c => c == '\r');
        if (lines > 0 && !_term.BracketedPaste)
        {
            var answer = Msg.Show(FindForm(), $"Paste {lines + 1} lines? Without bracketed-paste support on the server, every line is run as a command as soon as it arrives.",
                "Paste multiple lines", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
            if (answer != DialogResult.Yes) return;
        }
        Send(_term.BracketedPaste ? "\u001b[200~" + text + "\u001b[201~" : text);
    }

    private void SelectAll()
    {
        _selStart = (0, 0);
        _selEnd = (_term.ScrollbackCount + _term.Rows - 1, _term.Columns - 1);
        Invalidate();
    }

    // ---------- mouse ----------

    private void ScrollView(int lines)
    {
        _scrollOffset = Math.Clamp(_scrollOffset + lines, 0, _term.ScrollbackCount);
        Invalidate();
    }

    protected override void OnMouseWheel(MouseEventArgs e)
    {
        base.OnMouseWheel(e);
        if (ModifierKeys.HasFlag(Keys.Control))
        {
            _fontSize = Math.Clamp(_fontSize + (e.Delta > 0 ? 1 : -1), 7f, 28f);
            _font.Dispose();
            _bold.Dispose();
            _font = MakeFont(FontStyle.Regular);
            _bold = MakeFont(FontStyle.Bold);
            MeasureCell();
            ApplyGrid();
            Invalidate();
            return;
        }
        var notches = Math.Max(1, Math.Abs(e.Delta) / 120) * 3;
        if (_term.IsAlternateScreen)
        {
            // full-screen apps (less, vim, man) get arrow keys instead of scrollback
            var up = e.Delta > 0;
            var key = _term.ApplicationCursorKeys ? (up ? "\u001bOA" : "\u001bOB") : (up ? "\u001b[A" : "\u001b[B");
            Send(string.Concat(Enumerable.Repeat(key, notches)));
        }
        else
        {
            ScrollView(e.Delta > 0 ? notches : -notches);
        }
    }

    private (int Line, int Col) CellAt(Point p)
    {
        var col = Math.Clamp((p.X - Padding_) / _cellW, 0, _term.Columns - 1);
        var row = Math.Clamp((p.Y - Padding_) / _cellH, 0, _term.Rows - 1);
        return (_term.ScrollbackCount - _scrollOffset + row, col);
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        Focus();
        if (e.Button != MouseButtons.Left) return;
        _selStart = _selEnd = CellAt(e.Location);
        _dragging = true;
        Invalidate();
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        if (!_dragging) return;
        _selEnd = CellAt(e.Location);
        Invalidate();
    }

    protected override void OnMouseUp(MouseEventArgs e)
    {
        base.OnMouseUp(e);
        if (e.Button != MouseButtons.Left) return;
        _dragging = false;
        if (_selStart == _selEnd) { _selStart = _selEnd = null; Invalidate(); }
    }

    protected override void OnMouseDoubleClick(MouseEventArgs e)
    {
        base.OnMouseDoubleClick(e);
        var (line, col) = CellAt(e.Location);
        var cells = _term.GetLine(line);
        if (cells is null) return;
        bool IsWord(int c) => c < cells.Length && !char.IsWhiteSpace(cells[c].Char) && cells[c].Char != '\0';
        if (!IsWord(col)) return;
        var from = col;
        var to = col;
        while (from > 0 && IsWord(from - 1)) from--;
        while (to < cells.Length - 1 && IsWord(to + 1)) to++;
        _selStart = (line, from);
        _selEnd = (line, to);
        Invalidate();
    }
}
