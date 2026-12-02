using System.Text;

namespace KeyManager.Core.Terminal;

[Flags]
public enum CellAttributes : byte
{
    None = 0,
    Bold = 1,
    Dim = 2,
    Italic = 4,
    Underline = 8,
    Reverse = 16,
}

/// <summary>One character cell. Colors: -1 = default, 0..255 = palette index, (0x1000000 | RGB) = true color.</summary>
public struct Cell
{
    public char Char;
    public int Foreground;
    public int Background;
    public CellAttributes Attributes;

    public static Cell Blank(int background = -1) => new() { Char = ' ', Foreground = -1, Background = background };
}

/// <summary>
/// A VT100/xterm-style terminal screen model: parses the byte stream from a remote shell into a grid of cells with
/// colors, scrollback, scroll regions, alternate screen and query replies. Contains no UI code.
/// </summary>
public sealed class TerminalEmulator
{
    public const int TrueColorFlag = 0x1000000;

    private enum State { Ground, Escape, Csi, Osc, OscEscape, IgnoreString, IgnoreStringEscape, Charset }

    private readonly int _maxScrollback;
    private readonly List<Cell[]> _scrollback = new();
    private readonly Decoder _decoder = Encoding.UTF8.GetDecoder();
    private readonly StringBuilder _csi = new();
    private readonly StringBuilder _osc = new();
    private Cell[][] _screen;
    private Cell[][]? _mainScreenWhileAlt;
    private State _state = State.Ground;
    private char _csiPrefix;
    private int _top, _bottom;
    private bool _pendingWrap;
    private bool _autoWrap = true;
    private int _fg = -1, _bg = -1;
    private CellAttributes _attr;
    private int _savedX, _savedY, _savedFg = -1, _savedBg = -1;
    private CellAttributes _savedAttr;

    public int Columns { get; private set; }
    public int Rows { get; private set; }
    public int CursorX { get; private set; }
    public int CursorY { get; private set; }
    public bool CursorVisible { get; private set; } = true;
    public bool ApplicationCursorKeys { get; private set; }
    public bool BracketedPaste { get; private set; }
    public bool IsAlternateScreen => _mainScreenWhileAlt is not null;
    public int ScrollbackCount => _scrollback.Count;

    /// <summary>Raised when the terminal must answer the host (cursor-position and device-attribute queries).</summary>
    public event Action<byte[]>? Reply;

    public event Action<string>? TitleChanged;

    public TerminalEmulator(int columns, int rows, int maxScrollback = 5000)
    {
        Columns = Math.Max(2, columns);
        Rows = Math.Max(1, rows);
        _maxScrollback = maxScrollback;
        _screen = NewScreen(Columns, Rows);
        _top = 0;
        _bottom = Rows - 1;
    }

    // ---------- public API ----------

    public void Feed(ReadOnlySpan<byte> data)
    {
        var chars = new char[Encoding.UTF8.GetMaxCharCount(data.Length) + 2];
        var count = _decoder.GetChars(data, chars, false);
        for (var i = 0; i < count; i++) Process(chars[i]);
    }

    public void Feed(string text) => Feed(Encoding.UTF8.GetBytes(text));

    /// <summary>Line by combined index: scrollback lines first, then the live screen rows. Null if out of range.</summary>
    public Cell[]? GetLine(int combinedIndex)
    {
        if (combinedIndex < 0) return null;
        if (combinedIndex < _scrollback.Count) return _scrollback[combinedIndex];
        var row = combinedIndex - _scrollback.Count;
        return row < Rows ? _screen[row] : null;
    }

    public void ClearScrollback() => _scrollback.Clear();

    public void Resize(int columns, int rows)
    {
        columns = Math.Max(2, columns);
        rows = Math.Max(1, rows);
        if (columns == Columns && rows == Rows) return;

        var list = _screen.ToList();
        while (list.Count > rows)
        {
            if (CursorY >= rows && !IsAlternateScreen)
            {
                _scrollback.Add(list[0]);
                list.RemoveAt(0);
                CursorY--;
            }
            else
            {
                list.RemoveAt(list.Count - 1);
            }
        }
        while (list.Count < rows) list.Add(NewLine(columns));
        for (var i = 0; i < list.Count; i++)
        {
            if (list[i].Length != columns)
            {
                var resized = NewLine(columns);
                Array.Copy(list[i], resized, Math.Min(list[i].Length, columns));
                list[i] = resized;
            }
        }
        _screen = list.ToArray();
        Columns = columns;
        Rows = rows;
        _top = 0;
        _bottom = rows - 1;
        CursorX = Math.Min(CursorX, columns - 1);
        CursorY = Math.Clamp(CursorY, 0, rows - 1);
        _pendingWrap = false;
        TrimScrollback();
    }

