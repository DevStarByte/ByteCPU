using System.Text.Json;

namespace ByteGPU.Sim;

public sealed class GameSettings
{
    public bool SoundOn { get; set; } = true;
    /// <summary>Effects volume, 0..100.</summary>
    public double Volume { get; set; } = 80;
    /// <summary>Animated dots on live wires.</summary>
    public bool SignalFlow { get; set; } = true;
    /// <summary>Draw wires as straight lines instead of routed PCB traces.</summary>
    public bool StraightWires { get; set; }
    /// <summary>Test playback: 0 normal, 1 fast, 2 instant.</summary>
    public int RunSpeed { get; set; }
    public bool Fullscreen { get; set; }
    /// <summary>Look for new versions in the background and download them.</summary>
    public bool AutoUpdate { get; set; } = true;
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
    /// <summary>Chips the player designed in the workshop.</summary>
    public List<CustomChip> CustomChips { get; set; } = [];
    /// <summary>Unlocked achievements and when.</summary>
    public Dictionary<string, DateTime> Achievements { get; set; } = [];
    /// <summary>Counters some achievements track (clock ticks, undos).</summary>
    public Dictionary<string, int> Stats { get; set; } = [];

    static readonly string Dir = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ByteGPU");
    static readonly string FilePath = Path.Combine(Dir, "save.json");
    static readonly JsonSerializerOptions Options = new() { WriteIndented = true };

    public static SaveGame Load()
    {
        try
        {
            if (File.Exists(FilePath))
                return JsonSerializer.Deserialize<SaveGame>(File.ReadAllText(FilePath), Options) ?? new();
        }
        catch (Exception e)
        {
            Console.Error.WriteLine($"Could not read save file, starting fresh: {e.Message}");
        }
        return new();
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
