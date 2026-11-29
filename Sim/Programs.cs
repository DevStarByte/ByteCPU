namespace ByteCPU.Sim;

/// <summary>
/// What a programming job asks for. Without sensors: the values the accumulator must go through. Repeats
/// of the same value in a row count once, so only the order matters, not how many ticks each value lasts.
/// A job with a <see cref="Cycle"/> wants the <see cref="Intro"/> once and then the cycle over and over;
/// without one, ACC must end on the intro's last value and stay there.
/// <para>
/// With <see cref="Sensors"/> (jobs for CPU core 2): the sensors on the IN port change every
/// <see cref="Segment"/> ticks, and by the end of each stretch the OUT port must show
/// <see cref="Response"/> of what the sensors read.
/// </para>
/// </summary>
public sealed record ProgramJob(int[] Intro, int[] Cycle, int Ticks = 64)
{
    public bool Repeats => Cycle.Length > 0;
    /// <summary>The processor the job runs on: the lesson whose board is used.</summary>
    public string Core { get; init; } = Programs.CoreLevel;
    public int[]? Sensors { get; init; }
    public Func<int, int>? Response { get; init; }
    public int Segment { get; init; } = 24;
    public bool Reactive => Sensors is not null;
    public int RunTicks => Sensors is { } s ? s.Length * Segment : Ticks;

    /// <summary>A job for CPU core 2: react to the sensors.</summary>
    public static ProgramJob React(int[] sensors, Func<int, int> response) =>
        new([], []) { Core = Programs.Core2Level, Sensors = sensors, Response = response };
}

/// <summary>One instruction as the player wrote it, or a reason it can't be read.</summary>
public sealed record AssembledLine(int Address, int Op, int N, string? Error);

/// <summary>
/// The tutorial processor's instruction set, the assembler for the program editor, and running a
/// program on the processor the player built.
/// </summary>
public static class Programs
{
    /// <summary>
    /// Opcodes as the decoders number them. CPU core 1 knows 0 to 7; CPU core 2 adds IN and OUT (8 and 9)
    /// and treats 10 to 15 as NOP.
    /// </summary>
    public static readonly string[] Mnemonics = ["NOP", "LDI", "ADD", "SUB", "AND", "OR", "JMP", "JZ", "IN", "OUT"];
    public const int NOP = 0, LDI = 1, ADD = 2, SUB = 3, AND = 4, OR = 5, JMP = 6, JZ = 7, IN = 8, OUT = 9;
    /// <summary>Program memory: 16 addresses, one instruction each.</summary>
    public const int Size = 16;
    /// <summary>The lessons whose boards are the player's processors.</summary>
    public const string CoreLevel = "p-cpu", Core2Level = "io-cpu";

    /// <summary>An instruction in program memory: the opcode in the low 4 bits, N above it.</summary>
    public static int Encode(int op, int n) => op | n << 4;
    public static int OpOf(int instruction) => instruction & 15;
    public static int NOf(int instruction) => (instruction >> 4) & 15;

    /// <summary>The instructions a core knows: core 1 has no IN or OUT.</summary>
    public static int OpcodesFor(string core) => core == Core2Level ? 10 : 8;

