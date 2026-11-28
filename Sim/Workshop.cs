namespace ByteGPU.Sim;

/// <summary>A chip the player designed in the workshop.</summary>
public sealed class CustomChip
{
    public string Name { get; set; } = "";
    public string[] Inputs { get; set; } = [];
    public string[] Outputs { get; set; } = [];
    /// <summary>Output bits for every input combination (input 0 is the low bit of the row index).</summary>
    public int[] Table { get; set; } = [];
    /// <summary>Price per part: the total cost of the parts inside.</summary>
    public int Cost { get; set; }
    /// <summary>The board the chip was built on, so it can be edited later.</summary>
    public CircuitData Source { get; set; } = new();
    /// <summary>Other custom chips used inside this one.</summary>
    public List<string> Uses { get; set; } = [];
}

/// <summary>Creating, compiling and registering custom chips.</summary>
public static class Workshop
{
    public const int MaxPins = 8, MaxNameLength = 10, MaxPinLength = 8;

    /// <summary>The editing session for a chip, as a level without tests.</summary>
    public static Level LevelFor(string name, string[] inputs, string[] outputs) => new()
    {
        Id = "workshop:" + name,
        Kind = LevelKind.Workshop,
        Title = name,
        Inputs = inputs,
        Outputs = outputs,
        Description = "Build the inside of your chip. The terminals on the left and right become its pins. "
                    + "When it does what you want, save it: it turns into a part you can use in contracts and the sandbox, "
                    + "priced at what its parts cost.",
    };

    public static Level LevelFor(CustomChip c) => LevelFor(c.Name, c.Inputs, c.Outputs);

    public static void RegisterAll(SaveGame save)
    {
        foreach (var c in save.CustomChips) Register(c);
    }

    public static void Register(CustomChip c)
    {
        var table = c.Table;
        int outs = c.Outputs.Length;
        Library.Chips[c.Name] = new ChipSpec
        {
            Name = c.Name,
            Inputs = c.Inputs,
            Outputs = c.Outputs,
            Category = ChipCategory.Custom,
            Cost = c.Cost,
            Eval = ins =>
            {
                int row = 0;
                for (int i = 0; i < ins.Length; i++) if (ins[i]) row |= 1 << i;
                int bits = row < table.Length ? table[row] : 0;
                var o = new bool[outs];
                for (int i = 0; i < outs; i++) o[i] = ((bits >> i) & 1) == 1;
                return o;
            },
        };
    }

    public static void Unregister(string name) => Library.Chips.Remove(name);

    public static bool IsCustom(string type) => Library.Chips.TryGetValue(type, out var s) && s.Category == ChipCategory.Custom;

    /// <summary>Turns a board into a chip: its truth table, its price and the custom chips it uses.</summary>
    public static (int[] Table, int Cost, List<string> Uses, bool Cycle) Compile(CircuitData board, Level level)
    {
        var ev = new Evaluator(board, level);
        int n = level.Inputs.Length;
        var table = new int[1 << n];
        for (int r = 0; r < table.Length; r++)
        {
            var o = ev.Run(Evaluator.Row(r, n));
            int bits = 0;
            for (int i = 0; i < o.Length; i++) if (o[i]) bits |= 1 << i;
            table[r] = bits;
        }
        var parts = board.Nodes.Where(x => !x.IsIO && Library.Chips.ContainsKey(x.Type)).ToList();
        int cost = parts.Sum(x => Library.Chips[x.Type].Cost);
        var uses = parts.Where(x => IsCustom(x.Type)).Select(x => x.Type).Distinct().ToList();
        return (table, cost, uses, ev.HasCycle);
    }

    /// <summary>Saves a chip from its workshop board, then rebuilds every chip that depends on it.</summary>
    public static string? Save(SaveGame save, Level level, CircuitData board)
    {
        if (board.Nodes.Any(n => !n.IsIO && Library.Chips.TryGetValue(n.Type, out var s) && s.IsStateful))
            return "Chips can't contain memory parts yet. Remove the REG, TOGGLE, HOLD and COUNT2 parts before saving.";
        var (table, cost, uses, cycle) = Compile(board, level);
        if (cycle) return "A trace loops back into its own chain. Remove it before saving.";

        var chip = save.CustomChips.FirstOrDefault(c => c.Name == level.Title);
        if (chip is null)
        {
            chip = new CustomChip { Name = level.Title, Inputs = level.Inputs, Outputs = level.Outputs };
            save.CustomChips.Add(chip);
        }
        chip.Table = table;
        chip.Cost = cost;
        chip.Uses = uses;
        chip.Source = Clone(board);
        Register(chip);
        RebuildDependents(save, chip.Name);
        return null;
    }

