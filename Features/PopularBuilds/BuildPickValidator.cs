using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.LevelUp;

namespace DndMcpAICsharpFun.Features.PopularBuilds;

/// <summary>Checks the allowed subclasses and feats of each progression row against the corpus option lists.</summary>
public sealed class BuildPickValidator(IClassDataSource data)
{
    private const int MaxAbilityPoints = 2;

    /// <summary>One error per bad value, each naming it. Empty when the build has no picks. An empty option list
    /// (store outage) is one error and nothing is accepted blindly.</summary>
    public async Task<IReadOnlyList<string>> ValidateAsync(PopularBuild build, CancellationToken ct)
    {
        // An invalid edition returns no errors only because the static PopularBuildService.Validate always runs first.
        if (build.Progression is null || !BuildEdition.TryParse(build.Edition, out var edition))
            return [];

        var errors = new List<string>();
        var subclassLists = new Dictionary<string, HashSet<string>>(StringComparer.OrdinalIgnoreCase);
        HashSet<string>? feats = null;
        var notLoaded = $"Option lists for {build.Edition} are not loaded; try again in a moment";

        foreach (var step in build.Progression)
        {
            if (step.Subclasses is { Count: > 0 })
            {
                if (!subclassLists.TryGetValue(step.Class, out var names))
                {
                    names = await NamesAsync(ChoiceListKind.Subclass, step.Class, edition, ct);
                    subclassLists[step.Class] = names;
                }
                if (names.Count == 0) return [notLoaded];
                errors.AddRange(step.Subclasses.Where(s => !names.Contains(s))
                    .Select(s => $"Unknown subclass \"{s}\" at level {step.Level}."));
            }

            if (step.Feats is { Count: > 0 })
            {
                feats ??= await NamesAsync(ChoiceListKind.Feat, "", edition, ct);
                if (feats.Count == 0) return [notLoaded];
                foreach (var entry in step.Feats)
                {
                    if (AsiValue.TryFeatName(entry, out var feat))
                    {
                        if (!feats.Contains(feat))
                            errors.Add($"Unknown feat \"{feat}\" at level {step.Level}.");
                    }
                    else if (entry.Trim().StartsWith(AsiValue.FeatPrefix, StringComparison.OrdinalIgnoreCase))
                    {
                        errors.Add($"Unknown feat \"{entry}\" at level {step.Level}.");
                    }
                    else if (!IsAbilityEntry(entry))
                    {
                        errors.Add($"Unknown pick \"{entry}\" at level {step.Level}: use feat:Name, CHA+2, or a split like CHA+1|CON+1 (each ability entry adds up to 2).");
                    }
                }
            }
        }
        return errors;
    }

    private async Task<HashSet<string>> NamesAsync(ChoiceListKind kind, string className, DndVersion edition, CancellationToken ct) =>
        (await data.OptionsAsync(kind, className, 0, edition, ct)).Select(o => o.Name).ToHashSet(StringComparer.OrdinalIgnoreCase);

    /// <summary>Six abilities only, every token an increase, total exactly 2 (CHA+2 or CHA+1|CON+1).</summary>
    private static bool IsAbilityEntry(string entry)
    {
        var tokens = entry.Split([',', '|'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        if (tokens.Length == 0) return false;
        var total = 0;
        foreach (var token in tokens)
        {
            var increases = AsiValue.AbilityIncreases(token);
            if (increases is not { Count: 1 }) return false;
            total += increases.Values.Single();
        }
        return total == MaxAbilityPoints;
    }
}
