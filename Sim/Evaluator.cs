namespace ByteGPU.Sim;

/// <summary>Evaluates a combinational circuit for one set of input values.</summary>
public sealed class Evaluator
{
    readonly CircuitData circuit;
    readonly Dictionary<int, Node> byId;
    readonly Dictionary<(int node, int pin), (int node, int pin)> source = [];
    readonly Dictionary<int, bool[]> memo = [];
    readonly HashSet<int> visiting = [];
    readonly int outputCount;
    bool[] inputs = [];

    public bool HasCycle { get; private set; }
    /// <summary>Output pin values of every evaluated node (after <see cref="Run"/>).</summary>
    public IReadOnlyDictionary<int, bool[]> Values => memo;

    public Evaluator(CircuitData circuit, Level level)
    {
        this.circuit = circuit;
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

    /// <summary>Every input combination for the level, in binary counting order (input 0 is the low bit).</summary>
    public static bool[] Row(int row, int inputCount)
    {
        var v = new bool[inputCount];
        for (int i = 0; i < inputCount; i++) v[i] = ((row >> i) & 1) == 1;
        return v;
    }
}
