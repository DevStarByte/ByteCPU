namespace ByteCPU.Sim;

/// <summary>
/// Career progression: the tutorial gate, a random board of contract offers, the fixed
/// storyline jobs, profit-based credits and ranks.
/// </summary>
public static class Career
{
    public sealed record Rank(string Title, int Credits);

    public static readonly Rank[] Ranks =
    [
        new("Apprentice", 0),
        new("Technician", 250),
        new("Engineer", 700),
        new("Senior engineer", 1400),
        new("Chip architect", 3000),
    ];

    public const int BoardSize = 4;

    public static IEnumerable<Level> Lessons => Library.Levels.Where(l => l.Kind == LevelKind.Lesson);
    public static IEnumerable<Level> Contracts => Library.Levels.Where(l => l.Kind == LevelKind.Contract);
    public static IEnumerable<Level> Story => Contracts.Where(l => l.Story);
    public static IEnumerable<Level> Pool => Contracts.Where(l => !l.Story);

    public static Level ById(string id) => Library.Levels.First(l => l.Id == id);

    /// <summary>
    /// The chapters each tutorial chapter builds on. Its first lesson opens once they're all finished;
    /// the basics need nothing.
    /// </summary>
    public static readonly Dictionary<string, string[]> ChapterNeeds = new()
    {
        ["Arithmetic"] = ["Basics"],
        ["ALU"] = ["Arithmetic"],
        ["Memory"] = ["Basics"],
        ["Registers"] = ["ALU", "Memory"],
        ["Processor"] = ["Registers"],
        ["Input and output"] = ["Processor"],
    };

    /// <summary>Chapters whose lessons run on the clock, so memory parts are allowed in them.</summary>
    public static readonly HashSet<string> ClockedChapters = ["Memory", "Registers", "Processor", "Input and output"];

    public static bool ChapterDone(string chapter, ISet<string> completed) =>
        Lessons.Where(l => l.Chapter == chapter).All(l => completed.Contains(l.Id));

    public static string[] NeedsOf(string chapter) => ChapterNeeds.TryGetValue(chapter, out var needs) ? needs : [];

    /// <summary>The basics chapter is the tutorial: finishing it opens contracts, the workshop and the next chapters.</summary>
    public static bool TutorialDone(ISet<string> completed) =>
        Lessons.Where(l => l.Chapter == "Basics").All(l => completed.Contains(l.Id));

    /// <summary>Credits earned for the rank: the best profit on each delivered job (a loss counts as 0).</summary>
    public static int Credits(SaveGame save) => save.Earnings.Values.Sum(v => Math.Max(0, v));

    /// <summary>What a new company starts with.</summary>
    public const int StartCapital = 100;

    public static int Cash(SaveGame save) => save.Cash ?? StartCapital;

    /// <summary>Take the job: the client pays the fee up front.</summary>
    public static void Accept(SaveGame save, Level c)
    {
        if (save.Completed.Contains(c.Id) || !save.Accepted.Add(c.Id)) return;
        save.Cash = Cash(save) + c.Payout;
    }

    /// <summary>Hand an accepted job back unfinished: the fee goes back to the client and the offer leaves the board.</summary>
    public static void GiveBack(SaveGame save, Level c)
    {
        if (!save.Accepted.Remove(c.Id)) return;
        save.Cash = Cash(save) - c.Payout;
        if (save.Board.Contains(c.Id)) Decline(save, c);
    }

    /// <summary>
    /// A first delivery: the parts are paid from the company's money. A job started without accepting it
    /// first (from the sidebar) gets its fee now.
    /// </summary>
    public static void PayDelivery(SaveGame save, Level c, int partsCost)
    {
        int fee = save.Accepted.Remove(c.Id) ? 0 : c.Payout;
        save.Cash = Cash(save) + fee - partsCost;
    }

    public const int MinCompanyName = 2, MaxCompanyName = 24;

    /// <summary>The player still has to name their company before taking contracts.</summary>
    public static bool NeedsCompanyName(SaveGame save) => TutorialDone(save.Completed) && string.IsNullOrWhiteSpace(save.CompanyName);

