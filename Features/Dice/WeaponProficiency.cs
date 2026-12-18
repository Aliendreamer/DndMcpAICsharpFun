namespace DndMcpAICsharpFun.Features.Dice;

public enum ProficiencyMatch { NotProficient, Proficient, Unknown }

/// <summary>Reads the weapon proficiency strings a sheet stores ("Simple weapons", "Rapiers", "Martial weapons that
/// have the light property"…) against one weapon.</summary>
public static class WeaponProficiency
{
    private const string SimpleCategory = "simple";
    private const string MartialCategory = "martial";

    private static readonly string[] ConditionMarkers = [" that ", " with ", " having ", " which ", " property", ",", "("];

    /// <summary>Lower case, no trailing " weapon"/" weapons", singular ("Rapiers" and "Rapier" give the same text).</summary>
    public static string Normalise(string text)
    {
        var s = text.Trim().ToLowerInvariant();
        foreach (var suffix in new[] { " weapons", " weapon" })
            if (s.EndsWith(suffix, StringComparison.Ordinal))
            {
                s = s[..^suffix.Length].TrimEnd();
                break;
            }
        return s.Length > 3 && s.EndsWith('s') ? s[..^1] : s;
    }

    /// <summary>Proficient when a plain entry names the weapon or its category. A conditional or unreadable entry that
    /// could cover the weapon's category makes the answer Unknown when no plain entry decides it.</summary>
    public static ProficiencyMatch Check(IEnumerable<string> stored, WeaponInfo weapon)
    {
        var name = Normalise(weapon.Name);
        var category = Normalise(weapon.Category);
        var unknown = false;
        foreach (var entry in stored)
        {
            var padded = " " + entry.Trim().ToLowerInvariant() + " ";
            if (ConditionMarkers.Any(padded.Contains))
            {
                var firstWord = Normalise(entry.Trim().Split(' ', 2)[0]);
                var named = firstWord is SimpleCategory or MartialCategory;
                if (!named || firstWord == category)
                    unknown = true;
                continue;
            }
            var plain = Normalise(entry);
            if (plain == name || plain == category)
                return ProficiencyMatch.Proficient;
        }
        return unknown ? ProficiencyMatch.Unknown : ProficiencyMatch.NotProficient;
    }
}