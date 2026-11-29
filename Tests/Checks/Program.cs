// ByteCPU checks: every lesson and job can be solved with what the player has at that point.
//
//   dotnet run --project Tests/Checks
//
// For each level it wires a reference solution (from the parts the player has unlocked by then, or the
// built-in part itself) and runs it through the game's own simulator and tests. Programming jobs run a
// reference program on a reference CPU core board, and some deliberately wrong programs must fail.
// Exit code 0 when everything passes.
using ByteCPU.Sim;

int fails = 0;
Level L(string id) => Library.Levels.First(l => l.Id == id);

// Board helper: named nodes, wires by (node, pin name).
CircuitData board = null; Level level = null; Dictionary<string, Node> parts = null;
void New(string id) { level = L(id); board = Library.NewCircuit(level); foreach (var o in board.Nodes.Where(n => n.Type == "OUT")) o.X = 1180; parts = new(); }
int In(string name) => board.Nodes.First(n => n.Type == "IN" && level.Inputs[n.Index] == name).Id;
int Out(string name) => board.Nodes.First(n => n.Type == "OUT" && level.Outputs[n.Index] == name).Id;
void Part(string key, string type) { int k = parts.Count; parts[key] = board.Add(type, 264 + (k % 4) * 216, 24 + (k / 4) * 216); }
var boards = new Dictionary<string, CircuitData>();
int OutPin(string type, string pin) => Array.IndexOf(Library.Chips[type].Outputs, pin);
int InPin(string type, string pin) => Array.IndexOf(Library.Chips[type].Inputs, pin);
// from: "IN:A0" or "key.PIN"; to: "OUT:S0" or "key.PIN"
void W(string from, string to)
{
    int fn, fp, tn, tp;
    if (from.StartsWith("IN:")) { fn = In(from[3..]); fp = 0; }
    else { var (k, p) = Split(from); fn = parts[k].Id; fp = OutPin(parts[k].Type, p); }
    if (to.StartsWith("OUT:")) { tn = Out(to[4..]); tp = 0; }
    else { var (k, p) = Split(to); tn = parts[k].Id; tp = InPin(parts[k].Type, p); }
    if (fp < 0 || tp < 0) throw new Exception($"bad pin {from} -> {to}");
    board.Wires.Add(new Wire { FromNode = fn, FromPin = fp, ToNode = tn, ToPin = tp });
}
(string, string) Split(string s) { int i = s.LastIndexOf('.'); return (s[..i], s[(i + 1)..]); }

void Check(string what)
{
    bool ok;
    if (level.Sequence is { } seq)
    {
        IReadOnlyDictionary<int, int> state = new Dictionary<int, int>();
        ok = true;
        for (int t = 0; t < seq.Ticks; t++)
        {
            var ev = new Evaluator(board, level, state);
            var got = ev.Run(seq.Inputs[t], evaluateAll: true);
            if (ev.HasCycle || !seq.Expected[t].AsSpan().SequenceEqual(got))
            {
                ok = false;
                Console.WriteLine($"  tick {t}: want {string.Concat(seq.Expected[t].Select(b => b ? 1 : 0))} got {string.Concat(got.Select(b => b ? 1 : 0))}");
                break;
            }
            state = ev.NextState();
        }
    }
    else
    {
        var ev = new Evaluator(board, level);
        var rows = level.TestRows();
        ok = rows.All(r => level.Spec(r).AsSpan().SequenceEqual(ev.Run(r))) && !ev.HasCycle;
        Console.Write($"  ({rows.Length} cases)");
    }
    Console.WriteLine($"  {what}: {(ok ? "PASS" : "FAIL")}");
    if (!ok) fails++;
}

