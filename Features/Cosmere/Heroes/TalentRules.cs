using System.Text.Json;

using DndMcpAICsharpFun.Domain;

namespace DndMcpAICsharpFun.Features.Cosmere.Heroes;

/// <param name="Taken">The hero has it, or one of the same name in another path, which counts as this one.</param>
/// <param name="Missing">What the hero lacks, in plain words.</param>
/// <param name="AskGm">Conditions only the GM can judge, in the book's words.</param>
public sealed record TalentAnswer(bool Taken, IReadOnlyList<string> Missing, IReadOnlyList<string> AskGm)
{
    /// <summary>It can be taken now, if the GM agrees to what is asked.</summary>
    public bool Free => !Taken && Missing.Count == 0;
}

/// <summary>Which talents a hero can take next. Pure: made for one sheet, asked for as many talents as a page shows.</summary>
/// <param name="era">The hero's era; null in a world without eras.</param>
public sealed class TalentRules(CosmereSheet sheet, HeroRulebook book, int? era = null)
{
    private const string Or = " or ";

    private sealed record SkillNeed(string? Skill = null, int Rank = 0, IReadOnlyList<SkillNeed>? AnyOf = null);

    private sealed record Needs(
        IReadOnlyList<SkillNeed>? Skills = null, IReadOnlyList<IReadOnlyList<string>>? Talents = null, IReadOnlyList<string>? Other = null);

    private readonly HashSet<string> _names =
        [.. sheet.Talents.Select(t => book.Records.GetValueOrDefault(t.Id)).OfType<CosmereRecord>().Select(r => HeroRecords.Full(r.Name))];

    private readonly Dictionary<string, int> _ranks = Scores(sheet, book);

    private readonly List<PowerGain> _powers = [.. CosmereSheetRules.Active(sheet, book.Rules).SelectMany(e => e.Powers ?? [])];

    /// <summary>What a condition with a number is compared with: the own ranks of each skill, and the attributes, since the
    /// books ask for one in the same words. A form only lends its points.</summary>
    internal static Dictionary<string, int> Scores(CosmereSheet sheet, HeroRulebook book)
    {
        var scores = CosmereSheetRules.Work(sheet, book).Skills.ToDictionary(s => s.Name, s => s.OwnRanks, StringComparer.OrdinalIgnoreCase);
        foreach (var (attribute, points) in CosmereSheetRules.Work(sheet with { Form = null }, book).Attributes) scores.TryAdd(attribute.ToString(), points);
        return scores;
    }

    public TalentAnswer Judge(CosmereRecord talent)
    {
        List<string> missing = [], askGm = [];
        if (era is not null && talent.Era() is { } its && its != era) missing.Add($"Era {its}");
        if (Closed(talent) is { } gate) missing.Add(gate);

        var needs = talent.Fields.TryGetProperty("prerequisites", out var said) ? said.Deserialize<Needs>(CosmereJson.Options) : null;
        missing.AddRange((needs?.Skills ?? []).Where(n => !Met(n)).Select(Text));
        foreach (var names in needs?.Talents ?? [])
        {
            var linked = names.SelectMany(n => Linked(n, talent)).ToList();
            var text = "Talent: " + string.Join(Or, names);
            if (linked.Count == 0) askGm.Add(text);
            else if (!linked.Any(Has)) missing.Add(text);
        }

        foreach (var words in needs?.Other ?? [])
        {
            // A condition nobody has written a rule for is the GM's too, never one that is met.
            var condition = book.Rules.Conditions.FirstOrDefault(c => c.Says == words);
            if (condition is null or { ByGm: true }) askGm.Add(words);
            else if (!Met(condition, talent)) missing.Add(words);
        }

        return new TalentAnswer(Has(talent), [.. missing.Distinct()], askGm);
    }

    /// <summary>The ids of the talents that open this one: one of each list is needed.</summary>
    public IReadOnlyList<IReadOnlyList<string>> Links(CosmereRecord talent)
    {
        var needs = talent.Fields.TryGetProperty("prerequisites", out var said) ? said.Deserialize<Needs>(CosmereJson.Options) : null;
        return [.. (needs?.Talents ?? []).Select(names => (IReadOnlyList<string>)[.. names.SelectMany(n => Linked(n, talent)).Select(t => t.Id).Distinct()])];
    }

