using DndMcpAICsharpFun.Features.Campaigns.Rests;
using DndMcpAICsharpFun.Features.Campaigns.State;

namespace DndMcpAICsharpFun.CompanionUI.Live;

/// <summary>The words of item charges.</summary>
public static class ItemChargeTexts
{
    public const string Title = "Item charges";
    public const string NotAttunedText = "not attuned";
    public const string GoneText = "no longer usable";

    public static string Name(string name, int copy, bool several) => several ? $"{name} (copy {copy})" : name;

    public static string Regain(string regain) => $"long rest: {regain}";

    public static string Uncounted(string name, int copies) =>
        $"{name}: only the first {ItemChargeRules.MostCopies} are counted; {copies} more have no counter.";

    /// <summary>What happened at a copy's last charge: the d20, when the book asks for one, and the book's words.
    /// </summary>
    public static string LastCharge(string name, ChargeRoll roll) =>
        roll.Face > 0 ? $"{name}: d20 shows {roll.Face}. {roll.Sentence}" : $"{name}: {roll.Sentence}";

    /// <summary>One copy under what a rest gives back; the dice stand for a number not rolled yet.</summary>
    public static string Back(ItemBack item, bool several) =>
        $"{Name(item.Name, item.Copy, several)}: +{item.Back?.ToString() ?? item.Regain} "
        + (item.Back == 1 ? "charge" : "charges");
}