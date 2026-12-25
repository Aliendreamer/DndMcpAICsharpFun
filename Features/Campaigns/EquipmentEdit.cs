using System.Text.Json;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns.Gifts;

namespace DndMcpAICsharpFun.Features.Campaigns;

/// <summary>
/// What an edited sheet's equipment becomes when another version was saved since the editor opened, so an item that changed
/// hands meanwhile is neither lost nor doubled. Only the equipment has this rule: the rest of the edit is saved as typed.
/// Pure.
/// </summary>
public static class EquipmentEdit
{
    /// <param name="basis">The version the editor opened from.</param>
    /// <returns>The sheet to save: the edit, or a copy of it with the newest equipment when the edit left the equipment
    /// alone. Null when both changed it, or when the edit wears something that is gone.</returns>
    public static CharacterSheet? Over(CharacterSheet basis, CharacterSheet edited, CharacterSheet newest)
    {
        var from = Lines(basis);
        if (from.SetEquals(Lines(newest))) return edited;
        if (!from.SetEquals(Lines(edited))) return null;
        if (HandOverRules.LosesWorn(edited.WornArmor, edited.EquipmentNames, newest.EquipmentNames)) return null;

        var copy = JsonSerializer.Deserialize<CharacterSheet>(JsonSerializer.Serialize(edited))!;
        copy.Equipment = [.. newest.Equipment];
        // Others are kept from a secret item's name only while the sheet has its line, so the name goes with it.
        var gone = edited.Equipment.Where(l => l.Secret).Select(l => l.Name.Trim())
            .Where(n => !copy.Equipment.Any(l => string.Equals(l.Name.Trim(), n, StringComparison.OrdinalIgnoreCase)))
            .ToHashSet(StringComparer.OrdinalIgnoreCase);
        copy.AttunedItems.RemoveAll(a => gone.Contains(a.Trim()));
        if (copy.Derived is { } derived)
            foreach (var key in derived.Breakdowns
                         .Where(b => gone.Any(n => b.Value.Contains(n, StringComparison.OrdinalIgnoreCase)))
                         .Select(b => b.Key).ToList())
                derived.Breakdowns.Remove(key);
        return copy;
    }

    // By value: the same things may be written as one line or as several.
    private static HashSet<EquipmentLine> Lines(CharacterSheet sheet) =>
    [
        .. sheet.Equipment
            .GroupBy(l => new EquipmentLine(l.Name.Trim(), 0, l.Carried, l.Weight, l.Secret))
            .Select(g => g.Key with { Quantity = g.Sum(l => l.Quantity) }),
    ];
}