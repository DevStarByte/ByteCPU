using System.Buffers.Text;
using System.IO.Compression;
using System.Text.Json;

namespace ByteGPU.Sim;

/// <summary>
/// Turns a board into a short text code people can paste anywhere, and back.
/// The code carries the level it belongs to and any custom chips the board uses.
/// </summary>
public static class ShareCode
{
    const string Prefix = "BGPU1:";

    public sealed class Payload
    {
        public string Level { get; set; } = "";
        public List<Node> Nodes { get; set; } = [];
        public List<Wire> Wires { get; set; } = [];
        public List<CustomChip> Chips { get; set; } = [];
        public List<Note> Notes { get; set; } = [];
    }

    public static string Encode(Level level, CircuitData board, SaveGame save)
    {
        var payload = new Payload
        {
            Level = level.Id,
            Nodes = board.Nodes.Select(n => new Node { Id = n.Id, Type = n.Type, Index = n.Index, X = n.X, Y = n.Y, Color = n.Color }).ToList(),
            Wires = board.Wires.ToList(),
            Chips = UsedChips(board, save),
            Notes = board.Notes.ToList(),
        };
        var json = JsonSerializer.SerializeToUtf8Bytes(payload);
        using var packed = new MemoryStream();
        using (var brotli = new BrotliStream(packed, CompressionLevel.SmallestSize)) brotli.Write(json);
        return Prefix + Base64Url.EncodeToString(packed.ToArray());
    }

    /// <summary>Reads a code. Returns null and a reason when the text isn't a valid code.</summary>
    public static Payload? Decode(string? text, out string? error)
    {
        error = null;
        text = text?.Trim() ?? "";
        if (!text.StartsWith(Prefix, StringComparison.Ordinal))
        {
            error = Loc.T("That doesn't look like a ByteGPU code. Codes start with BGPU1:");
            return null;
        }
        try
        {
            var packed = Base64Url.DecodeFromChars(text.AsSpan(Prefix.Length));
            using var brotli = new BrotliStream(new MemoryStream(packed), CompressionMode.Decompress);
            using var json = new MemoryStream();
            brotli.CopyTo(json);
            return JsonSerializer.Deserialize<Payload>(json.ToArray()) ?? throw new InvalidDataException();
        }
        catch (Exception)
        {
            error = Loc.T("That code is damaged or incomplete. Try copying it again.");
            return null;
        }
    }

    /// <summary>Custom chips on the board, plus the chips inside them.</summary>
    static List<CustomChip> UsedChips(CircuitData board, SaveGame save)
    {
        var names = new HashSet<string>();
        var queue = new Queue<string>(board.Nodes.Select(n => n.Type).Where(Workshop.IsCustom));
        while (queue.Count > 0)
        {
            var name = queue.Dequeue();
            if (!names.Add(name)) continue;
            foreach (var inner in save.CustomChips.FirstOrDefault(c => c.Name == name)?.Uses ?? []) queue.Enqueue(inner);
        }
        return save.CustomChips.Where(c => names.Contains(c.Name)).ToList();
    }

    /// <summary>
    /// Adds the code's custom chips the player doesn't have yet. Chips with a name the player already
    /// uses are skipped; their names are returned so the player can be told.
    /// </summary>
    public static List<string> AddChips(Payload payload, SaveGame save)
    {
        var skipped = new List<string>();
        foreach (var chip in payload.Chips)
        {
            var mine = save.CustomChips.FirstOrDefault(c => c.Name == chip.Name);
            if (mine is not null)
            {
                if (!mine.Table.AsSpan().SequenceEqual(chip.Table)) skipped.Add(chip.Name);
                continue;
            }
            if (Library.Chips.ContainsKey(chip.Name))
            {
                skipped.Add(chip.Name); // clashes with a built-in part
                continue;
            }
            save.CustomChips.Add(chip);
            Workshop.Register(chip);
        }
        return skipped;
    }
}
