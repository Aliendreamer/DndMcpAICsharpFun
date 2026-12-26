namespace DndMcpAICsharpFun.Domain;

/// <summary>
/// One evening of play in a campaign. Open while <see cref="EndedAt"/> is null; a campaign has at most one open session.
/// Its number is not stored: it is its place in the order of the start times.
/// </summary>
public sealed class CampaignSession
{
    public long Id { get; set; }
    public long CampaignId { get; set; }
    /// <summary>May be empty.</summary>
    public string Title { get; set; } = string.Empty;
    public DateTime StartedAt { get; set; }
    public DateTime? EndedAt { get; set; }
    /// <summary>Who started or added it; null once that account is purged.</summary>
    public long? CreatedByUserId { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    /// <summary>Set when a pasted story made the session.</summary>
    public bool FromStory { get; set; }
    /// <summary>The campaign's day when the session started; null for a session without days.</summary>
    public int? FirstDay { get; set; }
    /// <summary>The campaign's day when the session ended; null while it is open.</summary>
    public int? LastDay { get; set; }
}