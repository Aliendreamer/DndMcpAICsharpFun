namespace DndMcpAICsharpFun.Features.Campaigns.Writes;

/// <summary>The write is stored.</summary>
public sealed record Saved<T>(T Value);

/// <summary>The write found nothing different from what is stored.</summary>
public sealed record NothingToChange;

/// <summary>The database refused the write, or the row is not there for this user. <paramref name="Constraint"/> is set when
/// a foreign key or a named guard stopped it, which tells it from a refusal by row-level security.</summary>
public sealed record Refused(string? Constraint = null);

/// <summary>A uniqueness rule stopped the write; <paramref name="Constraint"/> says which.</summary>
public sealed record Conflict(string? Constraint);

/// <summary>How a campaign write ended.</summary>
public readonly union WriteResult<T>(Saved<T>, NothingToChange, Refused, Conflict);

/// <summary>What a change reports to <see cref="CampaignWriter"/>; made by <see cref="Change"/>.</summary>
public readonly record struct Change<T>
{
    internal Change(ChangeKind kind, T value)
    {
        Kind = kind;
        Value = value;
    }

    internal ChangeKind Kind { get; }

    internal T Value { get; }
}

internal enum ChangeKind
{
    Nothing,
    Done,
    Refused,
}

public static class Change
{
    /// <summary>The change was made.</summary>
    public static Change<T> Done<T>(T value) => new(ChangeKind.Done, value);

    /// <summary>Compared with what is stored, there is nothing to change.</summary>
    public static Change<T> Nothing<T>() => new(ChangeKind.Nothing, default!);

    /// <summary>The count an update or delete returned: 0 rows means the row was hidden, gone or not theirs.</summary>
    public static Change<T> Rows<T>(int count, T value) =>
        count > 0 ? Done(value) : new Change<T>(ChangeKind.Refused, default!);
}