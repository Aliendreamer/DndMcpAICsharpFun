using DndMcpAICsharpFun.Domain;

namespace DndMcpAICsharpFun.Features.Cosmere.Heroes;

/// <summary>What a hero may spend up to its level, everything counted from level 1.</summary>
/// <param name="Either">How many times the player takes one more rank or one more talent.</param>
/// <param name="AnyExpertises">Expertises of any kind.</param>
public sealed record HeroAllowance(
    int AttributePoints, int SkillRanks, int Talents, int Either, int CulturalExpertises, int AnyExpertises);

/// <param name="Problems">What is more than the book allows, or not allowed at all.</param>
/// <param name="Open">What is still to choose.</param>
public sealed record SheetAnswer(IReadOnlyList<string> Problems, IReadOnlyList<string> Open);

/// <summary>Whether a sheet's choices are those the book gives for its level. Pure.</summary>
public static class SheetCheck
{
    /// <summary>The field of a starting kit that gives one more expertise.</summary>
    public const string KitExpertise = "additionalExpertise";

    // A talent the level, the ancestry or the path gives, from this level on.
    private sealed record Slot(int Level, Func<CosmereRecord, bool> Takes, string Open);

    public static HeroAllowance Allowed(CosmereSheet sheet, HeroRulebook book)
    {
        var rows = book.Levels.Until(sheet.Level).ToList();
        var ancestry = Ancestry(sheet, book);
        var score = CosmereSheetRules.Work(sheet with { Form = null }, book).Attributes[book.Rules.Creation.ExpertisesFor];
        var kit = book.Records.GetValueOrDefault(sheet.Kit ?? "")?.Fields.TryGetProperty(KitExpertise, out _) == true ? 1 : 0;
        return new HeroAllowance(
            (ancestry?.Points ?? book.Rules.Creation.Points) + rows.Skip(1).Sum(r => r.AttributePoints),
            rows.Where(r => !r.RankOrTalent).Sum(r => r.SkillRanks) + (Path(sheet, book)?.StartingSkill is null ? 0 : 1),
            rows.Where(r => !r.RankOrTalent).Sum(r => r.Talents)
            + (ancestry?.Talents.Count ?? 0) + (ancestry?.Bonus.Sum(b => b.Levels.Count(l => l <= sheet.Level)) ?? 0),
            rows.Count(r => r.RankOrTalent),
            book.Rules.Creation.CulturalExpertises,
            Math.Max(0, score) + kit);
    }

    /// <summary>The most points the hero may put into the attribute now.</summary>
    public static int Highest(CosmereSheet sheet, HeroRulebook book, CosmereAttribute attribute)
    {
        var limit = Ancestry(sheet, book)?.Limits?.FirstOrDefault(l => l.Attribute == attribute);
        return sheet.Level == 1
            ? limit?.HighestAtFirst ?? book.Rules.Creation.HighestAtFirst
            : limit?.Highest ?? book.Rules.Creation.Highest;
    }

    public static SheetAnswer Of(CosmereSheet sheet, HeroRulebook book, int? era = null)
    {
        List<string> problems = [], open = [];
        var allowed = Allowed(sheet, book);
        var ancestry = Ancestry(sheet, book);
        var path = Path(sheet, book);

        if (ancestry is null) open.Add("Choose an ancestry.");
        else if (era is not null && book.Records.GetValueOrDefault(ancestry.Record)?.Era() is { } its && its != era)
            problems.Add($"This ancestry belongs to era {its}.");
        if (path is null) open.Add("Choose a starting path.");
        else if (!path.CanStart) problems.Add($"A hero can't start with {path.Name}.");
        if (sheet.Ideals < 0 || sheet.Ideals > book.Rules.Ideals.Count) problems.Add("There are not that many Ideals.");

        Attributes(sheet, book, allowed, problems, open);
        var ranksOver = Skills(sheet, book, allowed, path, problems, open);
        Talents(sheet, book, era, allowed.Either - ranksOver, ancestry, path, problems, open);
        Expertises(sheet, book, allowed, problems, open);
        Gifts(sheet, ancestry, problems, open);
        Powers(sheet, book, era, problems, open);
        if (sheet.Form is { } form && Forms(sheet, book).All(f => f.Id != form)) problems.Add("The hero can't take this form.");
        return new SheetAnswer(problems, open);
    }