    /// <summary>Plain text between two positions (combined line index + column), trailing spaces trimmed per line.</summary>
    public string GetText(int startLine, int startColumn, int endLine, int endColumn)
    {
        if (endLine < startLine || (endLine == startLine && endColumn < startColumn))
            (startLine, startColumn, endLine, endColumn) = (endLine, endColumn, startLine, startColumn);
        var sb = new StringBuilder();
        for (var line = startLine; line <= endLine; line++)
        {
            var cells = GetLine(line);
            if (cells is null) continue;
            var from = line == startLine ? startColumn : 0;
            var to = line == endLine ? endColumn : cells.Length - 1;
            var text = new StringBuilder();
            for (var c = Math.Max(0, from); c <= Math.Min(to, cells.Length - 1); c++) text.Append(cells[c].Char == '\0' ? ' ' : cells[c].Char);
            sb.Append(text.ToString().TrimEnd());
            if (line < endLine) sb.Append('\n');
        }
        return sb.ToString();
    }

    /// <summary>Visible screen as plain text (used by tests).</summary>
    public string ScreenText() =>
        string.Join("\n", _screen.Select(row => new string(row.Select(c => c.Char == '\0' ? ' ' : c.Char).ToArray()).TrimEnd()));

    // ---------- screen helpers ----------

    private static Cell[] NewLine(int columns, int background = -1)
    {
        var line = new Cell[columns];
        Array.Fill(line, Cell.Blank(background));
        return line;
    }

    private static Cell[][] NewScreen(int columns, int rows)
    {
        var screen = new Cell[rows][];
        for (var i = 0; i < rows; i++) screen[i] = NewLine(columns);
        return screen;
    }

    private void TrimScrollback()
    {
        if (_scrollback.Count > _maxScrollback) _scrollback.RemoveRange(0, _scrollback.Count - _maxScrollback);
    }

    private void ScrollUp(int count)
    {
        for (var n = 0; n < count; n++)
        {
            var removed = _screen[_top];
            if (!IsAlternateScreen && _top == 0 && _bottom == Rows - 1)
            {
                _scrollback.Add(removed);
                TrimScrollback();
            }
            for (var r = _top; r < _bottom; r++) _screen[r] = _screen[r + 1];
            _screen[_bottom] = NewLine(Columns, _bg);
        }
    }

    private void ScrollDown(int count)
    {
        for (var n = 0; n < count; n++)
        {
            for (var r = _bottom; r > _top; r--) _screen[r] = _screen[r - 1];
            _screen[_top] = NewLine(Columns, _bg);
        }
    }

    private void LineFeed()
    {
        if (CursorY == _bottom) ScrollUp(1);
        else if (CursorY < Rows - 1) CursorY++;
    }

    private void ReverseIndex()
    {
        if (CursorY == _top) ScrollDown(1);
        else if (CursorY > 0) CursorY--;
    }

    private void Print(char c)
    {
        if (char.IsLowSurrogate(c)) return;
        if (char.IsHighSurrogate(c)) c = '�';
        if (_pendingWrap)
        {
            if (_autoWrap)
            {
                CursorX = 0;
                LineFeed();
            }
            _pendingWrap = false;
        }
        _screen[CursorY][CursorX] = new Cell { Char = c, Foreground = _fg, Background = _bg, Attributes = _attr };
        if (CursorX >= Columns - 1) _pendingWrap = _autoWrap;
        else CursorX++;
    }

    // ---------- parser ----------

    private void Process(char c)
    {
        switch (_state)
        {
            case State.Ground:
                if (c < 0x20) Control(c);
                else if (c != 0x7F) Print(c);
                break;

            case State.Escape:
                Escape(c);
                break;

            case State.Csi:
                if (c == 0x1B) { _state = State.Escape; break; }
                if (c < 0x20) { Control(c); break; }
                if ((c >= '0' && c <= '9') || c == ';' || c == ':') _csi.Append(c);
                else if (c >= '<' && c <= '?' && _csi.Length == 0 && _csiPrefix == '\0') _csiPrefix = c;
                else if (c >= 0x20 && c <= 0x2F) { /* intermediate bytes (e.g. cursor style) are ignored */ }
                else if (c >= 0x40 && c <= 0x7E) { ExecuteCsi(c); _state = State.Ground; }
                else _state = State.Ground;
                break;

            case State.Osc:
                if (c == 0x07) EndOsc();
                else if (c == 0x1B) _state = State.OscEscape;
                else _osc.Append(c);
                break;

            case State.OscEscape:
                EndOsc();
                break;

            case State.IgnoreString:
                if (c == 0x07) _state = State.Ground;
                else if (c == 0x1B) _state = State.IgnoreStringEscape;
                break;

            case State.IgnoreStringEscape:
                _state = State.Ground;
                break;

            case State.Charset:
                _state = State.Ground;
                break;
        }
    }

