using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Avalonia.Media.Imaging;
using ByteGPU.UI;

namespace ByteGPU;

public sealed partial class App : Application
{
    public override void Initialize() => AvaloniaXamlLoader.Load(this);

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var args = desktop.Args ?? [];
            string? Arg(string name) => Array.IndexOf(args, name) is var i and >= 0 && i + 1 < args.Length ? args[i + 1] : null;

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
