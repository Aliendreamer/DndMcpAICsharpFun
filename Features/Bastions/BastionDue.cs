namespace DndMcpAICsharpFun.Features.Bastions;

/// <summary>How many Bastion turns have fallen due on the campaign's day, one for each full turn length since the day the
/// last turn counts from, and the day of the one after them.</summary>
public sealed record BastionDue(int Count, int NextDay)
{
    public static BastionDue Of(int day, int lastTurnDay, int turnDays)
    {
        var length = Math.Max(turnDays, 1);
        var count = Math.Max(day - lastTurnDay, 0) / length; // a day set back makes nothing due
        return new(count, lastTurnDay + (count + 1) * length);
    }

    public string Text => Count switch
    {
        0 => $"next turn on day {NextDay}",
        1 => "1 turn due",
        _ => $"{Count} turns due",
    };

    /// <summary>Why the Bastion's owner can't take a turn now.</summary>
    public string NotYetText => $"No turn is due yet. The next one is on day {NextDay}.";
}

/// <summary>A campaign's Bastion with a turn due.</summary>
public sealed record DueBastion(long Id, string Name, BastionDue Due);