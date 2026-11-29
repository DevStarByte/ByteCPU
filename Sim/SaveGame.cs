using System.Text.Json;

namespace ByteCPU.Sim;

public sealed class GameSettings
{
    public bool SoundOn { get; set; } = true;
    /// <summary>Effects volume, 0..100.</summary>
    public double Volume { get; set; } = 80;
    /// <summary>Animated dots on live wires.</summary>
    public bool SignalFlow { get; set; } = true;
    /// <summary>Draw wires as straight lines instead of routed PCB traces.</summary>
    public bool StraightWires { get; set; }
    /// <summary>Test playback: 0 normal, 1 fast, 2 instant, 3 slow (numbered by when they were added).</summary>
    public int RunSpeed { get; set; }

    /// <summary>The speeds from slowest to fastest, as stored in <see cref="RunSpeed"/>.</summary>
    public static readonly int[] RunSpeedOrder = [3, 0, 1, 2];
    public bool Fullscreen { get; set; }
    /// <summary>Look for new versions in the background and download them.</summary>
    public bool AutoUpdate { get; set; } = true;
    /// <summary>"en" or "de"; null until first launch picks one from the system language.</summary>
    public string? Language { get; set; }
}

public sealed class SaveGame
{
    public HashSet<string> Completed { get; set; } = [];
    public Dictionary<string, CircuitData> Circuits { get; set; } = [];
    /// <summary>Fewest parts used to solve each level.</summary>
    public Dictionary<string, int> Best { get; set; } = [];
    public GameSettings Settings { get; set; } = new();
    /// <summary>Best profit (payout minus parts cost) made on each delivered contract. Credits are their sum.</summary>
    public Dictionary<string, int> Earnings { get; set; } = [];
    /// <summary>Contract ids currently offered on the random board.</summary>
    public List<string> Board { get; set; } = [];
    /// <summary>Seed and draw counter for the board, so offers survive a restart.</summary>
    public int BoardSeed { get; set; }
    public int BoardDraws { get; set; }
    /// <summary>
    /// The player's company, named when the contract board opens. Shown on the board and in the sidebar;
    /// meant as the player's name in a future ranking.
    /// </summary>
    public string? CompanyName { get; set; }
    /// <summary>
    /// The company's money: starting capital, plus every fee clients paid up front, minus the parts of
    /// every delivery and the fees repaid for jobs given back. Null until it's set up (Career.Migrate).
    /// </summary>
    public int? Cash { get; set; }
    /// <summary>Contracts accepted (fee paid up front) but not delivered yet.</summary>
    public HashSet<string> Accepted { get; set; } = [];
    /// <summary>Chips the player designed in the workshop.</summary>
    public List<CustomChip> CustomChips { get; set; } = [];
    /// <summary>Unlocked achievements and when.</summary>
    public Dictionary<string, DateTime> Achievements { get; set; } = [];
    /// <summary>Counters some achievements track (clock ticks, undos).</summary>
    public Dictionary<string, int> Stats { get; set; } = [];
    /// <summary>Levels solved at least once with nothing but NAND gates.</summary>
    public HashSet<string> NandOnly { get; set; } = [];
    /// <summary>Programming jobs: the program text the player wrote for each.</summary>
    public Dictionary<string, string> Programs { get; set; } = [];
    /// <summary>Lessons whose guide (explanation, tips and quiz) has been worked through.</summary>
    public HashSet<string> GuidesDone { get; set; } = [];

    /// <summary>
    /// Where the save lives. On Windows this must not be %LocalAppData%\ByteCPU: that's the Velopack
    /// install folder, which the installer and uninstaller wipe. Roaming AppData is ours alone.
    /// </summary>
    static readonly string Dir = Path.Combine(
        Environment.GetFolderPath(OperatingSystem.IsWindows()
            ? Environment.SpecialFolder.ApplicationData
            : Environment.SpecialFolder.LocalApplicationData), "ByteCPU");
    static readonly string FilePath = Path.Combine(Dir, "save.json");
    static readonly JsonSerializerOptions Options = new() { WriteIndented = true };

    /// <summary>Where Windows builds kept the save before it moved out of the install folder.</summary>
    static string LegacyFilePath => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ByteCPU", "save.json");

    public static SaveGame Load()
    {
        MigrateLegacySave();
        try
        {
            if (File.Exists(FilePath))
            {
                var save = JsonSerializer.Deserialize<SaveGame>(File.ReadAllText(FilePath), Options) ?? new();
                // A known-good copy from this launch, in case a later write goes wrong.
                File.Copy(FilePath, FilePath + ".bak", overwrite: true);
                return save;
            }
        }
        catch (Exception e)
        {
            Console.Error.WriteLine($"Could not read save file, starting fresh: {e.Message}");
            // Keep the unreadable file aside so the next save doesn't overwrite the player's progress.
            try { File.Copy(FilePath, $"{FilePath}.unreadable-{DateTime.Now:yyyyMMdd-HHmmss}", overwrite: false); }
            catch { }
        }
        return new();
    }

    static void MigrateLegacySave()
    {
        try
        {
            var legacy = LegacyFilePath;
            if (legacy == FilePath || File.Exists(FilePath) || !File.Exists(legacy)) return;
            Directory.CreateDirectory(Dir);
            File.Copy(legacy, FilePath);
        }
        catch (Exception e)
        {
            Console.Error.WriteLine($"Could not move the old save file: {e.Message}");
        }
    }

    public void Save()
    {
        try
        {
            Directory.CreateDirectory(Dir);
            var tmp = FilePath + ".tmp";
            File.WriteAllText(tmp, JsonSerializer.Serialize(this, Options));
            File.Move(tmp, FilePath, overwrite: true);
        }
        catch (Exception e)
        {
            Console.Error.WriteLine($"Could not save: {e.Message}");
        }
    }
}
