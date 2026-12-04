namespace ByteCPU.Sim;

/// <summary>All chip types and the campaign levels.</summary>
public static class Library
{
    static bool Bit(int v, int b) => ((v >> b) & 1) == 1;

    public static readonly Dictionary<string, ChipSpec> Chips = new ChipSpec[]
    {
        new() { Name = "NAND", Summary = "Y is 0 only when A and B are both 1, otherwise 1. \"Not AND\": every other gate can be built from NANDs.", Cost = 2, Inputs = ["A", "B"], Outputs = ["Y"], Eval = i => [!(i[0] && i[1])], Category = ChipCategory.Gate, IsGate = true },
        new() { Name = "NOT", Summary = "Flips the signal: Y is 1 when A is 0, and 0 when A is 1.", Cost = 2,  Inputs = ["A"], Outputs = ["Y"], Eval = i => [!i[0]], Category = ChipCategory.Gate, IsGate = true },
        new() { Name = "AND", Summary = "Y is 1 only when A and B are both 1.", Cost = 3,  Inputs = ["A", "B"], Outputs = ["Y"], Eval = i => [i[0] && i[1]], Category = ChipCategory.Gate, IsGate = true },
        new() { Name = "OR", Summary = "Y is 1 when A or B (or both) is 1.", Cost = 3,   Inputs = ["A", "B"], Outputs = ["Y"], Eval = i => [i[0] || i[1]], Category = ChipCategory.Gate, IsGate = true },
        new() { Name = "NOR", Summary = "Y is 1 only when A and B are both 0. \"Not OR\": like NAND, every other gate can be built from NORs.", Cost = 4, Inputs = ["A", "B"], Outputs = ["Y"], Eval = i => [!(i[0] || i[1])], Category = ChipCategory.Gate, IsGate = true },
        new() { Name = "XOR", Summary = "Y is 1 when A and B differ, 0 when they are the same.", Cost = 4,  Inputs = ["A", "B"], Outputs = ["Y"], Eval = i => [i[0] ^ i[1]], Category = ChipCategory.Gate, IsGate = true },
        new() { Name = "XNOR", Summary = "Y is 1 when A and B are the same, 0 when they differ. An equality check for one bit.", Cost = 5, Inputs = ["A", "B"], Outputs = ["Y"], Eval = i => [i[0] == i[1]], Category = ChipCategory.Gate, IsGate = true },
        new() { Name = "HALF ADD", Summary = "Adds two bits. SUM is the low bit of A + B, CARRY is 1 when both are 1 (1 + 1 = 10 in binary).", Cost = 6, Inputs = ["A", "B"], Outputs = ["SUM", "CARRY"], Eval = i => [i[0] ^ i[1], i[0] && i[1]], Category = ChipCategory.Arithmetic },
        new() { Name = "FULL ADD", Summary = "Adds three bits: A + B + CIN. SUM is the low bit, COUT the carry into the next column.", Cost = 9, Inputs = ["A", "B", "CIN"], Outputs = ["SUM", "COUT"],
                Eval = i => { int s = (i[0] ? 1 : 0) + (i[1] ? 1 : 0) + (i[2] ? 1 : 0); return [Bit(s, 0), Bit(s, 1)]; }, Category = ChipCategory.Arithmetic },
        new() { Name = "MUX", Summary = "A switch: OUT follows A when SEL is 0, and B when SEL is 1.", Cost = 6, Inputs = ["SEL", "A", "B"], Outputs = ["OUT"], Eval = i => [i[0] ? i[2] : i[1]], Category = ChipCategory.Routing },
        new() { Name = "ADD2", Summary = "Adds two 2-bit numbers (0 to 3 each). A0 and B0 are the low bits; S2 S1 S0 is the sum (0 to 6).", Cost = 14, Inputs = ["A0", "A1", "B0", "B1"], Outputs = ["S0", "S1", "S2"],
                Eval = i => { int s = (i[0] ? 1 : 0) + (i[1] ? 2 : 0) + (i[2] ? 1 : 0) + (i[3] ? 2 : 0); return [Bit(s, 0), Bit(s, 1), Bit(s, 2)]; }, Category = ChipCategory.Arithmetic },
        new() { Name = "EQ3", Summary = "EQ is 1 when the 3-bit numbers A and B are equal.", Cost = 12, Inputs = ["A0", "A1", "A2", "B0", "B1", "B2"], Outputs = ["EQ"],
                Eval = i => [i[0] == i[3] && i[1] == i[4] && i[2] == i[5]], Category = ChipCategory.Routing },

        // Buses: splitting a 4-bit bus into its wires and joining wires into a bus. They're only wiring, so they're free.
        // A steady 1, for an input that should always be on (an unwired input already reads 0). Free, like a wire.
        new() { Name = "HIGH", Summary = "Always 1. Wire it to an input that should stay on, like a LOAD that stores on every tick. An input with nothing wired to it reads 0.", Cost = 0,
                Inputs = [], Outputs = ["Y"], Eval = _ => [true], Category = ChipCategory.Routing },
        new() { Name = "SPLIT4", Summary = "Splits a 4-bit bus into its four wires: B0 is the low bit (worth 1), B3 the high bit (worth 8).", Cost = 0,
                Inputs = ["IN"], InWidths = [4], Outputs = Pins("B", 4), Eval = i => i, Category = ChipCategory.Routing },
        new() { Name = "JOIN4", Summary = "Joins four wires into a 4-bit bus: B0 is the low bit (worth 1), B3 the high bit (worth 8).", Cost = 0,
                Inputs = Pins("B", 4), Outputs = ["OUT"], OutWidths = [4], Eval = i => i, Category = ChipCategory.Routing },

        // The processor's parts: 4-bit arithmetic, the ALU and instruction decoding.
        new() { Name = "ADD4", Summary = "Adds two 4-bit numbers plus a carry in: S is the low four bits of A + B + CIN, COUT the carry out.", Cost = 36,
                Inputs = ["A", "B", "CIN"], InWidths = [4, 4, 1], Outputs = ["S", "COUT"], OutWidths = [4, 1],
                Eval = i => B4(N(i, 0, 4) + N(i, 4, 4) + (i[8] ? 1 : 0), 5), Category = ChipCategory.Arithmetic },
        new() { Name = "INC4", Summary = "Adds 1 to a 4-bit number. C is 1 when it wraps from 15 back to 0.", Cost = 24,
                Inputs = ["A"], InWidths = [4], Outputs = ["S", "C"], OutWidths = [4, 1], Eval = i => B4(N(i, 0, 4) + 1, 5), Category = ChipCategory.Arithmetic },
        new() { Name = "ADDSUB4", Summary = "Adds B to A when SUB is 0 and subtracts it when SUB is 1 (results wrap around). C is the adder's carry: when subtracting, 1 means A was at least B.", Cost = 52,
                Inputs = ["A", "B", "SUB"], InWidths = [4, 4, 1], Outputs = ["S", "C"], OutWidths = [4, 1],
                Eval = i => { int r = Alu(i[8] ? 1 : 0, N(i, 0, 4), N(i, 4, 4), out bool c); return [.. B4(r, 4), c]; }, Category = ChipCategory.Arithmetic },
        new() { Name = "ZERO4", Summary = "Z is 1 when all four bits of A are 0.", Cost = 10,
                Inputs = ["A"], InWidths = [4], Outputs = ["Z"], Eval = i => [N(i, 0, 4) == 0], Category = ChipCategory.Routing },
        new() { Name = "MUX4", Summary = "A 4-bit switch: O follows A when SEL is 0, and B when SEL is 1.", Cost = 24,
                Inputs = ["SEL", "A", "B"], InWidths = [1, 4, 4], Outputs = ["O"], OutWidths = [4],
                Eval = i => B4(i[0] ? N(i, 5, 4) : N(i, 1, 4), 4), Category = ChipCategory.Routing },
        new() { Name = "ALU4", Summary = "The arithmetic logic unit. F1 F0 picks the operation: 00 A + B, 01 A − B, 10 A AND B, 11 A OR B. C is the carry, Z is 1 when the result is 0.", Cost = 120,
                Inputs = ["F0", "F1", "A", "B"], InWidths = [1, 1, 4, 4], Outputs = ["R", "C", "Z"], OutWidths = [4, 1, 1],
                Eval = i => { int r = Alu(N(i, 0, 2), N(i, 2, 4), N(i, 6, 4), out bool c); return [.. B4(r, 4), c, r == 0]; }, Category = ChipCategory.Arithmetic },
        new() { Name = "DECODE", Summary = "The instruction decoder: turns the 3-bit opcode (and the zero flag Z) into the control lines that steer the processor.", Cost = 30,
                Inputs = ["OP0", "OP1", "OP2", "Z"], Outputs = ["WRITE", "PASS", "F0", "F1", "JUMP"],
                Eval = i => Decode(N(i, 0, 3), i[3]), Category = ChipCategory.Routing },
        new() { Name = "DECODE2", Summary = "The decoder for CPU core 2: a 4-bit opcode with IN (8) and OUT (9) on top of the first eight. IN loads ACC from the sensors, OUT copies ACC to the output port.", Cost = 40,
                Inputs = ["OP0", "OP1", "OP2", "OP3", "Z"], Outputs = ["WRITE", "PASS", "F0", "F1", "JUMP", "IN", "OUT"],
                Eval = i => Decode2(N(i, 0, 4), i[4]), Category = ChipCategory.Routing },
        // Memory parts: their outputs are what they stored on the previous clock tick.
        new() { Name = "REG", Summary = "Memory: on each clock tick, stores D. Q shows what D was one tick ago.", Cost = 5, Inputs = ["D"], Outputs = ["Q"], Category = ChipCategory.Memory,
                StateBits = 1, Next = (i, s) => i[0] ? 1 : 0, Eval = _ => [false] },
        new() { Name = "TOGGLE", Summary = "Memory: on each clock tick where T is 1, Q flips. When T is 0, Q stays.", Cost = 8, Inputs = ["T"], Outputs = ["Q"], Category = ChipCategory.Memory,
                StateBits = 1, Next = (i, s) => s ^ (i[0] ? 1 : 0), Eval = _ => [false] },
        new() { Name = "HOLD", Summary = "Memory: on a tick where LOAD is 1, stores D. Otherwise Q keeps its value.", Cost = 10, Inputs = ["D", "LOAD"], Outputs = ["Q"], Category = ChipCategory.Memory,
                StateBits = 1, Next = (i, s) => i[1] ? (i[0] ? 1 : 0) : s, Eval = _ => [false] },
        new() { Name = "COUNT2", Summary = "Memory: a 2-bit counter. On each tick where EN is 1, Q1 Q0 counts up by one (0, 1, 2, 3, then back to 0).", Cost = 16, Inputs = ["EN"], Outputs = ["Q0", "Q1"], Category = ChipCategory.Memory,
                StateBits = 2, Next = (i, s) => i[0] ? s + 1 : s, Eval = _ => [false, false] },
        new() { Name = "REG4", Summary = "Memory: a 4-bit register. On a tick where LOAD is 1, stores D. Q shows what's stored.", Cost = 40,
                Inputs = ["D", "LOAD"], InWidths = [4, 1], Outputs = ["Q"], OutWidths = [4], Category = ChipCategory.Memory,
                StateBits = 4, Next = (i, s) => i[4] ? N(i, 0, 4) : s, Eval = _ => new bool[4] },
        new() { Name = "PC4", Summary = "Memory: the program counter. Each tick it counts up by one, or jumps to A when JUMP is 1. PC is the address of the current instruction.", Cost = 60,
                Inputs = ["JUMP", "A"], InWidths = [1, 4], Outputs = ["PC"], OutWidths = [4], Category = ChipCategory.Memory,
                StateBits = 4, Next = (i, s) => i[0] ? N(i, 1, 4) : (s + 1) & 15, Eval = _ => new bool[4] },
        // The clock itself, for building memory from NAND gates. The evaluator drives its output.
        new() { Name = "CLK", Summary = "The clock signal: 0 while the logic settles, then a short pulse of 1 on every tick. With it, NAND gates wired in loops can remember, just like a REG.", Cost = 1,
                Inputs = [], Outputs = ["CLK"], Category = ChipCategory.Memory, Eval = _ => [false] },
    }.ToDictionary(c => c.Name);

