using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace ByteGPU.UI;

/// <summary>
/// The target image and the image your shader renders, side by side (8x8 pixels), under CRT scanlines.
/// The pixel for the X/Y currently toggled on the board is outlined on both screens.
/// </summary>
public sealed class ScreenView : Control
{
    public bool[][]? Target { get; set; }
    public bool[][]? Got { get; set; }
    /// <summary>How many pixels of "your" screen are drawn (for the scan-out animation).</summary>
    public int Reveal { get; set; } = 64;
    /// <summary>Pixel index (x + 8y) the board's live inputs point at.</summary>
    public int LivePixel { get; set; } = -1;

    const double Gap = 16, TitleH = 22;
    static readonly IPen WrongPen = new Pen(Tokens.Danger, 1);
    static readonly IPen LivePen = new Pen(Tokens.TextPrimary, 1.5);
    static readonly IBrush Off = Tokens.BgInput;
    static readonly IBrush Glass = new SolidColorBrush(Color.Parse("#05080B"));

    double Cell => Math.Clamp((Bounds.Width - Gap) / 16, 10, 22);

    protected override Size MeasureOverride(Size available)
    {
        double w = double.IsInfinity(available.Width) ? 320 : available.Width;
        double cell = Math.Clamp((w - Gap) / 16, 10, 22);
        return new Size(w, TitleH + cell * 8 + 4);
    }

    public override void Render(DrawingContext ctx)
    {
        if (Target is null) return;
        double cell = Cell, size = cell * 8;
        DrawScreen(ctx, new Point(0, TitleH), cell, Target, null, 64, "Target");
        DrawScreen(ctx, new Point(size + Gap, TitleH), cell, Got, Target, Reveal, "Your GPU");
    }

    void DrawScreen(DrawingContext ctx, Point o, double cell, bool[][]? px, bool[][]? compare, int reveal, string title)
    {
        ctx.DrawText(new FormattedText(title, CultureInfo.InvariantCulture, FlowDirection.LeftToRight,
            new Typeface(Tokens.Display, FontStyle.Normal, FontWeight.SemiBold), 14, Tokens.TextSecondary), new Point(o.X, 0));

        var glass = new Rect(o.X - 2, o.Y - 2, cell * 8 + 4, cell * 8 + 4);
        ctx.DrawRectangle(Glass, new Pen(Tokens.BorderDefault, 1), glass);
        for (int i = 0; i < 64; i++)
        {
            int x = i & 7, y = i >> 3;
            var r = new Rect(o.X + x * cell + 1, o.Y + y * cell + 1, cell - 2, cell - 2);
            if (px is null || i >= reveal)
            {
                ctx.FillRectangle(Off, r);
                continue;
            }
            ctx.FillRectangle(PixelBrush(px[i]), r);
            if (compare is not null && !px[i].AsSpan().SequenceEqual(compare[i]))
                using (ctx.PushOpacity(0.7)) ctx.DrawRectangle(null, WrongPen, r.Deflate(1.5));
        }
        using (ctx.PushOpacity(0.55)) ctx.FillRectangle(Tokens.Scanlines, glass);

        if (LivePixel is >= 0 and < 64)
        {
            int x = LivePixel & 7, y = LivePixel >> 3;
            ctx.DrawRectangle(null, LivePen, new Rect(o.X + x * cell - 0.5, o.Y + y * cell - 0.5, cell + 1, cell + 1));
        }
    }

    static IBrush PixelBrush(bool[] v)
    {
        if (v.Length == 1) return v[0] ? Tokens.Accent : Off;
        byte C(bool b) => b ? (byte)235 : (byte)16;
        return new SolidColorBrush(Color.FromRgb(C(v[0]), C(v[1]), C(v[2])));
    }
}
