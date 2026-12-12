using System.Text.Json;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities.Fields;

namespace DndMcpAICsharpFun.Features.LevelUp;

public static class OriginRules
{
    private static readonly string[] AbilityKeys = ["STR", "DEX", "CON", "INT", "WIS", "CHA"];

    /// <summary>Fixed bonuses from a 5etools <c>ability</c> array; "choose" blocks are ignored.</summary>
    public static IReadOnlyDictionary<string, int> SpeciesIncreases2014(RaceFields race)
    {
        var result = new Dictionary<string, int>();
        if (race.Ability is null) return result;
        foreach (var element in race.Ability)
        {
            if (element.ValueKind != JsonValueKind.Object) continue;
            foreach (var prop in element.EnumerateObject())
            {
                var key = prop.Name.ToUpperInvariant();
                if (!AbilityKeys.Contains(key) || prop.Value.ValueKind != JsonValueKind.Number) continue;
                result[key] = result.GetValueOrDefault(key) + prop.Value.GetInt32();
            }
        }
        return result;
    }

    /// <summary>Null when valid. 2024: +2/+1 or +1/+1/+1 among the abilities the background's corpus entry offers.
    /// 2014 custom origin: +2/+1 on different scores. Other 2014 origins are not checked here.</summary>
    public static string? ValidateIncreases(DndVersion edition, HeroOrigin origin, BackgroundInfo? background = null)
    {
        var inc = origin.Increases.Where(kv => kv.Value != 0).ToList();
        foreach (var kv in inc)
            if (!AbilityKeys.Contains(kv.Key.ToUpperInvariant()))
                return $"'{kv.Key}' is not an ability";

        if (edition == DndVersion.Edition2024)
        {
            if (background is null || background.Abilities.Count == 0)
                return $"'{origin.Background}' is not in the 2024 books on file";
            if (inc.Any(kv => !background.Abilities.Contains(kv.Key.ToUpperInvariant())))
                return $"Increases must be among {string.Join(", ", background.Abilities)}";
            var values = inc.Select(kv => kv.Value).OrderByDescending(v => v).ToArray();
            return values.SequenceEqual([2, 1]) || values.SequenceEqual([1, 1, 1])
                ? null
                : "Use +2 and +1, or +1 on all three";
        }

        if (!origin.CustomOrigin) return null;
        var v2014 = inc.Select(kv => kv.Value).OrderByDescending(v => v).ToArray();
        return v2014.SequenceEqual([2, 1]) ? null : "Use +2 on one score and +1 on a different one";
    }
}