    /// <summary>
    /// Test cases for a level with too many inputs to try them all: the <paramref name="must"/> rows (edge
    /// cases worth checking every time), then random rows up to <paramref name="count"/>. The seed keeps the
    /// list the same on every run and every machine.
    /// </summary>
    static long[] Cases(int inputs, int count, int seed, params long[] must)
    {
        var rows = new List<long>(must.Distinct());
        ulong x = (ulong)seed;
        long space = 1L << inputs;
        while (rows.Count < Math.Min(count, space))
        {
            // SplitMix64: fixed here so the cases never change with the .NET version.
            ulong z = x += 0x9E3779B97F4A7C15;
            z = (z ^ (z >> 30)) * 0xBF58476D1CE4E5B9;
            z = (z ^ (z >> 27)) * 0x94D049BB133111EB;
            long r = (long)((z ^ (z >> 31)) % (ulong)space);
            if (!rows.Contains(r)) rows.Add(r);
        }
        return rows.ToArray();
    }

    /// <summary>
    /// Builds a clocked test from one 0/1 pattern per input and a reference model of the device:
    /// given this tick's inputs and the current state, the model returns the outputs and the next state.
    /// </summary>
    static SequenceTest Seq(string[] patterns, Func<bool[], int, (bool[] Out, int Next)> model)
    {
        int ticks = patterns[0].Length;
        var ins = new bool[ticks][];
        var exp = new bool[ticks][];
        int state = 0;
        for (int t = 0; t < ticks; t++)
        {
            ins[t] = patterns.Select(p => p[t] == '1').ToArray();
            (exp[t], state) = model(ins[t], state);
        }
        return new SequenceTest(ins, exp);
    }

    static int N(bool[] i, int from, int count)
    {
        int v = 0;
        for (int b = 0; b < count; b++) if (i[from + b]) v |= 1 << b;
        return v;
    }

    /// <summary>Programming jobs run on the CPU core, so they show its terminals.</summary>
    static readonly string[] CoreInputs = ["OP0", "OP1", "OP2", "N"], CoreOutputs = ["PC", "ACC"];
    static readonly string[] Core2Inputs = ["OP0", "OP1", "OP2", "OP3", "N", "IN"], Core2Outputs = ["PC", "ACC", "OUT"];

    /// <summary>Pin names for a number: Pins("A", 4) is A0, A1, A2, A3 (A0 is the low bit).</summary>
    static string[] Pins(string name, int count) => Enumerable.Range(0, count).Select(b => name + b).ToArray();

    /// <summary>The low <paramref name="count"/> bits of a number, low bit first.</summary>
    static bool[] B4(int v, int count) => Enumerable.Range(0, count).Select(b => Bit(v, b)).ToArray();

    /// <summary>
    /// What ALU4 does: F = 0 add, 1 subtract, 2 AND, 3 OR, on 4-bit numbers. The carry is the adder's
    /// carry out; subtracting adds the inverted B plus 1, so C is 1 when A is at least B.
    /// </summary>
    static int Alu(int f, int a, int b, out bool carry)
    {
        carry = false;
        switch (f)
        {
            case 0: carry = a + b > 15; return (a + b) & 15;
            case 1: carry = a + (~b & 15) + 1 > 15; return (a - b) & 15;
            case 2: return a & b;
            default: return a | b;
        }
    }

    // ---------- The instruction set of the tutorial's 4-bit processor ----------
    // An instruction is 7 bits: a 3-bit opcode OP and a 4-bit number N. There is one register, the
    // accumulator ACC. The opcodes are numbered so the ALU's F1 F0 are just OP2 and OP0.
    const int NOP = 0, LDI = 1, ADD = 2, SUB = 3, AND = 4, OR = 5, JMP = 6, JZ = 7;

    /// <summary>DECODE's control lines for an opcode: WRITE, PASS, F0, F1, JUMP.</summary>
    static bool[] Decode(int op, bool zero) =>
        [op is >= LDI and <= OR, op == LDI, Bit(op, 0), Bit(op, 2), op == JMP || op == JZ && zero];

    /// <summary>DECODE2's control lines: the first eight opcodes as before, then IN (8) and OUT (9); 10 to 15 do nothing.</summary>
    static bool[] Decode2(int op, bool zero) =>
        op < 8 ? [.. Decode(op, zero), false, false] : [false, false, false, false, false, op == 8, op == 9];

    /// <summary>
    /// CPU core 2's test: a program from ROM with the sensors changing as it runs. Inputs are OP3..OP0, N and
    /// IN; the outputs PC, ACC and OUT as a correct processor shows them before each tick.
    /// </summary>
    static SequenceTest Core2Test(int[] program, int[] sensors, int segment)
    {
        var rom = new int[Programs.Size];
        program.CopyTo(rom, 0);
        var job = new ProgramJob([], []) { Core = Programs.Core2Level, Sensors = sensors, Segment = segment, Response = _ => 0 };
        var trace = Programs.Reference(job, rom);
        int ticks = job.RunTicks;
        var ins = new bool[ticks][];
        var exp = new bool[ticks][];
        for (int t = 0; t < ticks; t++)
        {
            int instruction = rom[trace.Pc[t]];
            ins[t] = Evaluator.Row(Programs.OpOf(instruction) | Programs.NOf(instruction) << 4 | Programs.SensorAt(job, t) << 8, 12);
            exp[t] = Evaluator.Row(trace.Pc[t] | trace.Acc[t] << 4 | trace.Out[t] << 8, 12);
        }
        return new SequenceTest(ins, exp);
    }

    /// <summary>One instruction as an input row: OP2..OP0 then N3..N0.</summary>
    static long I(int op, int n) => op | n << 3;

    /// <summary>A clocked test whose inputs on each tick are given as row numbers (input 0 is the low bit).</summary>
    static SequenceTest Ticks(int inputs, long[] rows, Func<bool[], int, (bool[] Out, int Next)> model)
    {
        var ins = new bool[rows.Length][];
        var exp = new bool[rows.Length][];
        int state = 0;
        for (int t = 0; t < rows.Length; t++)
        {
            ins[t] = Evaluator.Row(rows[t], inputs);
            (exp[t], state) = model(ins[t], state);
        }
        return new SequenceTest(ins, exp);
    }

    /// <summary>
    /// The test bench plays a program from ROM: on each tick it feeds the instruction at the address the
    /// correct processor would be at, and expects PC and ACC as they are before that instruction runs.
    /// A processor that goes wrong shows a different PC or ACC on the next tick.
    /// </summary>
    static SequenceTest Program(long[] rom, int ticks)
    {
        var ins = new bool[ticks][];
        var exp = new bool[ticks][];
        int pc = 0, acc = 0;
        for (int t = 0; t < ticks; t++)
        {
            long instruction = pc < rom.Length ? rom[pc] : I(NOP, 0);
            ins[t] = Evaluator.Row(instruction, 7);
            exp[t] = [.. B4(pc, 4), .. B4(acc, 4)];
            int op = (int)(instruction & 7), n = (int)(instruction >> 3);
            var c = Decode(op, acc == 0);
            if (c[0]) acc = c[1] ? n : Alu(N(c, 2, 2), acc, n, out _);
            pc = c[4] ? n : (pc + 1) & 15;
        }
        return new SequenceTest(ins, exp);
    }

