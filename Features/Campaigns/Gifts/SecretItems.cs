using System.Text.Json;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.LevelUp;

namespace DndMcpAICsharpFun.Features.Campaigns.Gifts;

/// <summary>A sheet as someone may see it. Pure.</summary>
public static class SecretItems
{
    /// <summary>
    /// The sheet itself for who sees secrets, and for one without any. Else a copy without the secret lines, without their
    /// names in the attuned items and the worn armour, and without the "how it is worked out" texts that name them; a name an
    /// open line has too stays. The copy is marked <see cref="CharacterSheet.Filtered"/> and is never saved. Numbers that
    /// follow from an item (armour class, a bonus) stay.
    /// </summary>
    public static CharacterSheet For(CharacterSheet sheet, bool seesSecrets)
    {
        if (seesSecrets || !HasAny(sheet)) return sheet;
        var copy = JsonSerializer.Deserialize<CharacterSheet>(JsonSerializer.Serialize(sheet))!;
        Strip(copy);
        copy.Filtered = true;
        return copy;
    }

    private static bool HasAny(CharacterSheet sheet) =>
        sheet.Equipment.Any(l => l.Secret) || sheet.Baseline is { } baseline && HasAny(baseline);

    private static void Strip(CharacterSheet sheet)
    {
        // The sheet an imported hero started from has lines of its own.
        if (sheet.Baseline is { } baseline) Strip(baseline);

        var open = sheet.Equipment.Where(l => !l.Secret).Select(l => l.Name.Trim())
            .ToHashSet(StringComparer.OrdinalIgnoreCase);
        var gone = sheet.Equipment.Where(l => l.Secret).Select(l => l.Name.Trim())
            .Where(n => !open.Contains(n)).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var all = sheet.EquipmentNames;
        sheet.Equipment.RemoveAll(l => l.Secret);
        sheet.AttunedItems.RemoveAll(a => gone.Contains(a.Trim()));
        // Worn armour is kept under the catalogue's name, and a shield in use under none.
        if (HandOverRules.LosesArmor(sheet.WornArmor.ArmorName, all, sheet.EquipmentNames)) sheet.WornArmor.ArmorName = "";
        if (ValueBreakdown.HasShield(all) && !ValueBreakdown.HasShield(sheet.EquipmentNames)) sheet.WornArmor.Shield = false;
        if (sheet.Derived is not { } derived) return;
        foreach (var key in derived.Breakdowns
                     .Where(b => gone.Any(n => b.Value.Contains(n, StringComparison.OrdinalIgnoreCase)))
                     .Select(b => b.Key).ToList())
            derived.Breakdowns.Remove(key);
    }
}