namespace ByteCPU.Sim;

/// <summary>
/// What a programming job asks for: the values the accumulator must go through. Repeats of the same value
/// in a row count once, so only the order matters, not how many ticks each value lasts. A job with a
/// <see cref="Cycle"/> wants the <see cref="Intro"/> once and then the cycle over and over; without one,
/// ACC must end on the intro's last value and stay there.
/// </summary>
public sealed record ProgramJob(int[] Intro, int[] Cycle, int Ticks = 64)
{
    public bool Repeats => Cycle.Length > 0;
}

/// <summary>One instruction as the player wrote it, or a reason it can't be read.</summary>
public sealed record AssembledLine(int Address, int Op, int N, string? Error);

/// <summary>
/// The tutorial processor's instruction set, the assembler for the program editor, and running a
/// program on the processor the player built.
/// </summary>
public static class Programs
{
    /// <summary>Opcodes 0 to 7, as the decoder numbers them.</summary>
    public static readonly string[] Mnemonics = ["NOP", "LDI", "ADD", "SUB", "AND", "OR", "JMP", "JZ"];
    public const int NOP = 0, LDI = 1, ADD = 2, SUB = 3, AND = 4, OR = 5, JMP = 6, JZ = 7;
    /// <summary>Program memory: 16 addresses, one instruction each.</summary>
    public const int Size = 16;
    /// <summary>The lesson whose board is the player's processor.</summary>
    public const string CoreLevel = "p-cpu";

    /// <summary>An instruction as the processor's inputs see it: OP2..OP0 then N3..N0 (7 bits).</summary>
    public static int Encode(int op, int n) => op | n << 3;

    /// <summary>
    /// Reads the editor's text. Line k is address k; a blank line (or one with only a comment after ;) is a
    /// NOP. Returns the 16 instructions, or the first problem with its line.
    /// </summary>
    public static (int[] Rom, AssembledLine? Error) Assemble(string text)
    {
        var rom = new int[Size];
        var lines = text.Replace("\r", "").Split('\n');
        // Trailing blank lines don't use up program memory.
        int count = lines.Length;
        while (count > 0 && StripComment(lines[count - 1]).Trim().Length == 0) count--;
        if (count > Size)
            return (rom, new AssembledLine(Size, 0, 0, Loc.F("The program memory holds {0} instructions, one per line.", Size)));
        for (int a = 0; a < count; a++)
        {
            var line = ParseLine(a, lines[a]);
            if (line.Error is not null) return (rom, line);
            rom[a] = Encode(line.Op, line.N);
        }
        return (rom, null);
    }

    static string StripComment(string line) => line.Split(';')[0];

    static AssembledLine ParseLine(int address, string raw)
    {
        var parts = StripComment(raw).Split([' ', '\t', ','], StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length == 0) return new(address, NOP, 0, null);
        int op = Array.IndexOf(Mnemonics, parts[0].ToUpperInvariant());
        if (op < 0)
            return new(address, 0, 0, Loc.F("Line {0}: there's no instruction called {1}. The processor knows {2}.", address, parts[0], string.Join(", ", Mnemonics)));
        if (op == NOP)
            return parts.Length == 1 ? new(address, NOP, 0, null) : new(address, 0, 0, Loc.F("Line {0}: NOP takes no number.", address));
        if (parts.Length != 2 || !int.TryParse(parts[1], out int n))
            return new(address, 0, 0, Loc.F("Line {0}: {1} needs one number after it, like {1} 3.", address, Mnemonics[op]));
        if (n is < 0 or > 15)
            return new(address, 0, 0, Loc.F("Line {0}: numbers are 4 bits here, 0 to 15.", address));
        return new(address, op, n, null);
    }

    /// <summary>How many instructions the program uses: up to its last line that isn't a NOP.</summary>
    public static int Length(string text)
    {
        var (rom, error) = Assemble(text);
        if (error is not null) return 0;
        int last = Array.FindLastIndex(rom, i => i != 0);
        return last + 1;
    }

