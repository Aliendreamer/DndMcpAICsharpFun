using DndMcpAICsharpFun.Domain;

namespace DndMcpAICsharpFun.Features.Cosmere.Heroes;

/// <summary>What a player chose for one level: only what is added.</summary>
/// <param name="Powers">Powers chosen for a talent that gives some.</param>
public sealed record LevelPicks(
    IReadOnlyDictionary<CosmereAttribute, int> Attributes, IReadOnlyDictionary<string, int> SkillRanks,
    IReadOnlyList<TakenTalent> Talents, IReadOnlyList<CosmereExpertise> Expertises, IReadOnlyList<string> Powers)
{
    public static LevelPicks None { get; } = new(new Dictionary<CosmereAttribute, int>(), new Dictionary<string, int>(), [], [], []);
}

/// <summary>A level with the picks so far.</summary>
/// <param name="After">The sheet as it would be.</param>
/// <param name="Problems">What the picks make wrong.</param>
/// <param name="Open">What the level still gives.</param>
public sealed record LevelPlan(LevelRow Row, CosmereSheet After, IReadOnlyList<string> Problems, IReadOnlyList<string> Open)
{
    public bool Ready => Problems.Count == 0 && Open.Count == 0;
}

/// <summary>The next level of a hero by its handbook's table. Pure.</summary>
public static class HeroLevels
{
    public const int Last = 99;

    public static LevelPlan Plan(CosmereSheet sheet, LevelPicks picks, HeroRulebook book, int? era)
    {
        var level = sheet.Level + 1;
        var after = sheet with
        {
            Level = level,
            Attributes = Added(sheet.Attributes, picks.Attributes),
            SkillRanks = Added(sheet.SkillRanks, picks.SkillRanks),
            Talents = [.. sheet.Talents, .. picks.Talents.Select(t => t with { Level = level })],
            Expertises = [.. sheet.Expertises, .. picks.Expertises.Select(e => e with { Name = e.Name.Trim() })],
            Powers = [.. sheet.Powers, .. picks.Powers.Select(p => new CosmerePower(p))],
        };

        // A printed hero may differ from the book: what was wrong or open before the level doesn't stop it.
        var before = SheetCheck.Of(sheet, book, era);
        var now = SheetCheck.Of(after, book, era);
        List<string> problems = [.. now.Problems.Except(before.Problems)];
        if (picks.Attributes.Values.Concat(picks.SkillRanks.Values).Any(v => v < 0)) problems.Add("A level takes nothing away.");
        if (level > Last) problems.Add($"The app knows levels up to {Last}.");
        return new LevelPlan(book.Levels[level], after, problems, [.. now.Open.Except(before.Open)]);
    }

    /// <summary>What the hero has after its most changed: by the book the current value rises with the maximum.</summary>
    public static HeroValues Risen(HeroValues values, WorkedSheet before, WorkedSheet after)
    {
        int By(CosmereNumber number) => Math.Max(0, (after.Numbers[number].Amount ?? 0) - (before.Numbers[number].Amount ?? 0));
        return HeroEditRules.Within(values with
        {
            Health = values.Health + By(CosmereNumber.Health),
            Focus = values.Focus + By(CosmereNumber.Focus),
            Investiture = values.Investiture + By(CosmereNumber.Investiture),
        }, after);
    }

    private static Dictionary<T, int> Added<T>(IReadOnlyDictionary<T, int> have, IReadOnlyDictionary<T, int> more) where T : notnull
    {
        var all = have.ToDictionary();
        foreach (var (what, by) in more.Where(m => m.Value != 0)) all[what] = all.GetValueOrDefault(what) + by;
        return all;
    }
}

/// <param name="After">The talents of the same tree, one of which opens it: a list for each condition.</param>
public sealed record TreeTalent(CosmereRecord Record, IReadOnlyList<IReadOnlyList<string>> After);

/// <summary>A talent tree as rows: each talent stands below those that open it. Pure.</summary>
/// <param name="Path">The path, ancestry or power the tree belongs to.</param>
public sealed record TalentTree(string Name, string Path, IReadOnlyList<IReadOnlyList<TreeTalent>> Rows)
{
    /// <summary>All trees of the handbook that have a talent of the era, those of the paths first. Each tree of a path starts
    /// with the path's first talent, which has no tree of its own then.</summary>
    public static IReadOnlyList<TalentTree> All(HeroRulebook book, int? era)
    {
        var links = new TalentRules(new CosmereSheet(), book, era);
        var talents = book.Records.Values
            .Where(r => r.Kind == HeroRecords.Talent && r.Tree().Length > 0 && (era is null || r.Era() is not { } its || its == era))
            .ToLookup(r => r.Tree());
        var firsts = book.Rules.Paths.SelectMany(p => p.Trees.Select(t => (Tree: t, p.KeyTalent))).DistinctBy(t => t.Tree)
            .ToDictionary(t => t.Tree, t => t.KeyTalent, StringComparer.Ordinal);
        IReadOnlyList<CosmereRecord> Whole(string tree)
        {
            var own = talents[tree].ToList();
            return firsts.TryGetValue(tree, out var id) && own.All(t => t.Id != id)
                && book.Records.TryGetValue(id, out var first) && talents[first.Tree()].Any(t => t.Id == id) ? [first, .. own] : own;
        }

        bool OnlyFirst(string tree) => talents[tree].All(t => firsts.GetValueOrDefault(tree) == t.Id)
            && book.Rules.Paths.Any(p => p.Trees.Count > 1 && p.Trees.Contains(tree) && p.Trees.Any(t => t != tree && talents.Contains(t)));

        var order = book.Rules.Paths.SelectMany(p => p.Trees.Select(t => (Tree: t, Path: p.Name)))
            .Concat(book.Rules.Ancestries.Where(a => a.Tree is not null)
                .Select(a => (Tree: a.Tree!, Path: book.Records.GetValueOrDefault(a.Record)?.Name ?? a.Tree!)))
            .Concat(talents.Select(t => (Tree: t.Key, Path: "Powers")));
        return [.. order.DistinctBy(o => o.Tree).Where(o => talents.Contains(o.Tree) && !OnlyFirst(o.Tree))
            .Select(o => Of(o.Tree, o.Path, Whole(o.Tree), links))];
    }

    private static TalentTree Of(string name, string path, IReadOnlyList<CosmereRecord> talents, TalentRules links)
    {
        var ids = talents.Select(t => t.Id).ToHashSet(StringComparer.Ordinal);
        var nodes = talents.Select(t => new TreeTalent(t,
            [.. links.Links(t).Select(any => (IReadOnlyList<string>)[.. any.Where(id => ids.Contains(id) && id != t.Id)]).Where(any => any.Count > 0)]))
            .ToList();
        var depth = new Dictionary<string, int>(StringComparer.Ordinal);
        // A row is what the rows above it open; what only opens itself in a circle comes last.
        for (var row = 0; depth.Count < nodes.Count; row++)
        {
            var open = nodes.Where(n => !depth.ContainsKey(n.Record.Id) && n.After.All(any => any.Any(depth.ContainsKey))).ToList();
            if (open.Count == 0) open = [.. nodes.Where(n => !depth.ContainsKey(n.Record.Id))];
            foreach (var id in open.Select(n => n.Record.Id).ToList()) depth[id] = row;
        }

        return new TalentTree(name, path, [.. nodes.GroupBy(n => depth[n.Record.Id]).OrderBy(g => g.Key).Select(g => (IReadOnlyList<TreeTalent>)[.. g])]);
    }
}