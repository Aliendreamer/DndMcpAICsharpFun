using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

using DndMcpAICsharpFun.Features.Equipment;

namespace DndMcpAICsharpFun.Features.LevelUp;

/// <summary>The weapons a class may pick a mastery for: weapons with a mastery property that the class's weapon
/// proficiencies allow (a category, optionally narrowed to weapons with certain properties, like the Rogue's finesse or
/// light martial weapons), and melee only when the class's Weapon Mastery feature says so (the Barbarian). Both are read
/// from the class data: the tagged form (<c>{@filter ...|items|type=martial weapon|property=finesse;light}</c>) and the
/// plain prose the canonical books keep.</summary>
public static partial class WeaponMasteryOptions
{
    // The weapon property names of the books mapped to the item data's property codes.
    private static readonly Dictionary<string, string> PropertyCodes = new(StringComparer.OrdinalIgnoreCase)
    {
        ["ammunition"] = "A", ["finesse"] = "F", ["heavy"] = "H", ["light"] = "L", ["loading"] = "LD", ["reach"] = "R",
        ["special"] = "S", ["thrown"] = "T", ["two-handed"] = "2H", ["versatile"] = "V",
    };

    private sealed record Allowance(string Category, IReadOnlyList<string> AnyOfProperties);

    public static IReadOnlyList<string> For(
        IEnumerable<CatalogItem> items, JsonElement? startingProficiencies, string? masteryFeatureText, IEnumerable<string> known)
    {
        var allowances = Allowances(startingProficiencies);
        var meleeOnly = masteryFeatureText is not null && MeleeRegex().IsMatch(masteryFeatureText);
        var taken = new HashSet<string>(known, StringComparer.OrdinalIgnoreCase);
        return [.. items
            .Where(i => i.HasMastery && !i.Magic && i.WeaponCategory is not null && !taken.Contains(i.Name)
                && (!meleeOnly || i.IsMelee)
                && allowances.Any(a => string.Equals(a.Category, i.WeaponCategory, StringComparison.OrdinalIgnoreCase)
                    && (a.AnyOfProperties.Count == 0 || a.AnyOfProperties.Any(p => i.Properties?.Contains(p, StringComparer.OrdinalIgnoreCase) == true))))
            .Select(i => i.Name)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Order(StringComparer.OrdinalIgnoreCase)];
    }

    /// <summary>How many kinds of weapons the feature's text grants ("the mastery properties of two kinds of ..."), for the
    /// classes whose table has no Weapon Mastery column (Paladin, Ranger, Rogue); null when the text does not say.</summary>
    public static int? KindsIn(string? masteryFeatureText) =>
        masteryFeatureText is not null && KindsRegex().Match(masteryFeatureText) is { Success: true } m
            ? Array.FindIndex(NumberWords, w => string.Equals(w, m.Groups[1].Value, StringComparison.OrdinalIgnoreCase)) + 1
            : null;

    private static readonly string[] NumberWords = ["one", "two", "three", "four", "five", "six"];

    [GeneratedRegex(@"mastery propert(?:y|ies) of (one|two|three|four|five|six) kinds?", RegexOptions.IgnoreCase)]
    private static partial Regex KindsRegex();

    /// <summary>The text of the named feature among a class's <c>entries</c> (all nested strings), or null.</summary>
    public static string? FeatureText(IEnumerable<JsonElement>? entries, string featureName)
    {
        foreach (var e in entries ?? [])
            if (Find(e, featureName) is { } found) return found;
        return null;
    }

    private static string? Find(JsonElement e, string name)
    {
        if (e.ValueKind == JsonValueKind.Array)
            return e.EnumerateArray().Select(x => Find(x, name)).FirstOrDefault(t => t is not null);
        if (e.ValueKind != JsonValueKind.Object) return null;
        if (e.TryGetProperty("name", out var n) && n.ValueKind == JsonValueKind.String
            && string.Equals(n.GetString(), name, StringComparison.OrdinalIgnoreCase))
        {
            var sb = new StringBuilder();
            Flatten(e, sb);
            return sb.ToString();
        }
        return e.TryGetProperty("entries", out var inner) ? Find(inner, name) : null;
    }

    private static void Flatten(JsonElement e, StringBuilder sb)
    {
        switch (e.ValueKind)
        {
            case JsonValueKind.String: sb.Append(e.GetString()).Append(' '); break;
            case JsonValueKind.Array: foreach (var x in e.EnumerateArray()) Flatten(x, sb); break;
            case JsonValueKind.Object when e.TryGetProperty("entries", out var inner): Flatten(inner, sb); break;
        }
    }

    // Each weapons entry gives one allowance per category it names; "...that have the finesse or light property" (or the
    // tag's property=finesse;light) narrows it to weapons with any of those properties.
    private static List<Allowance> Allowances(JsonElement? starting)
    {
        var result = new List<Allowance>();
        if (starting is not { ValueKind: JsonValueKind.Object } obj
            || !obj.TryGetProperty("weapons", out var weapons) || weapons.ValueKind != JsonValueKind.Array) return result;
        foreach (var w in weapons.EnumerateArray().Where(w => w.ValueKind == JsonValueKind.String).Select(w => w.GetString()!))
        {
            var props = PropertiesOf(w);
            foreach (Match m in CategoryRegex().Matches(w))
                result.Add(new Allowance(m.Value.ToLowerInvariant(), props));
        }
        return result;
    }

    private static List<string> PropertiesOf(string entry)
    {
        var names = new List<string>();
        if (TagPropertyRegex().Match(entry) is { Success: true } tag) names.AddRange(tag.Groups[1].Value.Split(';'));
        else if (ProsePropertyRegex().Match(entry) is { Success: true } prose)
            names.AddRange(Regex.Split(prose.Groups[1].Value, @"\s+or\s+|\s+and\s+|,\s*"));
        return [.. names.Select(n => n.Trim()).Where(PropertyCodes.ContainsKey).Select(n => PropertyCodes[n]).Distinct()];
    }

    [GeneratedRegex(@"(simple|martial)", RegexOptions.IgnoreCase)]
    private static partial Regex CategoryRegex();

    [GeneratedRegex(@"property=([^}|]+)", RegexOptions.IgnoreCase)]
    private static partial Regex TagPropertyRegex();

    [GeneratedRegex(@"that have the\s+(?:\{@filter\s+)?(.+?)\s+propert", RegexOptions.IgnoreCase)]
    private static partial Regex ProsePropertyRegex();

    [GeneratedRegex(@"\bmelee\b", RegexOptions.IgnoreCase)]
    private static partial Regex MeleeRegex();
}
