using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Encounters;

namespace DndMcpAICsharpFun.Features.Combat.Live;

/// <summary>Every message to the table actors names its campaign; <see cref="TablesActor"/> routes on it.</summary>
public interface ITableMessage
{
    long CampaignId { get; }
}

/// <summary>
/// A message that changes something. It carries the moment its sender gives up; once that has passed, the actors drop it
/// before deciding or writing anything (a change reported as failed must not land later). Null never expires. Reads and
/// the fight's own internal messages are not expiring.
/// </summary>
public interface IExpiring : ITableMessage
{
    DateTimeOffset? Deadline { get; }
}

public static class FightDeadline
{
    /// <summary>True when the message has a deadline and it is not in the future.</summary>
    public static bool Passed(object? message, TimeProvider clock) =>
        message is IExpiring { Deadline: { } deadline } && clock.GetUtcNow() >= deadline;
}

/// <summary>The running fight as it is now. Answers <see cref="FightReply"/>.</summary>
public sealed record GetFight(long CampaignId) : ITableMessage;

/// <summary>One change to the running fight. Answers <see cref="FightReply"/>.</summary>
public sealed record ChangeFight(long CampaignId, FightCaller Caller, FightCommand Command, DateTimeOffset? Deadline = null) : IExpiring;

/// <summary>
/// Starts a fight without fighters (DM only). Answers <see cref="FightReply"/>; <see cref="FightRefusal.AlreadyRunning"/>
/// when one runs. No page sends it (<see cref="StartEncounter"/> does that); the actor tests set up their fights with it.
/// </summary>
public sealed record StartFight(long CampaignId, FightCaller Caller, string Name, DndVersion Edition, DateTimeOffset? Deadline = null) : IExpiring;

/// <summary>
/// Starts a fight from a campaign encounter with its monsters and the party, all of it or nothing (DM only). Answers
/// <see cref="FightReply"/>: <see cref="FightRefusal.AlreadyRunning"/> (nothing is added) or <see cref="FightRefusal.EncounterGone"/>.
/// </summary>
public sealed record StartEncounter(
    long CampaignId, FightCaller Caller, long EncounterId, bool Hidden, DndVersion Edition,
    DateTimeOffset? Deadline = null) : IExpiring;

/// <summary>Adds the campaign's heroes that are not in the fight yet (DM only). Answers <see cref="FightReply"/>.</summary>
public sealed record AddParty(long CampaignId, FightCaller Caller, DateTimeOffset? Deadline = null) : IExpiring;

public sealed record AddFighter(
    long CampaignId, FightCaller Caller, string Name, int MaxHp, bool IsPlayer, string? PlayerName, bool Hidden,
    DateTimeOffset? Deadline = null) : IExpiring;

/// <summary>Saves the fight to the tables, ends it and forgets its journal (DM only). Answers <see cref="FightEnded"/>.</summary>
public sealed record EndFight(
    long CampaignId, FightCaller Caller, IReadOnlyDictionary<long, int> ApprovedHp, DateTimeOffset? Deadline = null,
    bool Defeated = false, IReadOnlyDictionary<long, IReadOnlyList<Condition>>? KeptConditions = null) : IExpiring;

/// <summary>A hero's hit point maximum changed outside the fight. Not a <see cref="FightCommand"/>: no page sends it,
/// whoever saved the change does. It never expires: the change is saved already. Answers <see cref="FightReply"/>.
/// </summary>
public sealed record FollowHeroMaxHp(long CampaignId, long HeroId, HeroMaxChange Change) : ITableMessage;

/// <summary>These heroes came into the session: those still in it and not in the running fight join it. No page sends it,
/// whoever saved the change does, so it checks no caller. It never expires. Answers <see cref="FightReply"/>.</summary>
public sealed record AddSessionHeroes(long CampaignId, IReadOnlyList<long> HeroIds) : ITableMessage;

/// <summary>Something outside the fight changed its rows (a hero left, the campaign went). No reply.</summary>
public sealed record CampaignRowsChanged(long CampaignId) : ITableMessage;

public sealed record FightReply(FightRefusal Refusal, FightState? State, HpStep? Step = null);

public sealed record FightEnded(FightRefusal Refusal, IReadOnlyList<string> NotSaved);

/// <summary>Tells the table actors that a campaign's rows changed outside the fight. Never starts an actor.</summary>
public interface ITableNotifier
{
    void CampaignRowsChanged(long campaignId);
}

/// <summary>How long the fight actors wait; the defaults are the real values, tests shorten them.</summary>
public sealed record FightTimings(
    TimeSpan SyncDelay, TimeSpan RetryDelay, TimeSpan Idle, TimeSpan DeleteWait, TimeSpan? CleanupLimit = null,
    TimeSpan? RequestTimeout = null)
{
    public static FightTimings Default { get; } = new(
        TimeSpan.FromMilliseconds(500), TimeSpan.FromSeconds(5), TimeSpan.FromMinutes(30), TimeSpan.FromSeconds(10));
}