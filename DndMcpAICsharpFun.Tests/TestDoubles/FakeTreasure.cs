using System.Text.Json;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Encounters.Treasure;
using DndMcpAICsharpFun.Features.Equipment;
using DndMcpAICsharpFun.Infrastructure.Persistence;

using NSubstitute;

namespace DndMcpAICsharpFun.Tests.TestDoubles;

/// <summary>
/// 2014 treasure tables whose dice can only come up one way: each monster carries 5 gp, a hoard is 100 gp, one "+1 Weapon"
/// and one 50 gp pearl. No 2024 tables. <see cref="Gate"/> holds a roll back.
/// </summary>
public sealed class FakeTreasure : ITreasureSource
{
    private static readonly CanonicalTreasureTable[] Tables =
    [
        new("e", TreasureTableKind.Individual, "individual-0-4", 0, 4, null, null, null, null,
            [new(1, 100, Coins: [new(1, 1, 5, Coin.Gold)])]),
        new("e", TreasureTableKind.Hoard, "hoard-0-4", 0, 4, null, null, null, [new(1, 1, 100, Coin.Gold)],
            [new(1, 100, Valuables: new("gems", new(1, 1, 1)), Items: [new("items", new(1, 1, 1))])]),
        new("e", TreasureTableKind.Gemstones, "gems", null, null, 50, null, null, null, [new(1, 1, Names: ["Pearl"])]),
        new("e", TreasureTableKind.MagicItems, "items", null, null, null, null, null, null, [new(1, 100, Names: ["+1 Weapon"])]),
    ];

    // 2024: one hoard whose item is of a rarity, and one table of that rarity for each of two themes.
    private static readonly CanonicalTreasureTable[] Themed =
    [
        new("e", TreasureTableKind.Hoard, "hoard-0-4", 0, 4, null, null, null, null,
            [new(1, 100, Items: [new("rarity", new(1, 1, 1))])]),
        new("e", TreasureTableKind.MagicItems, "rarity", null, null, null, null, null, null, [new(1, 100, Rarity: "Rare")]),
        new("e", TreasureTableKind.MagicItems, "arcana", null, null, null, "Rare", TreasureTheme.Arcana, null,
            [new(1, 100, Names: ["Wand"])]),
        new("e", TreasureTableKind.MagicItems, "relics", null, null, null, "Rare", TreasureTheme.Relics, null,
            [new(1, 100, Names: ["Idol"])]),
    ];

    private TreasureBook _book = Book(DndVersion.Edition2014, Tables);

    private static TreasureBook Book(DndVersion edition, CanonicalTreasureTable[] tables) => new(
    [
        .. tables.Select(t => new TreasureTableDbRow
        {
            Edition = edition.ToString(), SourceBook = "b", Key = t.Key, TableJson = JsonSerializer.Serialize(t),
        }),
    ]);

    public TaskCompletionSource? Gate { get; set; }

    /// <summary>What the next reads throw.</summary>
    public Exception? Fails { get; set; }

    /// <summary>Swaps the 2014 tables for 2024 ones with two themes.</summary>
    public void UseThemed2024() => _book = Book(DndVersion.Edition2024, Themed);

    public async Task<TreasureBook> GetAsync(CancellationToken ct)
    {
        if (Gate is { } gate) await gate.Task;
        return Fails is { } failure ? throw failure : _book;
    }

    /// <summary>A longsword, which the books offer with +1, and one named magic item.</summary>
    public static IEquipmentCatalog Catalog()
    {
        var catalog = Substitute.For<IEquipmentCatalog>();
        catalog.GetAsync(Arg.Any<DndVersion>(), Arg.Any<CancellationToken>()).Returns(
        [
            new CatalogItem("Longsword", "Martial Melee Weapon", "Mundane", "PHB"),
            new CatalogItem("Weapon, +1, +2, or +3", "Weapon", "Varies", "DMG", Magic: true, Bonuses: [1, 2, 3]),
            new CatalogItem("Cloak of Protection", "Wondrous Item", "Uncommon", "DMG", Magic: true),
        ]);
        return catalog;
    }
}