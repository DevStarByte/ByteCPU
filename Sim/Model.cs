namespace ByteGPU.Sim;

/// <summary>A placed component. Type is "IN", "OUT" or the name of a chip in <see cref="Library.Chips"/>.</summary>
public sealed class Node
{
    public int Id { get; set; }
    public string Type { get; set; } = "";
    /// <summary>For IN/OUT nodes: which level pin this node represents.</summary>
    public int Index { get; set; }
    public double X { get; set; }
    public double Y { get; set; }

    public bool IsIO => Type is "IN" or "OUT";
}

public sealed class Wire
{
    public int FromNode { get; set; }
    public int FromPin { get; set; }
    public int ToNode { get; set; }
    public int ToPin { get; set; }
}

public sealed class CircuitData
{
    public List<Node> Nodes { get; set; } = [];
    public List<Wire> Wires { get; set; } = [];
    public int NextId { get; set; } = 1;

    public Node Add(string type, double x, double y, int index = 0)
    {
        var n = new Node { Id = NextId++, Type = type, X = x, Y = y, Index = index };
        Nodes.Add(n);
        return n;
    }

    public void Remove(Node n)
    {
        Nodes.Remove(n);
        Wires.RemoveAll(w => w.FromNode == n.Id || w.ToNode == n.Id);
    }

    public int PartCount => Nodes.Count(n => !n.IsIO);
}

public enum ChipCategory { Gate, Arithmetic, Routing, Shader, Custom }

/// <summary>A component type: its pins and its logic.</summary>
public sealed class ChipSpec
{
    public required string Name { get; init; }
    public required string[] Inputs { get; init; }
    public required string[] Outputs { get; init; }
    public required Func<bool[], bool[]> Eval { get; init; }
    public required ChipCategory Category { get; init; }
    /// <summary>Small gates are drawn compact without pin labels.</summary>
    public bool IsGate { get; init; }
    /// <summary>Price per part in contracts, in credits.</summary>
    public int Cost { get; init; }
}

public enum LevelKind { Lesson, Contract, Sandbox, Workshop }

public sealed class Level
{
    public required string Id { get; init; }
    public required string Title { get; init; }
    public required string Description { get; init; }
    public required string[] Inputs { get; init; }
    public required string[] Outputs { get; init; }
    /// <summary>Expected behaviour. Null for the sandbox.</summary>
    public Func<bool[], bool[]>? Spec { get; init; }
    /// <summary>Chip that becomes available after solving this level.</summary>
    public string? Unlocks { get; init; }
    /// <summary>Inputs are X0..X2,Y0..Y2 and the result is shown on an 8x8 screen.</summary>
    public bool Screen { get; init; }
    public LevelKind Kind { get; init; }
    /// <summary>Contracts: the client company and the person who wrote the brief.</summary>
    public string? Client { get; init; }
    public string? Contact { get; init; }
    /// <summary>Contracts: credits paid on completion.</summary>
    public int Payout { get; init; }
    /// <summary>Contracts: career credits needed before the client will hire you.</summary>
    public int MinCredits { get; init; }
    /// <summary>Contracts that must be finished first (e.g. the chips a job builds on).</summary>
    public string[] Requires { get; init; } = [];
    /// <summary>Contracts: the most the parts may cost. Over budget, the client refuses delivery.</summary>
    public int Budget { get; init; }
    /// <summary>Contracts: part of the fixed storyline (always offered in order) rather than the random board.</summary>
    public bool Story { get; init; }

    /// <summary>Sidebar group the level is listed under.</summary>
    public string Section => Kind switch
    {
        LevelKind.Lesson => "Tutorial",
        LevelKind.Contract => "Contracts",
        LevelKind.Workshop => "Workshop",
        _ => "Free build",
    };

    public bool IsSandbox => Kind == LevelKind.Sandbox;
}