// The built-in parts against each lesson's spec (a board holding just that part).
foreach (var id in new[] { "a-add4", "a-inc", "a-sub", "a-zero", "u-mux4", "u-alu", "p-decode", "r-reg4", "r-pc", "io-decode" })
{
    New(id);
    var type = level.Unlocks;
    Part("x", type);
    var spec = Library.Chips[type];
    for (int k = 0; k < level.Inputs.Length; k++) W("IN:" + level.Inputs[k], "x." + spec.Inputs[k]);
    for (int k = 0; k < level.Outputs.Length; k++) W("x." + spec.Outputs[k], "OUT:" + level.Outputs[k]);
    Check($"{id} with the {type} part");
}

// Buses: double A with SPLIT4/JOIN4 and wires only.
New("a-bus"); Part("s", "SPLIT4"); Part("j", "JOIN4");
W("IN:A", "s.IN"); W("s.B0", "j.B1"); W("s.B1", "j.B2"); W("s.B2", "j.B3"); W("s.B3", "OUT:C"); W("j.OUT", "OUT:D");
Check("Buses: doubling with SPLIT4/JOIN4");

// ADD4 from full adders.
New("a-add4"); Part("sa", "SPLIT4"); Part("sb", "SPLIT4"); Part("j", "JOIN4");
W("IN:A", "sa.IN"); W("IN:B", "sb.IN"); W("j.OUT", "OUT:S");
for (int b = 0; b < 4; b++) { Part("f" + b, "FULL ADD"); W("sa.B" + b, $"f{b}.A"); W("sb.B" + b, $"f{b}.B"); W($"f{b}.SUM", "j.B" + b); }
W("IN:CIN", "f0.CIN"); for (int b = 1; b < 4; b++) W($"f{b - 1}.COUT", $"f{b}.CIN"); W("f3.COUT", "OUT:COUT");
Check("ADD4 from full adders"); boards["a-add4"] = board;

// INC4 from half adders (bit 0 = NOT A0, carry = A0).
New("a-inc"); Part("sa", "SPLIT4"); Part("j", "JOIN4"); Part("n", "NOT");
W("IN:A", "sa.IN"); W("j.OUT", "OUT:S"); W("sa.B0", "n.A"); W("n.Y", "j.B0");
Part("h1", "HALF ADD"); Part("h2", "HALF ADD"); Part("h3", "HALF ADD");
W("sa.B1", "h1.A"); W("sa.B0", "h1.B"); W("h1.SUM", "j.B1");
W("sa.B2", "h2.A"); W("h1.CARRY", "h2.B"); W("h2.SUM", "j.B2");
W("sa.B3", "h3.A"); W("h2.CARRY", "h3.B"); W("h3.SUM", "j.B3"); W("h3.CARRY", "OUT:C");
Check("INC4 from half adders");

// ADDSUB4: XOR on B, ADD4 with CIN = SUB.
New("a-sub"); Part("add", "ADD4"); Part("sb", "SPLIT4"); Part("j", "JOIN4");
W("IN:B", "sb.IN"); W("j.OUT", "add.B"); W("IN:A", "add.A"); W("add.S", "OUT:S");
for (int b = 0; b < 4; b++) { Part("x" + b, "XOR"); W("sb.B" + b, $"x{b}.A"); W("IN:SUB", $"x{b}.B"); W($"x{b}.Y", "j.B" + b); }
W("IN:SUB", "add.CIN"); W("add.COUT", "OUT:C");
Check("ADDSUB4 from XOR + ADD4");

// MUX4 from MUXes.
New("u-mux4"); Part("sa", "SPLIT4"); Part("sb", "SPLIT4"); Part("j", "JOIN4");
W("IN:A", "sa.IN"); W("IN:B", "sb.IN"); W("j.OUT", "OUT:O");
for (int b = 0; b < 4; b++) { Part("m" + b, "MUX"); W("IN:SEL", $"m{b}.SEL"); W("sa.B" + b, $"m{b}.A"); W("sb.B" + b, $"m{b}.B"); W($"m{b}.OUT", "j.B" + b); }
Check("MUX4 from MUXes");

