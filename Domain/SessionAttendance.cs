namespace DndMcpAICsharpFun.Domain;

/// <summary>A person's answer for one session. No row means "not answered yet".</summary>
public enum AttendanceState
{
    Joined,
    /// <summary>The player said so.</summary>
    NotToday,
    /// <summary>They joined a session of another campaign.</summary>
    Left,
    /// <summary>The DM said so; only the DM puts them back.</summary>
    TakenOut,
}

/// <summary>Who plays in a session. Read by the campaign's members and admins; written by database functions only.</summary>
public sealed class CampaignSessionPlayer
{
    public long SessionId { get; set; }
    public long UserId { get; set; }
    public long CampaignId { get; set; }
    public AttendanceState State { get; set; }
    public DateTime UpdatedAt { get; set; }
}

/// <summary>A hero chosen for a session. It is in the session while its owner is <see cref="AttendanceState.Joined"/>.</summary>
public sealed class CampaignSessionHero
{
    public long SessionId { get; set; }
    public long HeroId { get; set; }
    public long CampaignId { get; set; }
    public DateTime AddedAt { get; set; }
}