    private void Control(char c)
    {
        switch (c)
        {
            case '\b':
                if (CursorX > 0) CursorX--;
                _pendingWrap = false;
                break;
            case '\t':
                CursorX = Math.Min(Columns - 1, (CursorX / 8 + 1) * 8);
                _pendingWrap = false;
                break;
            case '\n':
            case '\v':
            case '\f':
                LineFeed();
                _pendingWrap = false;
                break;
            case '\r':
                CursorX = 0;
                _pendingWrap = false;
                break;
            case (char)0x1B:
                _state = State.Escape;
                break;
        }
    }

    private void Escape(char c)
    {
        _state = State.Ground;
        switch (c)
        {
            case '[':
                _csi.Clear();
                _csiPrefix = '\0';
                _state = State.Csi;
                break;
            case ']':
                _osc.Clear();
                _state = State.Osc;
                break;
            case 'P':
            case '^':
            case '_':
            case 'X':
                _state = State.IgnoreString;
                break;
            case '(':
            case ')':
            case '*':
            case '+':
                _state = State.Charset;
                break;
            case '7': SaveCursor(); break;
            case '8': RestoreCursor(); break;
            case 'D': LineFeed(); break;
            case 'E': CursorX = 0; LineFeed(); break;
            case 'M': ReverseIndex(); break;
            case 'c': FullReset(); break;
            case (char)0x1B: _state = State.Escape; break;
        }
    }

    private void EndOsc()
    {
        _state = State.Ground;
        var text = _osc.ToString();
        var semi = text.IndexOf(';');
        if (semi > 0 && text[..semi] is "0" or "2") TitleChanged?.Invoke(text[(semi + 1)..]);
    }

    private void FullReset()
    {
        _mainScreenWhileAlt = null;
        _screen = NewScreen(Columns, Rows);
        _scrollback.Clear();
        _top = 0;
        _bottom = Rows - 1;
        CursorX = CursorY = 0;
        _fg = _bg = -1;
        _attr = CellAttributes.None;
        _pendingWrap = false;
        _autoWrap = true;
        CursorVisible = true;
        ApplicationCursorKeys = false;
        BracketedPaste = false;
    }

    private void SaveCursor()
    {
        _savedX = CursorX; _savedY = CursorY; _savedFg = _fg; _savedBg = _bg; _savedAttr = _attr;
    }

    private void RestoreCursor()
    {
        CursorX = Math.Clamp(_savedX, 0, Columns - 1);
        CursorY = Math.Clamp(_savedY, 0, Rows - 1);
        _fg = _savedFg; _bg = _savedBg; _attr = _savedAttr;
        _pendingWrap = false;
    }

    private List<int> Params()
    {
        var list = new List<int>();
        if (_csi.Length == 0) return list;
        foreach (var part in _csi.ToString().Split(';'))
            list.Add(int.TryParse(part.Split(':')[0], out var v) ? v : 0);
        return list;
    }

    private static int Get(List<int> p, int index, int fallback) => index < p.Count && p[index] > 0 ? p[index] : fallback;