// ALU4: ADDSUB4, AND/OR per bit, MUX per bit picks the logic op, MUX4 picks arithmetic vs logic, ZERO4.
New("u-alu"); Part("as", "ADDSUB4"); Part("m", "MUX4"); Part("z", "ZERO4"); Part("c", "AND"); Part("nf1", "NOT");
Part("sa", "SPLIT4"); Part("sb", "SPLIT4"); Part("lj", "JOIN4");
W("IN:A", "as.A"); W("IN:B", "as.B"); W("IN:A", "sa.IN"); W("IN:B", "sb.IN");
for (int b = 0; b < 4; b++)
{
    Part("and" + b, "AND"); Part("or" + b, "OR"); Part("lm" + b, "MUX");
    W("sa.B" + b, $"and{b}.A"); W("sb.B" + b, $"and{b}.B"); W("sa.B" + b, $"or{b}.A"); W("sb.B" + b, $"or{b}.B");
    W("IN:F0", $"lm{b}.SEL"); W($"and{b}.Y", $"lm{b}.A"); W($"or{b}.Y", $"lm{b}.B"); W($"lm{b}.OUT", "lj.B" + b);
}
W("as.S", "m.A"); W("lj.OUT", "m.B"); W("m.O", "OUT:R"); W("m.O", "z.A");
W("IN:F0", "as.SUB"); W("IN:F1", "m.SEL"); W("IN:F1", "nf1.A"); W("nf1.Y", "c.A"); W("as.C", "c.B"); W("c.Y", "OUT:C"); W("z.Z", "OUT:Z");
Check("ALU4 from ADDSUB4, gates, MUX4, ZERO4");

// REG4 from HOLDs.
New("r-reg4"); Part("sd", "SPLIT4"); Part("j", "JOIN4");
W("IN:D", "sd.IN"); W("j.OUT", "OUT:Q");
for (int b = 0; b < 4; b++) { Part("h" + b, "HOLD"); W("sd.B" + b, $"h{b}.D"); W("IN:LOAD", $"h{b}.LOAD"); W($"h{b}.Q", "j.B" + b); }
Check("REG4 from HOLDs");

// Program counter: REGs + INC4 + MUX4.
New("r-pc"); Part("inc", "INC4"); Part("m", "MUX4"); Part("j", "JOIN4"); Part("s", "SPLIT4");
for (int b = 0; b < 4; b++) { Part("r" + b, "REG"); W($"r{b}.Q", "j.B" + b); W("s.B" + b, $"r{b}.D"); }
W("j.OUT", "inc.A"); W("j.OUT", "OUT:PC"); W("inc.S", "m.A"); W("IN:A", "m.B"); W("m.O", "s.IN"); W("IN:JUMP", "m.SEL");
Check("PC from REGs, INC4, MUX4");

// Accumulator: REG4 + ALU4.
New("r-acc"); Part("acc", "REG4"); Part("alu", "ALU4");
W("acc.Q", "alu.A"); W("IN:N", "alu.B"); W("alu.R", "acc.D"); W("acc.Q", "OUT:ACC");
W("IN:F0", "alu.F0"); W("IN:F1", "alu.F1"); W("IN:WRITE", "acc.LOAD");
Check("Accumulator from REG4 + ALU4");

// CPU core.
New("p-cpu"); Part("pc", "PC4"); Part("acc", "REG4"); Part("dec", "DECODE"); Part("alu", "ALU4"); Part("z", "ZERO4"); Part("m", "MUX4");
W("IN:OP0", "dec.OP0"); W("IN:OP1", "dec.OP1"); W("IN:OP2", "dec.OP2"); W("z.Z", "dec.Z");
W("dec.F0", "alu.F0"); W("dec.F1", "alu.F1"); W("dec.PASS", "m.SEL"); W("dec.WRITE", "acc.LOAD"); W("dec.JUMP", "pc.JUMP");
W("acc.Q", "alu.A"); W("IN:N", "alu.B"); W("alu.R", "m.A"); W("IN:N", "m.B"); W("m.O", "acc.D");
W("acc.Q", "z.A"); W("IN:N", "pc.A"); W("pc.PC", "OUT:PC"); W("acc.Q", "OUT:ACC");
Check("CPU core"); boards["p-cpu"] = board;