    /// <summary>A company name tidied up: trimmed, with runs of spaces collapsed.</summary>
    public static string CleanCompanyName(string name) =>
        string.Join(' ', name.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries));

    /// <summary>What's wrong with a company name, or null when it's fine.</summary>
    public static string? CompanyNameProblem(string name)
    {
        if (name.Length < MinCompanyName) return Loc.F("Give your company a name of at least {0} characters.", MinCompanyName);
        if (name.Length > MaxCompanyName) return Loc.F("Company names can be up to {0} characters.", MaxCompanyName);
        if (name.Any(char.IsControl)) return Loc.T("Use letters, numbers and punctuation only.");
        return null;
    }

    public static Rank RankFor(int credits) => Ranks.Last(r => credits >= r.Credits);

    public static Rank? NextRank(int credits) => Ranks.FirstOrDefault(r => r.Credits > credits);

    /// <summary>What the parts on a board cost, in credits.</summary>
    public static int Cost(CircuitData c) =>
        c.Nodes.Where(n => !n.IsIO && Library.Chips.ContainsKey(n.Type)).Sum(n => Library.Chips[n.Type].Cost);

    /// <summary>Saves from before profits existed: count each delivered contract at its full payout.</summary>
    public static void Migrate(SaveGame save)
    {
        foreach (var c in Contracts)
            if (save.Completed.Contains(c.Id) && !save.Earnings.ContainsKey(c.Id))
                save.Earnings[c.Id] = c.Payout;
        // Lessons added after a save was made (NOR, XNOR): count them as done when a later lesson of the
        // same chapter is, so finished tutorials don't lock again. They stay open for replay.
        foreach (var chapter in Lessons.GroupBy(l => l.Chapter))
        {
            var list = chapter.ToList();
            int last = list.FindLastIndex(l => save.Completed.Contains(l.Id));
            for (int i = 0; i < last; i++) save.Completed.Add(list[i].Id);
        }
        if (save.BoardSeed == 0) save.BoardSeed = Random.Shared.Next(1, int.MaxValue);
        // Saves from before company money: start with the capital plus everything earned so far.
        save.Cash ??= StartCapital + Credits(save);
        save.Accepted.RemoveWhere(save.Completed.Contains);
        RefillBoard(save);
    }

    /// <summary>A board job the player's rank allows (tutorial done, enough credits).</summary>
    static bool Eligible(Level c, SaveGame save) =>
        TutorialDone(save.Completed) && Credits(save) >= c.MinCredits && !save.Completed.Contains(c.Id)
        && c.Requires.All(save.Completed.Contains);

    /// <summary>Drops offers that are done or no longer valid, then fills empty slots with random eligible jobs.</summary>
    public static void RefillBoard(SaveGame save, string? exclude = null)
    {
        save.Board.RemoveAll(id => Library.Levels.All(l => l.Id != id) || save.Completed.Contains(id));
        while (save.Board.Count < BoardSize)
        {
            var candidates = Pool.Where(c => Eligible(c, save) && !save.Board.Contains(c.Id) && c.Id != exclude).ToList();
            if (candidates.Count == 0) break;
            var rng = new Random(unchecked(save.BoardSeed + save.BoardDraws++ * 7919));
            save.Board.Add(candidates[rng.Next(candidates.Count)].Id);
        }
    }

    /// <summary>Turn an offer down; another random job takes its slot.</summary>
    public static void Decline(SaveGame save, Level c)
    {
        save.Board.Remove(c.Id);
        RefillBoard(save, exclude: c.Id);
    }

    /// <summary>
    /// Storyline jobs the player can take right now, at most one per client (each story is a chain).
    /// Locked ones are never recommended.
    /// </summary>
    public static IEnumerable<Level> FeaturedStories(SaveGame save) =>
        Story.Where(l => !save.Completed.Contains(l.Id) && IsUnlocked(l, save)).DistinctBy(l => l.Client);

    public static IEnumerable<Level> Offers(SaveGame save) => save.Board.Select(ById);

    /// <summary>Lessons in order; contracts when offered (board or storyline) or already delivered (to improve profit).</summary>
    public static bool IsUnlocked(Level level, SaveGame save)
    {
        var completed = save.Completed;
        switch (level.Kind)
        {
            case LevelKind.Sandbox:
            case LevelKind.Workshop:
                return true;
            case LevelKind.Lesson:
                // Lessons go in order within a chapter; a chapter opens once the chapters it builds on are done
                // (Memory and Arithmetic both open after the basics, so they can be played in either order).
                var chapter = Lessons.Where(l => l.Chapter == level.Chapter).ToList();
                int i = chapter.IndexOf(level);
                if (i > 0) return completed.Contains(chapter[i - 1].Id);
                return NeedsOf(level.Chapter).All(c => ChapterDone(c, completed));
            default:
                if (completed.Contains(level.Id)) return true;
                if (!TutorialDone(completed) || Credits(save) < level.MinCredits) return false;
                return level.Story ? level.Requires.All(completed.Contains) : save.Board.Contains(level.Id);
        }
    }

    /// <summary>Why a level is still locked, in the player's words.</summary>
    public static string LockReason(Level level, SaveGame save)
    {
        var completed = save.Completed;
        if (level.Kind == LevelKind.Lesson)
        {
            if (level != Lessons.First(l => l.Chapter == level.Chapter)) return Loc.T("Finish the previous lesson first.");
            var chapters = NeedsOf(level.Chapter).Where(c => !ChapterDone(c, completed)).ToList();
            if (chapters.Count == 0) return Loc.T("Finish the previous lesson first.");
            return chapters is ["Basics"]
                ? Loc.T("Finish the basics first.")
                : Loc.F("Finish these chapters first: {0}.", string.Join(", ", chapters.Select(Loc.T)));
        }
        if (!TutorialDone(completed)) return Loc.T("Finish the tutorial to open the contract board.");
        if (Credits(save) < level.MinCredits) return Loc.F("Requires the rank {0}.", Loc.T(RankFor(level.MinCredits).Title));
        var missing = level.Requires.Where(r => !completed.Contains(r)).Select(r => Loc.T(ById(r).Title)).ToList();
        return missing.Count > 0 ? Loc.F("Finish first: {0}.", string.Join(", ", missing)) : Loc.T("Not on offer right now.");
    }

    /// <summary>Where "Continue" should take the player.</summary>
    public static Level NextUp(SaveGame save)
    {
        var completed = save.Completed;
        return Lessons.FirstOrDefault(l => l.Chapter == "Basics" && !completed.Contains(l.Id))
            ?? FeaturedStories(save).FirstOrDefault()
            ?? Offers(save).FirstOrDefault()
            ?? Lessons.FirstOrDefault(l => !completed.Contains(l.Id))
            ?? Library.Levels.First(l => l.IsSandbox);
    }
}
