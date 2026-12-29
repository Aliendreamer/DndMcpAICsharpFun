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

    private readonly List<CosmereRecord> _talents = [.. book.Records.Values.Where(r => r.Kind == HeroRecords.Talent)];

    private readonly HashSet<string> _names =
        [.. sheet.Talents.Select(t => book.Records.GetValueOrDefault(t.Id)).OfType<CosmereRecord>().Select(r => HeroRecords.Full(r.Name))];

    private readonly Dictionary<string, int> _ranks =
        CosmereSheetRules.Work(sheet, book).Skills.ToDictionary(s => s.Name, s => s.OwnRanks, StringComparer.OrdinalIgnoreCase);

    private readonly List<PowerGain> _powers = [.. CosmereSheetRules.Active(sheet, book.Rules).SelectMany(e => e.Powers ?? [])];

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
        var exact = _talents.Where(t => HeroRecords.Full(t.Name) == HeroRecords.Full(name)).ToList();
        if (exact.Count > 0) return exact;
        var alike = _talents.Where(t => HeroRecords.Plain(t.Name) == HeroRecords.Plain(name)).ToList();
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