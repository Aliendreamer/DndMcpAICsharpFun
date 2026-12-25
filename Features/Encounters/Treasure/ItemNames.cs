using System.Collections.Frozen;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns.Gifts;
using DndMcpAICsharpFun.Features.Equipment;

namespace DndMcpAICsharpFun.Features.Encounters.Treasure;

/// <summary>
/// What the items of an edition are called, which <see cref="TreasureRules.Item"/> reads: the names "Give magic item" offers,
/// the kinds a +N goes on, the armours, the names the treasure tables print and every name of the catalog. All are compared
/// without case.
/// </summary>
public sealed record ItemNames(
    FrozenSet<string> Gifts, FrozenSet<string> Kinds, FrozenSet<string> Armours, FrozenSet<string> Printed,
    FrozenSet<string> Catalog)
{
    /// <summary>The catalog's <see cref="CatalogItem.PlusKind"/> of armour.</summary>
    private const string ArmourKind = "Armor";

    /// <summary>No books: every name is unknown.</summary>
    public static ItemNames None { get; } = new(
        FrozenSet<string>.Empty, FrozenSet<string>.Empty, FrozenSet<string>.Empty, FrozenSet<string>.Empty,
        FrozenSet<string>.Empty);

    public static ItemNames Of(IReadOnlyList<CatalogItem> catalog, TreasureBook book, DndVersion edition) => new(
        Set(MagicItemGifts.Of(catalog).Select(g => g.Name)),
        Set(catalog.Select(i => i.PlusKind).OfType<string>()),
        Set(catalog.Where(i => i.PlusKind == ArmourKind).Select(i => i.Name)),
        Set(book.PrintedItems(edition)),
        Set(catalog.Select(i => i.Name)));

    private static FrozenSet<string> Set(IEnumerable<string> names) => names.ToFrozenSet(StringComparer.OrdinalIgnoreCase);
}

/// <summary>An item the books leave open, such as "+1 Weapon": the DM picks which one of <paramref name="Kind"/>.</summary>
public sealed record OpenItem(string Kind, int Bonus);