    /// <summary>
    /// Reads the editor's text. Line k is address k; a blank line (or one with only a comment after ;) is a
    /// NOP. Returns the 16 instructions, or the first problem with its line.
    /// </summary>
    public static (int[] Rom, AssembledLine? Error) Assemble(string text, int opcodes = 8)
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
            var line = ParseLine(a, lines[a], opcodes);
            if (line.Error is not null) return (rom, line);
            rom[a] = Encode(line.Op, line.N);
        }
        return (rom, null);
    }

    static string StripComment(string line) => line.Split(';')[0];

    static AssembledLine ParseLine(int address, string raw, int opcodes)
    {
        var parts = StripComment(raw).Split([' ', '\t', ','], StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length == 0) return new(address, NOP, 0, null);
        int op = Array.IndexOf(Mnemonics, parts[0].ToUpperInvariant());
        if (op < 0 || op >= opcodes)
            return new(address, 0, 0, Loc.F("Line {0}: there's no instruction called {1}. The processor knows {2}.", address, parts[0], string.Join(", ", Mnemonics.Take(opcodes))));
        if (op is NOP or IN or OUT)
            return parts.Length == 1 ? new(address, op, 0, null) : new(address, 0, 0, Loc.F("Line {0}: {1} takes no number.", address, Mnemonics[op]));
        if (parts.Length != 2 || !int.TryParse(parts[1], out int n))
            return new(address, 0, 0, Loc.F("Line {0}: {1} needs one number after it, like {1} 3.", address, Mnemonics[op]));
        if (n is < 0 or > 15)
            return new(address, 0, 0, Loc.F("Line {0}: numbers are 4 bits here, 0 to 15.", address));
        return new(address, op, n, null);
    }

    /// <summary>How many instructions the program uses: up to its last line that isn't a NOP.</summary>
    public static int Length(string text, int opcodes = 10)
    {
        var (rom, error) = Assemble(text, opcodes);
        if (error is not null) return 0;
        int last = Array.FindLastIndex(rom, i => i != 0);
        return last + 1;
    }

    /// <summary>What the processor shows before each tick: PC, ACC and the OUT port.</summary>
    public sealed record Trace(int[] Pc, int[] Acc, int[] Out);

    /// <summary>The sensors on the IN port at a tick of a job (0 for jobs without sensors).</summary>
    public static int SensorAt(ProgramJob job, int tick) =>
        job.Sensors is { } s ? s[Math.Min(s.Length - 1, tick / job.Segment)] : 0;

    /// <summary>The reference processor: what a correct CPU core shows on every tick of a job.</summary>
    public static Trace Reference(ProgramJob job, int[] rom)
    {
        int ticks = job.RunTicks;
        var pcs = new int[ticks];
        var accs = new int[ticks];
        var outs = new int[ticks];
        int pc = 0, acc = 0, port = 0;
        for (int t = 0; t < ticks; t++)
        {
            pcs[t] = pc;
            accs[t] = acc;
            outs[t] = port;
            int op = OpOf(rom[pc]), n = NOf(rom[pc]);
            bool zero = acc == 0; // Z is whether ACC is 0 before the instruction runs
            switch (op)
            {
                case LDI: acc = n; break;
                case ADD: acc = (acc + n) & 15; break;
                case SUB: acc = (acc - n) & 15; break;
                case AND: acc &= n; break;
                case OR: acc |= n; break;
                case IN: acc = SensorAt(job, t); break;
                case OUT: port = acc; break;
            }
            pc = op == JMP || op == JZ && zero ? n : (pc + 1) & 15;
        }
        return new Trace(pcs, accs, outs);
    }

    /// <summary>A run of a program on a processor board, tick by tick.</summary>
    public sealed record Run(bool[][] Inputs, bool[][] Outputs, Trace Trace, bool Cycle);

    /// <summary>The processor's input bits for an instruction (and the sensors, on core 2).</summary>
    static bool[] InputsFor(Level core, int instruction, int sensors)
    {
        var bits = new bool[core.InputBits];
        for (int i = 0; i < core.Inputs.Length; i++)
        {
            string name = core.Inputs[i];
            ulong v = name switch
            {
                "N" => (ulong)NOf(instruction),
                "IN" => (ulong)sensors,
                _ when name.StartsWith("OP") => (ulong)((OpOf(instruction) >> (name[2] - '0')) & 1),
                _ => 0,
            };
            Bits.Set(bits, core.InOffset(i), core.InWidth(i), v);
        }
        return bits;
    }

    static int Output(Level core, bool[] outs, string name)
    {
        int i = Array.IndexOf(core.Outputs, name);
        return i < 0 ? 0 : (int)Bits.Get(outs, core.OutOffset(i), core.OutWidth(i));
    }

    /// <summary>
    /// Runs a program on the player's processor (a CPU core lesson's board): on each tick the program
    /// memory reads the address the board's PC shows and hands that instruction to its inputs, and the
    /// sensors of the job's current stretch go to its IN port.
    /// </summary>
    public static Run RunOn(CircuitData board, Level core, ProgramJob job, int[] rom)
    {
        int ticks = job.RunTicks;
        var ins = new bool[ticks][];
        var outs = new bool[ticks][];
        var pcs = new int[ticks];
        var accs = new int[ticks];
        var ports = new int[ticks];
        IReadOnlyDictionary<int, int> state = new Dictionary<int, int>();
        bool cycle = false;
        for (int t = 0; t < ticks; t++)
        {
            // Where is the processor? Read PC first, then fetch the instruction at that address.
            var ev = new Evaluator(board, core, state);
            int pc = Output(core, ev.Run(new bool[core.InputBits]), "PC");
            ins[t] = InputsFor(core, rom[pc & 15], SensorAt(job, t));
            outs[t] = ev.Run(ins[t], evaluateAll: true);
            pcs[t] = Output(core, outs[t], "PC");
            accs[t] = Output(core, outs[t], "ACC");
            ports[t] = Output(core, outs[t], "OUT");
            cycle |= ev.HasCycle;
            state = ev.NextState();
        }
        return new Run(ins, outs, new Trace(pcs, accs, ports), cycle);
    }

    /// <summary>
    /// Sensor jobs: the stretches where the OUT port is wrong at the end (it must show the response to that
    /// stretch's sensors by then). Empty when the job is done.
    /// </summary>
    public static List<int> WrongStretches(ProgramJob job, Trace trace)
    {
        var wrong = new List<int>();
        for (int k = 0; k < job.Sensors!.Length; k++)
        {
            int last = (k + 1) * job.Segment - 1;
            if (trace.Out[last] != job.Response!(job.Sensors[k])) wrong.Add(k);
        }
        return wrong;
    }

    /// <summary>Whether a run does the job.</summary>
    public static bool Passes(ProgramJob job, Trace trace) =>
        job.Reactive ? WrongStretches(job, trace).Count == 0 : Passes(job, trace.Acc);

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
