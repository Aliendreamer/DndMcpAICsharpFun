using System.Text.RegularExpressions;

namespace DndMcpAICsharpFun.Features.LevelUp;

/// <summary>Keys of <c>LevelStep.Choices</c> that the build matching reads.</summary>
public static class ChoiceKeys
{
    public const string Subclass = "subclass";
    public const string Asi = "asi";
}

/// <summary>Reads the stored <c>asi</c> choice value: <c>feat:Name|picks</c> or ability increases like <c>CHA+1,CON+1</c>.</summary>
public static partial class AsiValue
{
    public const string FeatPrefix = "feat:";

    [GeneratedRegex(@"^(STR|DEX|CON|INT|WIS|CHA)\s*\+\s*(\d)$", RegexOptions.IgnoreCase)]
    private static partial Regex IncreaseRegex();

    /// <summary>True when the value is a feat pick; <paramref name="name"/> is the feat name only (no ability sub-picks).</summary>
    public static bool TryFeatName(string value, out string name)
    {
        name = "";
        var text = value.Trim();
        if (!text.StartsWith(FeatPrefix, StringComparison.OrdinalIgnoreCase)) return false;
        name = text[FeatPrefix.Length..].Split('|', 2)[0].Trim();
        return name.Length > 0;
    }

    /// <summary>The ability increases of a plain pick (tokens split on <c>,</c> and <c>|</c>, keys upper-cased);
    /// null for a feat pick. Tokens that are not an ability increase are ignored.</summary>
    public static IReadOnlyDictionary<string, int>? AbilityIncreases(string value)
    {
        var text = value.Trim();
        if (text.StartsWith(FeatPrefix, StringComparison.OrdinalIgnoreCase)) return null;
        var result = new Dictionary<string, int>(StringComparer.Ordinal);
        foreach (var token in text.Split([',', '|'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            var m = IncreaseRegex().Match(token);
            if (!m.Success) continue;
            var key = m.Groups[1].Value.ToUpperInvariant();
            result[key] = result.GetValueOrDefault(key) + int.Parse(m.Groups[2].Value);
        }
        return result;
    }
}
