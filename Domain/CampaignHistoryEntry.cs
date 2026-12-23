namespace DndMcpAICsharpFun.Domain;

/// <summary>A dated entry in a campaign's history: written by the Owner or a Co-DM, read by everyone who can see the campaign.</summary>
public sealed class CampaignHistoryEntry
{
    public long Id { get; set; }
    public long CampaignId { get; set; }
    public string Title { get; set; } = string.Empty;
    public DateOnly SessionDate { get; set; }
    public string Body { get; set; } = string.Empty;
    /// <summary>The writer; null once that account is purged (the entry stays).</summary>
    public long? CreatedByUserId { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    /// <summary>The session it belongs to; null for none.</summary>
    public long? SessionId { get; set; }
}