    private static HeroAncestry? Ancestry(CosmereSheet sheet, HeroRulebook book) =>
        book.Rules.Ancestries.FirstOrDefault(a => a.Record == sheet.Ancestry);

    private static HeroPath? Path(CosmereSheet sheet, HeroRulebook book) =>
        book.Rules.Paths.FirstOrDefault(p => p.Name == sheet.StartingPath);

    private static string Count(int count, string what) => count == 1 ? $"1 {what}" : $"{count} {what}s";

    private static void Attributes(CosmereSheet sheet, HeroRulebook book, HeroAllowance allowed, List<string> problems, List<string> open)
    {
        foreach (var (attribute, points) in sheet.Attributes)
        {
            if (points < 0) problems.Add($"{attribute} is below 0.");
            else if (points > Highest(sheet, book, attribute)) problems.Add($"{attribute} can have {Highest(sheet, book, attribute)} at most.");
        }

        var left = allowed.AttributePoints - sheet.Attributes.Values.Sum();
        if (left < 0) problems.Add($"{Count(-left, "attribute point")} too many.");
        if (left > 0) open.Add($"{Count(left, "attribute point")} left.");
    }

    /// <returns>The ranks taken in place of a talent.</returns>
    private static int Skills(
        CosmereSheet sheet, HeroRulebook book, HeroAllowance allowed, HeroPath? path, List<string> problems, List<string> open)
    {
        var known = CosmereSheetRules.Work(sheet, book).Skills;
        var highest = book.Levels[sheet.Level].HighestRank;
        foreach (var (name, ranks) in sheet.SkillRanks)
        {
            if (known.FirstOrDefault(s => s.Name == name) is not { } skill) problems.Add($"The hero has no skill {name}.");
            else if (ranks < 0) problems.Add($"{name} is below 0.");
            else if (skill.OwnRanks > highest) problems.Add($"{name} can have {Count(highest, "rank")} at most at this level.");
        }

        if (path?.StartingSkill is { } starting && sheet.SkillRanks.GetValueOrDefault(starting) < 1)
            problems.Add($"{path.Name} starts with a rank in {starting}.");

        var over = sheet.SkillRanks.Values.Sum() - allowed.SkillRanks;
        if (over > allowed.Either) problems.Add($"{Count(over - allowed.Either, "skill rank")} too many.");
        if (over < 0) open.Add($"{Count(-over, "skill rank")} left.");
        return Math.Clamp(over, 0, allowed.Either);
    }

    private static void Talents(
        CosmereSheet sheet, HeroRulebook book, int? era, int either, HeroAncestry? ancestry, HeroPath? path,
        List<string> problems, List<string> open)
    {
        var taken = new List<(TakenTalent Talent, CosmereRecord Record)>();
        foreach (var talent in sheet.Talents.OrderBy(t => t.Level))
        {
            if (book.Records.GetValueOrDefault(talent.Id) is not { Kind: HeroRecords.Talent } record) problems.Add("One talent isn't in the book.");
            else if (talent.Level < 1 || talent.Level > sheet.Level) problems.Add($"{record.Name} is taken at a level the hero doesn't have.");
            else taken.Add((talent, record));
        }

        var filled = Fill(taken, Slots(sheet, book, either, ancestry, path));
        problems.AddRange(filled.Without.Select(r => $"{r.Name}: no talent is left for it at that level."));
        open.AddRange(filled.Free.Select(s => s.Open));
        problems.AddRange(Closed(taken, sheet, book, era));
        ChosenExpertises(taken, book, problems, open);
    }

    private static List<Slot> Slots(CosmereSheet sheet, HeroRulebook book, int either, HeroAncestry? ancestry, HeroPath? path)
    {
        List<Slot> slots = [];
        foreach (var row in book.Levels.Until(sheet.Level))
        {
            if (row.RankOrTalent && either-- <= 0) continue;
            for (var i = 0; i < row.Talents; i++)
            {
                // The first one is the starting path's own.
                slots.Add(row.Level == 1 && i == 0 && path is not null
                    ? new Slot(1, r => r.Id == path.KeyTalent, $"The first talent of {path.Name}.")
                    : new Slot(row.Level, _ => true, $"A talent of level {row.Level}."));
            }
        }

        if (ancestry is null) return slots;
        slots.AddRange(ancestry.Talents.Select(id => new Slot(1, r => r.Id == id, "The talent every hero of this ancestry has.")));
        foreach (var bonus in ancestry.Bonus)
        {
            var from = (bonus.FromOwnTree, bonus.FromHeroicPaths) switch
            {
                (true, true) => "the ancestry or a heroic path",
                (true, false) => "the ancestry",
                _ => "a heroic path",
            };
            slots.AddRange(bonus.Levels.Where(l => l <= sheet.Level).Select(level => new Slot(
                level,
                Takes(ancestry, bonus, book),
                $"The bonus talent of level {level}, from {from}.")));
        }

        return slots;
    }

