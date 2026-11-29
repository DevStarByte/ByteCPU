namespace ByteGPU.Sim;

/// <summary>What's inside a part: the board it was built on, or why there isn't one.</summary>
/// <param name="Level">The level the board belongs to (its terminals and test mode). Null when there's no board.</param>
public sealed record Blueprint(Level? Level, CircuitData? Board, string Note);

/// <summary>Finds the board behind a part, for looking inside it.</summary>
public static class Blueprints
{
    public static Blueprint For(SaveGame save, string type)
    {
        if (save.CustomChips.FirstOrDefault(c => c.Name == type) is { } chip)
            return new(Workshop.LevelFor(chip), Clone(chip.Source), Loc.T("Your own chip, as you built it in the workshop."));

        switch (type)
        {
            case "NAND":
                return new(null, null, Loc.T("NAND is where everything starts. Every other part is built from NAND gates, so there's nothing smaller inside."));
            case "CLK":
                return new(null, null, Loc.T("CLK is the clock itself: it reads 0 while the logic settles, then pulses to 1 on every tick."));
            case "REG":
                return FlipFlop();
        }

        if (Library.Levels.FirstOrDefault(l => l.Unlocks == type) is { } level)
        {
            bool lesson = level.Kind == LevelKind.Lesson;
            string title = Loc.T(level.Title);
            if (!save.Completed.Contains(level.Id))
                return new(null, null, lesson
                    ? Loc.F("You build {0} yourself in the {1} lesson. Finish it and you can look inside here.", type, title)
                    : Loc.F("You build {0} yourself in the {1} contract. Finish it and you can look inside here.", type, title));
            if (save.Circuits.TryGetValue(level.Id, out var board) && Library.IsValid(board, level))
                return new(level, Clone(board), lesson
                    ? Loc.F("Your build from the {0} lesson.", title)
                    : Loc.F("Your build from the {0} contract.", title));
            return new(null, null, lesson
                ? Loc.F("{0} came from the {1} lesson, but your board from it isn't saved any more. Rebuild it there to see it here.", type, title)
                : Loc.F("{0} came from the {1} contract, but your board from it isn't saved any more. Rebuild it there to see it here.", type, title));
        }
        return new(null, null, Loc.F("{0} is a basic part with nothing to look inside.", type));
    }

    /// <summary>
    /// REG is a basic part, but it can be built from NANDs and the clock: a master-slave flip-flop. The
    /// first latch follows D while CLK is 0, the second copies it when CLK pulses.
    /// </summary>
    static Blueprint FlipFlop()
    {
        var delay = Library.Levels.First(l => l.Id == "m-delay");
        var level = new Level
        {
            Id = "inside:REG", Kind = LevelKind.Lesson, Chapter = "Memory", Title = "REG",
            Inputs = ["D"], Outputs = ["Q"], Sequence = delay.Sequence,
            Description = "",
        };
        var c = new CircuitData();
        int d = c.Add("IN", 0, 36).Id;
        int clk = c.Add("CLK", 0, 432).Id;
        int Nand(double x, double y) => c.Add("NAND", x, y).Id;
        void W(int a, int b, int pin) => c.Wires.Add(new Wire { FromNode = a, ToNode = b, ToPin = pin });

        int nclk = Nand(216, 432);
        int ms = Nand(408, 24), mr = Nand(408, 216), mq = Nand(624, 24), mqb = Nand(624, 216);
        int ss = Nand(840, 24), sr = Nand(840, 216), sq = Nand(1056, 24), sqb = Nand(1056, 216);
        int q = c.Add("OUT", 1272, 36).Id;

        W(clk, nclk, 0); W(clk, nclk, 1);
        // Master latch: open while CLK is 0.
        W(d, ms, 0); W(nclk, ms, 1);
        W(ms, mr, 0); W(nclk, mr, 1);
        W(ms, mq, 0); W(mqb, mq, 1);
        W(mr, mqb, 0); W(mq, mqb, 1);
        // Slave latch: copies the master while CLK is 1.
        W(mq, ss, 0); W(clk, ss, 1);
        W(ss, sr, 0); W(clk, sr, 1);
        W(ss, sq, 0); W(sqb, sq, 1);
        W(sr, sqb, 0); W(sq, sqb, 1);
        W(sq, q, 0);
        return new(level, c, Loc.T("REG is a basic part, but this is how you could build one from 9 NANDs and the clock: two latches in a row, a master-slave flip-flop."));
    }

    static CircuitData Clone(CircuitData c) =>
        System.Text.Json.JsonSerializer.Deserialize<CircuitData>(System.Text.Json.JsonSerializer.Serialize(c))!;
}
