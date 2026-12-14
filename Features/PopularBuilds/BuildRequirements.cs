using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.LevelUp;
using DndMcpAICsharpFun.Features.Resolution;

namespace DndMcpAICsharpFun.Features.PopularBuilds;

/// <summary>The multiclass ability score a build asks of a hero for one class: <c>Groups</c> are any-of groups of
/// all-of scores, as <see cref="MulticlassRules.MulticlassInfo"/> keeps them.</summary>
public sealed record ScoreNeed(string Class, int FirstLevel, IReadOnlyList<IReadOnlyList<MulticlassRules.AbilityRequirement>> Groups);

/// <summary>The minimum ability scores a build needs to reach level 20, worked out from the books' multiclass rules.</summary>
public static class BuildRequirements
{
    private const string NeedsPrefix = "Needs ";

    /// <summary>One need per distinct class of the progression, in order of first appearance, but only when the build
    /// has two or more classes. A class without rules, or with no ability requirement, is skipped.</summary>
    public static IReadOnlyList<ScoreNeed> Needs(PopularBuild build, Func<string, MulticlassRules.MulticlassInfo?> info)
    {
        var firstLevels = new List<(string Class, int Level)>();
        foreach (var step in build.Progression.OrderBy(s => s.Level))
            if (!firstLevels.Any(f => string.Equals(f.Class, step.Class, StringComparison.OrdinalIgnoreCase)))
                firstLevels.Add((step.Class, step.Level));
        if (firstLevels.Count < 2) return [];

        var needs = new List<ScoreNeed>();
        foreach (var (@class, level) in firstLevels)
            if (info(@class) is { Requirement.Count: > 0 } found)
                needs.Add(new ScoreNeed(@class, level, found.Requirement));
        return needs;
    }

    /// <summary>The "Needs ..." line, identical requirements merged ("Needs Charisma 13 (Sorcerer, Warlock)"); empty for none.</summary>
    public static string Text(IReadOnlyList<ScoreNeed> needs)
    {
        if (needs.Count == 0) return "";
        var parts = needs.GroupBy(n => Requirement(n.Groups))
            .Select(g => $"{g.Key} ({string.Join(", ", g.Select(n => n.Class))})");
        return NeedsPrefix + string.Join("; ", parts);
    }

    /// <summary>One message per unmet need, naming the class, its first level, the requirement and the hero's scores.</summary>
    public static IReadOnlyList<string> Missing(PopularBuild build, IReadOnlyList<ScoreNeed> needs, CharacterSheet sheet) =>
        [.. needs.Where(n => !Met(n, sheet)).Select(n =>
            $"{build.Name} takes {n.Class} at level {n.FirstLevel}, which needs {Requirement(n.Groups)}; you have {Scores(n, sheet)}")];

    private static bool Met(ScoreNeed need, CharacterSheet sheet) =>
        need.Groups.Any(group => group.All(r => MulticlassRules.Score(sheet, r.Ability) >= r.Minimum));

    private static string Requirement(IReadOnlyList<IReadOnlyList<MulticlassRules.AbilityRequirement>> groups) =>
        string.Join(" or ", groups.Select(g => string.Join(" and ", g.Select(r => $"{r.Ability} {r.Minimum}"))));

    private static string Scores(ScoreNeed need, CharacterSheet sheet) =>
        string.Join(" and ", need.Groups.SelectMany(g => g).Select(r => r.Ability).Distinct()
            .Select(a => $"{a} {MulticlassRules.Score(sheet, a)}"));
}

/// <summary>Works out a build's needs from the class data. Scoped because the class data source is.</summary>
public sealed class BuildRequirementService(IClassDataSource data)
{
    public async Task<IReadOnlyList<ScoreNeed>> NeedsAsync(PopularBuild build, CancellationToken ct = default)
    {
        if (!BuildEdition.TryParse(build.Edition, out var edition)) return [];
        var classes = build.Progression.Select(s => s.Class).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
        if (classes.Count < 2) return [];
        var info = await MulticlassRules.LoadAsync(data, classes, edition, ct);
        return BuildRequirements.Needs(build, info);
    }
}