    private static Func<CosmereRecord, bool> Takes(HeroAncestry ancestry, BonusTalent bonus, HeroRulebook book)
    {
        var heroic = book.Rules.Paths.Where(p => p.Kind == PathKind.Heroic).SelectMany(p => p.Trees).ToHashSet(StringComparer.Ordinal);
        return r => (bonus.FromOwnTree && r.Tree() == ancestry.Tree) || (bonus.FromHeroicPaths && heroic.Contains(r.Tree()));
    }

    /// <summary>The bonus talents the ancestry gives at this very level: what each may be.</summary>
    internal static IReadOnlyList<Func<CosmereRecord, bool>> BonusAt(CosmereSheet sheet, HeroRulebook book, int level) =>
        Ancestry(sheet, book) is not { } ancestry ? [] :
        [.. ancestry.Bonus.SelectMany(b => b.Levels.Where(l => l == level).Select(_ => Takes(ancestry, b, book)))];

    // Gives each talent a slot of its own level or an earlier one; a talent moves on when another one fits nowhere else.
    private static (List<CosmereRecord> Without, List<Slot> Free) Fill(List<(TakenTalent Talent, CosmereRecord Record)> taken, List<Slot> slots)
    {
        var holder = new int?[slots.Count];
        bool Place(int talent, HashSet<int> tried)
        {
            for (var s = 0; s < slots.Count; s++)
            {
                if (slots[s].Level > taken[talent].Talent.Level || !slots[s].Takes(taken[talent].Record) || !tried.Add(s)) continue;
                if (holder[s] is { } other && !Place(other, tried)) continue;
                holder[s] = talent;
                return true;
            }

            return false;
        }

        var without = Enumerable.Range(0, taken.Count).Where(t => !Place(t, [])).Select(t => taken[t].Record).ToList();
        return (without, [.. slots.Where((_, s) => holder[s] is null)]);
    }

    // Built up from nothing, so talents that only open each other stay closed.
    private static IEnumerable<string> Closed(
        List<(TakenTalent Talent, CosmereRecord Record)> taken, CosmereSheet sheet, HeroRulebook book, int? era)
    {
        List<TakenTalent> placed = [];
        var waiting = taken.ToList();
        for (var i = 0; i < waiting.Count;)
        {
            if (Judge(waiting[i]) is not { Free: true }) { i++; continue; }
            placed.Add(waiting[i].Talent);
            waiting.RemoveAt(i);
            i = 0;
        }

        foreach (var left in waiting)
        {
            var answer = Judge(left);
            yield return answer.Taken
                ? $"{left.Record.Name} is taken twice."
                : $"{left.Record.Name} is closed: {string.Join("; ", answer.Missing)}.";
        }

        foreach (var (talent, record) in taken.Where(t => !t.Talent.AgreedByGm && !waiting.Contains(t)))
        {
            var asks = Judge((talent, record)).AskGm;
            if (asks.Count > 0) yield return $"{record.Name}: does the GM agree? {string.Join("; ", asks)}.";
        }

        TalentAnswer Judge((TakenTalent Talent, CosmereRecord Record) talent) =>
            new TalentRules(sheet with { Level = talent.Talent.Level, Talents = placed }, book, era).Judge(talent.Record);
    }

    private static void ChosenExpertises(
        List<(TakenTalent Talent, CosmereRecord Record)> taken, HeroRulebook book, List<string> problems, List<string> open)
    {
        foreach (var (talent, record) in taken)
        {
            var gains = Choices(book, talent.Id);
            var chosen = talent.Expertises ?? [];
            if (chosen.Count > gains.Count || chosen.Any(c => !gains.Any(g => Fits(g, c)))) problems.Add($"{record.Name} doesn't give these expertises.");
            else if (chosen.Count < gains.Count) open.Add($"{record.Name}: {Count(gains.Count - chosen.Count, "expertise")} to choose.");
        }
    }

