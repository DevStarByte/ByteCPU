using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using ByteGPU.Sim;

namespace ByteGPU.UI;

/// <summary>A part's schematic symbol at icon size, stroked in its category colour.</summary>
public sealed class SymbolGlyph : Control
{
    readonly string type;

    public SymbolGlyph(string type)
    {
        this.type = type;
        Width = 24;
        Height = 18;
    }

    public override void Render(DrawingContext ctx)
    {
        var natural = Symbols.BoxSize(type);
        double s = Math.Min(Bounds.Width / natural.Width, Bounds.Height / natural.Height);
        double ox = (Bounds.Width - natural.Width * s) / 2, oy = (Bounds.Height - natural.Height * s) / 2;
        using var _ = ctx.PushTransform(Matrix.CreateScale(s, s) * Matrix.CreateTranslation(ox, oy));
        var pen = new Pen(Tokens.Category(Library.Chips[type].Category), 1.6 / s * 1.1, lineJoin: PenLineJoin.Round);
        Symbols.Draw(ctx, type, new Rect(natural), pen);
    }
}
