using System.Globalization;
using System.Text.Json;

namespace DndMcpAICsharpFun.Features.LevelUp;

/// <summary>What a magic item adds to its wearer, read from the item's own record (the 5etools bonus fields the field-fill
/// copies onto the entity): <c>bonusAc</c>, <c>bonusSpellAttack</c>, <c>bonusSpellSaveDc</c>, <c>bonusProficiencyBonus</c>,
/// <c>ability</c>, <c>modifySpeed</c>, <c>bonusSavingThrow</c> and <c>bonusAbilityCheck</c> (those two read by the dice box).
/// <c>reqAttune</c> says whether the bonuses count only while attuned. Weapon and resistance fields are not read: the sheet
/// has nowhere to put them yet.</summary>
/// <param name="WornGear">An armour or shield: its AC is the worn armour's business (<c>WornArmor.MagicBonus</c>), not an item bonus.</param>
/// <param name="AbilitySets">"Becomes N if higher" (Gauntlets of Ogre Power), by ability key STR..CHA.</param>
/// <param name="AbilityAdds">Plain additions to an ability score, by ability key.</param>
/// <param name="AbilityMax">The score cap the item names for its additions; 0 = the usual 20.</param>
public sealed record MagicItemBonuses(
    string Name, bool RequiresAttunement, bool WornGear, int Ac, int SpellAttack, int SpellSaveDc, int Proficiency,
    IReadOnlyDictionary<string, int> AbilitySets, IReadOnlyDictionary<string, int> AbilityAdds, int AbilityMax,
    int? WalkSet, int WalkAdd, int WalkMultiply)
{
    /// <summary>The bonus to every saving throw (<c>bonusSavingThrow</c>: Cloak and Ring of Protection); 0 = none.</summary>
    public int SavingThrow { get; init; }

    /// <summary>The bonus to every ability check, skills included (<c>bonusAbilityCheck</c>: Luckstone); 0 = none.</summary>
    public int AbilityCheck { get; init; }

    /// <summary>The classes that may attune to the item (from <c>reqAttuneTags</c> <c>{"class": ...}</c>); empty = any class.</summary>
    public IReadOnlyList<string> AttuneClasses { get; init; } = [];

    /// <summary>True when only a spellcaster may attune (<c>reqAttuneTags</c> <c>{"spellcasting": true}</c>).</summary>
    public bool AttuneNeedsSpellcasting { get; init; }

    /// <summary>Why a hero with these classes cannot attune to the item; null when it can. Only the class and spellcasting
    /// requirements are checked (alignment, species and the like are left to the table).</summary>
    public string? AttuneRestriction(IEnumerable<string> heroClasses, bool isSpellcaster)
    {
        var classes = heroClasses.Select(c => c.Trim()).ToList();
        if (AttuneClasses.Count > 0
            && !AttuneClasses.Any(a => classes.Any(c => string.Equals(c, a, StringComparison.OrdinalIgnoreCase))))
            return $"{Name} can only be attuned by a {JoinOr(AttuneClasses.Select(c => c.ToLowerInvariant()).ToList())}.";
        if (AttuneNeedsSpellcasting && !isSpellcaster) return $"{Name} can only be attuned by a spellcaster.";
        return null;
    }

    private static string JoinOr(IReadOnlyList<string> items) => items.Count switch
    {
        1 => items[0],
        2 => $"{items[0]} or {items[1]}",
        _ => $"{string.Join(", ", items.Take(items.Count - 1))} or {items[^1]}",
    };

    private static readonly string[] AbilityKeys = ["str", "dex", "con", "int", "wis", "cha"];

    /// <summary>True when the item changes anything the engine works out.</summary>
    public bool HasEffect => Ac != 0 || SpellAttack != 0 || SpellSaveDc != 0 || Proficiency != 0
        || AbilitySets.Count > 0 || AbilityAdds.Count > 0 || WalkSet is not null || WalkAdd != 0 || WalkMultiply > 1;

    /// <summary>Reads the bonuses from a magic item entity's fields; never null (an item without bonuses has none).</summary>
    public static MagicItemBonuses From(string name, JsonElement fields)
    {
        var sets = new Dictionary<string, int>();
        var adds = new Dictionary<string, int>();
        var max = 0;
        if (Prop(fields, "ability") is { ValueKind: JsonValueKind.Object } ability)
        {
            foreach (var p in ability.EnumerateObject())
            {
                if (p.Name == "static" && p.Value.ValueKind == JsonValueKind.Object)
                {
                    foreach (var s in p.Value.EnumerateObject())
                        if (Signed(s.Value) is { } n && AbilityKeys.Contains(s.Name)) sets[s.Name.ToUpperInvariant()] = n;
                }
                else if (p.Name == "max") max = Signed(p.Value) ?? 0;
                else if (AbilityKeys.Contains(p.Name) && Signed(p.Value) is { } n && n != 0) adds[p.Name.ToUpperInvariant()] = n;
            }
        }

        int? walkSet = null;
        var walkAdd = 0;
        var walkMultiply = 0;
        if (Prop(fields, "modifySpeed") is { ValueKind: JsonValueKind.Object } speed)
        {
            walkSet = Walk(speed, "static");
            walkAdd = Walk(speed, "bonus") ?? 0;
            walkMultiply = Walk(speed, "multiply") ?? 0;
        }

        return new MagicItemBonuses(
            name.Trim(), RequiresAttune(fields), IsWornGear(fields),
            Signed(Prop(fields, "bonusAc")) ?? 0, Signed(Prop(fields, "bonusSpellAttack")) ?? 0,
            Signed(Prop(fields, "bonusSpellSaveDc")) ?? 0, Signed(Prop(fields, "bonusProficiencyBonus")) ?? 0,
            sets, adds, max, walkSet, walkAdd, walkMultiply)
        {
            SavingThrow = Signed(Prop(fields, "bonusSavingThrow")) ?? 0,
            AbilityCheck = Signed(Prop(fields, "bonusAbilityCheck")) ?? 0,
            AttuneClasses = AttuneTags(fields, "class"),
            AttuneNeedsSpellcasting = Prop(fields, "reqAttuneTags") is { ValueKind: JsonValueKind.Array } tags
                && tags.EnumerateArray().Any(t => t.ValueKind == JsonValueKind.Object
                    && t.TryGetProperty("spellcasting", out var s) && s.ValueKind == JsonValueKind.True),
        };
    }

    // The values of one key across the reqAttuneTags alternatives ([{"class":"sorcerer"},{"class":"wizard"}]), title-cased.
    private static IReadOnlyList<string> AttuneTags(JsonElement fields, string key) =>
        Prop(fields, "reqAttuneTags") is { ValueKind: JsonValueKind.Array } tags
            ? [.. tags.EnumerateArray()
                .Where(t => t.ValueKind == JsonValueKind.Object && t.TryGetProperty(key, out var v) && v.ValueKind == JsonValueKind.String)
                .Select(t => t.GetProperty(key).GetString()!.Trim())
                .Where(v => v.Length > 0)
                .Select(v => CultureInfo.InvariantCulture.TextInfo.ToTitleCase(v.ToLowerInvariant()))
                .Distinct(StringComparer.OrdinalIgnoreCase)]
            : [];

    private static JsonElement? Prop(JsonElement fields, string name) =>
        fields.ValueKind == JsonValueKind.Object && fields.TryGetProperty(name, out var v) ? v : null;

    /// <summary>"+2", "-1", "2" or the number 2; null for anything else.</summary>
    private static int? Signed(JsonElement? value) => value switch
    {
        { ValueKind: JsonValueKind.Number } n when n.TryGetInt32(out var i) => i,
        { ValueKind: JsonValueKind.String } s
            when int.TryParse(s.GetString()?.Trim(), NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var i) => i,
        _ => null,
    };

    // The walking speed inside {"static"|"bonus"|"multiply": {"walk": N}} ("*" names every speed, walking included).
    private static int? Walk(JsonElement speed, string kind)
    {
        if (!speed.TryGetProperty(kind, out var obj) || obj.ValueKind != JsonValueKind.Object) return null;
        if (obj.TryGetProperty("walk", out var walk) && Signed(walk) is { } n) return n;
        return obj.TryGetProperty("*", out var any) ? Signed(any) : null;
    }

    private static bool RequiresAttune(JsonElement fields) => Prop(fields, "reqAttune") switch
    {
        { ValueKind: JsonValueKind.True } => true,
        { ValueKind: JsonValueKind.String } s => !string.IsNullOrWhiteSpace(s.GetString()),
        _ => false,
    };

    // "LA"/"MA"/"HA"/"S" in the raw data, "armor"/"shield" words in the canonical type text.
    private static bool IsWornGear(JsonElement fields)
    {
        if (Prop(fields, "type") is not { ValueKind: JsonValueKind.String } t) return false;
        var type = (t.GetString() ?? "").Split('|')[0].Trim().ToLowerInvariant();
        return type is "la" or "ma" or "ha" or "s" || type.Contains("armor", StringComparison.Ordinal)
            || type.Contains("shield", StringComparison.Ordinal);
    }
}
