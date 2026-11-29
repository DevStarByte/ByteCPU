using Avalonia;
using Avalonia.Media;
using Avalonia.Styling;
using ByteCPU.Sim;

namespace ByteCPU.UI;

/// <summary>
/// Token access for custom-drawn controls. Every value comes from Themes/Tokens.axaml,
/// so the board, table and screen stay in step with the styled controls.
/// </summary>
public static class Tokens
{
    static object Res(string key) =>
        Application.Current!.TryGetResource(key, ThemeVariant.Dark, out var v) && v is not null
            ? v
            : throw new InvalidOperationException($"Missing theme resource '{key}'");

    public static Color GetColor(string key) => (Color)Res(key);
    public static IBrush GetBrush(string key) => (IBrush)Res(key);
    public static FontFamily GetFont(string key) => (FontFamily)Res(key);

    public static readonly IBrush BgBase = GetBrush("BgBase");
    public static readonly IBrush BgSidebar = GetBrush("BgSidebar");
    public static readonly IBrush BgPanel = GetBrush("BgPanel");
    public static readonly IBrush BgRaised = GetBrush("BgRaised");
    public static readonly IBrush BgInput = GetBrush("BgInput");
    public static readonly IBrush BgSelected = GetBrush("BgSelected");
    public static readonly IBrush BorderSubtle = GetBrush("BorderSubtle");
    public static readonly IBrush BorderDefault = GetBrush("BorderDefault");
    public static readonly IBrush BorderStrong = GetBrush("BorderStrong");
    public static readonly IBrush TextPrimary = GetBrush("TextPrimary");
    public static readonly IBrush TextSecondary = GetBrush("TextSecondary");
    public static readonly IBrush TextMuted = GetBrush("TextMuted");
    public static readonly IBrush TextFaint = GetBrush("TextFaint");
    public static readonly IBrush Accent = GetBrush("Accent");
    public static readonly IBrush AccentHover = GetBrush("AccentHover");
    public static readonly IBrush AccentMuted = GetBrush("AccentMuted");
    public static readonly IBrush AccentDim = GetBrush("AccentDim");
    public static readonly IBrush AccentForeground = GetBrush("AccentForeground");
    public static readonly IBrush AccentBlue = GetBrush("AccentBlue");
    public static readonly IBrush Danger = GetBrush("Danger");
    public static readonly IBrush DangerMuted = GetBrush("DangerMuted");
    public static readonly IBrush Warning = GetBrush("Warning");
    public static readonly IBrush Pulse = GetBrush("Pulse");
    public static readonly IBrush CustomPart = GetBrush("CustomPart");
    public static readonly IBrush MemoryPart = GetBrush("MemoryPart");
    public static readonly IBrush WireLow = new SolidColorBrush(GetColor("WireLowColor"));
    public static readonly IBrush WireGlow = new SolidColorBrush(GetColor("WireGlowColor"));
    /// <summary>Wire color tags, indexed by <see cref="Wire.Color"/> minus one.</summary>
    public static readonly Color[] WireTags =
        [GetColor("WarningColor"), GetColor("WireTagGreenColor"), GetColor("CustomPartColor"), GetColor("PulseColor")];
    public static readonly IBrush Scanlines = GetBrush("Scanlines");

    public static readonly FontFamily Display = GetFont("DisplayFont");
    public static readonly FontFamily Ui = GetFont("UiFont");
    public static readonly FontFamily Mono = GetFont("MonoFont");

    public static IBrush Category(ChipCategory c) => c switch
    {
        ChipCategory.Gate => AccentBlue,
        ChipCategory.Arithmetic => Accent,
        ChipCategory.Routing => Warning,
        ChipCategory.Custom => CustomPart,
        ChipCategory.Memory => MemoryPart,
        _ => Pulse,
    };

    /// <summary>Chamfered outline (cut top-left and bottom-right), the shared Byte surface shape.</summary>
    public static StreamGeometry Chamfer(Rect r, double cut)
    {
        var c = Math.Min(cut, Math.Min(r.Width, r.Height) / 3);
        var g = new StreamGeometry();
        using var ctx = g.Open();
        ctx.BeginFigure(new Point(r.X + c, r.Y), true);
        ctx.LineTo(new Point(r.Right, r.Y));
        ctx.LineTo(new Point(r.Right, r.Bottom - c));
        ctx.LineTo(new Point(r.Right - c, r.Bottom));
        ctx.LineTo(new Point(r.X, r.Bottom));
        ctx.LineTo(new Point(r.X, r.Y + c));
        ctx.EndFigure(true);
        return g;
    }
}
