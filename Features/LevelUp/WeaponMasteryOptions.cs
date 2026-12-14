using System.Text.Json;

using DndMcpAICsharpFun.Features.Equipment;

namespace DndMcpAICsharpFun.Features.LevelUp;

/// <summary>The weapons a class may pick a mastery for: weapons with a mastery property whose category (simple or
/// martial) the class's starting weapon proficiencies name.</summary>
public static class WeaponMasteryOptions
{
    private static readonly string[] Categories = ["simple", "martial"];

    public static IReadOnlyList<string> For(
        IEnumerable<CatalogItem> items, JsonElement? startingProficiencies, IEnumerable<string> known)
    {
        var allowed = CategoriesOf(startingProficiencies);
        var taken = new HashSet<string>(known, StringComparer.OrdinalIgnoreCase);
        return [.. items
            .Where(i => i.HasMastery && !i.Magic && i.WeaponCategory is not null
                && allowed.Contains(i.WeaponCategory, StringComparer.OrdinalIgnoreCase) && !taken.Contains(i.Name))
            .Select(i => i.Name)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Order(StringComparer.OrdinalIgnoreCase)];
    }

    // "simple", "martial", or prose that begins with one ("martial weapons that have the finesse or light property").
    private static HashSet<string> CategoriesOf(JsonElement? starting)
    {
        var result = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        if (starting is not { ValueKind: JsonValueKind.Object } obj
            || !obj.TryGetProperty("weapons", out var weapons) || weapons.ValueKind != JsonValueKind.Array) return result;
        foreach (var w in weapons.EnumerateArray().Where(w => w.ValueKind == JsonValueKind.String))
            foreach (var c in Categories.Where(c => w.GetString()!.StartsWith(c, StringComparison.OrdinalIgnoreCase)))
                result.Add(c);
        return result;
    }
}