// Board jobs for the processor era.
New("checksum"); Part("sa", "SPLIT4"); Part("sb", "SPLIT4"); Part("j", "JOIN4");
W("IN:A", "sa.IN"); W("IN:B", "sb.IN"); W("j.OUT", "OUT:C");
for (int b = 0; b < 4; b++) { Part("x" + b, "XOR"); W("sa.B" + b, $"x{b}.A"); W("sb.B" + b, $"x{b}.B"); W($"x{b}.Y", "j.B" + b); }
Check("Packet checksum");

New("popcount"); Part("sa", "SPLIT4"); Part("j", "JOIN4"); Part("f", "FULL ADD"); Part("h", "HALF ADD"); Part("x", "XOR"); Part("a", "AND");
W("IN:A", "sa.IN"); W("sa.B0", "f.A"); W("sa.B1", "f.B"); W("sa.B2", "f.CIN"); W("f.SUM", "h.A"); W("sa.B3", "h.B");
W("h.SUM", "j.B0"); W("f.COUT", "x.A"); W("h.CARRY", "x.B"); W("x.Y", "j.B1"); W("f.COUT", "a.A"); W("h.CARRY", "a.B"); W("a.Y", "j.B2");
W("j.OUT", "OUT:N");
Check("Bit counter");

New("shifter"); Part("j", "JOIN4");
for (int b = 0; b < 4; b++) { Part("r" + b, "REG"); W($"r{b}.Q", "j.B" + b); if (b > 0) W($"r{b - 1}.Q", $"r{b}.D"); }
W("IN:IN", "r0.D"); W("j.OUT", "OUT:Q");
Check("Scrolling ticker");

New("highscore"); Part("one", "NAND"); Part("as", "ADDSUB4"); Part("m", "MUX4");
W("one.Y", "as.SUB"); W("IN:A", "as.A"); W("IN:B", "as.B"); W("as.C", "m.SEL"); W("IN:B", "m.A"); W("IN:A", "m.B"); W("m.O", "OUT:MAX");
Check("High-score keeper");

New("distance"); Part("one", "NAND"); Part("ab", "ADDSUB4"); Part("ba", "ADDSUB4"); Part("m", "MUX4");
W("one.Y", "ab.SUB"); W("one.Y", "ba.SUB"); W("IN:A", "ab.A"); W("IN:B", "ab.B"); W("IN:B", "ba.A"); W("IN:A", "ba.B");
W("ab.C", "m.SEL"); W("ba.S", "m.A"); W("ab.S", "m.B"); W("m.O", "OUT:D");
Check("Distance meter");

New("totaliser"); Part("one", "NAND"); Part("acc", "REG4"); Part("add", "ADD4"); Part("m", "MUX4");
W("one.Y", "acc.LOAD"); W("acc.Q", "add.A"); W("IN:COIN", "add.B"); W("add.S", "m.A"); W("IN:CLEAR", "m.SEL"); W("m.O", "acc.D"); W("acc.Q", "OUT:TOTAL");
Check("Coin totaliser");

// Every contract on the random board can be reached: what it requires exists, and it isn't a story job.
foreach (var c in Career.Pool)
    foreach (var r in c.Requires)
        if (Library.Levels.All(l => l.Id != r)) { Console.WriteLine($"  {c.Id} requires missing level {r}: FAIL"); fails++; }

// A wire between different widths must not slip through: SPLIT4's B0 into a 4-bit pin reads only bit 0.
Console.WriteLine($"  width of IN:A on a-add4 = {Evaluator.PinWidth(Library.NewCircuit(L("a-add4")).Nodes.First(), 0, true, L("a-add4"))}");