    public static readonly Level[] Levels =
    [
        // ---------- Tutorial: build the basic chips, one lesson at a time ----------
        new() { Id = "not", Kind = LevelKind.Lesson, Title = "NOT", Unlocks = "NOT",
            Inputs = ["A"], Outputs = ["OUT"], Spec = Chips["NOT"].Eval,
            Description = "Every chip starts with a single gate. A NAND outputs 0 only when both of its inputs are 1.\n\nBuild a NOT: OUT must always be the opposite of A. The coach on the board will walk you through it." },
        new() { Id = "and", Kind = LevelKind.Lesson, Title = "AND", Unlocks = "AND",
            Inputs = ["A", "B"], Outputs = ["OUT"], Spec = Chips["AND"].Eval,
            Description = "OUT is 1 only when A and B are both 1.\n\nYou now have NOT. NAND means \"not AND\"..." },
        new() { Id = "or", Kind = LevelKind.Lesson, Title = "OR", Unlocks = "OR",
            Inputs = ["A", "B"], Outputs = ["OUT"], Spec = Chips["OR"].Eval,
            Description = "OUT is 1 when A or B (or both) is 1.\n\nHint: A OR B is the same as NOT(NOT A AND NOT B)." },
        new() { Id = "nor", Kind = LevelKind.Lesson, Title = "NOR", Unlocks = "NOR",
            Inputs = ["A", "B"], Outputs = ["OUT"], Spec = Chips["NOR"].Eval,
            Description = "OUT is 1 only when A and B are both 0.\n\nNOR means \"not OR\", just as NAND means \"not AND\"." },
        new() { Id = "xor", Kind = LevelKind.Lesson, Title = "XOR", Unlocks = "XOR",
            Inputs = ["A", "B"], Outputs = ["OUT"], Spec = Chips["XOR"].Eval,
            Description = "OUT is 1 when A and B differ.\n\nXOR is the heart of binary addition." },
        new() { Id = "xnor", Kind = LevelKind.Lesson, Title = "XNOR", Unlocks = "XNOR",
            Inputs = ["A", "B"], Outputs = ["OUT"], Spec = Chips["XNOR"].Eval,
            Description = "OUT is 1 when A and B are the same.\n\nXNOR is the opposite of XOR: a one-bit equality check." },
        new() { Id = "half", Kind = LevelKind.Lesson, Title = "HALF ADD", Unlocks = "HALF ADD",
            Inputs = ["A", "B"], Outputs = ["SUM", "CARRY"], Spec = Chips["HALF ADD"].Eval,
            Description = "Add two 1-bit numbers. 1 + 1 = 10 in binary: SUM is the low bit, CARRY the high bit." },
        new() { Id = "full", Kind = LevelKind.Lesson, Title = "FULL ADD", Unlocks = "FULL ADD",
            Inputs = ["A", "B", "CIN"], Outputs = ["SUM", "COUT"], Spec = Chips["FULL ADD"].Eval,
            Description = "Add three bits: A + B + CIN. Chain these and you can add numbers of any width.\n\nHint: two half adders and one more gate." },
        new() { Id = "mux", Kind = LevelKind.Lesson, Title = "MUX", Unlocks = "MUX",
            Inputs = ["SEL", "A", "B"], Outputs = ["OUT"], Spec = Chips["MUX"].Eval,
            Description = "A multiplexer routes data. When SEL is 0, OUT = A. When SEL is 1, OUT = B." },
        new() { Id = "add2", Kind = LevelKind.Lesson, Title = "ADD2", Unlocks = "ADD2",
            Inputs = ["A0", "A1", "B0", "B1"], Outputs = ["S0", "S1", "S2"], Spec = Chips["ADD2"].Eval,
            Description = "Add two 2-bit numbers (0 to 3). A0 and B0 are the low bits. The result S2 S1 S0 goes up to 6." },
        new() { Id = "eq3", Kind = LevelKind.Lesson, Title = "EQ3", Unlocks = "EQ3",
            Inputs = ["A0", "A1", "A2", "B0", "B1", "B2"], Outputs = ["EQ"], Spec = Chips["EQ3"].Eval,
            Description = "EQ is 1 when the 3-bit numbers A and B are equal.\n\nTwo bits are equal when they are NOT different. Finish this and the contract board opens." },

        // ---------- Arithmetic chapter: numbers four bits wide ----------
        new() { Id = "a-bus", Kind = LevelKind.Lesson, Chapter = "Arithmetic", Title = "Buses",
            Inputs = ["A"], InputWidths = [4], Outputs = ["D", "C"], OutputWidths = [4, 1],
            Spec = i => [.. B4(N(i, 0, 4) << 1, 4), i[3]],
            Description = "From here on, numbers travel on buses: one thick wire carrying all 4 bits at once. Click a bus input to count it up, Ctrl + click to count down.\n\nSPLIT4 splits a bus into its four wires, B0 (worth 1) to B3 (worth 8). JOIN4 joins four wires into a bus. Both are free.\n\nDouble A: D = A × 2, wrapping past 15, and C is 1 when the doubled number needs a fifth bit.\n\nHint: doubling moves every bit one place up. You need no gates, only wires. A pin with nothing wired to it reads 0." },
        new() { Id = "a-add4", Kind = LevelKind.Lesson, Chapter = "Arithmetic", Title = "ADD4", Unlocks = "ADD4",
            Inputs = ["A", "B", "CIN"], InputWidths = [4, 4, 1], Outputs = ["S", "COUT"], OutputWidths = [4, 1], Spec = Chips["ADD4"].Eval,
            Cases = Cases(9, 24, 401, 0, 511, 31, 241, 271, 53),
            Description = "A processor works on numbers several bits wide. Ours uses 4 bits: 0 to 15.\n\nAdd A and B plus the carry CIN. S is the 4-bit sum and COUT the carry out of the top bit.\n\nHint: split A and B into their bits, add them with one full adder per bit, each passing its carry to the next (a ripple-carry adder), and join the sums into S." },
        new() { Id = "a-inc", Kind = LevelKind.Lesson, Chapter = "Arithmetic", Title = "INC4", Unlocks = "INC4",
            Inputs = ["A"], InputWidths = [4], Outputs = ["S", "C"], OutputWidths = [4, 1], Spec = Chips["INC4"].Eval,
            Description = "Add 1 to A. C is 1 when the count wraps from 15 back to 0.\n\nA processor does this all the time: it's how it moves on to the next instruction.\n\nHint: adding 1 is a chain of half adders, the first one adding the 1." },
        new() { Id = "a-sub", Kind = LevelKind.Lesson, Chapter = "Arithmetic", Title = "ADDSUB4", Unlocks = "ADDSUB4",
            Inputs = ["A", "B", "SUB"], InputWidths = [4, 4, 1], Outputs = ["S", "C"], OutputWidths = [4, 1], Spec = Chips["ADDSUB4"].Eval,
            Cases = Cases(9, 24, 402, 0, 256, 272, 341, 313, 403, 255, 511),
            Description = "When SUB is 0, add: S = A + B. When SUB is 1, subtract: S = A − B. Results wrap around, so 0 − 1 gives 15.\n\nC is the adder's carry out. When subtracting it's 1 if A was at least B.\n\nHint: A − B is the same as A + (NOT B) + 1. XOR flips a bit only when its other input is 1." },
        new() { Id = "a-zero", Kind = LevelKind.Lesson, Chapter = "Arithmetic", Title = "ZERO4", Unlocks = "ZERO4",
            Inputs = ["A"], InputWidths = [4], Outputs = ["Z"], Spec = Chips["ZERO4"].Eval,
            Description = "Z is 1 when the number A is 0, that is when all four bits are 0.\n\nProcessors keep this as the zero flag, so a program can ask \"did that come out as 0?\" and act on the answer." },

        // ---------- ALU chapter: one unit that does all the maths ----------
        new() { Id = "u-mux4", Kind = LevelKind.Lesson, Chapter = "ALU", Title = "MUX4", Unlocks = "MUX4",
            Inputs = ["SEL", "A", "B"], InputWidths = [1, 4, 4], Outputs = ["O"], OutputWidths = [4], Spec = Chips["MUX4"].Eval,
            Cases = Cases(9, 20, 403, 0, 1, 30, 31, 480, 481, 330, 331),
            Description = "A selector for whole numbers: when SEL is 0, O is A. When SEL is 1, it's B.\n\nInside a processor, selectors pick which value goes where: which result to keep, which address to jump to.\n\nHint: split A and B, use one MUX per bit, all sharing the same SEL, and join the results into O." },
        new() { Id = "u-alu", Kind = LevelKind.Lesson, Chapter = "ALU", Title = "ALU4", Unlocks = "ALU4",
            Inputs = ["F0", "F1", "A", "B"], InputWidths = [1, 1, 4, 4], Outputs = ["R", "C", "Z"], OutputWidths = [4, 1, 1], Spec = Chips["ALU4"].Eval,
            Cases = Cases(10, 36, 404, 0, 1, 2, 3, 688, 689, 690, 691, 340, 341, 342, 343, 124, 125, 126, 127),
            Description = "The heart of every processor: the arithmetic logic unit. F1 F0 picks what it does with A and B:\n\n00  R = A + B\n01  R = A − B\n10  R = A AND B (bit by bit)\n11  R = A OR B (bit by bit)\n\nC is the adder's carry for 00 and 01, and 0 for the logic operations. Z is 1 when R is 0.\n\nHint: work out every answer at once, then let selectors pick the one F asks for." },

        // ---------- Memory chapter: clocked circuits ----------
        new() { Id = "m-delay", Kind = LevelKind.Lesson, Chapter = "Memory", Title = "Delay line",
            Inputs = ["IN"], Outputs = ["OUT"],
            Sequence = Seq(["0110100111010010"], (i, s) => ([s == 1], i[0] ? 1 : 0)),
            Description = "Until now every circuit answered instantly. Real chips also remember.\n\nThis board runs on a clock. On every tick the logic settles, then each REG stores what's on its D input and shows it on Q until the next tick.\n\nMake OUT show what IN was one tick ago.\n\nFeeling brave? Skip the REG: the CLK part hands you the clock signal, and NAND gates wired in loops can hold a bit. Two latches in a row, one open while CLK is 0 and one while it is 1, make a flip-flop." },
        new() { Id = "m-toggle", Kind = LevelKind.Lesson, Chapter = "Memory", Title = "TOGGLE", Unlocks = "TOGGLE",
            Inputs = ["T"], Outputs = ["Q"],
            Sequence = Seq(["1101001110110100"], (i, s) => ([s == 1], s ^ (i[0] ? 1 : 0))),
            Description = "Q starts at 0. On every tick where T is 1, Q flips for the next tick. When T is 0 it keeps its value.\n\nHint: feed the REG's own output back into it, through a gate that flips it only when T is 1." },
        new() { Id = "m-hold", Kind = LevelKind.Lesson, Chapter = "Memory", Title = "HOLD", Unlocks = "HOLD",
            Inputs = ["D", "LOAD"], Outputs = ["Q"],
            Sequence = Seq(["1011001101011100", "1000100010010001"], (i, s) => ([s == 1], i[1] ? (i[0] ? 1 : 0) : s)),
            Description = "A register that only listens when told to.\n\nOn a tick where LOAD is 1, store D. Otherwise keep the old value. Q shows what's stored.\n\nHint: a selector can choose between the old value and the new one." },
        new() { Id = "m-count", Kind = LevelKind.Lesson, Chapter = "Memory", Title = "COUNT2", Unlocks = "COUNT2",
            Inputs = ["EN"], Outputs = ["Q0", "Q1"],
            Sequence = Seq(["1111011101111011"], (i, s) => ([(s & 1) == 1, (s & 2) == 2], i[0] ? (s + 1) & 3 : s)),
            Description = "Count clock ticks. Q1 Q0 is a 2-bit number that goes up by one on every tick where EN is 1, wrapping from 3 back to 0.\n\nHint: two REGs hold the count. Adding 1 is a job for a half adder." },

        // ---------- Registers chapter: numbers that stay ----------
        new() { Id = "r-reg4", Kind = LevelKind.Lesson, Chapter = "Registers", Title = "REG4", Unlocks = "REG4",
            Inputs = ["D", "LOAD"], InputWidths = [4, 1], Outputs = ["Q"], OutputWidths = [4],
            Sequence = Ticks(5, [21, 9, 3, 19, 12, 31, 0, 16, 10, 26, 6, 22, 17, 14, 24, 2],
                (i, s) => (B4(s, 4), i[4] ? N(i, 0, 4) : s)),
            Description = "A register holds a whole number. On a tick where LOAD is 1, store D. Otherwise keep what's there. Q shows the stored number.\n\nHint: it's four of the HOLD you built in the Memory chapter, side by side." },
        new() { Id = "r-pc", Kind = LevelKind.Lesson, Chapter = "Registers", Title = "Program counter", Unlocks = "PC4",
            Inputs = ["JUMP", "A"], InputWidths = [1, 4], Outputs = ["PC"], OutputWidths = [4],
            Sequence = Ticks(5, [14, 0, 6, 19, 4, 0, 29, 10, 0, 2, 5, 30, 0, 1, 12, 0],
                (i, s) => (B4(s, 4), i[0] ? N(i, 1, 4) : (s + 1) & 15)),
            Description = "A program is a list of instructions in memory, numbered 0, 1, 2 and so on. The program counter remembers the number of the one running now.\n\nPC starts at 0. On every tick it moves on by one (from 15 back to 0). On a tick where JUMP is 1 it jumps to A instead.\n\nHint: a register for PC, INC4 for the next number, and MUX4 to pick between counting and jumping." },
        new() { Id = "r-acc", Kind = LevelKind.Lesson, Chapter = "Registers", Title = "Accumulator",
            Inputs = ["F0", "F1", "WRITE", "N"], InputWidths = [1, 1, 1, 4], Outputs = ["ACC"], OutputWidths = [4],
            Sequence = Ticks(7, [44, 28, 21, 102, 31, 72, 61, 124, 12, 87, 101, 2, 62, 53, 7, 76],
                (i, s) => (B4(s, 4), i[2] ? Alu(N(i, 0, 2), s, N(i, 3, 4), out _) : s)),
            Description = "Join the ALU to a register and you get an accumulator: a register that keeps a running result.\n\nACC starts at 0. On a tick where WRITE is 1, ACC becomes ACC (op) N, with F1 F0 choosing the operation as in the ALU. When WRITE is 0, ACC stays.\n\nHint: the register's own output goes back into the ALU as A." },

        // ---------- Processor chapter: instructions, and a program that runs ----------
        new() { Id = "p-decode", Kind = LevelKind.Lesson, Chapter = "Processor", Title = "Decoder", Unlocks = "DECODE",
            Inputs = ["OP0", "OP1", "OP2", "Z"], Outputs = ["WRITE", "PASS", "F0", "F1", "JUMP"], Spec = Chips["DECODE"].Eval,
            Description = "Our processor understands 8 instructions. Each has a 3-bit opcode OP and a 4-bit number N:\n\n0 NOP  do nothing\n1 LDI  ACC = N\n2 ADD  ACC = ACC + N\n3 SUB  ACC = ACC − N\n4 AND  ACC = ACC AND N\n5 OR   ACC = ACC OR N\n6 JMP  jump to N\n7 JZ   jump to N if ACC is 0 (Z = 1)\n\nThe decoder turns OP into control lines: WRITE (ACC changes: opcodes 1 to 5), PASS (ACC takes N as it is: LDI), F1 F0 (the ALU operation: they're just OP2 and OP0) and JUMP." },
        new() { Id = "p-cpu", Kind = LevelKind.Lesson, Chapter = "Processor", Title = "CPU core",
            Inputs = ["OP0", "OP1", "OP2", "N"], InputWidths = [1, 1, 1, 4], Outputs = ["PC", "ACC"], OutputWidths = [4, 4],
            Sequence = Program([I(LDI, 5), I(ADD, 3), I(SUB, 1), I(AND, 6), I(OR, 1), I(NOP, 0), I(JZ, 0), I(SUB, 7),
                                I(JZ, 11), I(LDI, 15), I(NOP, 0), I(ADD, 2), I(JMP, 14), I(LDI, 9), I(SUB, 3), I(JMP, 1)], 24),
            Description = "Put it all together: a processor that runs a program.\n\nOn every tick the program memory hands you the instruction at address PC, as OP and N. Run it: the decoder sets the control lines, the ALU works out ACC (op) N, and the program counter moves on or jumps.\n\nPC and ACC both start at 0 and must show the values before each instruction runs. Z is whether ACC is 0 right now.\n\nParts: PC4, REG4 for ACC, DECODE, ALU4, ZERO4, and MUX4 to load N directly for LDI." },

        // ---------- Input and output: a processor that senses and acts ----------
        new() { Id = "io-decode", Kind = LevelKind.Lesson, Chapter = "Input and output", Title = "I/O decoder", Unlocks = "DECODE2",
            Inputs = ["OP0", "OP1", "OP2", "OP3", "Z"], Outputs = ["WRITE", "PASS", "F0", "F1", "JUMP", "IN", "OUT"], Spec = Chips["DECODE2"].Eval,
            Description = "A processor that only talks to itself isn't much use. Two new instructions connect it to the world:\n\n8 IN   ACC = the sensors on the IN port\n9 OUT  the OUT port = ACC\n\nThat needs a fourth opcode bit, OP3. Opcodes 0 to 7 work as before. For 8 and up, every old control line is 0, IN is 1 only for opcode 8, and OUT only for opcode 9. 10 to 15 do nothing.\n\nHint: your DECODE does the first eight. Switch its outputs off when OP3 is 1." },
        new() { Id = "io-cpu", Kind = LevelKind.Lesson, Chapter = "Input and output", Title = "CPU core 2",
            Inputs = Core2Inputs, InputWidths = [1, 1, 1, 1, 4, 4], Outputs = Core2Outputs, OutputWidths = [4, 4, 4],
            Sequence = Core2Test([Programs.Encode(Programs.IN, 0), Programs.Encode(Programs.OUT, 0), Programs.Encode(Programs.SUB, 5),
                Programs.Encode(Programs.JZ, 6), Programs.Encode(Programs.LDI, 9), Programs.Encode(Programs.OUT, 0), Programs.Encode(Programs.JMP, 0)],
                [5, 3, 5, 12, 0], 6),
            Description = "Your CPU core, with a way in and a way out.\n\nIN brings 4 bits from the sensors. On an IN instruction, ACC takes the value of IN instead of N or the ALU's result. OUT is the output port: a register that takes ACC on an OUT instruction and keeps it until the next one. Motors and lights hang off it.\n\nPC, ACC and OUT all start at 0. The test runs a program that reads the sensors while they change.\n\nParts: rebuild your CPU core with DECODE2, add a MUX4 so IN can reach ACC, and a REG4 for the OUT port." },

        // ---------- Contracts: real devices for (fictional) clients ----------
        new() { Id = "fridge-door", Kind = LevelKind.Contract, Budget = 15, Title = "Fridge door module",
            Client = "FrostLine Appliances", Contact = "Mara Lind, product lead", Payout = 150,
            Inputs = ["DOOR", "TIMER"], Outputs = ["LIGHT", "ALARM"],
            Spec = i => [i[0], i[0] && i[1]],
            Description = "Our new smart fridge needs its door logic.\n\nWhen the DOOR is open (1), the LIGHT comes on. TIMER goes to 1 once the door has been open for 30 seconds: if the door is open and the timer has run out, sound the ALARM." },
        new() { Id = "brew", Kind = LevelKind.Contract, Budget = 30, Title = "Espresso interlock",
            Client = "Brewmaster", Contact = "Teo Vance, hardware", Payout = 200,
            Inputs = ["WATER", "BEANS", "CUP", "BUTTON"], Outputs = ["BREW", "REFILL"],
            Spec = i => [i[0] && i[1] && i[2] && i[3], !i[0] || !i[1]],
            Description = "Customers keep brewing onto the drip tray.\n\nOnly BREW when there is WATER, there are BEANS, a CUP is in place and the BUTTON is pressed. Light the REFILL lamp whenever the water or the beans run out." },
        new() { Id = "fridge-cool", Kind = LevelKind.Contract, Budget = 24, Title = "Compressor control",
            Client = "FrostLine Appliances", Contact = "Mara Lind, product lead", Payout = 250,
            Inputs = ["TEMP_HI", "DEFROST", "DOOR"], Outputs = ["COOL", "FAN"],
            Spec = i => { bool cool = i[0] && !i[1]; return [cool, cool || i[2]]; },
            Description = "The door module was perfect. Now the cooling.\n\nRun the compressor (COOL) when the temperature is too high (TEMP_HI), but never during a DEFROST cycle. The FAN runs whenever the compressor does, and also while the DOOR is open so cold air keeps circulating." },
        new() { Id = "garage", Kind = LevelKind.Contract, Budget = 40, Title = "Garage door safety",
            Client = "SafeHaven Doors", Contact = "Ruth Okafor, safety engineer", Payout = 300, MinCredits = 250,
            Inputs = ["OPEN", "CLOSE", "BLOCKED"], Outputs = ["UP", "DOWN"],
            Spec = i => [i[0] || (i[1] && i[2]), i[1] && !i[2] && !i[0]],
            Description = "Safety first. The door has two buttons and a light beam that reports BLOCKED when something is under it.\n\nDrive the motor UP when OPEN is pressed, or when CLOSE is pressed but the path is blocked (back off!). Drive it DOWN only when CLOSE is pressed, nothing is blocking, and OPEN is not pressed." },
        new() { Id = "keypad", Kind = LevelKind.Contract, Budget = 35, Title = "Keypad lock",
            Client = "Harbor Security", Contact = "Ines Duarte, field ops", Payout = 350, MinCredits = 250,
            Inputs = ["K0", "K1", "K2", "ARMED"], Outputs = ["UNLOCK", "ALARM"],
            Spec = i => { bool code = i[0] && !i[1] && i[2]; return [code, i[3] && !code]; },
            Description = "Our warehouse keypad sends a 3-bit code on K0 (low bit) to K2. The secret code is 5, which is 101 in binary.\n\nUNLOCK when the code is exactly 5. If the system is ARMED and the code is wrong, raise the ALARM." },
        new() { Id = "elevator", Kind = LevelKind.Contract, Budget = 30, Title = "Floor arrival",
            Client = "Skyward Lifts", Contact = "Jun Park, controls", Payout = 400, MinCredits = 700,
            Inputs = ["CUR0", "CUR1", "CUR2", "DST0", "DST1", "DST2"], Outputs = ["STOP"],
            Spec = i => [N(i, 0, 3) == N(i, 3, 3)],
            Description = "Our lifts serve 8 floors. The car reports its current floor on CUR (3 bits, CUR0 is the low bit) and the passenger's destination on DST.\n\nSignal STOP when the car has arrived at the destination floor." },
        new() { Id = "icemaker", Kind = LevelKind.Contract, Budget = 30, Title = "Ice dispenser",
            Client = "FrostLine Appliances", Contact = "Mara Lind, product lead", Payout = 380, MinCredits = 700,
            Inputs = ["MODE", "CUBED", "CRUSHED", "LOCK"], Outputs = ["CHUTE"],
            Spec = i => [!i[3] && (i[0] ? i[2] : i[1])],
            Description = "Premium models dispense two kinds of ice.\n\nMODE picks the type: 0 means cubed, 1 means crushed. Open the CHUTE when the selected type is requested (CUBED or CRUSHED), unless the child LOCK is on." },
        new() { Id = "vending", Kind = LevelKind.Contract, Budget = 50, Title = "Coin counter",
            Client = "CoinOp Vending", Contact = "Sal Moreno, owner", Payout = 450, MinCredits = 700,
            Inputs = ["A0", "A1", "B0", "B1"], Outputs = ["T0", "T1", "T2", "VEND"],
            Spec = i => { int t = N(i, 0, 2) + N(i, 2, 2); return [Bit(t, 0), Bit(t, 1), Bit(t, 2), t >= 3]; },
            Description = "Our machines take coins in two slots. Each slot reports how many coins it holds, 0 to 3, as a 2-bit number (A1 A0 and B1 B0).\n\nShow the TOTAL on T2 T1 T0 and VEND once the total reaches 3 coins, the price of a snack." },
        new() { Id = "crossing", Kind = LevelKind.Contract, Budget = 40, Title = "Pedestrian crossing",
            Client = "Metro Transit", Contact = "Dana Wiik, traffic systems", Payout = 500, MinCredits = 700,
            Inputs = ["WALK", "NIGHT", "SIREN"], Outputs = ["WALK_GO", "CAR_GO", "ALL_RED"],
            Spec = i => { bool walk = i[0] && !i[1] && !i[2]; return [walk, !walk && !i[2], i[2]]; },
            Description = "A crossing for a busy street.\n\nPedestrians get WALK_GO when someone pressed WALK, except at NIGHT (the crossing is closed) and whenever an emergency SIREN is near. Cars get CAR_GO whenever pedestrians don't, except during a siren: then every light shows ALL_RED." },

        // ---------- More jobs for the random contract board ----------
        new() { Id = "seatbelt", Kind = LevelKind.Contract, Budget = 20, Title = "Seatbelt chime",
            Client = "Northway Motors", Contact = "Ola Brandt, cabin electronics", Payout = 160,
            Inputs = ["IGNITION", "SEAT", "BELT"], Outputs = ["CHIME"],
            Spec = i => [i[0] && i[1] && !i[2]],
            Description = "Every car needs one.\n\nSound the CHIME when the IGNITION is on and someone is in the SEAT, but their BELT isn't buckled." },
        new() { Id = "stairs", Kind = LevelKind.Contract, Budget = 24, Title = "Two-way stair light",
            Client = "Casa Lights", Contact = "Pia Romero, installer", Payout = 180,
            Inputs = ["DOWN_SW", "UP_SW", "MASTER"], Outputs = ["LIGHT"],
            Spec = i => [(i[0] ^ i[1]) && !i[2]],
            Description = "A light switch at the bottom of the stairs and one at the top. Flipping either one must toggle the LIGHT.\n\nThe house also has a MASTER off switch: when it's on, the light stays off whatever the stair switches say." },
        new() { Id = "doorbell", Kind = LevelKind.Contract, Budget = 20, Title = "Smart doorbell",
            Client = "Porchlight", Contact = "Eli Hart, firmware", Payout = 170,
            Inputs = ["PRESS", "MOTION", "NIGHT"], Outputs = ["CHIME", "CAMERA", "LAMP"],
            Spec = i => [i[0], i[0] || i[1], i[1] && i[2]],
            Description = "Our doorbell does three things.\n\nCHIME when the button is PRESSed. Turn the CAMERA on when the button is pressed or there is MOTION on the porch. Switch the porch LAMP on for motion, but only at NIGHT." },
        new() { Id = "sprinkler", Kind = LevelKind.Contract, Budget = 26, Title = "Garden sprinkler",
            Client = "GreenThumb", Contact = "Noor Aziz, irrigation", Payout = 190,
            Inputs = ["DRY", "RAIN", "DAY"], Outputs = ["WATER"],
            Spec = i => [i[0] && !i[1] && !i[2]],
            Description = "Water the lawn only when it needs it.\n\nOpen the valve (WATER) when the soil is DRY, it isn't RAINing, and it isn't DAYtime (watering at night wastes less)." },
        new() { Id = "washer", Kind = LevelKind.Contract, Budget = 24, Title = "Washer door lock",
            Client = "Spinner Home", Contact = "Lena Voss, appliance safety", Payout = 260, MinCredits = 250,
            Inputs = ["RUNNING", "WATER", "HANDLE"], Outputs = ["LOCKED", "OPEN"],
            Spec = i => { bool locked = i[0] || i[1]; return [locked, i[2] && !locked]; },
            Description = "Nobody wants a flooded laundry room.\n\nKeep the door LOCKED while the drum is RUNNING or there is still WATER inside. When the HANDLE is pulled and the door isn't locked, OPEN it." },
        new() { Id = "microwave", Kind = LevelKind.Contract, Budget = 32, Title = "Microwave interlock",
            Client = "Kitchenly", Contact = "Omar Said, product safety", Payout = 280, MinCredits = 250,
            Inputs = ["SHUT", "START", "TIME_LEFT"], Outputs = ["HEAT", "LAMP"],
            Spec = i => { bool heat = i[0] && i[1] && i[2]; return [heat, !i[0] || heat]; },
            Description = "The magnetron must never run with the door open.\n\nHEAT only when the door is SHUT, START was pressed and there is TIME_LEFT on the timer. The inside LAMP is on while the door is open, and while heating." },
        new() { Id = "charger", Kind = LevelKind.Contract, Budget = 32, Title = "Battery charger",
            Client = "VoltCell", Contact = "Tariq Lund, power systems", Payout = 300, MinCredits = 250,
            Inputs = ["PLUGGED", "FULL", "HOT"], Outputs = ["CHARGE", "GREEN", "RED"],
            Spec = i => [i[0] && !i[1] && !i[2], i[0] && i[1], i[2]],
            Description = "A charger for our power banks.\n\nCHARGE while PLUGGED in, unless the battery is already FULL or running HOT. Light the GREEN lamp when it's plugged in and full. Light the RED lamp whenever it's too hot." },
        new() { Id = "drone", Kind = LevelKind.Contract, Budget = 24, Title = "Return-to-home",
            Client = "SkyBee Drones", Contact = "Mei Tan, flight software", Payout = 280, MinCredits = 250,
            Inputs = ["BATT_LOW", "NO_SIG", "MANUAL"], Outputs = ["RETURN", "BEEP"],
            Spec = i => [(i[0] || i[1]) && !i[2], i[0]],
            Description = "Our drones keep flying away.\n\nFly home (RETURN) when the battery is low (BATT_LOW) or the controller signal is lost (NO_SIG), unless the pilot has taken MANUAL control. BEEP whenever the battery is low." },
        new() { Id = "pool", Kind = LevelKind.Contract, Budget = 24, Title = "Pool gate alarm",
            Client = "AquaSafe", Contact = "Ivo Petrov, safety", Payout = 260, MinCredits = 250,
            Inputs = ["GATE", "ADULT", "NIGHT"], Outputs = ["ALARM"],
            Spec = i => [i[0] && (!i[1] || i[2])],
            Description = "Kids and pools don't mix.\n\nSound the ALARM when the pool GATE opens and no ADULT is nearby. At NIGHT the alarm sounds for any open gate, adult or not." },
        new() { Id = "voter", Kind = LevelKind.Contract, Budget = 40, Title = "Triple-redundant sensor",
            Client = "Orbital Avionics", Contact = "Freya Holm, avionics", Payout = 480, MinCredits = 700,
            Inputs = ["A", "B", "C"], Outputs = ["VOTE", "FAULT"],
            Spec = i => { int n = (i[0] ? 1 : 0) + (i[1] ? 1 : 0) + (i[2] ? 1 : 0); return [n >= 2, n is 1 or 2]; },
            Description = "Aircraft carry three copies of every critical sensor.\n\nVOTE is whatever at least two of A, B and C agree on. Raise FAULT when the three sensors don't all agree.\n\nHint: count the ones. You have a chip that counts three bits." },
        new() { Id = "parity", Kind = LevelKind.Contract, Budget = 30, Title = "Parity bit",
            Client = "DataStream Networks", Contact = "Sana Iqbal, protocols", Payout = 420, MinCredits = 700,
            Inputs = ["D0", "D1", "D2", "D3"], Outputs = ["PARITY"],
            Spec = i => [i[0] ^ i[1] ^ i[2] ^ i[3]],
            Description = "We add a check bit to every packet so we can spot flipped bits.\n\nPARITY must be 1 when an odd number of D0 to D3 are 1, so the total count of ones (data plus parity) is always even." },
        new() { Id = "decoder", Kind = LevelKind.Contract, Budget = 60, Title = "Sign segment decoder",
            Client = "Lumina Signs", Contact = "Rafael Cruz, LED signs", Payout = 520, MinCredits = 700,
            Inputs = ["S0", "S1", "EN"], Outputs = ["L0", "L1", "L2", "L3"],
            Spec = i => { int s = N(i, 0, 2); return [i[2] && s == 0, i[2] && s == 1, i[2] && s == 2, i[2] && s == 3]; },
            Description = "Our shop sign has four lamps. The controller sends a lamp number on S1 S0 (0 to 3).\n\nLight exactly that lamp (L0 to L3) while the sign is ENabled, and none of them when it isn't." },
        new() { Id = "greenhouse", Kind = LevelKind.Contract, Budget = 30, Title = "Greenhouse climate",
            Client = "GreenThumb", Contact = "Noor Aziz, irrigation", Payout = 450, MinCredits = 700,
            Inputs = ["T0", "T1", "WIND"], Outputs = ["VENT", "HEATER"],
            Spec = i => { int t = N(i, 0, 2); return [t >= 2 && !i[2], t == 0]; },
            Description = "The sprinklers worked out. Now the greenhouse.\n\nThe thermometer reports a temperature level from 0 (cold) to 3 (hot) on T1 T0. Open the VENT at level 2 or above, but never in strong WIND. Run the HEATER at level 0." },
        new() { Id = "mux4", Kind = LevelKind.Contract, Budget = 45, Title = "4-way data selector",
            Client = "DataStream Networks", Contact = "Sana Iqbal, protocols", Payout = 650, MinCredits = 1400,
            Inputs = ["SEL0", "SEL1", "D0", "D1", "D2", "D3"], Outputs = ["OUT"],
            Spec = i => [i[2 + N(i, 0, 2)]],
            Description = "Our router picks one of four data lines.\n\nSEL1 SEL0 is a line number from 0 to 3. Pass that data line (D0 to D3) through to OUT." },
        new() { Id = "pinball", Kind = LevelKind.Contract, Budget = 45, Title = "Score adder",
            Client = "Arcadia Pinball", Contact = "Bea Lindqvist, cabinet hardware", Payout = 650, MinCredits = 1400,
            Inputs = ["A0", "A1", "B0", "B1", "CIN"], Outputs = ["S0", "S1", "COUT"],
            Spec = i => { int t = N(i, 0, 2) + N(i, 2, 2) + (i[4] ? 1 : 0); return [Bit(t, 0), Bit(t, 1), Bit(t, 2)]; },
            Description = "Our score counter is built from 2-bit slices chained together.\n\nAdd A (A1 A0) and B (B1 B0) plus the carry coming in from the slice below (CIN). Output the 2-bit sum on S1 S0 and the carry out to the next slice on COUT." },
        new() { Id = "vault", Kind = LevelKind.Contract, Budget = 36, Title = "Two-person vault",
            Client = "Ironclad Bank", Contact = "Victor Hale, security", Payout = 600, MinCredits = 1400,
            Inputs = ["KEY_A", "KEY_B", "TIMELOCK"], Outputs = ["OPEN", "ALERT"],
            Spec = i => [i[0] && i[1] && !i[2], i[2] && (i[0] || i[1])],
            Description = "Our vault needs two managers turning their keys at the same time.\n\nOPEN only when KEY_A and KEY_B are both turned and the TIMELOCK isn't active. If anyone turns a key while the time lock is active, send an ALERT to the security desk." },

        // ---------- Clocked contracts (need the memory chapter) ----------
        new() { Id = "bike-light", Kind = LevelKind.Contract, Budget = 12, Title = "Bike light",
            Client = "Pedalo Bikes", Contact = "Finn Ekberg, e-bikes", Payout = 140,
            Inputs = ["DARK", "MOVING", "BUTTON"], Outputs = ["LIGHT"],
            Spec = i => [i[2] || (i[0] && i[1])],
            Description = "Our e-bike headlight should look after itself.\n\nSwitch the LIGHT on when it's DARK and the bike is MOVING. The rider can also force it on with the BUTTON at any time." },
        new() { Id = "dryer", Kind = LevelKind.Contract, Budget = 10, Title = "Hand dryer",
            Client = "DryJet", Contact = "Kim Sandoval, product design", Payout = 130,
            Inputs = ["HANDS", "HOT"], Outputs = ["FAN", "HEATER"],
            Spec = i => [i[0], i[0] && !i[1]],
            Description = "A dryer for public washrooms.\n\nRun the FAN while HANDS are under it. The HEATER runs too, except when the element is already too HOT." },
        new() { Id = "gray", Kind = LevelKind.Contract, Budget = 14, Title = "Rotary encoder",
            Client = "Rotor Instruments", Contact = "Hugo Feld, sensors", Payout = 400, MinCredits = 700,
            Inputs = ["B0", "B1", "B2"], Outputs = ["G0", "G1", "G2"],
            Spec = i => [i[0] ^ i[1], i[1] ^ i[2], i[2]],
            Description = "Our volume knob reports its position as a 3-bit number on B2 B1 B0. When two bits flip at once, the reader sometimes catches one before the other and the volume jumps.\n\nConvert the position to Gray code, where only one bit changes per step: G2 = B2, G1 = B2 XOR B1 and G0 = B1 XOR B0." },
        new() { Id = "press", Kind = LevelKind.Contract, Budget = 20, Title = "Press detector",
            Client = "Porchlight", Contact = "Eli Hart, firmware", Payout = 460, MinCredits = 700, Requires = ["m-delay"],
            Inputs = ["PRESS"], Outputs = ["PULSE"],
            Sequence = Seq(["0111001101000111"], (i, s) => ([i[0] && s == 0], i[0] ? 1 : 0)),
            Description = "Holding the doorbell button rings it over and over. We only want one ring per press.\n\nSend a PULSE on the tick the button goes from released to PRESSed, and only on that tick." },
        new() { Id = "blinker", Kind = LevelKind.Contract, Budget = 24, Title = "Turn signal",
            Client = "Northway Motors", Contact = "Ola Brandt, cabin electronics", Payout = 500, MinCredits = 700, Requires = ["m-toggle"],
            Inputs = ["TURN"], Outputs = ["LAMP"],
            Sequence = Seq(["0111111100111110"], (i, s) => ([s == 1], i[0] ? 1 - s : 0)),
            Description = "The seatbelt chime was spot on. Now the indicator.\n\nWhile the TURN stalk is on, the LAMP blinks: on one tick, off the next, starting with off. When the stalk goes back, the lamp turns off and the next blink starts from off again." },
        new() { Id = "turnstile", Kind = LevelKind.Contract, Budget = 30, Title = "Metro turnstile",
            Client = "Metro Transit", Contact = "Dana Wiik, traffic systems", Payout = 520, MinCredits = 700, Requires = ["m-hold"],
            Inputs = ["COIN", "PUSH"], Outputs = ["OPEN"],
            Sequence = Seq(["0100001000100100", "0010010100110010"], (i, s) => ([s == 1], i[0] ? 1 : i[1] ? 0 : s)),
            Description = "The classic.\n\nThe turnstile starts locked. A COIN unlocks it (OPEN from the next tick). Pushing through (PUSH) while it's open locks it again. Pushing a locked turnstile does nothing, and a coin always wins if both happen at once." },
        new() { Id = "traffic", Kind = LevelKind.Contract, Budget = 50, Title = "Traffic light cycle",
            Client = "Metro Transit", Contact = "Dana Wiik, traffic systems", Payout = 650, MinCredits = 1400, Requires = ["m-count"],
            Inputs = ["RUN"], Outputs = ["GREEN", "AMBER", "RED"],
            Sequence = Seq(["1111111101111111"], (i, s) => ([s == 0, s is 1 or 3, s is 2 or 3], i[0] ? (s + 1) & 3 : s)),
            Description = "A four-phase traffic light: GREEN, then AMBER, then RED, then RED and AMBER together, then back to GREEN.\n\nThe light moves to the next phase on every tick while RUN is on, and stays put while it's off. It starts on GREEN." },
        new() { Id = "credit", Kind = LevelKind.Contract, Budget = 50, Title = "Coin credit",
            Client = "CoinOp Vending", Contact = "Sal Moreno, owner", Payout = 620, MinCredits = 1400, Requires = ["m-count"],
            Inputs = ["COIN"], Outputs = ["VEND"],
            Sequence = Seq(["0101101100111010"], (i, s) => ([i[0] && s == 2], i[0] ? (s == 2 ? 0 : s + 1) : s)),
            Description = "The coin counter was a hit. The new machines take one coin at a time.\n\nCount the coins as they come in. On the tick the third coin arrives, VEND, and start counting from zero again." },

        new() { Id = "debounce", Kind = LevelKind.Contract, Budget = 16, Title = "Button debouncer",
            Client = "Arcadia Pinball", Contact = "Bea Lindqvist, cabinet hardware", Payout = 460, MinCredits = 700, Requires = ["m-delay"],
            Inputs = ["IN"], Outputs = ["OUT"],
            Sequence = Seq(["0101100111011110"], (i, s) => ([i[0] && s == 1], i[0] ? 1 : 0)),
            Description = "Our flipper buttons chatter: one press flickers on and off for a moment before it settles.\n\nOnly pass a press through when it's real: OUT is 1 on a tick where IN is 1 and was also 1 on the tick before." },

        // ---------- Board jobs for the processor era: buses, arithmetic and registers ----------
        new() { Id = "checksum", Kind = LevelKind.Contract, Budget = 20, Title = "Packet checksum",
            Client = "NetCore Routers", Contact = "Amir Haddad, firmware", Payout = 420, MinCredits = 700, Requires = ["a-bus"],
            Inputs = ["A", "B"], InputWidths = [4, 4], Outputs = ["C"], OutputWidths = [4],
            Spec = i => B4(N(i, 0, 4) ^ N(i, 4, 4), 4), Cases = Cases(8, 24, 501, 0, 255, 0x0F, 0xF0, 0x5A, 0xA5),
            Description = "Our routers check every packet. The checksum of two 4-bit words is A XOR B, bit by bit: C0 = A0 XOR B0, and so on.\n\nA and B come in on buses; C goes out on one." },
        new() { Id = "popcount", Kind = LevelKind.Contract, Budget = 40, Title = "Bit counter",
            Client = "NetCore Routers", Contact = "Amir Haddad, firmware", Payout = 480, MinCredits = 700, Requires = ["a-bus"],
            Inputs = ["A"], InputWidths = [4], Outputs = ["N"], OutputWidths = [4],
            Spec = i => B4(i.Take(4).Count(b => b), 4),
            Description = "Our error checker needs to know how many bits of a word are 1.\n\nN (0 to 4) is the number of 1s in A.\n\nHint: a full adder adds three single bits. Add up the bits, then add the partial sums." },
        new() { Id = "shifter", Kind = LevelKind.Contract, Budget = 30, Title = "Scrolling ticker",
            Client = "Lumina Signs", Contact = "Rafael Cruz, LED signs", Payout = 500, MinCredits = 700, Requires = ["a-bus", "m-delay"],
            Inputs = ["IN"], Outputs = ["Q"], OutputWidths = [4],
            Sequence = Ticks(1, [1, 0, 1, 1, 0, 0, 0, 1, 1, 1, 1, 0, 1, 0, 0, 0], (i, s) => (B4(s, 4), ((s << 1) | (i[0] ? 1 : 0)) & 15)),
            Description = "Our ticker scrolls text one column per tick. Every tick, shift the 4 stored bits up by one: the new bit from IN goes into Q0, Q0 moves to Q1, and so on. Q3 falls off the end.\n\nQ starts at 0. This is a shift register." },
        new() { Id = "highscore", Kind = LevelKind.Contract, Budget = 90, Title = "High-score keeper",
            Client = "Arcadia Pinball", Contact = "Bea Lindqvist, cabinet hardware", Payout = 650, MinCredits = 1400, Requires = ["a-sub", "u-mux4"],
            Inputs = ["A", "B"], InputWidths = [4, 4], Outputs = ["MAX"], OutputWidths = [4],
            Spec = i => B4(Math.Max(N(i, 0, 4), N(i, 4, 4)), 4), Cases = Cases(8, 24, 502, 0, 255, 0x0F, 0xF0, 0x55, 0x56, 0x65, 0x9E),
            Description = "The table shows the higher of two scores. MAX is the bigger of A and B (either one when they're equal).\n\nHint: subtract and look at the carry. When subtracting, it's 1 exactly when A is at least B. HIGH gives a steady 1." },
        new() { Id = "distance", Kind = LevelKind.Contract, Budget = 140, Title = "Distance meter",
            Client = "Rotor Instruments", Contact = "Hugo Feld, sensors", Payout = 750, MinCredits = 1400, Requires = ["a-sub", "u-mux4"],
            Inputs = ["A", "B"], InputWidths = [4, 4], Outputs = ["D"], OutputWidths = [4],
            Spec = i => B4(Math.Abs(N(i, 0, 4) - N(i, 4, 4)), 4), Cases = Cases(8, 24, 503, 0, 255, 0x0F, 0xF0, 0x37, 0x73, 0x88),
            Description = "Two position sensors, A and B. We need how far apart they are: D = A − B or B − A, whichever isn't negative.\n\nHint: work out both, then let the carry decide. HIGH gives a steady 1." },
        new() { Id = "totaliser", Kind = LevelKind.Contract, Budget = 90, Title = "Coin totaliser",
            Client = "CoinOp Vending", Contact = "Sal Moreno, owner", Payout = 700, MinCredits = 1400, Requires = ["r-reg4", "a-add4"],
            Inputs = ["COIN", "CLEAR"], InputWidths = [4, 1], Outputs = ["TOTAL"], OutputWidths = [4],
            Sequence = Ticks(5, [2, 3, 0, 5, 16, 1, 1, 4, 0, 8, 7, 16, 9, 9, 0, 3],
                (i, s) => (B4(s, 4), i[4] ? 0 : (s + N(i, 0, 4)) & 15)),
            Description = "The new machines take coins worth 0 to 15 and keep a running total.\n\nOn every tick, add COIN to TOTAL (wrapping past 15, the display only has one digit). On a tick where CLEAR is 1, set TOTAL back to 0 instead.\n\nTOTAL starts at 0.\n\nHint: a REG4 whose LOAD is held at 1 stores every tick. HIGH gives a steady 1." },

        // Bitsy Robotics: a garage startup and its parcel robot, from the first job to the production run.
        new() { Id = "bitsy-bump", Kind = LevelKind.Contract, Budget = 20, Story = true, Title = "Bumpers",
            Client = "Bitsy Robotics", Contact = "Juno Reyes, founder", Payout = 200,
            Inputs = ["BUMP_L", "BUMP_R"], Outputs = ["STOP", "TURN_L", "TURN_R"],
            Spec = i => [i[0] || i[1], i[1] && !i[0], i[0] && !i[1]],
            Description = "We're two people in a garage building Bitsy, a little robot that carries parcels around offices. Our prototype keeps driving into walls.\n\nBitsy has a bumper on each side. STOP whenever either one is pressed. If only the left bumper (BUMP_L) hits, TURN_R away from it; if only the right one hits, TURN_L. If both hit, just stop." },
        new() { Id = "bitsy-line", Kind = LevelKind.Contract, Budget = 20, Story = true, Title = "Line follower",
            Client = "Bitsy Robotics", Contact = "Juno Reyes, founder", Payout = 240, Requires = ["bitsy-bump"],
            Inputs = ["SEN_L", "SEN_C", "SEN_R"], Outputs = ["MOTOR_L", "MOTOR_R", "LOST"],
            Spec = i => [i[1] || i[2], i[1] || i[0], !i[0] && !i[1] && !i[2]],
            Description = "No more dents in the walls, thank you! Next, Bitsy should follow the tape lines we stuck on the office floor.\n\nThree sensors look down: SEN_L, SEN_C and SEN_R are 1 when they see the line. Run the left motor (MOTOR_L) when the centre or right sensor sees it, and the right motor (MOTOR_R) when the centre or left one does. That steers Bitsy back onto the line. If no sensor sees it, Bitsy is LOST." },
        new() { Id = "bitsy-battery", Kind = LevelKind.Contract, Budget = 24, Story = true, Title = "Battery check",
            Client = "Bitsy Robotics", Contact = "Juno Reyes, founder", Payout = 320, MinCredits = 250, Requires = ["bitsy-line"],
            Inputs = ["B0", "B1", "DOCKED"], Outputs = ["GO_HOME", "CHARGE", "LOW"],
            Spec = i => { int b = N(i, 0, 2); return [b <= 1 && !i[2], i[2] && b < 3, b == 0]; },
            Description = "We showed Bitsy to our first real customer, and it ran out of power halfway across their office. Embarrassing.\n\nThe battery reports its level from 0 (empty) to 3 (full) on B1 B0. At level 1 or below, GO_HOME unless Bitsy is already DOCKED. While docked, CHARGE until the level reaches 3. Light the LOW lamp at level 0." },
        new() { Id = "bitsy-brake", Kind = LevelKind.Contract, Budget = 32, Story = true, Title = "Safe distance",
            Client = "Bitsy Robotics", Contact = "Juno Reyes, founder", Payout = 460, MinCredits = 700, Requires = ["bitsy-battery"],
            Inputs = ["D0", "D1", "S0", "S1"], Outputs = ["BRAKE"],
            Spec = i => [N(i, 0, 2) < N(i, 2, 2)],
            Description = "Good news: we signed our first customer, and Bitsy now drives between real people with real coffee.\n\nThe front sensor reports the distance to whatever is ahead on D1 D0 (0 to 3), and the wheels report the speed on S1 S0 (0 to 3). BRAKE when the distance is less than the speed." },
        new() { Id = "bitsy-warn", Kind = LevelKind.Contract, Budget = 22, Story = true, Title = "Bump memory",
            Client = "Bitsy Robotics", Contact = "Juno Reyes, founder", Payout = 520, MinCredits = 700, Requires = ["bitsy-brake", "m-hold"],
            Inputs = ["HIT", "RESET"], Outputs = ["WARN"],
            Sequence = Seq(["0100000010001000", "0000100000000110"], (i, s) => ([s == 1], i[1] ? 0 : i[0] ? 1 : s)),
            Description = "A customer says Bitsy nudged their desk while nobody was watching. They want to know when it happens.\n\nWhen HIT is 1, turn the WARN lamp on from the next tick and keep it on, even after the bump is over, until someone presses RESET. If both happen on the same tick, RESET wins." },
        new() { Id = "bitsy-parcels", Kind = LevelKind.Contract, Budget = 80, Story = true, Title = "Parcel slots",
            Client = "Bitsy Robotics", Contact = "Juno Reyes, founder", Payout = 950, MinCredits = 1400, Requires = ["bitsy-warn", "m-count"],
            Inputs = ["LOAD", "DROP"], Outputs = ["FULL", "EMPTY"],
            Sequence = Seq(["1101100011101000", "0000110110010111"], (i, s) =>
                ([s == 3, s == 0], i[0] && !i[1] ? Math.Min(s + 1, 3) : i[1] && !i[0] ? Math.Max(s - 1, 0) : s)),
            Description = "Bitsy is going into production! One last job before the first hundred roll off the line.\n\nBitsy carries up to 3 parcels. Keep count: LOAD adds one and DROP takes one away. The count can't go above 3 or below 0, and if both happen on the same tick it stays the same. Light FULL at 3 parcels and EMPTY at 0. The count starts at 0." },

        // Bitsy Robotics, a year later: the robot gets a brain. These jobs are programs for the processor the
        // player built in the CPU core lesson; ACC drives Bitsy's status lights.
        new() { Id = "bp-hello", Kind = LevelKind.Contract, Story = true, Title = "Hello, brain",
            Client = "Bitsy Robotics", Contact = "Juno Reyes, founder", Payout = 600, MinCredits = 1400, Requires = ["bitsy-parcels", Programs.CoreLevel],
            Inputs = CoreInputs, InputWidths = [1, 1, 1, 4], Outputs = CoreOutputs, OutputWidths = [4, 4],
            Program = new([0, 5, 9], []),
            Description = "It's been a year. Bitsy sells, but every new trick means a new board, and we're out of room. Then we saw your processor: one board, and the behaviour lives in a program. Let's try it.\n\nBitsy's status light shows ACC. As a first test, make it show 5, then 9, and stay on 9.\n\nWrite one instruction per line, like LDI 5. Line 0 runs first, then line 1 and so on; after line 15 the processor wraps round to line 0. To stop, end with a JMP to its own line." },
        new() { Id = "bp-countdown", Kind = LevelKind.Contract, Story = true, Title = "Countdown",
            Client = "Bitsy Robotics", Contact = "Juno Reyes, founder", Payout = 750, MinCredits = 1400, Requires = ["bp-hello"],
            Inputs = CoreInputs, InputWidths = [1, 1, 1, 4], Outputs = CoreOutputs, OutputWidths = [4, 4],
            Program = new([0, 9, 8, 7, 6, 5, 4, 3, 2, 1, 0], []),
            Description = "It works! Now something a board can't easily do: Bitsy counts down before it sets off, so people can step aside.\n\nCount ACC down from 9 to 0, then stop at 0.\n\nHint: a loop. SUB 1, then jump back, until JZ sees zero. A JMP to its own line stops the program." },
        new() { Id = "bp-blink", Kind = LevelKind.Contract, Story = true, Title = "Hazard lights",
            Client = "Bitsy Robotics", Contact = "Juno Reyes, founder", Payout = 800, MinCredits = 1400, Requires = ["bp-countdown"],
            Inputs = CoreInputs, InputWidths = [1, 1, 1, 4], Outputs = CoreOutputs, OutputWidths = [4, 4],
            Program = new([0], [15, 0]),
            Description = "When Bitsy is stuck, its lights should flash: all on (15), all off (0), on, off, for as long as it runs.\n\nA program that never ends is fine here. It's what most programs in machines do." },
        new() { Id = "bp-odometer", Kind = LevelKind.Contract, Story = true, Title = "Odometer",
            Client = "Bitsy Robotics", Contact = "Juno Reyes, founder", Payout = 900, MinCredits = 1400, Requires = ["bp-blink"],
            Inputs = CoreInputs, InputWidths = [1, 1, 1, 4], Outputs = CoreOutputs, OutputWidths = [4, 4],
            Program = new([], [0, 2, 4, 6, 8, 10, 12, 14]),
            Description = "The wheel sensor ticks every 10 cm, and the display counts in twos: 0, 2, 4 up to 14, then back to 0 and on again.\n\nYou'll be surprised how short this can be. What happens when you add 2 to 14 on 4 bits?" },
        new() { Id = "bp-patrol", Kind = LevelKind.Contract, Story = true, Title = "Patrol lights",
            Client = "Bitsy Robotics", Contact = "Juno Reyes, founder", Payout = 2000, MinCredits = 1400, Requires = ["bp-odometer"],
            Inputs = CoreInputs, InputWidths = [1, 1, 1, 4], Outputs = CoreOutputs, OutputWidths = [4, 4],
            Program = new([0], [1, 2, 4, 8, 4, 2]),
            Description = "Bitsy 2 is nearly ready, with your processor inside. Next up: the light bar. One light runs from end to end and back, like a scanner: 1, 2, 4, 8, 4, 2, then 1 again, forever.\n\nThe four lights are the four bits of ACC." },

        // Bitsy 2: programs that read the robot's sensors and drive its motors through CPU core 2.
        new() { Id = "b2-echo", Kind = LevelKind.Contract, Story = true, Title = "Remote control",
            Client = "Bitsy Robotics", Contact = "Juno Reyes, founder", Payout = 900, MinCredits = 1400, Requires = ["bp-patrol", "io-cpu"],
            Inputs = Core2Inputs, InputWidths = [1, 1, 1, 1, 4, 4], Outputs = Core2Outputs, OutputWidths = [4, 4, 4],
            Program = ProgramJob.React([3, 0, 9, 15, 6, 1], s => s),
            Description = "Bitsy 2 has your new core inside, wired to the robot: the radio receiver on IN, the four motor and light outputs on OUT.\n\nFirst, plain remote control: whatever comes in on IN goes straight out on OUT. The radio changes its value every 24 ticks, and by the end of each stretch OUT must show it." },
        new() { Id = "b2-bumper", Kind = LevelKind.Contract, Story = true, Title = "Bumper reflex",
            Client = "Bitsy Robotics", Contact = "Juno Reyes, founder", Payout = 1000, MinCredits = 1400, Requires = ["b2-echo"],
            Inputs = Core2Inputs, InputWidths = [1, 1, 1, 1, 4, 4], Outputs = Core2Outputs, OutputWidths = [4, 4, 4],
            Program = ProgramJob.React([0, 1, 0, 2, 3, 0, 2], s => s == 0 ? 3 : 0),
            Description = "Remember the bumper board you built for the first Bitsy? Now it's a few lines of code.\n\nIN: bit 0 is the left bumper, bit 1 the right one. OUT: bits 0 and 1 drive the two motors.\n\nWhile no bumper is pressed, drive (OUT = 3). As soon as either one is, stop (OUT = 0)." },
        new() { Id = "b2-battery", Kind = LevelKind.Contract, Story = true, Title = "Battery saver",
            Client = "Bitsy Robotics", Contact = "Juno Reyes, founder", Payout = 1100, MinCredits = 1400, Requires = ["b2-bumper"],
            Inputs = Core2Inputs, InputWidths = [1, 1, 1, 1, 4, 4], Outputs = Core2Outputs, OutputWidths = [4, 4, 4],
            Program = ProgramJob.React([15, 9, 4, 3, 7, 1, 0, 12], s => s < 4 ? 8 : 3),
            Description = "IN now carries the battery level, 0 (empty) to 15 (full).\n\nAbove 3, keep driving: OUT = 3. At 3 or below, head for the charger: OUT = 8 (bit 3 is the go-home signal).\n\nHint: there's no compare instruction. Which bits does a number below 4 have?" },
        new() { Id = "b2-line", Kind = LevelKind.Contract, Story = true, Finale = true, Title = "Line follower 2",
            Client = "Bitsy Robotics", Contact = "Juno Reyes, founder", Payout = 2500, MinCredits = 1400, Requires = ["b2-battery"],
            Inputs = Core2Inputs, InputWidths = [1, 1, 1, 1, 4, 4], Outputs = Core2Outputs, OutputWidths = [4, 4, 4],
            Program = ProgramJob.React([2, 1, 2, 4, 0, 2, 4, 1], s => s switch { 2 => 3, 1 => 2, 4 => 1, _ => 0 }),
            Description = "The job that started it all, back as a program: follow the tape on the floor. This is the last one before Bitsy 2 ships.\n\nIN: bit 0 is the left sensor, bit 1 the centre, bit 2 the right. One of them sees the line, or none.\n\nOUT: centre → 3 (straight ahead), left → 2 (turn left), right → 1 (turn right), no line → 0 (stop).\n\nYour program has 16 lines and 24 ticks to answer each reading. Keep it tight." },

        new() { Id = "sandbox", Kind = LevelKind.Sandbox, Title = "Sandbox",
            Inputs = ["IN0", "IN1", "IN2", "IN3"], Outputs = ["OUT0", "OUT1", "OUT2", "OUT3"],
            Description = "Free build with every chip you've unlocked. No tests: click inputs to toggle them and watch the signals flow." },
    ];

