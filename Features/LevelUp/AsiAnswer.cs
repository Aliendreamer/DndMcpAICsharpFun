using DndMcpAICsharpFun.Features.CharacterAdvice;

namespace DndMcpAICsharpFun.Features.LevelUp;

/// <summary>What the player has filled in for an ability increase, a feat or an Epic Boon.</summary>
/// <param name="FeatAbility">The ability typed for a feat the books give no list for.</param>
/// <param name="Alternative">Which of the feat's ability alternatives, counted from 1.</param>
/// <param name="Picks">The abilities picked for that alternative, by slot; an empty one is not picked yet.</param>
public sealed record AsiFields(
    string Mode, string First = "", string Second = "", string Feat = "", string FeatAbility = "",
    int Alternative = 1, IReadOnlyList<string>? Picks = null);

/// <summary>Turns the filled-in fields into the stored answer the level-up engine reads.</summary>
public static class AsiAnswer
{
    /// <summary>The answer, or null while something is still missing.</summary>
    /// <param name="key">The choice's key: an Epic Boon is stored without the feat prefix.</param>
    public static string? Of(string key, AsiFields fields, IReadOnlyList<CitedOption> options) => fields.Mode switch
    {
        AsiValue.ModeAbilities2 when fields.First.Length > 0 => $"{fields.First}+2",
        AsiValue.ModeAbilities11 when fields.First.Length > 0 && fields.Second.Length > 0 && fields.First != fields.Second =>
            $"{fields.First}+1,{fields.Second}+1",
        AsiValue.ModeFeat when fields.Feat.Trim() is { Length: > 0 } name && FeatIncrease(fields, name, options) is { } increase =>
            $"{(key == ChoiceKeys.EpicBoon ? "" : AsiValue.FeatPrefix)}{name}{(increase.Length > 0 ? $"|{increase}" : "")}",
        _ => null,
    };

    /// <summary>The fields of a stored answer, so an answer made earlier shows in the panel, the feat's own ability
    /// picks too.</summary>
    public static AsiFields Read(string key, string value)
    {
        var boon = key == ChoiceKeys.EpicBoon && AsiValue.AbilityIncreases(value) is not { Count: > 0 };
        var state = AsiValue.ToState(boon && !value.StartsWith(AsiValue.FeatPrefix, StringComparison.OrdinalIgnoreCase)
            ? AsiValue.FeatPrefix + value : value);
        if (state.Mode != AsiValue.ModeFeat) return new AsiFields(state.Mode, state.First, state.Second);

        var tail = value.Split('|', 2) is [_, var rest] ? rest : "";
        var alternative = 1;
        if (tail.StartsWith('#') && tail.IndexOf(':') is > 1 and var colon && int.TryParse(tail[1..colon], out var n))
            (alternative, tail) = (n, tail[(colon + 1)..]);
        var picks = tail.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(t => t.Split('+', 2)[0].Trim().ToUpperInvariant()).ToList();
        return new AsiFields(
            state.Mode, Feat: state.Feat, FeatAbility: picks.FirstOrDefault() ?? "", Alternative: alternative, Picks: picks);
    }

    /// <summary>The feat's ability part; empty when it has none, null while its picks are not all made.</summary>
    private static string? FeatIncrease(AsiFields fields, string name, IReadOnlyList<CitedOption> options)
    {
        var known = options.FirstOrDefault(o => string.Equals(o.Name, name, StringComparison.OrdinalIgnoreCase));
        if (known?.Abilities is not { Count: > 0 } alternatives)
            return fields.FeatAbility.Length > 0 ? $"{fields.FeatAbility}+1" : "";

        var index = Math.Clamp(fields.Alternative, 1, alternatives.Count);
        var chosen = alternatives[index - 1];
        // The picks must all be made (different ones, from the feat's list) before the feat counts as answered.
        var picks = (fields.Picks ?? []).Take(chosen.ChooseCount)
            .Where(p => chosen.ChooseFrom.Contains(p, StringComparer.OrdinalIgnoreCase)).Distinct().ToList();
        if (chosen.ChooseFrom.Count > 0 && picks.Count != chosen.ChooseCount) return null;
        return (alternatives.Count > 1 ? $"#{index}:" : "") + string.Join(",", picks.Select(p => $"{p}+{chosen.ChooseAmount}"));
    }
}