    private void ExecuteCsi(char final)
    {
        var p = Params();
        _pendingWrap = false;
        switch (final)
        {
            case 'A': CursorY = Math.Max(CursorY >= _top ? _top : 0, CursorY - Get(p, 0, 1)); break;
            case 'B': CursorY = Math.Min(CursorY <= _bottom ? _bottom : Rows - 1, CursorY + Get(p, 0, 1)); break;
            case 'C': CursorX = Math.Min(Columns - 1, CursorX + Get(p, 0, 1)); break;
            case 'D': CursorX = Math.Max(0, CursorX - Get(p, 0, 1)); break;
            case 'E': CursorX = 0; CursorY = Math.Min(Rows - 1, CursorY + Get(p, 0, 1)); break;
            case 'F': CursorX = 0; CursorY = Math.Max(0, CursorY - Get(p, 0, 1)); break;
            case 'G': CursorX = Math.Clamp(Get(p, 0, 1) - 1, 0, Columns - 1); break;
            case 'H':
            case 'f':
                CursorY = Math.Clamp(Get(p, 0, 1) - 1, 0, Rows - 1);
                CursorX = Math.Clamp(Get(p, 1, 1) - 1, 0, Columns - 1);
                break;
            case 'd': CursorY = Math.Clamp(Get(p, 0, 1) - 1, 0, Rows - 1); break;
            case 'J': EraseInDisplay(p.Count > 0 ? p[0] : 0); break;
            case 'K': EraseInLine(p.Count > 0 ? p[0] : 0); break;
            case 'L': if (CursorY >= _top && CursorY <= _bottom) InsertLines(Get(p, 0, 1)); break;
            case 'M': if (CursorY >= _top && CursorY <= _bottom) DeleteLines(Get(p, 0, 1)); break;
            case '@': InsertChars(Get(p, 0, 1)); break;
            case 'P': DeleteChars(Get(p, 0, 1)); break;
            case 'X': EraseChars(Get(p, 0, 1)); break;
            case 'S': ScrollUp(Get(p, 0, 1)); break;
            case 'T': ScrollDown(Get(p, 0, 1)); break;
            case 'm': Sgr(); break;
            case 'r':
            {
                var top = Get(p, 0, 1) - 1;
                var bottom = Get(p, 1, Rows) - 1;
                if (top < bottom && bottom < Rows)
                {
                    _top = top;
                    _bottom = bottom;
                    CursorX = 0;
                    CursorY = 0;
                }
                break;
            }
            case 's': if (_csiPrefix == '\0') SaveCursor(); break;
            case 'u': if (_csiPrefix == '\0') RestoreCursor(); break;
            case 'h': SetMode(p, true); break;
            case 'l': SetMode(p, false); break;
            case 'n':
                if (_csiPrefix == '\0' && p.Count > 0)
                {
                    if (p[0] == 6) Reply?.Invoke(Encoding.ASCII.GetBytes($"\u001b[{CursorY + 1};{CursorX + 1}R"));
                    else if (p[0] == 5) Reply?.Invoke(Encoding.ASCII.GetBytes("\u001b[0n"));
                }
                break;
            case 'c':
                if (_csiPrefix == '>') Reply?.Invoke(Encoding.ASCII.GetBytes("\u001b[>0;0;0c"));
                else if (_csiPrefix == '\0') Reply?.Invoke(Encoding.ASCII.GetBytes("\u001b[?1;2c"));
                break;
        }
    }

    private void SetMode(List<int> p, bool on)
    {
        if (_csiPrefix != '?') return;
        foreach (var mode in p)
        {
            switch (mode)
            {
                case 1: ApplicationCursorKeys = on; break;
                case 7: _autoWrap = on; break;
                case 25: CursorVisible = on; break;
                case 2004: BracketedPaste = on; break;
                case 47:
                case 1047:
                case 1049:
                    if (on) EnterAlternateScreen(mode == 1049);
                    else LeaveAlternateScreen(mode == 1049);
                    break;
            }
        }
    }

    private void EnterAlternateScreen(bool saveCursor)
    {
        if (IsAlternateScreen) return;
        if (saveCursor) SaveCursor();
        _mainScreenWhileAlt = _screen;
        _screen = NewScreen(Columns, Rows);
        _top = 0;
        _bottom = Rows - 1;
        CursorX = CursorY = 0;
    }

    private void LeaveAlternateScreen(bool restoreCursor)
    {
        if (!IsAlternateScreen) return;
        _screen = _mainScreenWhileAlt!;
        _mainScreenWhileAlt = null;
        _top = 0;
        _bottom = Rows - 1;
        if (restoreCursor) RestoreCursor();
    }

    private void EraseInDisplay(int mode)
    {
        switch (mode)
        {
            case 0:
                EraseRange(CursorY, CursorX, Columns - 1);
                for (var r = CursorY + 1; r < Rows; r++) _screen[r] = NewLine(Columns, _bg);
                break;
            case 1:
                for (var r = 0; r < CursorY; r++) _screen[r] = NewLine(Columns, _bg);
                EraseRange(CursorY, 0, CursorX);
                break;
            case 2:
                for (var r = 0; r < Rows; r++) _screen[r] = NewLine(Columns, _bg);
                break;
            case 3:
                _scrollback.Clear();
                break;
        }
    }

    private void EraseInLine(int mode)
    {
        switch (mode)
        {
            case 0: EraseRange(CursorY, CursorX, Columns - 1); break;
            case 1: EraseRange(CursorY, 0, CursorX); break;
            case 2: EraseRange(CursorY, 0, Columns - 1); break;
        }
    }

