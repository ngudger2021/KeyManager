using System.Drawing.Drawing2D;

namespace KeyManager.App;

/// <summary>The application icon: a blue rounded tile with a key glyph (rendered, no binary resource needed at runtime).</summary>
public static class AppIcon
{
    private static Icon? _icon;

    public static Icon Get()
    {
        if (_icon is not null) return _icon;
        using var bitmap = Render(64);
        _icon = Icon.FromHandle(bitmap.GetHicon());
        return _icon;
    }

    public static Bitmap Render(int size)
    {
        var bitmap = new Bitmap(size, size);
        using var g = Graphics.FromImage(bitmap);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        var inset = Math.Max(1, size / 16);
        var rect = new Rectangle(inset, inset, size - inset * 2, size - inset * 2);
        using var path = Icons.RoundedRect(rect, size / 5);
        using (var brush = new LinearGradientBrush(rect, Color.FromArgb(86, 150, 255), Color.FromArgb(34, 92, 214), 90f))
        {
            g.FillPath(brush, path);
        }
        using var glyph = Icons.Glyph(Icons.Secret, (int)(size * 0.58f), Color.White);
        g.DrawImage(glyph, (size - glyph.Width) / 2f, (size - glyph.Height) / 2f);
        return bitmap;
    }

    /// <summary>Writes a multi-resolution .ico (PNG-compressed entries). Used by the build tooling, not at runtime.</summary>
    public static void SaveIco(string path)
    {
        var sizes = new[] { 16, 24, 32, 48, 64, 128, 256 };
        var images = sizes.Select(s =>
        {
            using var bmp = Render(s);
            using var ms = new MemoryStream();
            bmp.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
            return ms.ToArray();
        }).ToList();

        using var stream = File.Create(path);
        using var w = new BinaryWriter(stream);
        w.Write((short)0);
        w.Write((short)1);
        w.Write((short)sizes.Length);
        var offset = 6 + 16 * sizes.Length;
        for (var i = 0; i < sizes.Length; i++)
        {
            w.Write((byte)(sizes[i] >= 256 ? 0 : sizes[i]));
            w.Write((byte)(sizes[i] >= 256 ? 0 : sizes[i]));
            w.Write((byte)0);
            w.Write((byte)0);
            w.Write((short)1);
            w.Write((short)32);
            w.Write(images[i].Length);
            w.Write(offset);
            offset += images[i].Length;
        }
        foreach (var image in images) w.Write(image);
    }
}
