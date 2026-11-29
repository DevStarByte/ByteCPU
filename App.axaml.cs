using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Avalonia.Media.Imaging;
using ByteCPU.UI;

namespace ByteCPU;

public sealed partial class App : Application
{
    /// <summary>Developer aid: renders the app icon (the logo on a dark tile) to a PNG.</summary>
    static void RenderIcon(string path, int size)
    {
        var tile = new Avalonia.Controls.Border
        {
            Width = size,
            Height = size,
            Background = Tokens.BgBase,
            BorderBrush = Tokens.BorderStrong,
            BorderThickness = new Thickness(Math.Max(1, size / 64.0)),
            CornerRadius = new CornerRadius(size * 0.22),
            Child = new LogoMark { Width = size * 0.66, Height = size * 0.66 },
        };
        tile.Measure(new Size(size, size));
        tile.Arrange(new Rect(0, 0, size, size));
        using var bmp = new RenderTargetBitmap(new PixelSize(size, size));
        bmp.Render(tile);
        bmp.Save(path);
    }

    public override void Initialize() => AvaloniaXamlLoader.Load(this);

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var args = desktop.Args ?? [];
            string? Arg(string name) => Array.IndexOf(args, name) is var i and >= 0 && i + 1 < args.Length ? args[i + 1] : null;

            if (Arg("--render-icon") is { } iconPath)
            {
                RenderIcon(iconPath, int.TryParse(Arg("--size"), out var px) ? px : 512);
                // Quit once the main loop runs: shutting down before it starts throws.
                Avalonia.Threading.Dispatcher.UIThread.Post(() => desktop.Shutdown());
                base.OnFrameworkInitializationCompleted();
                return;
            }
            Sound.Init();
            var window = new MainWindow(Arg("--level"));
            desktop.MainWindow = window;
            if (args.Contains("--autorun")) window.Opened += (_, _) => window.StartTests();
            if (Arg("--show") is { } show) window.Opened += (_, _) => window.DevShow(show);

            // Developer aid: render the window to a PNG and quit (captures only this window).
            if (Arg("--screenshot") is { } path)
            {
                window.Opened += async (_, _) =>
                {
                    await Task.Delay(int.TryParse(Arg("--delay"), out var ms) ? ms : 1500);
                    var size = new PixelSize((int)window.Bounds.Width, (int)window.Bounds.Height);
                    using var bmp = new RenderTargetBitmap(size);
                    bmp.Render(window);
                    bmp.Save(path, quality: null);
                    desktop.Shutdown();
                };
            }
        }
        base.OnFrameworkInitializationCompleted();
    }
}