    private void EraseRange(int row, int fromColumn, int toColumn)
    {
        for (var c = Math.Max(0, fromColumn); c <= Math.Min(toColumn, Columns - 1); c++) _screen[row][c] = Cell.Blank(_bg);
    }

    private void InsertLines(int count)
    {
        count = Math.Min(count, _bottom - CursorY + 1);
        for (var n = 0; n < count; n++)
        {
            for (var r = _bottom; r > CursorY; r--) _screen[r] = _screen[r - 1];
            _screen[CursorY] = NewLine(Columns, _bg);
        }
        CursorX = 0;
    }

    private void DeleteLines(int count)
    {
        count = Math.Min(count, _bottom - CursorY + 1);
        for (var n = 0; n < count; n++)
        {
            for (var r = CursorY; r < _bottom; r++) _screen[r] = _screen[r + 1];
            _screen[_bottom] = NewLine(Columns, _bg);
        }
        CursorX = 0;
    }

    private void InsertChars(int count)
    {
        var line = _screen[CursorY];
        count = Math.Min(count, Columns - CursorX);
        for (var c = Columns - 1; c >= CursorX + count; c--) line[c] = line[c - count];
        for (var c = CursorX; c < CursorX + count; c++) line[c] = Cell.Blank(_bg);
    }

    private void DeleteChars(int count)
    {
        var line = _screen[CursorY];
        count = Math.Min(count, Columns - CursorX);
        for (var c = CursorX; c < Columns - count; c++) line[c] = line[c + count];
        for (var c = Columns - count; c < Columns; c++) line[c] = Cell.Blank(_bg);
    }

    private void EraseChars(int count) => EraseRange(CursorY, CursorX, CursorX + count - 1);

    private void Sgr()
    {
        var tokens = _csi.Length == 0 ? new[] { "0" } : _csi.ToString().Split(';');
        for (var i = 0; i < tokens.Length; i++)
        {
            var token = tokens[i];
            if (token.Contains(':'))
            {
                var sub = token.Split(':').Select(s => int.TryParse(s, out var v) ? v : 0).ToArray();
                if (sub[0] is 38 or 48 && sub.Length >= 3)
                {
                    var color = sub[1] == 5 ? sub[2] : TrueColor(sub[^3], sub[^2], sub[^1]);
                    if (sub[0] == 38) _fg = color; else _bg = color;
                }
                continue;
            }
            var n = int.TryParse(token, out var parsed) ? parsed : 0;
            switch (n)
            {
                case 0: _fg = _bg = -1; _attr = CellAttributes.None; break;
                case 1: _attr |= CellAttributes.Bold; break;
                case 2: _attr |= CellAttributes.Dim; break;
                case 3: _attr |= CellAttributes.Italic; break;
                case 4: _attr |= CellAttributes.Underline; break;
                case 7: _attr |= CellAttributes.Reverse; break;
                case 22: _attr &= ~(CellAttributes.Bold | CellAttributes.Dim); break;
                case 23: _attr &= ~CellAttributes.Italic; break;
                case 24: _attr &= ~CellAttributes.Underline; break;
                case 27: _attr &= ~CellAttributes.Reverse; break;
                case >= 30 and <= 37: _fg = n - 30; break;
                case 39: _fg = -1; break;
                case >= 40 and <= 47: _bg = n - 40; break;
                case 49: _bg = -1; break;
                case >= 90 and <= 97: _fg = n - 90 + 8; break;
                case >= 100 and <= 107: _bg = n - 100 + 8; break;
                case 38:
                case 48:
                {
                    int color = -1;
                    if (i + 2 < tokens.Length && tokens[i + 1] == "5")
                    {
                        color = int.TryParse(tokens[i + 2], out var idx) ? Math.Clamp(idx, 0, 255) : -1;
                        i += 2;
                    }
                    else if (i + 4 < tokens.Length && tokens[i + 1] == "2")
                    {
                        _ = int.TryParse(tokens[i + 2], out var r);
                        _ = int.TryParse(tokens[i + 3], out var g);
                        _ = int.TryParse(tokens[i + 4], out var b);
                        color = TrueColor(r, g, b);
                        i += 4;
                    }
                    if (color != -1) { if (n == 38) _fg = color; else _bg = color; }
                    break;
                }
            }
        }
    }

    private static int TrueColor(int r, int g, int b) => TrueColorFlag | (Math.Clamp(r, 0, 255) << 16) | (Math.Clamp(g, 0, 255) << 8) | Math.Clamp(b, 0, 255);
}
