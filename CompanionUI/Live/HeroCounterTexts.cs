using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Campaigns.State;

namespace DndMcpAICsharpFun.CompanionUI.Live;

/// <summary>The words of the counters in the hero page's "Now" panel.</summary>
public static class HeroCounterTexts
{
    public const string Title = "Features";
    public const string UnlimitedText = "unlimited";
    public const string OwnMark = "own";
    public const string AddText = "+ Own counter";
    public const string AddForText = "Add a counter";
    public const string StrongestText = "Used its strongest form";
    public const string EditText = "Edit";
    public const string RemoveText = "Remove";
    public const string KeepText = "Keep";
    public const string NewTitle = "New counter";
    public const string EditTitle = "Edit counter";
    public const string SaveText = "Save";
    public const string CancelText = "Cancel";
    public const string NotEnoughText = "Not enough left.";
    public const string GoneText = "This counter was removed meanwhile.";
    public const string RemovedText = "This counter was removed meanwhile. Look again.";
    public const string RemovedFormText = "This counter was removed meanwhile. Save adds it as a new one.";

    public static readonly string UsesText = $"Enter a number from 1 to {FeatureUseRules.MaxOwnUses}.";

    /// <summary>A large counter (Lay on Hands) takes a typed amount.</summary>
    public static bool TakesAmount(HeroCounter counter) => counter.Max > 10;

    public static string WithoutCount(string name) => $"{name}: count not in the books";

    public static string RemoveQuestion(string name) => $"Remove {name}?";

    public static string? Wait(HeroCounter counter) => counter switch
    {
        { WaitRests: 1 } => "back after 1 long rest",
        { WaitRests: > 1 } => $"back after {counter.WaitRests} long rests",
        { WaitDays: { } days } => $"back after {days} days",
        _ => null,
    };

    /// <summary>"short rest: 1, long rest: all".</summary>
    public static string Rules(HeroCounter counter)
    {
        var parts = new List<string>(2);
        if (Back(counter.ShortRest) is { } shortRest) parts.Add($"short rest: {shortRest}");
        if (Back(counter.LongRest) is { } longRest) parts.Add($"long rest: {longRest}");
        return parts.Count == 0 ? "no rest gives it back" : string.Join(", ", parts);
    }

    private static string? Back(UsesBack back) => back.All ? "all" : back.Number > 0 ? $"{back.Number}" : null;
}
