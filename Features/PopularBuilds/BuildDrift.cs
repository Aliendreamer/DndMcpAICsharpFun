using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.LevelUp;

namespace DndMcpAICsharpFun.Features.PopularBuilds;

public enum PickKind { Class, Subclass, Asi }

/// <param name="Allowed">What the build lists for this pick.</param>
/// <param name="Chosen">What the hero took.</param>
public sealed record PickDifference(PickKind Kind, IReadOnlyList<string> Allowed, string Chosen);

/// <summary>On build or off build per character level (design rules 1-3). Names compare case-insensitively;
/// only the character level keys the build row, never <c>ClassLevel</c>.</summary>
public static class BuildDrift
{
    public static ProgressionStep? RowFor(PopularBuild build, int characterLevel)
        => build.Progression.FirstOrDefault(r => r.Level == characterLevel);

    /// <summary>Blank or null subclass/asi means unknown, never a difference.</summary>
    public static IReadOnlyList<PickDifference> Differences(
        ProgressionStep row, string chosenClass, string? subclass, string? asi)
    {
        var result = new List<PickDifference>();
        if (!string.Equals(row.Class, chosenClass, StringComparison.OrdinalIgnoreCase))
            result.Add(new PickDifference(PickKind.Class, [row.Class], chosenClass));

        if (row.Subclasses is { Count: > 0 } subclasses && !string.IsNullOrWhiteSpace(subclass)
            && !subclasses.Any(s => string.Equals(s, subclass.Trim(), StringComparison.OrdinalIgnoreCase)))
            result.Add(new PickDifference(PickKind.Subclass, subclasses, subclass.Trim()));

        if (row.Feats is { Count: > 0 } feats && !string.IsNullOrWhiteSpace(asi)
            && !feats.Any(f => AsiMatches(f, asi)))
            result.Add(new PickDifference(PickKind.Asi, feats, asi.Trim()));

        return result;
    }

    /// <summary>Rule 1: a feat entry matches by feat name only; a plain entry matches an ability increase
    /// (not a feat) that raises every ability the entry names.</summary>
    public static bool AsiMatches(string entry, string chosen)
    {
        if (AsiValue.TryFeatName(entry, out var entryFeat))
            return AsiValue.TryFeatName(chosen, out var chosenFeat)
                && string.Equals(entryFeat, chosenFeat, StringComparison.OrdinalIgnoreCase);

        var wanted = AsiValue.AbilityIncreases(entry);
        var taken = AsiValue.AbilityIncreases(chosen);
        if (wanted is null || taken is null) return false;
        if (wanted.Count == 0)
            return string.Equals(entry.Trim(), chosen.Trim(), StringComparison.OrdinalIgnoreCase);
        return wanted.Keys.All(k => taken.GetValueOrDefault(k) > 0);
    }

    /// <summary>The lowest character level that is off build; levels without a build row are skipped.</summary>
    public static int? OffBuildSince(PopularBuild build, IReadOnlyList<LevelStep> levels)
    {
        int? lowest = null;
        foreach (var level in levels)
        {
            var row = RowFor(build, level.Level);
            if (row is null) continue;
            level.Choices.TryGetValue(ChoiceKeys.Subclass, out var subclass);
            level.Choices.TryGetValue(ChoiceKeys.Asi, out var asi);
            if (Differences(row, level.Class, subclass, asi).Count > 0 && (lowest is null || level.Level < lowest))
                lowest = level.Level;
        }
        return lowest;
    }
}