// Unlock order sanity.
var completed = new HashSet<string>(Library.Levels.Where(l => l.Kind == LevelKind.Lesson && l.Chapter == "Basics").Select(l => l.Id));
var save = new SaveGame { Completed = completed };
foreach (var l in Career.Lessons.GroupBy(l => l.Chapter).Select(g => g.First()))
    Console.WriteLine($"  first of {l.Chapter,-10} open after basics: {Career.IsUnlocked(l, save)}");

// Old one-bit lessons and chips still behave: the basics and memory lessons with the built-in parts.
foreach (var id in new[] { "half", "full", "add2", "eq3", "m-toggle", "m-hold", "m-count" })
{
    New(id); var type = level.Unlocks; Part("x", type); var spec = Library.Chips[type];
    for (int k = 0; k < level.Inputs.Length; k++) W("IN:" + level.Inputs[k], "x." + spec.Inputs[k]);
    for (int k = 0; k < level.Outputs.Length; k++) W("x." + spec.Outputs[k], "OUT:" + level.Outputs[k]);
    Check($"{id} (single-bit) with the {type} part");
}

// Workshop: a chip with bus pins compiles, registers and works on a board.
var ws = Workshop.LevelFor("TWICE", ["A:4"], ["D:4"]);
var wb = Library.NewCircuit(ws);
{
    level = ws; board = wb; parts = new();
    Part("s", "SPLIT4"); Part("j", "JOIN4");
    W("IN:A", "s.IN"); W("s.B0", "j.B1"); W("s.B1", "j.B2"); W("s.B2", "j.B3"); W("j.OUT", "OUT:D");
}
var gs = new SaveGame();
Console.WriteLine($"  workshop save: {Workshop.Save(gs, ws, wb) ?? "ok"}, widths {string.Join(",", gs.CustomChips[0].InputWidths ?? [])}");
var twice = Library.Chips["TWICE"];
Console.WriteLine($"  TWICE(5) = {Bits.Get(twice.Eval(Evaluator.Row(5, 4)), 0, 4)} (want 10)");
var json = System.Text.Json.JsonSerializer.Serialize(gs.CustomChips[0]);
Console.WriteLine($"  saved chip JSON has InputWidths: {json.Contains("InputWidths")}");
var old = System.Text.Json.JsonSerializer.Serialize(new CustomChip { Name = "OLD", Inputs = ["A"], Outputs = ["Y"], Table = [1, 0] });
Console.WriteLine($"  a one-bit chip's JSON leaves widths out: {!old.Contains("Widths")}");
var bp = Blueprints.For(new SaveGame(), "REG");
level = bp.Level; board = bp.Board; Check("REG as a NAND flip-flop (loops + CLK)");
// Programming jobs: reference solutions on the CPU core board built above.
var cpu = boards["p-cpu"];
void Prog(string id, string text, bool expect)
{
    var lv = L(id);
    var job = lv.Program;
    var core = L(job.Core);
    var (rom, err) = Programs.Assemble(text, Programs.OpcodesFor(job.Core));
    if (err is not null) { Console.WriteLine($"  {id}: assemble error {err.Error}"); fails++; return; }
    var run = Programs.RunOn(boards[job.Core], core, job, rom);
    var reference = Programs.Reference(job, rom);
    bool same = run.Trace.Acc.SequenceEqual(reference.Acc) && run.Trace.Pc.SequenceEqual(reference.Pc) && run.Trace.Out.SequenceEqual(reference.Out);
    bool pass = Programs.Passes(job, run.Trace);
    bool ok = pass == expect && same && !run.Cycle;
    var shown = job.Reactive ? "wrong stretches " + string.Join(",", Programs.WrongStretches(job, run.Trace)) : "acc " + string.Join(" ", Programs.Collapse(run.Trace.Acc).Take(18));
    Console.WriteLine($"  {id} [{Programs.Length(text)} lines] {(expect ? "solves" : "rejects")}: {(ok ? "PASS" : "FAIL")}  {shown}{(same ? "" : "  (board differs from reference!)")}");
    if (!ok) fails++;
}
// CPU core 2: core 1 plus DECODE2, a MUX4 for IN, and a REG4 for the OUT port.
New("io-cpu"); Part("pc", "PC4"); Part("acc", "REG4"); Part("dec", "DECODE2"); Part("alu", "ALU4"); Part("z", "ZERO4"); Part("m", "MUX4"); Part("mi", "MUX4"); Part("ld", "OR"); Part("out", "REG4");
W("IN:OP0", "dec.OP0"); W("IN:OP1", "dec.OP1"); W("IN:OP2", "dec.OP2"); W("IN:OP3", "dec.OP3"); W("z.Z", "dec.Z");
W("dec.F0", "alu.F0"); W("dec.F1", "alu.F1"); W("dec.PASS", "m.SEL"); W("dec.JUMP", "pc.JUMP");
W("dec.WRITE", "ld.A"); W("dec.IN", "ld.B"); W("ld.Y", "acc.LOAD");
W("acc.Q", "alu.A"); W("IN:N", "alu.B"); W("alu.R", "m.A"); W("IN:N", "m.B");
W("m.O", "mi.A"); W("IN:IN", "mi.B"); W("dec.IN", "mi.SEL"); W("mi.O", "acc.D");
W("acc.Q", "z.A"); W("IN:N", "pc.A"); W("pc.PC", "OUT:PC"); W("acc.Q", "OUT:ACC");
W("acc.Q", "out.D"); W("dec.OUT", "out.LOAD"); W("out.Q", "OUT:OUT");
Check("CPU core 2"); boards["io-cpu"] = board;
Prog("bp-hello", "LDI 5\nLDI 9\nJMP 2", true);
Prog("bp-hello", "LDI 5\nLDI 9", false);
Prog("bp-countdown", "LDI 9\nSUB 1\nJZ 4\nJMP 1\nJMP 4", true);
Prog("bp-countdown", "LDI 9\nSUB 1\nJMP 1", false);
Prog("bp-blink", "LDI 15\nLDI 0\nJMP 0", true);
Prog("bp-blink", "OR 15\nAND 0", true);
Prog("bp-odometer", "ADD 2\nJMP 0", true);
Prog("bp-odometer", "ADD 2", false);
Prog("bp-patrol", "LDI 1\nADD 1\nADD 2\nADD 4\nSUB 4\nSUB 2\nSUB 1\nJMP 1", true);
Prog("bp-patrol", "LDI 1\nADD 1\nADD 2\nADD 4\nSUB 4\nSUB 2\nJMP 0", true);
Prog("b2-echo", "IN\nOUT\nJMP 0", true);
Prog("b2-echo", "IN\nJMP 0", false);
Prog("b2-bumper", "IN\nJZ 4\nLDI 0\nJMP 5\nLDI 3\nOUT\nJMP 0", true);
Prog("b2-battery", "IN\nAND 12\nJZ 5\nLDI 3\nJMP 6\nLDI 8\nOUT\nJMP 0", true);
Prog("b2-battery", "IN\nSUB 4\nJZ 5\nLDI 3\nJMP 6\nLDI 8\nOUT\nJMP 0", false);
Prog("b2-line", "IN\nSUB 2\nJZ 10\nIN\nSUB 1\nJZ 12\nIN\nJZ 14\nLDI 1\nJMP 14\nLDI 3\nJMP 14\nLDI 2\nJMP 14\nOUT\nJMP 0", true);
Console.WriteLine($"  core 1 rejects IN: {Programs.Assemble("IN", 8).Error?.Error}");
Console.WriteLine($"  assembler: {Programs.Assemble("LDX 3").Error?.Error}");
Console.WriteLine($"  assembler: {Programs.Assemble("LDI 20").Error?.Error}");
Console.WriteLine($"  assembler: {Programs.Assemble("; comment\n\nLDI 3 ; load").Error?.Error ?? "comments and blank lines ok"}");
Console.WriteLine(fails == 0 ? "ALL OK" : $"{fails} FAILED");
return fails == 0 ? 0 : 1;
