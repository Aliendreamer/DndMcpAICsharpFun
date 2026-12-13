using System.Globalization;

namespace DndMcpAICsharpFun.Features.Equipment;

/// <summary>
/// The name of a +N armour, shield or weapon: the plain item's name, a space and "+N" ("Plate Armor +2"). The books list
/// these as one generic magic item per kind ("Armor, +1, +2, or +3") with a <c>variants</c> list; the equipment picker
/// builds the name from the chosen item and bonus, and the engine reads the bonus back from it.
/// </summary>
public static class MagicVariantName
{
    /// <summary>The bonuses the engine accepts when it has no item data at hand: the three variants of the generic
    /// "+1, +2, or +3" items of both editions. Anything else ("+4") is not a bonus.</summary>
    public static readonly IReadOnlyList<int> KnownBonuses = [1, 2, 3];

    /// <summary>"Plate Armor" and 2 give "Plate Armor +2"; a bonus of 0 or less gives the plain name.</summary>
    public static string Compose(string baseName, int bonus) =>
        bonus > 0 ? $"{baseName.Trim()} +{bonus.ToString(CultureInfo.InvariantCulture)}" : baseName.Trim();

    /// <summary>Splits "Plate Armor +2" into ("Plate Armor", 2). A name without a suffix, or with a bonus not in
    /// <paramref name="allowed"/> (default <see cref="KnownBonuses"/>), is returned whole with a bonus of 0.</summary>
    public static (string Base, int Bonus) Split(string? name, IReadOnlyCollection<int>? allowed = null)
    {
        var text = (name ?? "").Trim();
        var at = text.LastIndexOf(" +", StringComparison.Ordinal);
        if (at > 0
            && int.TryParse(text[(at + 2)..], NumberStyles.None, CultureInfo.InvariantCulture, out var bonus)
            && (allowed ?? KnownBonuses).Contains(bonus))
            return (text[..at].TrimEnd(), bonus);
        return (text, 0);
    }

    /// <summary>The best shield bonus among the equipment ("Shield +1" gives 1); 0 when there is no magic shield.</summary>
    public static int ShieldBonus(IEnumerable<string> equipment) =>
        equipment.Select(e => Split(e)).Where(s => s.Bonus > 0 && string.Equals(s.Base, "Shield", StringComparison.OrdinalIgnoreCase))
            .Select(s => s.Bonus).DefaultIfEmpty(0).Max();
}