    public static int InCount(Node n) => n.Type switch
    {
        "IN" => 0,
        "OUT" => 1,
        _ => Chips[n.Type].Inputs.Length,
    };

    public static int OutCount(Node n) => n.Type switch
    {
        "IN" => 1,
        "OUT" => 0,
        _ => Chips[n.Type].Outputs.Length,
    };

    /// <summary>Parts the player may use in a level: NAND plus everything unlocked by other solved levels.</summary>
    public static List<string> Available(Level level, ISet<string> completed)
    {
        var list = new List<string> { "NAND" };
        // Memory parts come with the memory chapter and are then usable in the clocked chapters, contracts, the
        // sandbox and the workshop (not in the lessons that test a truth table).
        bool memory = Career.TutorialDone(completed) &&
            (level.Kind == LevelKind.Lesson && Career.ClockedChapters.Contains(level.Chapter) || level.Kind is LevelKind.Contract or LevelKind.Sandbox or LevelKind.Workshop);
        if (memory) list.Add("REG");
        // Splitting and joining buses: plain wiring, there from the first lesson with bus terminals on.
        if (Career.TutorialDone(completed) || level.HasBuses) list.AddRange(["HIGH", "SPLIT4", "JOIN4"]);
        // The bare clock signal, for latches built from gates: only where loops are allowed.
        if (memory && (level.IsSequential || level.IsSandbox)) list.Add("CLK");
        foreach (var l in Levels)
            if (l.Unlocks is { } u && completed.Contains(l.Id) && u != level.Unlocks)
                list.Add(u);
        if (!memory) list.RemoveAll(p => Chips[p].IsStateful);
        return list;
    }

    public static CircuitData NewCircuit(Level level)
    {
        var c = new CircuitData();
        double inTop = 48, outTop = 48 + (level.Inputs.Length - level.Outputs.Length) * 36;
        for (int i = 0; i < level.Inputs.Length; i++) c.Add("IN", 0, inTop + i * 72, i);
        for (int i = 0; i < level.Outputs.Length; i++) c.Add("OUT", 528, Math.Max(48, outTop) + i * 72, i);
        return c;
    }

    /// <summary>Checks that a saved circuit still matches the level definition.</summary>
    public static bool IsValid(CircuitData c, Level level)
    {
        if (c.Nodes.Any(n => !n.IsIO && !Chips.ContainsKey(n.Type))) return false;
        var ins = c.Nodes.Where(n => n.Type == "IN").Select(n => n.Index).Order().ToList();
        var outs = c.Nodes.Where(n => n.Type == "OUT").Select(n => n.Index).Order().ToList();
        return ins.SequenceEqual(Enumerable.Range(0, level.Inputs.Length))
            && outs.SequenceEqual(Enumerable.Range(0, level.Outputs.Length));
    }
}
