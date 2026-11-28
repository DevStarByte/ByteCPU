namespace ByteGPU.Sim;

/// <summary>
/// Evaluates a circuit for one set of input values. Memory parts output their stored state,
/// which comes from <c>state</c>; <see cref="NextState"/> works out what they store on the next tick.
/// </summary>
public sealed class Evaluator
{
    readonly CircuitData circuit;
    readonly Dictionary<int, Node> byId;
    readonly Dictionary<(int node, int pin), (int node, int pin)> source = [];
    readonly Dictionary<int, bool[]> memo = [];
    readonly HashSet<int> visiting = [];
    readonly int outputCount;
    readonly IReadOnlyDictionary<int, int> state;
    bool[] inputs = [];

    public bool HasCycle { get; private set; }
    /// <summary>Output pin values of every evaluated node (after <see cref="Run"/>).</summary>
    public IReadOnlyDictionary<int, bool[]> Values => memo;

    public Evaluator(CircuitData circuit, Level level, IReadOnlyDictionary<int, int>? state = null)
    {
        this.circuit = circuit;
        this.state = state ?? new Dictionary<int, int>();
        outputCount = level.Outputs.Length;
        byId = circuit.Nodes.ToDictionary(n => n.Id);
        foreach (var w in circuit.Wires)
            if (byId.ContainsKey(w.FromNode) && byId.ContainsKey(w.ToNode))
                source[(w.ToNode, w.ToPin)] = (w.FromNode, w.FromPin);
    }

    public bool[] Run(bool[] inputValues, bool evaluateAll = false)
    {
        inputs = inputValues;
        memo.Clear();
        var result = new bool[outputCount];
        foreach (var n in circuit.Nodes)
            if (n.Type == "OUT" && n.Index < outputCount)
                result[n.Index] = InputValue(n.Id, 0);
        if (evaluateAll)
            foreach (var n in circuit.Nodes)
                if (n.Type != "OUT") Outputs(n.Id);
        return result;
    }

    public bool InputValue(int nodeId, int pin) =>
        source.TryGetValue((nodeId, pin), out var s) && Outputs(s.node) is var o && s.pin < o.Length && o[s.pin];

    bool[] Outputs(int id)
    {
        if (memo.TryGetValue(id, out var cached)) return cached;
        var node = byId[id];
        if (!visiting.Add(id))
        {
            // Feedback loop: not allowed in these combinational puzzles.
            HasCycle = true;
            return new bool[Library.OutCount(node)];
        }

        bool[] outs;
        if (node.Type == "IN")
            outs = [node.Index < inputs.Length && inputs[node.Index]];
        else if (node.Type == "OUT")
            outs = [];
        else if (Library.Chips[node.Type] is { IsStateful: true } mem)
        {
            int bits = state.TryGetValue(id, out var v) ? v : 0;
            if (mem.StateEval is { } eval)
            {
                // A custom chip with memory: only the inputs that reach its outputs right away are read now,
                // so a loop through its memory is allowed, just like a loop through a REG.
                var ins = new bool[mem.Inputs.Length];
                foreach (int i in mem.DirectInputs) ins[i] = InputValue(id, i);
                outs = eval(ins, bits);
            }
            else
            {
                // A memory part shows what it stored on the last tick; it doesn't look at its inputs now.
                outs = new bool[mem.Outputs.Length];
                for (int i = 0; i < outs.Length; i++) outs[i] = ((bits >> i) & 1) == 1;
            }
        }
        else
        {
            var spec = Library.Chips[node.Type];
            var ins = new bool[spec.Inputs.Length];
            for (int i = 0; i < ins.Length; i++) ins[i] = InputValue(id, i);
            outs = spec.Eval(ins);
        }

        visiting.Remove(id);
        memo[id] = outs;
        return outs;
    }

    /// <summary>What every memory part stores on the next clock tick (call after <see cref="Run"/>).</summary>
    public Dictionary<int, int> NextState()
    {
        var next = new Dictionary<int, int>();
        foreach (var n in circuit.Nodes)
        {
            if (n.IsIO || !Library.Chips.TryGetValue(n.Type, out var spec) || !spec.IsStateful) continue;
            var ins = new bool[spec.Inputs.Length];
            for (int i = 0; i < ins.Length; i++) ins[i] = InputValue(n.Id, i);
            next[n.Id] = spec.Next!(ins, state.TryGetValue(n.Id, out var v) ? v : 0) & ((1 << spec.StateBits) - 1);
        }
        return next;
    }

    /// <summary>Every input combination for the level, in binary counting order (input 0 is the low bit).</summary>
    public static bool[] Row(int row, int inputCount)
    {
        var v = new bool[inputCount];
        for (int i = 0; i < inputCount; i++) v[i] = ((row >> i) & 1) == 1;
        return v;
    }
}
