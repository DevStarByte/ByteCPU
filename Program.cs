using Avalonia;

namespace ByteGPU;

public static class Program
{
    [STAThread]
    public static void Main(string[] args)
    {
        // Must run first: lets the installer/updater hook install, update and uninstall events.
        Velopack.VelopackApp.Build().Run();
        AppBuilder.Configure<App>()
            .UsePlatformDetect()
            .WithInterFont()
            .LogToTrace()
            .StartWithClassicDesktopLifetime(args);
    }
}
