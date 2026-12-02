using System.Drawing.Drawing2D;
using System.Drawing.Text;

namespace KeyManager.App;

/// <summary>Vector-quality icons drawn from the Windows icon font (Segoe Fluent Icons / MDL2 Assets).</summary>
public static class Icons
{
    public const char Pgp = '';
    public const char Ssh = '';
    public const char X509 = '';
    public const char Secret = '';
    public const char Lock = '';
    public const char Unlock = '';
    public const char Add = '';
    public const char Delete = '';
    public const char Copy = '';
    public const char Save = '';
    public const char Search = '';
    public const char Edit = '';
    public const char Settings = '';
    public const char Refresh = '';
    public const char Export = '';
    public const char Import = '';
    public const char Info = '';
    public const char Star = '';
    public const char StarFilled = '';
    public const char Eye = '';
    public const char Check = '';
    public const char Warning = '';
    public const char Folder = '';
    public const char List = '';

    private static string? _family;

    private static string Family
    {
        get
        {
            if (_family is not null) return _family;
            using var installed = new InstalledFontCollection();
            var names = installed.Families.Select(f => f.Name).ToHashSet(StringComparer.OrdinalIgnoreCase);
            _family = names.Contains("Segoe Fluent Icons") ? "Segoe Fluent Icons"
                : names.Contains("Segoe MDL2 Assets") ? "Segoe MDL2 Assets"
                : "Segoe UI Symbol";
            return _family;
        }
    }

    /// <summary>Renders one glyph centered in a square bitmap.</summary>
    public static Bitmap Glyph(char glyph, int size, Color color)
    {
        var bitmap = new Bitmap(size, size);
        using var g = Graphics.FromImage(bitmap);
        g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        using var font = new Font(Family, size * 0.78f, GraphicsUnit.Pixel);
        using var brush = new SolidBrush(color);
        using var format = new StringFormat(StringFormat.GenericTypographic)
        {
            Alignment = StringAlignment.Center,
            LineAlignment = StringAlignment.Center,
        };
        g.DrawString(glyph.ToString(), font, brush, new RectangleF(0, 0, size, size + 1), format);
        return bitmap;
    }

    /// <summary>Rounded-square badge with a white glyph — used for key-type icons.</summary>
    public static Bitmap Badge(char glyph, Color fill, int canvasWidth, int canvasHeight, int badgeSize)
    {
        var bitmap = new Bitmap(canvasWidth, canvasHeight);
        using var g = Graphics.FromImage(bitmap);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        var rect = new Rectangle((canvasWidth - badgeSize) / 2, (canvasHeight - badgeSize) / 2, badgeSize, badgeSize);
        var radius = Math.Max(4, badgeSize / 4);
        using var path = RoundedRect(rect, radius);
        using (var brush = new LinearGradientBrush(rect, Lighten(fill, 0.12f), Darken(fill, 0.12f), 90f))
        {
            g.FillPath(brush, path);
        }
        using var icon = Glyph(glyph, (int)(badgeSize * 0.62f), Color.White);
        g.DrawImage(icon, rect.X + (badgeSize - icon.Width) / 2f, rect.Y + (badgeSize - icon.Height) / 2f);
        return bitmap;
    }

    public static GraphicsPath RoundedRect(Rectangle r, int radius)
    {
        var d = radius * 2;
        var path = new GraphicsPath();
        path.AddArc(r.X, r.Y, d, d, 180, 90);
        path.AddArc(r.Right - d - 1, r.Y, d, d, 270, 90);
        path.AddArc(r.Right - d - 1, r.Bottom - d - 1, d, d, 0, 90);
        path.AddArc(r.X, r.Bottom - d - 1, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }

    public static Color Lighten(Color c, float amount) => Color.FromArgb(c.A,
        (int)(c.R + (255 - c.R) * amount), (int)(c.G + (255 - c.G) * amount), (int)(c.B + (255 - c.B) * amount));

    public static Color Darken(Color c, float amount) => Color.FromArgb(c.A,
        (int)(c.R * (1 - amount)), (int)(c.G * (1 - amount)), (int)(c.B * (1 - amount)));
}
