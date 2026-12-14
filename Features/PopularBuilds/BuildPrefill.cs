using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.LevelUp;

namespace DndMcpAICsharpFun.Features.PopularBuilds;

/// <summary>Fills the subclass and ability-or-feat answers of a level from the build's row, and turns a
/// build's allowed values into something the plan's choice really offers. The one place that matching lives
/// (the level-up wizard and the new-hero page both use it).</summary>
public static class BuildPrefill
{
    /// <summary>Sets <c>subclass</c> and <c>asi</c> from the row when the plan asks for them and no answer is there yet.
    /// True when anything was set. The caller checks that the plan's class is the row's class.</summary>
    public static bool Apply(StepPlan plan, ProgressionStep? row, IDictionary<string, string> answers)
    {
        if (row is null) return false;
        var anySet = false;
        foreach (var c in plan.Choices.Where(c => !answers.ContainsKey(c.Key)))
        {
            var allowed = c.Key == ChoiceKeys.Subclass ? row.Subclasses : c.Key == ChoiceKeys.Asi ? row.Feats : null;
            if (allowed is not { Count: > 0 }) continue;
            if (FirstAllowedOption(c, allowed) is not { } pick) continue;
            answers[c.Key] = pick;
            anySet = true;
        }
        return anySet;
    }

    /// <summary>The first allowed value the choice actually offers, as the answer to store; null when none is.
    /// A choice without a list of options (typed answer) takes the first usable allowed value as it stands.</summary>
    public static string? FirstAllowedOption(StepChoice choice, IReadOnlyList<string> allowed)
    {
        foreach (var entry in allowed)
        {
            var value = choice.Key == ChoiceKeys.Asi ? AsiAnswer(choice, entry) : SubclassAnswer(choice, entry);
            if (value is not null) return value;
        }
        return null;
    }

    /// <summary>True when "Use the build's pick" would change something: a class difference (the caller restarts
    /// with the build's class) or a subclass/ASI difference the plan's choice really offers.</summary>
    public static bool CanApply(StepPlan? plan, IEnumerable<PickDifference> differences) =>
        differences.Any(d =>
        {
            if (d.Kind == PickKind.Class) return true;
            var key = d.Kind == PickKind.Subclass ? ChoiceKeys.Subclass : ChoiceKeys.Asi;
            var choice = plan?.Choices.FirstOrDefault(c => c.Key == key);
            return choice is not null && FirstAllowedOption(choice, d.Allowed) is not null;
        });

    private static string? SubclassAnswer(StepChoice choice, string entry)
    {
        var name = entry.Trim();
        if (name.Length == 0) return null;
        if (choice.Options.Count == 0) return name;
        return choice.Options.FirstOrDefault(o => string.Equals(o.Name, name, StringComparison.OrdinalIgnoreCase))?.Name;
    }

    // A feat entry matches the plan's feat options by name; an ability entry becomes "CHA+2" or "CHA+1,CON+1".
    private static string? AsiAnswer(StepChoice choice, string entry)
    {
        if (AsiValue.TryFeatName(entry, out var feat))
        {
            if (choice.Options.Count == 0) return AsiValue.FeatPrefix + feat;
            var option = choice.Options.FirstOrDefault(o => string.Equals(o.Name, feat, StringComparison.OrdinalIgnoreCase));
            return option is null ? null : AsiValue.FeatPrefix + option.Name;
        }
        var increases = AsiValue.AbilityIncreases(entry);
        if (increases is null) return null;
        var keys = increases.Keys.ToList();
        if (keys.Count == 1 && increases[keys[0]] == 2) return $"{keys[0]}+2";
        if (keys.Count == 2 && keys.All(k => increases[k] == 1)) return $"{keys[0]}+1,{keys[1]}+1";
        return null;
    }
}
