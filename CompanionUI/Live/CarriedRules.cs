using System.Globalization;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns.State;

namespace DndMcpAICsharpFun.CompanionUI.Live;

/// <summary>What the pages make of a typed quantity and weight, and the words about the carried weight.</summary>
public static class CarriedRules
{
    public const string QuantityText = "Quantity: a whole number from 1 to 9999.";
    public const string WeightText = "Weight: a number from 0 to 100000 pounds, or empty for the book's.";
    public const string UnknownWeightText = "weight unknown";
    public const string NotCarriedText = "not carried";
    public const string AnimalText = "Aspect of the Beast: write the animal in the feature's description. A bear doubles the limit.";

    /// <summary>A number out of range is moved into it, unreadable text changes nothing; both are said.</summary>
    public static (int Quantity, string? Message) TypedQuantity(string? typed, int current)
    {
        if (!int.TryParse(typed?.Trim(), NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var number))
            return (current, QuantityText);
        var kept = Math.Clamp(number, 1, EquipmentLine.MaxQuantity);
        return (kept, kept == number ? null : QuantityText);
    }

    /// <summary>Empty clears the typed weight; a weight that can't be is refused.</summary>
    public static (decimal? Weight, string? Message) TypedWeight(string? typed, decimal? current)
    {
        if (string.IsNullOrWhiteSpace(typed)) return (null, null);
        return decimal.TryParse(
                   typed.Trim(), NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var pounds)
               && pounds <= EquipmentLine.MaxWeight
            ? (pounds, null)
            : (current, WeightText);
    }

    public static string Pounds(decimal pounds) => pounds.ToString("0.##", CultureInfo.InvariantCulture);

    public static string Total(CarriedLoad load) => $"Carried {Pounds(load.Pounds)} of {load.Limit} lb";

    public static string? Unknown(CarriedLoad load) =>
        load.Unknown.Count == 0 ? null : $"without {string.Join(", ", load.Unknown)}, {UnknownWeightText}";

    /// <summary>The short name of what the weight does, beside the speed; null while it does nothing.</summary>
    public static string? BandName(LoadBand band) => band switch
    {
        LoadBand.Encumbered => "Encumbered",
        LoadBand.HeavilyEncumbered => CarryingRules.HeavyText,
        LoadBand.OverLimit or LoadBand.OverDrag => "Over the carrying limit",
        _ => null,
    };

    public static string? Reason(CarriedLoad load)
    {
        const string worse = "disadvantage on Strength, Dexterity and Constitution rolls";
        var over = $"Over the carrying limit: speed at most {CarryingRules.OverLimitSpeed} ft{(load.Variant ? $", {worse}" : "")}.";
        return load.Band switch
        {
            LoadBand.Encumbered => $"Encumbered: speed {CarryingRules.EncumberedSlow} ft slower.",
            LoadBand.HeavilyEncumbered => $"{CarryingRules.HeavyText}: speed {CarryingRules.HeavySlow} ft slower, {worse}.",
            LoadBand.OverLimit => over,
            LoadBand.OverDrag => $"{over} It is even more than the hero can drag.",
            _ => null,
        };
    }
}