    /// <summary>What must be taken before this talent, links and what opens its tree: one of each list is needed.</summary>
    public IReadOnlyList<IReadOnlyList<string>> Before(CosmereRecord talent)
    {
        List<IReadOnlyList<string>> before = [.. Links(talent)];
        var tree = talent.Tree();
        var paths = book.Rules.Paths.Where(p => p.Trees.Contains(tree)).ToList();
        if (paths.Count > 0 && paths.All(p => p.KeyTalent != talent.Id)) before.Add([.. paths.Select(p => p.KeyTalent)]);
        before.Add(Givers(e => (e.Powers ?? []).Any(p => p.Of.Contains(tree))));
        before.AddRange(Conditions(talent).Where(c => c.Power is not null)
            .Select(c => Givers(e => (e.Powers ?? []).Any(p => p.Of.Contains(c.Power!)))));
        before.AddRange(Ranks(talent).Where(any => !any.Any(n => _ranks.ContainsKey(n.Skill)))
            .Select(any => Givers(e => (e.Skills ?? []).Any(s => any.Any(n => n.Skill == s.Name)))));
        // A talent that gives its own power or skill doesn't wait for itself; no list left means nothing to take first.
        // What leaves no choice comes first: it decides which of several is meant in the others.
        return [.. before.Where(any => any.Count > 0 && !any.Contains(talent.Id)).OrderBy(any => any.Count)];
    }

    /// <summary>The skill ranks the talent asks for: one of each list is needed.</summary>
    public IReadOnlyList<IReadOnlyList<(string Skill, int Rank)>> Ranks(CosmereRecord talent) =>
        [.. (Said(talent)?.Skills ?? []).Select(n => (IReadOnlyList<(string, int)>)[.. Flat(n)])];

    /// <summary>The powers the talent can't be had without.</summary>
    public IReadOnlyList<string> PowersFor(CosmereRecord talent) =>
    [
        .. Conditions(talent).Select(c => c.Power).OfType<string>()
            .Concat(book.Rules.Effects.Any(e => (e.Powers ?? []).Any(p => p.Of.Contains(talent.Tree()))) ? [talent.Tree()] : []).Distinct(),
    ];

    /// <summary>Why this hero can never take the talent; empty when a way is open.</summary>
    public IReadOnlyList<string> Never(CosmereRecord talent)
    {
        List<string> never = [];
        if (era is not null && talent.Era() is { } its && its != era) never.Add($"Era {its}");
        if (book.Rules.Paths.All(p => !p.Trees.Contains(talent.Tree()))
            && book.Rules.Ancestries.FirstOrDefault(a => a.Tree == talent.Tree()) is { } ancestry && ancestry.Record != sheet.Ancestry)
            never.Add(Closed(talent)!);
        never.AddRange(Conditions(talent).Where(c => (c.Ancestries is not null || c.OnlyPathOf is not null) && !Met(c, talent)).Select(c => c.Says));
        return [.. never.Distinct()];
    }

    /// <summary>Whether the talent can't stand beside these: a path that allows no other of its kind.</summary>
    public bool Excluded(CosmereRecord talent, IReadOnlyList<CosmereRecord> beside)
    {
        PathKind? Kind(CosmereRecord t) => book.Rules.Paths.FirstOrDefault(p => p.KeyTalent == t.Id)?.Kind;
        IEnumerable<PathKind> Alone(CosmereRecord t) => Conditions(t).Select(c => c.OnlyPathOf).OfType<PathKind>();
        return beside.Any(b => b.Id != talent.Id
            && (Kind(b) is { } theirs && Alone(talent).Contains(theirs) || Kind(talent) is { } its && Alone(b).Contains(its)));
    }

    private Needs? Said(CosmereRecord talent) =>
        talent.Fields.TryGetProperty("prerequisites", out var said) ? said.Deserialize<Needs>(CosmereJson.Options) : null;

    private IEnumerable<TalentCondition> Conditions(CosmereRecord talent) =>
        (Said(talent)?.Other ?? []).Select(words => book.Rules.Conditions.FirstOrDefault(c => c.Says == words)).OfType<TalentCondition>();

    private static IEnumerable<(string, int)> Flat(SkillNeed need) =>
        need.AnyOf is { } any ? any.SelectMany(Flat) : need.Skill is { } skill ? [(skill, need.Rank)] : [];

