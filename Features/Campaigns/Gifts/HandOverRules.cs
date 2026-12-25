using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Equipment;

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

        if (left < 1 && Same(sheet.WornArmor.ArmorName, name)) return HandOverResult.Worn;
        if (sheet.WornArmor.Shield && IsShield(name))
        {
            var others = sheet.EquipmentNames.Where(n => !Same(n, name));
            var shieldsLeft = left > 0 ? others.Append(name).ToList() : others.ToList();
            // The last shield, or the one whose bonus counts in the armour class.
            if (!shieldsLeft.Any(IsShield)
                || MagicVariantName.ShieldBonus(shieldsLeft) < MagicVariantName.ShieldBonus(sheet.EquipmentNames))
                return HandOverResult.Worn;
        }

        return left < 1 && sheet.AttunedItems.Any(a => Same(a, name)) ? HandOverResult.Attuned : null;
    }

    private static bool Same(string a, string b) => string.Equals(a.Trim(), b.Trim(), StringComparison.OrdinalIgnoreCase);

    private static bool IsShield(string name) => Same(MagicVariantName.Split(name).Base, "Shield");
}