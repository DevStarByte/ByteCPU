using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Threading;
using ByteGPU.Sim;

namespace ByteGPU.UI;

/// <summary>
/// The target image and the image your shader renders, side by side (8x8 pixels), under CRT scanlines.
/// Animated shaders have several frames (rows are ordered pixel by pixel, then frame by frame); the
/// screens loop through them. The pixel for the X/Y (and frame) toggled on the board is outlined.
/// </summary>
public sealed class ScreenView : Control
{
    public bool[][]? Target { get; set; }
    public bool[][]? Got { get; set; }
    /// <summary>How many pixels (across all frames) of "your" screen are drawn, for the scan-out animation.</summary>
    public int Reveal { get; set; } = 64;
    /// <summary>Row index (x + 8y + 64·frame) the board's live inputs point at.</summary>
    public int LivePixel { get; set; } = -1;
    /// <summary>Draw only the target (the lesson guide's preview), not "your GPU" next to it.</summary>
    public bool TargetOnly { get; init; }

    int frames = 1, frame;
    /// <summary>Number of animation frames (1 for a still image).</summary>
    public int Frames
    {
        get => frames;
        set
        {
            frames = Math.Max(1, value);
            frame = Math.Min(frame, frames - 1);
            UpdateTimer();
            InvalidateVisual();
        }
    }

    /// <summary>The frame on screen. Setting it stops playback until <see cref="Playing"/> is turned back on.</summary>
    public int Frame
    {
        get => frame;
        set
        {
            frame = Math.Clamp(value, 0, frames - 1);
            InvalidateVisual();
        }
    }

    bool playing = true;
    /// <summary>Loop through the frames on their own (paused while a test run drives the frame).</summary>
    public bool Playing
    {
        get => playing;
        set
        {
            playing = value;
            UpdateTimer();
        }
    }

    readonly DispatcherTimer timer = new() { Interval = TimeSpan.FromMilliseconds(380) };

    const double Gap = 16, TitleH = 22;
    static readonly IPen WrongPen = new Pen(Tokens.Danger, 1);
    static readonly IPen LivePen = new Pen(Tokens.TextPrimary, 1.5);
    static readonly IBrush Off = Tokens.BgInput;
    static readonly IBrush Glass = new SolidColorBrush(Color.Parse("#05080B"));

    public ScreenView()
    {
        timer.Tick += (_, _) =>
        {
            frame = (frame + 1) % frames;
            InvalidateVisual();
        };
    }

    void UpdateTimer()
    {
        if (playing && frames > 1 && attached) timer.Start();
        else timer.Stop();
    }

    bool attached;

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        attached = true;
        UpdateTimer();
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        attached = false;
        timer.Stop();
        base.OnDetachedFromVisualTree(e);
    }

    double Cell => CellFor(Bounds.Width);

    double CellFor(double width) => TargetOnly ? Math.Clamp((width - 4) / 8, 10, 22) : Math.Clamp((width - Gap) / 16, 10, 22);

    protected override Size MeasureOverride(Size available)
    {
        double w = double.IsInfinity(available.Width) ? 320 : available.Width;
        double cell = CellFor(w);
        return new Size(w, TitleH + cell * 8 + 4);
    }

    public override void Render(DrawingContext ctx)
    {
        if (Target is null) return;
        double cell = Cell, size = cell * 8;
        string title = frames > 1 ? Loc.F("Target  frame {0}", frame) : Loc.T("Target");
        DrawScreen(ctx, new Point(0, TitleH), cell, Target, null, int.MaxValue, title);
        if (!TargetOnly) DrawScreen(ctx, new Point(size + Gap, TitleH), cell, Got, Target, Reveal, Loc.T("Your GPU"));
    }

    void DrawScreen(DrawingContext ctx, Point o, double cell, bool[][]? px, bool[][]? compare, int reveal, string title)
    {
        ctx.DrawText(new FormattedText(title, CultureInfo.InvariantCulture, FlowDirection.LeftToRight,
            new Typeface(Tokens.Display, FontStyle.Normal, FontWeight.SemiBold), 14, Tokens.TextSecondary), new Point(o.X, 0));

        var glass = new Rect(o.X - 2, o.Y - 2, cell * 8 + 4, cell * 8 + 4);
        ctx.DrawRectangle(Glass, new Pen(Tokens.BorderDefault, 1), glass);
        int baseRow = frame * 64;
        for (int i = 0; i < 64; i++)
        {
            int x = i & 7, y = i >> 3, row = baseRow + i;
            var r = new Rect(o.X + x * cell + 1, o.Y + y * cell + 1, cell - 2, cell - 2);
            if (px is null || row >= reveal || row >= px.Length)
            {
                ctx.FillRectangle(Off, r);
                continue;
            }
            ctx.FillRectangle(PixelBrush(px[row]), r);
            if (compare is not null && !px[row].AsSpan().SequenceEqual(compare[row]))
                using (ctx.PushOpacity(0.7)) ctx.DrawRectangle(null, WrongPen, r.Deflate(1.5));
        }
        using (ctx.PushOpacity(0.55)) ctx.FillRectangle(Tokens.Scanlines, glass);

        if (LivePixel >= baseRow && LivePixel < baseRow + 64)
        {
            int i = LivePixel - baseRow, x = i & 7, y = i >> 3;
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
