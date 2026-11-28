using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace ByteGPU.UI;

/// <summary>
/// Every input combination with the wanted and actual outputs. The row matching the
/// inputs currently toggled on the board is highlighted; failing rows are tinted.
/// </summary>
public sealed class TruthTable : Control
{
    const double RowH = 20, HeaderH = 40, Pad = 10;

    string[] inputs = [], outputs = [];
    bool[][] ins = [], want = [], got = [];
    int liveRow = -1;

    public void Set(string[] inputNames, string[] outputNames, bool[][] inRows, bool[][] wanted, bool[][] actual)
    {
        inputs = inputNames;
        outputs = outputNames;
        ins = inRows;
        want = wanted;
        got = actual;
        InvalidateMeasure();
        InvalidateVisual();
    }

    /// <summary>Rows whose results are shown. Results stay hidden until tests run.</summary>
    public int Revealed
    {
        get => revealed;
        set { revealed = value; InvalidateVisual(); }
    }
    int revealed;

    public int LiveRow
    {
        get => liveRow;
        set { liveRow = value; InvalidateVisual(); }
    }

    static readonly Typeface MonoFace = new(Tokens.Mono, FontStyle.Normal, FontWeight.Medium);
    static readonly Typeface UiFace = new(Tokens.Ui);

    static FormattedText Mono(string s, IBrush b, double size = 12) =>
        new(s, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, MonoFace, size, b);

    static FormattedText Ui(string s, IBrush b) =>
        new(s, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, UiFace, 11, b);

    static double ColW(string name) => Math.Max(22, name.Length * 6.9 + 12);

    const double Gap = 18, MarkW = 24;

    /// <summary>Width the table needs at full size.</summary>
    public static double NaturalWidth(string[] inputs, string[] outputs) =>
        Pad + inputs.Sum(ColW) + Gap + 2 * outputs.Sum(ColW) + Gap + MarkW;

    /// <summary>Shrink factor when the table is wider than the space it gets.</summary>
    double Fit(double width) => Math.Min(1, width / NaturalWidth(inputs, outputs));

    protected override Size MeasureOverride(Size available)
    {
        double w = double.IsInfinity(available.Width) ? 320 : available.Width;
        return new Size(w, (HeaderH + ins.Length * RowH + Pad) * Fit(w));
    }

    public override void Render(DrawingContext ctx)
    {
        if (ins.Length == 0) return;
        double fit = Fit(Bounds.Width);
        using var _ = ctx.PushTransform(Matrix.CreateScale(fit, fit));
        double width = Bounds.Width / fit;
        double gap = Gap;

        // Column x positions: inputs | wanted | yours | mark
        var xs = new List<double>();
        double x = Pad;
        double inStart = x;
        foreach (var n in inputs) { xs.Add(x); x += ColW(n); }
        double wantStart = x + gap;
        x = wantStart;
        foreach (var n in outputs) { xs.Add(x); x += ColW(n); }
        double gotStart = x + gap;
        x = gotStart;
        foreach (var n in outputs) { xs.Add(x); x += ColW(n); }
        double markX = x + 6;

        // Group labels and column names
        ctx.DrawText(Ui("Inputs", Tokens.TextMuted), new Point(inStart, 2));
        ctx.DrawText(Ui("Wanted", Tokens.TextMuted), new Point(wantStart, 2));
        ctx.DrawText(Ui("Yours", Tokens.TextMuted), new Point(gotStart, 2));
        var names = inputs.Concat(outputs).Concat(outputs).ToArray();
        for (int i = 0; i < names.Length; i++)
            ctx.DrawText(Mono(names[i], Tokens.TextSecondary, 11), new Point(xs[i], 18));
        ctx.FillRectangle(Tokens.BorderDefault, new Rect(0, HeaderH - 3, width, 1));

        var sep = new Pen(Tokens.BorderSubtle, 1);
        ctx.DrawLine(sep, new Point(wantStart - gap / 2, 18), new Point(wantStart - gap / 2, HeaderH + ins.Length * RowH));
        ctx.DrawLine(sep, new Point(gotStart - gap / 2, 18), new Point(gotStart - gap / 2, HeaderH + ins.Length * RowH));

        for (int r = 0; r < ins.Length; r++)
        {
            double y = HeaderH + r * RowH;
            bool shown = r < revealed;
            bool pass = !shown || want[r].AsSpan().SequenceEqual(got[r]);
            var row = new Rect(0, y, width, RowH);
            if (r == liveRow)
            {
                ctx.FillRectangle(Tokens.BgSelected, row);
                ctx.FillRectangle(Tokens.Accent, new Rect(0, y, 2, RowH));
            }
            else if (!pass) ctx.FillRectangle(Tokens.DangerMuted, row);

            var cells = ins[r].Concat(want[r]).Concat(got[r]).ToArray();
            for (int i = 0; i < cells.Length; i++)
            {
                bool isGot = i >= inputs.Length + outputs.Length;
                if (isGot && !shown)
                {
                    ctx.DrawText(Mono("·", Tokens.TextFaint), new Point(xs[i], y + 2));
                    continue;
                }
                IBrush b = cells[i]
                    ? (isGot && !pass ? Tokens.Danger : Tokens.Accent)
                    : (isGot && !pass ? Tokens.Danger : Tokens.TextFaint);
                ctx.DrawText(Mono(cells[i] ? "1" : "0", b), new Point(xs[i], y + 2));
            }
            if (shown) ctx.DrawText(Mono(pass ? "✓" : "✗", pass ? Tokens.Accent : Tokens.Danger), new Point(markX, y + 2));
        }
    }
}
