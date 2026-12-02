using KeyManager.Core.Vault;

namespace KeyManager.App;

/// <summary>Five-segment password strength meter.</summary>
public sealed class StrengthBar : Control
{
    private PasswordRating _rating = PasswordRating.Empty;

    public StrengthBar()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
        Height = 6;
    }

    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    [System.ComponentModel.Browsable(false)]
    public PasswordRating Rating
    {
        get => _rating;
        set
        {
            _rating = value;
            Invalidate();
        }
    }

    public static Color ColorFor(PasswordRating rating) => rating switch
    {
        PasswordRating.VeryWeak => UiTheme.Danger,
        PasswordRating.Weak => Color.FromArgb(232, 128, 64),
        PasswordRating.Fair => UiTheme.Warning,
        PasswordRating.Strong => UiTheme.Success,
        PasswordRating.Excellent => UiTheme.Success,
        _ => UiTheme.Border,
    };

    public static string LabelFor(PasswordRating rating) => rating switch
    {
        PasswordRating.VeryWeak => "Very weak",
        PasswordRating.Weak => "Weak",
        PasswordRating.Fair => "Fair",
        PasswordRating.Strong => "Strong",
        PasswordRating.Excellent => "Excellent",
        _ => "",
    };

    protected override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.Clear(Parent?.BackColor ?? UiTheme.WindowBack);
        const int segments = 5;
        const int gap = 4;
        var width = (Width - gap * (segments - 1)) / (double)segments;
        var filled = (int)_rating;
        using var on = new SolidBrush(ColorFor(_rating));
        using var off = new SolidBrush(UiTheme.Border);
        for (var i = 0; i < segments; i++)
        {
            var rect = new RectangleF((float)(i * (width + gap)), 0, (float)width, Height);
            e.Graphics.FillRectangle(i < filled ? on : off, rect);
        }
    }
}
