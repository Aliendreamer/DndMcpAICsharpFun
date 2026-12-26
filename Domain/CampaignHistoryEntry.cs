namespace DndMcpAICsharpFun.Domain;

/// <summary>Written by a DM, or automatic: what a DM corrected on a hero, which nobody changes or deletes.</summary>
public enum HistoryKind { Written, Correction }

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
    public HistoryKind Kind { get; set; }
    /// <summary>Only the hero's owner, the Owner, Co-DMs and admins read it.</summary>
    public bool Secret { get; set; }
    /// <summary>The hero a correction is about; null once that hero is deleted, and for a written entry.</summary>
    public long? HeroId { get; set; }
}