    private IReadOnlyList<string> Givers(Func<HeroEffect, bool> gives) =>
    [
        .. book.Rules.Effects.Where(e => !e.Conditional && gives(e)).SelectMany(e => e.Records)
            .Where(id => book.Records.GetValueOrDefault(id)?.Kind == HeroRecords.Talent).Distinct(),
    ];

    private bool Has(CosmereRecord talent) => _names.Contains(HeroRecords.Full(talent.Name));

    private bool Has(HeroPath path) => book.Records.TryGetValue(path.KeyTalent, out var key) && Has(key);

    // What opens the talent's tree: a path's first talent, a power, or the ancestry.
    private string? Closed(CosmereRecord talent)
    {
        var tree = talent.Tree();
        if (book.Rules.Paths.Any(p => p.KeyTalent == talent.Id)) return null;

        var paths = book.Rules.Paths.Where(p => p.Trees.Contains(tree)).ToList();
        if (paths.Count > 0)
        {
            var followed = paths.Where(Has).ToList();
            if (followed.Count == 0) return $"The first talent of {string.Join(Or, paths.Select(p => p.Name))}";
            return followed.Any(GoalsReached) ? null : "The goal of the path's first talent";
        }

        if (book.Rules.Ancestries.FirstOrDefault(a => a.Tree == tree) is { } ancestry)
            return sheet.Ancestry == ancestry.Record ? null : $"{book.Records.GetValueOrDefault(ancestry.Record)?.Name} ancestry";

        return !book.Rules.Effects.Any(e => (e.Powers ?? []).Any(p => p.Of.Contains(tree))) || HasFull(tree) ? null : tree;
    }

    // A talent that gives a goal keeps the later talents of its tree closed until the goal is reached.
    private bool GoalsReached(HeroPath path) => book.Rules.Effects
        .Where(e => e.Records.Contains(path.KeyTalent)).SelectMany(e => e.Powers ?? [])
        .All(gain => gain.Choose is null
            ? sheet.Powers.Any(p => p.Full && gain.Of.Contains(p.Name))
            : Chosen(gain) is { Count: > 0 } chosen && chosen.All(p => IsFull(p, gain)));

    private List<CosmerePower> Chosen(PowerGain gain) => [.. sheet.Powers.Where(p => gain.Of.Contains(p.Name)).Take(gain.Choose ?? int.MaxValue)];

    private static bool IsFull(CosmerePower power, PowerGain gain) => power.Full || gain.FullAtOnce?.Contains(power.Name) == true;

    private bool HasFull(string power) => _powers.Where(g => g.Of.Contains(power)).Any(gain =>
        Chosen(gain).Any(p => p.Name == power && IsFull(p, gain))
        || (gain.Choose is null && gain.FullAtOnce?.Contains(power) == true));

    // The book links by name. Several trees share names, so a name without its addition means the one of the talent's own paths.
    private List<CosmereRecord> Linked(string name, CosmereRecord from)
    {
        var exact = book.Talents.Named(name).ToList();
        if (exact.Count > 0) return exact;
        var alike = book.Talents.Alike(name).ToList();
        var trees = book.Rules.Paths.Where(p => p.Trees.Contains(from.Tree())).SelectMany(p => p.Trees).Append(from.Tree()).ToHashSet();
        var near = alike.Where(t => trees.Contains(t.Tree())).ToList();
        return near.Count > 0 ? near : alike;
    }

    private bool Met(SkillNeed need) =>
        need.AnyOf?.Any(Met) ?? _ranks.GetValueOrDefault(need.Skill ?? "") >= need.Rank;

    private static string Text(SkillNeed need) =>
        need.AnyOf is { } any ? string.Join(Or, any.Select(Text)) : $"{need.Skill} {need.Rank}+";

    private bool Met(TalentCondition condition, CosmereRecord talent) =>
        sheet.Level >= (condition.Level ?? 0)
        && sheet.Ideals >= (condition.Ideals ?? 0)
        && (condition.Ancestries is not { } ancestries || ancestries.Contains(sheet.Ancestry))
        && (condition.Power is not { } power || HasFull(power))
        && (condition.OnlyPathOf is not { } kind || !book.Rules.Paths.Any(p => p.Kind == kind && p.KeyTalent != talent.Id && Has(p)));
}