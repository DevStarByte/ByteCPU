using System.Reflection;
using Velopack;
using Velopack.Sources;
using ByteCPU.Sim;

namespace ByteCPU.UI;

/// <summary>
/// Auto-update through Velopack: checks GitHub Releases, downloads a newer version in the background
/// and applies it when the player chooses to restart. Only installed copies can update (not `dotnet run`).
/// </summary>
public static class Updater
{
    const string Repository = "https://github.com/DevStarByte/ByteCPU";

    static UpdateManager? manager;
    static UpdateInfo? pending;
    static bool checking;

    /// <summary>A short, player-facing line about the update state.</summary>
    public static string Status { get; private set; } = "";
    /// <summary>The version that's downloaded and waiting for a restart, if any.</summary>
    public static string? ReadyVersion => pending?.TargetFullRelease.Version.ToString();
    /// <summary>Raised (possibly on a background thread) whenever <see cref="Status"/> changes.</summary>
    public static event Action? Changed;

    public static string CurrentVersion =>
        Manager() is { IsInstalled: true } m && m.CurrentVersion is { } v
            ? v.ToString()
            : typeof(Updater).Assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion.Split('+')[0] ?? "dev";

    public static bool IsInstalled => Manager()?.IsInstalled == true;

    /// <summary>Installed by a package manager (the [devstarbyte] pacman repo), which handles updates itself.</summary>
    public static bool ManagedByPackageManager =>
        AppContext.BaseDirectory.StartsWith("/usr/lib/", StringComparison.Ordinal);

    static UpdateManager? Manager()
    {
        try
        {
            return manager ??= new UpdateManager(Source());
        }
        catch
        {
            return null;
        }
    }

    /// <summary>GitHub Releases, or a local folder when BYTECPU_UPDATE_SOURCE is set (for testing updates).</summary>
    static IUpdateSource Source() =>
        Environment.GetEnvironmentVariable("BYTECPU_UPDATE_SOURCE") is { Length: > 0 } folder
            ? new SimpleFileSource(new DirectoryInfo(folder))
            : new GithubSource(Repository, null, false);

    public static async Task CheckAsync()
    {
        if (checking || pending is not null) return;
        if (ManagedByPackageManager)
        {
            Set(Loc.T("Installed with pacman: updates come with sudo pacman -Syu."));
            return;
        }
        var m = Manager();
        if (m is null || !m.IsInstalled)
        {
            Set(Loc.T("Updates work in copies installed with the ByteCPU installer."));
            return;
        }

        checking = true;
        try
        {
            Set(Loc.T("Checking for updates…"));
            var info = await m.CheckForUpdatesAsync();
            if (info is null)
            {
                Set(Loc.T("You have the latest version."));
                return;
            }
            Set(Loc.F("Downloading version {0}…", info.TargetFullRelease.Version));
            await m.DownloadUpdatesAsync(info);
            pending = info;
            Set(Loc.F("Version {0} is ready. Restart to update.", info.TargetFullRelease.Version));
        }
        catch (Exception e)
        {
            Set(Loc.F("Couldn't check for updates ({0}). Try again later.", e.GetType().Name));
        }
        finally
        {
            checking = false;
        }
    }

    /// <summary>Installs the downloaded version and starts it.</summary>
    public static void RestartToUpdate()
    {
        if (manager is not null && pending is not null)
            manager.ApplyUpdatesAndRestart(pending.TargetFullRelease);
    }

    static void Set(string status)
    {
        Status = status;
        Changed?.Invoke();
    }
}
