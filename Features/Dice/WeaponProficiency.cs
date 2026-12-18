using System.Text.RegularExpressions;

using DndMcpAICsharpFun.Features.Equipment;

namespace DndMcpAICsharpFun.Features.Dice;

public enum ProficiencyMatch { NotProficient, Proficient, Unknown }

/// <summary>Reads the weapon proficiency strings a sheet stores ("Simple weapons", "Rapiers", "Martial weapons that
/// have the light property"…) against one weapon.</summary>
public static class WeaponProficiency
{
    private const string SimpleCategory = "simple";
    private const string MartialCategory = "martial";

    private static readonly string[] ConditionMarkers = [" that ", " with ", " having ", " which ", " property", ",", "("];

    private const string MarkupStart = "{@";

    private static readonly Regex ItemTag = new(@"\{@item\s+([^|}]*)(?:\|[^}]*)?\}", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant, TimeSpan.FromSeconds(1));

    /// <summary>"{@item name|source|label}" becomes "name"; other markup is left in place.</summary>
    private static string ResolveItemTags(string text) => ItemTag.Replace(text, m => m.Groups[1].Value.Trim());

    /// <summary>Lower case, item tags replaced by their name, no trailing " weapon"/" weapons", singular
    /// ("Rapiers" and "Rapier" give the same text).</summary>
    public static string Normalise(string text)
    {
        var s = ResolveItemTags(text).Trim().ToLowerInvariant();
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
        var name = Normalise(MagicVariantName.Split(weapon.Name).Base);
        var category = Normalise(weapon.Category);
        var unknown = false;
        foreach (var raw in stored)
        {
            var entry = ResolveItemTags(raw);
            if (entry.Contains(MarkupStart, StringComparison.Ordinal))
            {
                unknown = true;
                continue;
            }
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