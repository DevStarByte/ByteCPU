using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace ByteCPU.UI;

/// <summary>
/// ByteCPU mark: a chamfered die with pin rows on all four sides and an ALU in its core (the
/// notched V that schematics use for one), drawn on a 32x32 grid like the ByteOracle eye.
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

        var alu = new StreamGeometry();
        using (var g = alu.Open())
        {
            g.BeginFigure(new Point(10.5, 12.5), false);
            g.LineTo(new Point(14.5, 12.5));
            g.LineTo(new Point(16, 15));
            g.LineTo(new Point(17.5, 12.5));
            g.LineTo(new Point(21.5, 12.5));
            g.LineTo(new Point(19.2, 19.5));
            g.LineTo(new Point(12.8, 19.5));
            g.EndFigure(true);
        }
        // Two operands in, one result out.
        var bus = new Pen(Tokens.Accent, 1.4);
        ctx.DrawLine(bus, new Point(12.5, 10), new Point(12.5, 12.5));
        ctx.DrawLine(bus, new Point(19.5, 10), new Point(19.5, 12.5));
        ctx.DrawLine(bus, new Point(16, 19.5), new Point(16, 22));
        ctx.DrawGeometry(Tokens.AccentDim, new Pen(Tokens.Accent, 1.5, lineJoin: PenLineJoin.Miter), alu);
    }
}