    /// <summary>Chips that contain <paramref name="name"/>, directly or through other chips.</summary>
    public static HashSet<string> Dependents(SaveGame save, string name)
    {
        var found = new HashSet<string>();
        var queue = new Queue<string>([name]);
        while (queue.Count > 0)
        {
            var current = queue.Dequeue();
            foreach (var c in save.CustomChips.Where(c => c.Uses.Contains(current)))
                if (found.Add(c.Name)) queue.Enqueue(c.Name);
        }
        return found;
    }

    /// <summary>Recompiles chips built on top of an edited chip, inner chips first.</summary>
    static void RebuildDependents(SaveGame save, string name)
    {
        var pending = Dependents(save, name);
        while (pending.Count > 0)
        {
            var next = save.CustomChips.First(c => pending.Contains(c.Name) && !c.Uses.Any(pending.Contains));
            var (table, cost, uses, _) = Compile(next.Source, LevelFor(next));
            next.Table = table;
            next.Cost = cost;
            next.Uses = uses;
            Register(next);
            pending.Remove(next.Name);
        }
    }

    /// <summary>Custom chips allowed on a board: all of them, except a chip and the chips built from it while it's being edited.</summary>
    public static IEnumerable<string> AvailableFor(SaveGame save, Level level)
    {
        if (level.Kind is not (LevelKind.Contract or LevelKind.Sandbox or LevelKind.Workshop)) return [];
        var excluded = new HashSet<string>();
        if (level.Kind == LevelKind.Workshop)
        {
            excluded.Add(level.Title);
            excluded.UnionWith(Dependents(save, level.Title));
        }
        return save.CustomChips.Select(c => c.Name).Where(n => !excluded.Contains(n));
    }

    public static bool Delete(SaveGame save, string name)
    {
        if (save.CustomChips.Any(c => c.Uses.Contains(name))) return false;
        save.CustomChips.RemoveAll(c => c.Name == name);
        save.Circuits.Remove("workshop:" + name);
        Unregister(name);
        return true;
    }

    /// <summary>Checks a new chip's name and pins. Returns a message for the player, or null when it's fine.</summary>
    public static string? Validate(SaveGame save, string name, string[] inputs, string[] outputs)
    {
        if (name.Length == 0) return "Give the chip a name.";
        if (name.Length > MaxNameLength) return $"Keep the name to {MaxNameLength} characters.";
        if (!name.All(ch => char.IsAsciiLetterOrDigit(ch) || ch is ' ' or '-' or '_')) return "Use letters, digits, spaces, - or _ in the name.";
        if (name is "IN" or "OUT" || Library.Chips.ContainsKey(name)) return $"There's already a part called {name}.";
        if (inputs.Length is 0 or > MaxPins) return $"A chip needs 1 to {MaxPins} inputs.";
        if (outputs.Length is 0 or > MaxPins) return $"A chip needs 1 to {MaxPins} outputs.";
        var all = inputs.Concat(outputs).ToList();
        if (all.Any(p => p.Length is 0 or > MaxPinLength)) return $"Pin names need 1 to {MaxPinLength} characters.";
        if (all.Any(p => !p.All(ch => char.IsAsciiLetterOrDigit(ch) || ch == '_'))) return "Use letters, digits or _ in pin names.";
        if (all.Distinct().Count() != all.Count) return "Every pin needs its own name.";
        return null;
    }

    /// <summary>Splits "a, b cin" into upper-case pin names.</summary>
    public static string[] ParsePins(string text) =>
        text.Split([',', ' ', ';'], StringSplitOptions.RemoveEmptyEntries).Select(p => p.Trim().ToUpperInvariant()).ToArray();

    static CircuitData Clone(CircuitData c) =>
        System.Text.Json.JsonSerializer.Deserialize<CircuitData>(System.Text.Json.JsonSerializer.Serialize(c))!;
}
