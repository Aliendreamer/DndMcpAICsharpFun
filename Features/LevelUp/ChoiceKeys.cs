using System.Text.RegularExpressions;

namespace DndMcpAICsharpFun.Features.LevelUp;

/// <summary>Keys of <c>LevelStep.Choices</c>. They are stored in saved heroes, so never change a text.</summary>
public static class ChoiceKeys
{
    public const string Skills = "skills";
    public const string MulticlassSkills = "multiclassSkills";
    public const string MulticlassTools = "multiclassTools";
    public const string Maneuvers = "maneuvers";
    public const string FightingStyle = "fightingStyle";
    public const string Subclass = "subclass";
    public const string Asi = "asi";
    public const string EpicBoon = "epicBoon";
    public const string Metamagic = "metamagic";
    public const string Expertise = "expertise";
    public const string Invocations = "invocations";
    public const string WeaponMastery = "weaponMastery";
    public const string Cantrips = "cantrips";
    public const string Spells = "spells";
    public const string MysticArcanum = "mysticArcanum";

    /// <summary>Every key a level can ask for.</summary>
    public static IReadOnlyList<string> Choices { get; } =
    [
        Skills, MulticlassSkills, MulticlassTools, Maneuvers, FightingStyle, Subclass, Asi, EpicBoon, Metamagic, Expertise,
        Invocations, WeaponMastery, Cantrips, Spells, MysticArcanum,
    ];

    // Answers of a level that are not choices the level asks for.
    public const string SwapOut = "swapOut";
    public const string SwapIn = "swapIn";
    public const string HpRoll = "hpRoll";
}

/// <summary>Mode (abilities2, abilities11 or feat) and the fields of one ability increase or feat pick.</summary>
public sealed record AsiPick(string Mode, string First, string Second, string Feat);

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

    public const string ModeAbilities2 = "abilities2";
    public const string ModeAbilities11 = "abilities11";
    public const string ModeFeat = "feat";

    /// <summary>The wizard's fields for a stored <c>asi</c> value, so an answer made earlier (a build pre-fill) shows in the panel.</summary>
    public static AsiPick ToState(string value)
    {
        if (TryFeatName(value, out var feat)) return new AsiPick(ModeFeat, "", "", feat);
        var increases = AbilityIncreases(value) ?? new Dictionary<string, int>();
        var keys = increases.Keys.ToList();
        if (keys.Count == 1 && increases[keys[0]] >= 2) return new AsiPick(ModeAbilities2, keys[0], "", "");
        if (keys.Count >= 1)
            return new AsiPick(ModeAbilities11, keys[0], keys.Count > 1 ? keys[1] : "", "");
        return new AsiPick(ModeAbilities2, "", "", "");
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