    /// <summary>The expertises the talent lets the player choose.</summary>
    public static IReadOnlyList<ExpertiseGain> Choices(HeroRulebook book, string talent) =>
    [
        .. book.Rules.Effects.Where(e => !e.Conditional && e.Records.Contains(talent))
            .SelectMany(e => e.Expertises ?? []).Where(g => g.Name is null),
    ];

    private static bool Fits(ExpertiseGain gain, CosmereExpertise chosen) =>
        gain.Kinds.Contains(chosen.Kind) && (gain.Of is not { } of || of.Contains(chosen.Name, StringComparer.OrdinalIgnoreCase));

    private static void Expertises(CosmereSheet sheet, HeroRulebook book, HeroAllowance allowed, List<string> problems, List<string> open)
    {
        if (sheet.Expertises.Any(e => string.IsNullOrWhiteSpace(e.Name))) problems.Add("An expertise needs a name.");
        foreach (var twice in sheet.Expertises.GroupBy(e => e.Name.Trim(), StringComparer.OrdinalIgnoreCase).Where(g => g.Count() > 1))
            problems.Add($"The expertise {twice.Key} is there twice.");

        var cultural = Math.Min(sheet.Expertises.Count(e => e.Kind == ExpertiseKind.Cultural), allowed.CulturalExpertises);
        var any = sheet.Expertises.Count - cultural;
        if (cultural < allowed.CulturalExpertises) open.Add($"{Count(allowed.CulturalExpertises - cultural, "cultural expertise")} to choose.");
        if (any > allowed.AnyExpertises) problems.Add($"{Count(any - allowed.AnyExpertises, "expertise")} too many.");
        if (any < allowed.AnyExpertises) open.Add($"{Count(allowed.AnyExpertises - any, "expertise")} to choose.");
    }

    private static void Gifts(CosmereSheet sheet, HeroAncestry? ancestry, List<string> problems, List<string> open)
    {
        var offered = ancestry?.Gifts ?? [];
        if (sheet.Gifts.Count > Math.Min(1, offered.Count) || sheet.Gifts.Any(g => offered.All(o => o.Id != g)))
            problems.Add("The ancestry doesn't give this.");
        else if (offered.Count > 0 && sheet.Gifts.Count == 0) open.Add("Choose what the ancestry gives.");
    }

    private static void Powers(CosmereSheet sheet, HeroRulebook book, int? era, List<string> problems, List<string> open)
    {
        var gains = CosmereSheetRules.Active(sheet, book.Rules).SelectMany(e => e.Powers ?? []).ToList();
        foreach (var power in sheet.Powers)
        {
            if (!gains.Any(g => g.Of.Contains(power.Name))) problems.Add($"Nothing gives the hero {power.Name}.");
            else if (!InEra(book, power.Name, era)) problems.Add($"{power.Name} belongs to another era.");
        }

        if (sheet.Powers.GroupBy(p => p.Name).Any(g => g.Count() > 1)) problems.Add("A power is there twice.");
        foreach (var gain in gains.Where(g => g.Choose is not null))
        {
            var left = gain.Choose!.Value - sheet.Powers.Count(p => gain.Of.Contains(p.Name));
            if (left < 0) problems.Add($"{Count(-left, "power")} too many.");
            if (left > 0) open.Add($"{Count(left, "power")} to choose.");
        }
    }

    /// <summary>The forms the hero's talents let it take, in the book's order. Each form names its talent.</summary>
    public static IReadOnlyList<CosmereRecord> Forms(CosmereSheet sheet, HeroRulebook book)
    {
        var talents = sheet.Talents.Select(t => book.Records.GetValueOrDefault(t.Id)).OfType<CosmereRecord>()
            .Select(r => HeroRecords.Plain(r.Name)).ToHashSet(StringComparer.Ordinal);
        return
        [
            .. book.Records.Values.Where(r => r.Kind == HeroRecords.Form
                                              && r.Fields.TryGetProperty("talent", out var talent)
                                              && talents.Contains(HeroRecords.Plain(talent.GetString() ?? ""))),
        ];
    }

    /// <summary>Whether the power can be had in the era: its talents say so.</summary>
    public static bool InEra(HeroRulebook book, string power, int? era) =>
        era is null || !book.Talents.OfTree(power).Any(r => r.Era() is { } its && its != era);
}