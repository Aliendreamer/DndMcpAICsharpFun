using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Equipment;
using DndMcpAICsharpFun.Features.LevelUp;

namespace DndMcpAICsharpFun.Features.Campaigns.Gifts;

/// <summary>How a hand-over ended. The database answers with these names, except <see cref="Worn"/> and
/// <see cref="Attuned"/>.</summary>
public enum HandOverResult { Given, NotAllowed, InFight, Changed, NotEnough, CannotTake, Unreadable, Worn, Attuned }

/// <summary>
/// Worn and attuned items stay until taken off: the database can't work armour class out again. Pure.
/// </summary>
public static class HandOverRules
{
    /// <summary>Null when the pieces may go. The line is the one given; what stays is counted over the whole sheet, as the
    /// database takes the pieces from every matching line.</summary>
    public static HandOverResult? Refusal(CharacterSheet sheet, EquipmentLine line, int quantity)
    {
        var name = line.Name.Trim();
        var matching = sheet.Equipment
            .Where(l => Same(l.Name, name) && l.Carried == line.Carried && l.Weight == line.Weight && l.Secret == line.Secret)
            .Sum(l => l.Quantity);
        var given = Math.Min(quantity, matching);
        var left = sheet.Equipment.Where(l => Same(l.Name, name)).Sum(l => l.Quantity) - given;

        if (left > 0) return null;
        var before = sheet.EquipmentNames;
        var after = before.Where(n => !Same(n, name)).ToList();
        if (LosesWorn(sheet.WornArmor, before, after)) return HandOverResult.Worn;

        return sheet.AttunedItems.Any(a => Same(a, name)) ? HandOverResult.Attuned : null;
    }

    /// <summary>Whether the worn armour, or the shield in use, is among the names before and no longer after.</summary>
    public static bool LosesWorn(WornArmor worn, IReadOnlyList<string> before, IReadOnlyList<string> after)
    {
        if (LosesArmor(worn.ArmorName, before, after)) return true;
        // The last shield, or the one whose bonus counts in the armour class.
        return worn.Shield
               && (ValueBreakdown.HasShield(before) && !ValueBreakdown.HasShield(after)
                   || MagicVariantName.ShieldBonus(after) < MagicVariantName.ShieldBonus(before));
    }

    /// <summary>Whether the armour of this name is among the names before and no longer after. The sheet keeps the armour
    /// catalog's name ("Leather"), so what an item stands for is asked of the editor's lists.</summary>
    public static bool LosesArmor(string armor, IReadOnlyList<string> before, IReadOnlyList<string> after) =>
        before.Any(n => Same(n, armor)) && !after.Any(n => Same(n, armor))
        || Offers(before, armor) && !Offers(after, armor);

    private static bool Offers(IEnumerable<string> equipment, string armor) =>
        ValueBreakdown.ArmorOptions(equipment, null).Contains(armor.Trim(), StringComparer.OrdinalIgnoreCase);

    private static bool Same(string a, string b) => string.Equals(a.Trim(), b.Trim(), StringComparison.OrdinalIgnoreCase);
}