    /// <summary>The reference processor: PC and ACC before each tick, for a program.</summary>
    public static (int[] Pc, int[] Acc) Reference(int[] rom, int ticks)
    {
        var pcs = new int[ticks];
        var accs = new int[ticks];
        int pc = 0, acc = 0;
        for (int t = 0; t < ticks; t++)
        {
            pcs[t] = pc;
            accs[t] = acc;
            int op = rom[pc] & 7, n = rom[pc] >> 3;
            bool zero = acc == 0; // Z is whether ACC is 0 before the instruction runs
            switch (op)
            {
                case LDI: acc = n; break;
                case ADD: acc = (acc + n) & 15; break;
                case SUB: acc = (acc - n) & 15; break;
                case AND: acc &= n; break;
                case OR: acc |= n; break;
            }
            pc = op == JMP || op == JZ && zero ? n : (pc + 1) & 15;
        }
        return (pcs, accs);
    }

    /// <summary>A run of a program on a processor board, tick by tick.</summary>
    public sealed record Run(bool[][] Inputs, bool[][] Outputs, int[] Pc, int[] Acc, bool Cycle);

    /// <summary>
    /// Runs a program on the player's processor (the CPU core lesson's board): on each tick the program
    /// memory reads the address the board's PC shows and hands that instruction to its inputs.
    /// </summary>
    public static Run RunOn(CircuitData board, Level core, int[] rom, int ticks)
    {
        var ins = new bool[ticks][];
        var outs = new bool[ticks][];
        var pcs = new int[ticks];
        var accs = new int[ticks];
        IReadOnlyDictionary<int, int> state = new Dictionary<int, int>();
        bool cycle = false;
        for (int t = 0; t < ticks; t++)
        {
            // Where is the processor? Read PC first, then fetch the instruction at that address.
            var ev = new Evaluator(board, core, state);
            int pc = (int)Bits.Get(ev.Run(new bool[core.InputBits]), 0, 4);
            ins[t] = Evaluator.Row(rom[pc & 15], core.InputBits);
            outs[t] = ev.Run(ins[t], evaluateAll: true);
            pcs[t] = (int)Bits.Get(outs[t], 0, 4);
            accs[t] = (int)Bits.Get(outs[t], 4, 4);
            cycle |= ev.HasCycle;
            state = ev.NextState();
        }
        return new Run(ins, outs, pcs, accs, cycle);
    }

    /// <summary>The values ACC went through, with repeats in a row counted once.</summary>
    public static List<int> Collapse(IEnumerable<int> values)
    {
        var list = new List<int>();
        foreach (int v in values)
            if (list.Count == 0 || list[^1] != v) list.Add(v);
        return list;
    }

    /// <summary>The values a job wants, as long as <paramref name="length"/> (a cycle repeats to fill it).</summary>
    public static List<int> Wanted(ProgramJob job, int length)
    {
        var list = new List<int>(job.Intro);
        while (job.Repeats && list.Count < length) list.Add(job.Cycle[(list.Count - job.Intro.Length) % job.Cycle.Length]);
        return list;
    }

    /// <summary>
    /// Whether a run does the job: ACC goes through exactly the wanted values. A repeating job must show
    /// its cycle at least twice within the ticks.
    /// </summary>
    public static bool Passes(ProgramJob job, IReadOnlyList<int> acc)
    {
        var got = Collapse(acc);
        if (!job.Repeats) return got.SequenceEqual(job.Intro);
        if (got.Count < job.Intro.Length + 2 * job.Cycle.Length) return false;
        return got.SequenceEqual(Wanted(job, got.Count));
    }

    /// <summary>Where a run first goes wrong: the index into the collapsed values, or -1.</summary>
    public static int FirstMismatch(ProgramJob job, IReadOnlyList<int> acc)
    {
        var got = Collapse(acc);
        var want = Wanted(job, Math.Max(got.Count, job.Intro.Length + (job.Repeats ? 2 * job.Cycle.Length : 0)));
        for (int i = 0; i < Math.Max(got.Count, want.Count); i++)
            if (i >= got.Count || i >= want.Count || got[i] != want[i]) return i;
        return -1;
    }
}
