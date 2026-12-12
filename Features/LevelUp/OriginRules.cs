using System.Text.Json;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities.Fields;

namespace DndMcpAICsharpFun.Features.LevelUp;

public static class OriginRules
{
    private static readonly string[] AbilityKeys = ["STR", "DEX", "CON", "INT", "WIS", "CHA"];

    // The 16 PHB 2024 backgrounds (abilities and origin feat as printed in the book).
    private static readonly Dictionary<string, (string[] Abilities, string OriginFeat)> Backgrounds2024 =
        new(StringComparer.OrdinalIgnoreCase)
        {
            ["Acolyte"] = (["INT", "WIS", "CHA"], "Magic Initiate (Cleric)"),
            ["Artisan"] = (["STR", "DEX", "INT"], "Crafter"),
            ["Charlatan"] = (["DEX", "CON", "CHA"], "Skilled"),
            ["Criminal"] = (["DEX", "CON", "INT"], "Alert"),
            ["Entertainer"] = (["STR", "DEX", "CHA"], "Musician"),
            ["Farmer"] = (["STR", "CON", "WIS"], "Tough"),
            ["Guard"] = (["STR", "INT", "WIS"], "Alert"),
            ["Guide"] = (["DEX", "CON", "WIS"], "Magic Initiate (Druid)"),
            ["Hermit"] = (["CON", "WIS", "CHA"], "Healer"),
            ["Merchant"] = (["CON", "INT", "CHA"], "Lucky"),
            ["Noble"] = (["STR", "INT", "CHA"], "Skilled"),
            ["Sage"] = (["CON", "INT", "WIS"], "Magic Initiate (Wizard)"),
            ["Sailor"] = (["STR", "DEX", "WIS"], "Tavern Brawler"),
            ["Scribe"] = (["DEX", "INT", "WIS"], "Skilled"),
            ["Soldier"] = (["STR", "DEX", "CON"], "Savage Attacker"),
            ["Wayfarer"] = (["DEX", "WIS", "CHA"], "Lucky"),
        };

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

    public static (string[] Abilities, string OriginFeat)? Background2024(string background)
        => Backgrounds2024.TryGetValue(background?.Trim() ?? "", out var b) ? b : null;

    /// <summary>Null when valid. 2024: +2/+1 or +1/+1/+1 among the background's three abilities.
    /// 2014 custom origin: +2/+1 on different scores. Other 2014 origins are not checked here.</summary>
    public static string? ValidateIncreases(DndVersion edition, HeroOrigin origin)
    {
        var inc = origin.Increases.Where(kv => kv.Value != 0).ToList();
        foreach (var kv in inc)
            if (!AbilityKeys.Contains(kv.Key.ToUpperInvariant()))
                return $"'{kv.Key}' is not an ability";

        if (edition == DndVersion.Edition2024)
        {
            var bg = Background2024(origin.Background);
            if (bg is null) return $"'{origin.Background}' is not a 2024 background";
            if (inc.Any(kv => !bg.Value.Abilities.Contains(kv.Key.ToUpperInvariant())))
                return $"Increases must be among {string.Join(", ", bg.Value.Abilities)}";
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
