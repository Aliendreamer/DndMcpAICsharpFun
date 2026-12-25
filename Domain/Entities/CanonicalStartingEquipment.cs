using System.Text.Json.Serialization;

namespace DndMcpAICsharpFun.Domain.Entities;

/// <summary>One line of a package. The name is an item of the book's edition where there is one, else the book's words.</summary>
public sealed record PackageItem(string Name, int Quantity);

/// <summary>"Any simple weapon": <paramref name="Count"/> items the player picks from the list.</summary>
public sealed record PackagePick(string Label, int Count, IReadOnlyList<string> From);

/// <summary>One of the things a choice offers.</summary>
/// <param name="Key">"A", "B", …; null when the choice has only this option.</param>
/// <param name="Copper">The coins in it, in copper pieces.</param>
/// <param name="Note">What the book adds that the app can't hand out.</param>
public sealed record PackageOption(
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? Key = null,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] IReadOnlyList<PackageItem>? Items = null,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] IReadOnlyList<PackagePick>? Picks = null,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)] int Copper = 0,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? Note = null);

public sealed record PackageChoice(IReadOnlyList<PackageOption> Options);

/// <summary>The gold a 2014 class rolls instead of every package: dice, sides, and what the sum is multiplied by.</summary>
public sealed record StartingGold(int Dice, int Sides, int Times);

/// <summary>What a class or background of a book file's <c>startingEquipment</c> gives a new hero.</summary>
public sealed record CanonicalStartingEquipment(
    string EntityId,
    IReadOnlyList<PackageChoice> Choices,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] StartingGold? Gold = null);

/// <summary>How much magic the 2014 rules expect in a campaign. The 2024 rules have one row for all.</summary>
public enum MagicCampaign { Low, Standard, High }

/// <summary>One row of a book file's <c>magicItemGuide</c>: how many magic items a hero of these levels starts with.</summary>
/// <param name="EntityId">The entry of the book that prints the table.</param>
public sealed record CanonicalMagicItemGuide(
    string EntityId,
    int FromLevel,
    int ToLevel,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] MagicCampaign? Campaign = null,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)] int Common = 0,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)] int Uncommon = 0,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)] int Rare = 0,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)] int VeryRare = 0);