using System.Text.Json.Serialization;

namespace DndMcpAICsharpFun.Domain.Entities;

/// <summary>What a table of a book file's <c>treasureTables</c> is rolled for.</summary>
public enum TreasureTableKind { Individual, Hoard, Gemstones, ArtObjects, MagicItems }

/// <summary>The themes of the 2024 magic item tables.</summary>
public enum TreasureTheme { Arcana, Armaments, Implements, Relics }

/// <summary><paramref name="Count"/>d<paramref name="Size"/> less <paramref name="Minus"/>, times <paramref name="Times"/>.
/// A die of one side is a printed fixed number ("roll once").</summary>
/// <param name="Coin">The kind of coin, when the dice give money.</param>
public sealed record TreasureDice(
    int Count,
    int Size,
    int Times,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] Coin? Coin = null,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)] int Minus = 0);

/// <summary>So many rolls on the table with the key <paramref name="Table"/>.</summary>
public sealed record TreasureDraw(string Table, TreasureDice Amount);

/// <summary>What a roll from <paramref name="From"/> to <paramref name="To"/> gives.</summary>
/// <param name="Names">One name, or several of which one is picked evenly.</param>
/// <param name="Rarity">The rarity of the item to roll next (2024).</param>
public sealed record TreasureTableRow(
    int From,
    int To,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] IReadOnlyList<TreasureDice>? Coins = null,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] TreasureDraw? Valuables = null,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] IReadOnlyList<TreasureDraw>? Items = null,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] IReadOnlyList<string>? Names = null,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? Rarity = null);

/// <summary>One table of a book file's <c>treasureTables</c>.</summary>
/// <param name="EntityId">The entry of the book that prints the table.</param>
/// <param name="Key">The name other tables draw from it by; unique in the file.</param>
/// <param name="ToCr">Null: the band has no upper end.</param>
/// <param name="Worth">What each gemstone or art object of the table is worth, in gold pieces.</param>
/// <param name="Coins">The coins every hoard of the band has.</param>
public sealed record CanonicalTreasureTable(
    string EntityId,
    TreasureTableKind Kind,
    string Key,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] int? FromCr = null,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] int? ToCr = null,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] int? Worth = null,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? Rarity = null,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] TreasureTheme? Theme = null,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] IReadOnlyList<TreasureDice>? Coins = null,
    IReadOnlyList<TreasureTableRow> Rows = null!);