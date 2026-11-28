using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace ByteGPU.UI;

/// <summary>
/// Timing diagram for clocked levels: one trace per input, and for each output the wanted trace
/// (thick, dim) with yours drawn over it once the run reveals each tick. Wrong ticks are tinted.
/// </summary>
public sealed class WaveformView : Control
{
    const double RowH = 26, LabelW = 70, HeaderH = 20, Pad = 6;

    string[] inNames = [], outNames = [];
    bool[][] ins = [], want = [];
    bool[][]? got;
    int revealed, liveTick = -1;

    public void Set(string[] inputNames, string[] outputNames, bool[][] inputs, bool[][] expected, bool[][]? actual)
    {
        inNames = inputNames;
        outNames = outputNames;
        ins = inputs;
        want = expected;
        got = actual;
        InvalidateMeasure();
        InvalidateVisual();
    }

    /// <summary>Ticks whose results are shown.</summary>
    public int Revealed
    {
        get => revealed;
        set { revealed = value; InvalidateVisual(); }
    }

    /// <summary>The tick the board is on during a run (-1 for none).</summary>
    public int LiveTick
    {
        get => liveTick;
        set { liveTick = value; InvalidateVisual(); }
    }

    static readonly Typeface MonoFace = new(Tokens.Mono, FontStyle.Normal, FontWeight.Medium);
    static readonly IPen GridPen = new Pen(Tokens.BorderSubtle, 1);
    static readonly IPen InputPen = new Pen(Tokens.TextSecondary, 1.5, lineJoin: PenLineJoin.Miter);
    static readonly IPen WantPen = new Pen(Tokens.BorderStrong, 4, lineJoin: PenLineJoin.Miter);
    static readonly IPen GotPen = new Pen(Tokens.Accent, 1.5, lineJoin: PenLineJoin.Miter);
    static readonly IPen WrongPen = new Pen(Tokens.Danger, 1.5, lineJoin: PenLineJoin.Miter);

    static FormattedText Mono(string s, IBrush b, double size) =>
        new(s, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, MonoFace, size, b);

    protected override Size MeasureOverride(Size available) =>
        new(double.IsInfinity(available.Width) ? 320 : available.Width, HeaderH + (inNames.Length + outNames.Length) * RowH + Pad * 3);

    public override void Render(DrawingContext ctx)
    {
        int ticks = ins.Length;
        if (ticks == 0) return;
        double w = (Bounds.Width - LabelW - Pad) / ticks;
        double X(int t) => LabelW + t * w;

        // Tick numbers and faint tick lines
        double bottom = HeaderH + (inNames.Length + outNames.Length) * RowH + Pad;
        for (int t = 0; t <= ticks; t++)
        {
            ctx.DrawLine(GridPen, new Point(X(t), HeaderH - 2), new Point(X(t), bottom));
            if (t < ticks && t % 4 == 0)
                ctx.DrawText(Mono(t.ToString(), Tokens.TextMuted, 9.5), new Point(X(t) + 2, 2));
        }

        // Ticks where your outputs were wrong, tinted across the output rows
        double outTop = HeaderH + inNames.Length * RowH + Pad;
        if (got is not null)
            for (int t = 0; t < Math.Min(revealed, ticks); t++)
                if (!want[t].AsSpan().SequenceEqual(got[t]))
                    ctx.FillRectangle(Tokens.DangerMuted, new Rect(X(t), outTop, w, outNames.Length * RowH));

        double y = HeaderH;
        for (int i = 0; i < inNames.Length; i++, y += RowH)
        {
            Label(ctx, inNames[i], y, Tokens.TextSecondary);
            Trace(ctx, y, ticks, t => ins[t][i], InputPen, X);
        }

        y += Pad;
        ctx.DrawLine(new Pen(Tokens.BorderDefault, 1), new Point(0, y - Pad / 2), new Point(Bounds.Width, y - Pad / 2));
        for (int o = 0; o < outNames.Length; o++, y += RowH)
        {
            Label(ctx, outNames[o], y, Tokens.TextPrimary);
            Trace(ctx, y, ticks, t => want[t][o], WantPen, X);
            if (got is not null && revealed > 0)
            {
                int shown = Math.Min(revealed, ticks);
                Trace(ctx, y, shown, t => got[t][o], GotPen, X);
                for (int t = 0; t < shown; t++)
                    if (got[t][o] != want[t][o])
                        Segment(ctx, y, t, got[t][o], t > 0 ? got[t - 1][o] : got[t][o], WrongPen, X);
            }
        }

        if (liveTick >= 0 && liveTick < ticks)
        {
            double cx = X(liveTick) + w / 2;
            ctx.DrawLine(new Pen(Tokens.TextPrimary, 1), new Point(cx, HeaderH - 2), new Point(cx, bottom));
        }
    }

    static void Label(DrawingContext ctx, string name, double y, IBrush brush)
    {
        var t = Mono(name, brush, 11);
        ctx.DrawText(t, new Point(4, y + (RowH - t.Height) / 2));
    }

    /// <summary>A square wave: high near the top of the row, low near the bottom.</summary>
    static void Trace(DrawingContext ctx, double y, int ticks, Func<int, bool> value, IPen pen, Func<int, double> X)
    {
        for (int t = 0; t < ticks; t++)
            Segment(ctx, y, t, value(t), t > 0 ? value(t - 1) : value(t), pen, X);
    }

    static void Segment(DrawingContext ctx, double y, int t, bool v, bool prev, IPen pen, Func<int, double> X)
    {
        double hi = y + 6, lo = y + RowH - 6;
        double vy = v ? hi : lo;
        ctx.DrawLine(pen, new Point(X(t), vy), new Point(X(t + 1), vy));
        if (v != prev) ctx.DrawLine(pen, new Point(X(t), hi), new Point(X(t), lo));
    }
}
