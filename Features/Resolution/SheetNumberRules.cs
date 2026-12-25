using System.Text.Json;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Dice;

namespace DndMcpAICsharpFun.Features.Resolution;

/// <summary>The class features and feats that change armour class, speed or initiative, recognised by what the sheet records
/// (feature names, class and subclass). Pure.</summary>
internal static class SheetNumberRules
{
    public const string MonkClass = "Monk";
    private const string SorcererClass = "Sorcerer";
    private const string DraconicSubclass2014 = "Draconic Bloodline";
    private const string DraconicSubclass2024 = "Draconic Sorcery";
    private const string DefenseStyle = "Defense"; // a fighting style option in 2014, a feat in 2024
    public const string AlertFeat = "Alert";
    private const string JackOfAllTrades = "Jack of All Trades";
    private const string RemarkableAthlete = "Remarkable Athlete";
    private const string MovementColumn = "Unarmored Movement";

    private static bool Same(string a, string b) => string.Equals(a.Trim(), b, StringComparison.OrdinalIgnoreCase);

    public static bool HasFeature(CharacterSheet s, string name) => s.Features.Any(f => Same(f.Name, name));

    /// <summary>Body armour is worn; a shield alone is not armour.</summary>
    public static bool WearsArmor(CharacterSheet s) =>
        !string.IsNullOrWhiteSpace(s.WornArmor?.ArmorName) && !Same(s.WornArmor.ArmorName, "None");

    public static int DefenseBonus(CharacterSheet s) => WearsArmor(s) && HasFeature(s, DefenseStyle) ? 1 : 0;

    /// <summary>Draconic Resilience's base armour class (without armour); null for a hero without it. The subclass name
    /// tells the edition: 2014 is 13 + Dex, 2024 is 10 + Dex + Cha.</summary>
    public static int? DraconicArmorClass(CharacterSheet s)
    {
        int? best = null;
        foreach (var c in s.Classes.Where(c => Same(c.Class, SorcererClass)))
        {
            var dex = CharacterSheet.Modifier(s.Dexterity);
            if (Same(c.Subclass, DraconicSubclass2014)) best = 13 + dex;
            else if (Same(c.Subclass, DraconicSubclass2024)) best = 10 + dex + CharacterSheet.Modifier(s.Charisma);
        }
        return best;
    }

    public static int AlertInitiative(CharacterSheet s, DndVersion edition) =>
        !HasFeature(s, AlertFeat) ? 0 : edition == DndVersion.Edition2024 ? s.ProficiencyBonus : 5;

    /// <summary>Half the proficiency bonus on a check that has none: Jack of All Trades (rounded down; in 2024 only a check
    /// with a skill) or the 2014 Champion's Remarkable Athlete (rounded up; Strength, Dexterity and Constitution). A check
    /// takes it once, so a hero with both gets the better one; null when neither counts.</summary>
    public static (string Name, int Amount)? HalfProficiency(CharacterSheet s, DndVersion edition, Ability ability, bool withSkill)
    {
        var is2024 = edition == DndVersion.Edition2024;
        if (!is2024 && ability is Ability.Strength or Ability.Dexterity or Ability.Constitution && HasFeature(s, RemarkableAthlete))
            return (RemarkableAthlete, (s.ProficiencyBonus + 1) / 2);
        return (withSkill || !is2024) && HasFeature(s, JackOfAllTrades) ? (JackOfAllTrades, s.ProficiencyBonus / 2) : null;
    }

    /// <summary>What Unarmored Movement adds now: nothing in armour or with a shield.</summary>
    public static int UnarmoredMovement(CharacterSheet s, int bonus) =>
        WearsArmor(s) || s.WornArmor?.Shield == true ? 0 : bonus;

    /// <summary>The speed bonus at a Monk level, read from the class table column "Unarmored Movement" (cells are
    /// {"type":"bonusSpeed","value":10}); 0 when the table is not on file.</summary>
    public static int MonkMovement(JsonElement? groups, int level)
    {
        if (groups is not { ValueKind: JsonValueKind.Array } arr) return 0;
        foreach (var group in arr.EnumerateArray())
        {
            if (group.ValueKind != JsonValueKind.Object
                || !group.TryGetProperty("colLabels", out var labels) || labels.ValueKind != JsonValueKind.Array
                || !group.TryGetProperty("rows", out var rows) || rows.ValueKind != JsonValueKind.Array) continue;
            var index = labels.EnumerateArray().ToList().FindIndex(l =>
                l.ValueKind == JsonValueKind.String && Same(l.GetString()!, MovementColumn));
            if (index < 0) continue;
            var row = rows.EnumerateArray().ElementAtOrDefault(level - 1);
            if (row.ValueKind != JsonValueKind.Array || row.GetArrayLength() <= index) return 0;
            return row[index] is { ValueKind: JsonValueKind.Object } cell
                && cell.TryGetProperty("value", out var v) && v.TryGetInt32(out var bonus) ? bonus : 0;
        }
        return 0;
    }
}