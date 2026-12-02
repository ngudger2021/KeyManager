using System.Text;
using KeyManager.Core.Terminal;
using Xunit;

namespace KeyManager.Core.Tests;

public class TerminalEmulatorTests
{
    [Fact]
    public void PlainTextAndNewlines()
    {
        var t = new TerminalEmulator(20, 5);
        t.Feed("hello\r\nworld");
        Assert.Equal("hello\nworld\n\n\n", t.ScreenText());
        Assert.Equal(5, t.CursorX);
        Assert.Equal(1, t.CursorY);
    }

    [Fact]
    public void ColorsAreApplied_AndReset()
    {
        var t = new TerminalEmulator(20, 3);
        t.Feed("\u001b[31;1mR\u001b[0mN\u001b[38;5;200mP\u001b[48;2;1;2;3mT");
        var line = t.GetLine(0)!;
        Assert.Equal(1, line[0].Foreground);
        Assert.True(line[0].Attributes.HasFlag(CellAttributes.Bold));
        Assert.Equal(-1, line[1].Foreground);
        Assert.Equal(200, line[2].Foreground);
        Assert.Equal(TerminalEmulator.TrueColorFlag | (1 << 16) | (2 << 8) | 3, line[3].Background);
    }

    [Fact]
    public void CursorMovementAndErase()
    {
        var t = new TerminalEmulator(10, 3);
        t.Feed("abcdef\u001b[1;3H\u001b[K");   // move to col 3, erase to end of line
        Assert.Equal("ab", t.ScreenText().Split('\n')[0]);
        t.Feed("\u001b[2J\u001b[Hx");
        Assert.Equal("x", t.ScreenText().Split('\n')[0]);
    }

    [Fact]
    public void ScrollingPushesLinesIntoScrollback()
    {
        var t = new TerminalEmulator(10, 3);
        t.Feed("1\r\n2\r\n3\r\n4\r\n5");
        Assert.Equal(2, t.ScrollbackCount);
        Assert.Equal('1', t.GetLine(0)![0].Char);
        Assert.Equal("3\n4\n5", t.ScreenText());
    }

    [Fact]
    public void AlternateScreen_RestoresMainScreen()
    {
        var t = new TerminalEmulator(10, 3);
        t.Feed("main");
        t.Feed("\u001b[?1049h");
        Assert.True(t.IsAlternateScreen);
        t.Feed("vim");
        Assert.StartsWith("vim", t.ScreenText());
        t.Feed("\u001b[?1049l");
        Assert.False(t.IsAlternateScreen);
        Assert.StartsWith("main", t.ScreenText());
    }

    [Fact]
    public void CursorPositionQuery_IsAnswered()
    {
        var t = new TerminalEmulator(20, 5);
        byte[]? reply = null;
        t.Reply += r => reply = r;
        t.Feed("ab\r\nc\u001b[6n");
        Assert.Equal("\u001b[2;2R", Encoding.ASCII.GetString(reply!));
    }

    [Fact]
    public void Utf8SplitAcrossChunks_IsDecoded()
    {
        var t = new TerminalEmulator(10, 2);
        var bytes = Encoding.UTF8.GetBytes("é─");
        t.Feed(bytes.AsSpan(0, 1));
        t.Feed(bytes.AsSpan(1));
        Assert.StartsWith("é─", t.ScreenText());
    }

    [Fact]
    public void ScrollRegion_AndApplicationCursorMode()
    {
        var t = new TerminalEmulator(10, 5);
        t.Feed("\u001b[?1h");
        Assert.True(t.ApplicationCursorKeys);
        t.Feed("\u001b[2;4r");   // region rows 2-4
        t.Feed("\u001b[1;1Htop");
        t.Feed("\u001b[2;1Ha\r\nb\r\nc\r\nd");
        Assert.StartsWith("top", t.ScreenText());           // row 1 untouched by scrolling inside the region
        Assert.Equal(0, t.ScrollbackCount);                 // region scrolls do not enter scrollback
    }

    [Fact]
    public void Wrapping_AndResize()
    {
        var t = new TerminalEmulator(5, 3);
        t.Feed("abcdefg");
        Assert.Equal("abcde\nfg\n", t.ScreenText().TrimEnd('\n') + "\n");
        t.Resize(8, 2);
        Assert.Equal(8, t.Columns);
        Assert.Equal(2, t.Rows);
    }

    [Fact]
    public void SelectionText_IsExtracted()
    {
        var t = new TerminalEmulator(20, 3);
        t.Feed("hello world\r\nsecond line");
        Assert.Equal("world\nsecond", t.GetText(0, 6, 1, 5));
    }
}
