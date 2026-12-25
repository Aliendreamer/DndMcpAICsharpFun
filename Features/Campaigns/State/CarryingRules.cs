using System.Text.RegularExpressions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Dice;
using DndMcpAICsharpFun.Features.Resolution;

namespace DndMcpAICsharpFun.Features.Campaigns.State;

public enum LoadBand { Free, Encumbered, HeavilyEncumbered, OverLimit, OverDrag }

/// <summary>What a hero carries: the known weight, the limit, the items without a known weight and how heavy that is.
/// <see cref="Variant"/> says that the 2014 variant Encumbrance counted.</summary>
public sealed record CarriedLoad(decimal Pounds, int Limit, IReadOnlyList<string> Unknown, LoadBand Band, bool Variant)
{
    /// <summary>The hero has Aspect of the Beast and the sheet doesn't say which animal, so the limit may be too low.</summary>
    public bool AnimalUnnamed { get; init; }
}

/// <summary>
/// The carrying rules of both editions, pure: at most Strength times 15 pounds, above that a speed of at most 5 feet, and
/// with the 2014 variant slower from Strength times 5 and hindered from Strength times 10. A trait that counts as one
/// size larger doubles all of them. An item without a known weight is named and never counted.
/// </summary>
public static partial class CarryingRules
{
    public const int PerStrength = 15, EncumberedPerStrength = 5, HeavyPerStrength = 10;
    public const int EncumberedSlow = 10, HeavySlow = 20, OverLimitSpeed = 5;

    /// <summary>How a roll names the weight as a reason for its disadvantage.</summary>
    public const string HeavyText = "Heavily encumbered";

    // The book's choice of this trait is by animal, and only the bear's doubles.
    private const string AspectOfTheBeast = "Aspect of the Beast";

    /// <summary>The traits of the books that double what a hero can carry, as a sheet names them.</summary>
    public static readonly IReadOnlyList<string> DoublingTraits =
        ["Powerful Build", "Equine Build", "Little Giant", AspectOfTheBeast];

    [GeneratedRegex(@"\bbear\b", RegexOptions.IgnoreCase)]
    private static partial Regex Bear();

    // The animals of the Player's Handbook and the Sword Coast Adventurer's Guide.
    [GeneratedRegex(@"\b(bear|eagle|wolf|elk|tiger)\b", RegexOptions.IgnoreCase)]
    private static partial Regex Animal();

    /// <summary>Null without a Strength: then there is no limit. <paramref name="variant"/> counts only in 2014.</summary>
    public static CarriedLoad? For(
        CharacterSheet sheet, Coins coins, WeightBook weights, DndVersion edition, bool variant)
    {
        if (sheet.Strength <= 0) return null;

        var pounds = coins.Pounds;
        var unknown = new List<string>();
        foreach (var line in sheet.Equipment.Where(l => l.Carried))
        {
            var name = line.Name?.Trim() ?? "";
            if (name.Length == 0) continue;
            if ((line.Weight ?? weights.Of(name, edition)) is { } each) pounds += each * Math.Max(0, line.Quantity);
            else if (!unknown.Contains(name, StringComparer.OrdinalIgnoreCase)) unknown.Add(name);
        }

        var counted = variant && edition == DndVersion.Edition2014;
        var strength = sheet.Strength * (sheet.Features.Any(Doubles) ? 2 : 1);
        var limit = strength * PerStrength;
        var band = pounds > 2 * limit ? LoadBand.OverDrag
            : pounds > limit ? LoadBand.OverLimit
            : counted && pounds > strength * HeavyPerStrength ? LoadBand.HeavilyEncumbered
            : counted && pounds > strength * EncumberedPerStrength ? LoadBand.Encumbered
            : LoadBand.Free;
        return new CarriedLoad(pounds, limit, unknown, band, counted)
        {
            AnimalUnnamed = sheet.Features.Any(f => IsAspect(f) && !Names(f, Animal())),
        };
    }

    /// <summary>The sheet's speed less the variant, then what exhaustion leaves, and at most 5 feet over the limit.
    /// <c>Slowed</c> says that the weight took something off.</summary>
    public static (int Speed, bool Slowed) Speed(DndVersion edition, int sheetSpeed, int exhaustion, CarriedLoad? load)
    {
        var without = ExhaustionRules.Speed(edition, exhaustion, sheetSpeed);
        if (load is null) return (without, false);

        var penalty = !load.Variant || load.Band == LoadBand.Free ? 0
            : load.Band == LoadBand.Encumbered ? EncumberedSlow
            : HeavySlow;
        var speed = ExhaustionRules.Speed(edition, exhaustion, sheetSpeed - penalty);
        if (load.Band >= LoadBand.OverLimit) speed = Math.Min(speed, OverLimitSpeed);
        return (speed, speed < without);
    }

    /// <summary>Whether the weight gives disadvantage on a check, attack or save of that ability.</summary>
    public static bool Hinders(CarriedLoad? load, Ability? ability) =>
        load is { Variant: true, Band: >= LoadBand.HeavilyEncumbered }
        && ability is Ability.Strength or Ability.Dexterity or Ability.Constitution;

    private static bool Doubles(CharacterFeature feature) =>
        IsAspect(feature)
            ? Names(feature, Bear())
            : DoublingTraits.Contains(feature.Name?.Trim() ?? "", StringComparer.OrdinalIgnoreCase);

    private static bool IsAspect(CharacterFeature feature) =>
        feature.Name?.Trim().StartsWith(AspectOfTheBeast, StringComparison.OrdinalIgnoreCase) == true;

    private static bool Names(CharacterFeature feature, Regex animal) =>
        animal.IsMatch(feature.Name ?? "") || animal.IsMatch(feature.Description ?? "");
}