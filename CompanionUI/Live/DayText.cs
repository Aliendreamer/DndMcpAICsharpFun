using DndMcpAICsharpFun.Features.Campaigns.Days;

namespace DndMcpAICsharpFun.CompanionUI.Live;

/// <summary>The words of the campaign's day, shared by the campaign page, the Game table and the journal.</summary>
public static class DayText
{
    public const string AddOne = "+1 day";
    public const string Change = "Change day";
    public const string Label = "Day";
    public const string Passed = "Days that passed";
    public const string Changed = "The day has changed. Check it and try again.";
    public const string OutOfRange = "The day can't go below 1.";
    public const string NotAllowed = "You can't change the day of this campaign.";
    public const string Type = "Type a day, 1 or more.";
    public const string TypePassed = "Days that passed can't be below 0.";
    public const string Failed = "The day could not be changed.";

    public static string Day(int day) => $"Day {day}";

    /// <summary>A session's days: "Day 12" or "Days 12 to 15"; null for a session without days.</summary>
    public static string? Days(int? first, int? last) =>
        first is not { } from ? null
        : last is not { } to || to == from ? Day(from)
        : $"Days {from} to {to}";

    /// <summary>The sentence of a move that did not happen; null when it did, or there was nothing to move.</summary>
    public static string? Refusal(DayResult result) => result switch
    {
        DayResult.Moved or DayResult.Unchanged => null,
        DayResult.Stale => Changed,
        DayResult.OutOfRange => OutOfRange,
        _ => NotAllowed,
    };
}