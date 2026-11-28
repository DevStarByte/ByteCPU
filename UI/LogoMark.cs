using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace ByteGPU.UI;

/// <summary>
/// ByteGPU mark: a chamfered die with pin rows on all four sides and a lit core,
/// drawn on a 32x32 grid like the ByteOracle eye.
/// </summary>
public sealed class LogoMark : Control
{
    public LogoMark()
    {
        Width = 28;
        Height = 28;
    }

    public override void Render(DrawingContext ctx)
    {
        double s = Math.Min(Bounds.Width, Bounds.Height) / 32;
        using var _ = ctx.PushTransform(Matrix.CreateScale(s, s));

        ctx.DrawGeometry(null, new Pen(Tokens.Accent, 1.8, lineJoin: PenLineJoin.Miter), Tokens.Chamfer(new Rect(7, 7, 18, 18), 5));

        var pins = new Pen(Tokens.AccentBlue, 1.4);
        foreach (var t in new[] { 12.0, 16, 20 })
        {
            ctx.DrawLine(pins, new Point(t, 1.5), new Point(t, 5.5));
            ctx.DrawLine(pins, new Point(t, 26.5), new Point(t, 30.5));
            ctx.DrawLine(pins, new Point(1.5, t), new Point(5.5, t));
            ctx.DrawLine(pins, new Point(26.5, t), new Point(30.5, t));
        }

        ctx.FillRectangle(Tokens.Accent, new Rect(12, 12, 8, 8));
        ctx.FillRectangle(Tokens.BgBase, new Rect(14.5, 14.5, 3, 3));
    }
}
