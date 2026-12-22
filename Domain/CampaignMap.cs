namespace DndMcpAICsharpFun.Domain;

/// <summary>
/// A library map linked to a campaign: the Owner and Co-DMs see every link, everyone else only those shown to players.
/// </summary>
public sealed class CampaignMap
{
    public long Id { get; set; }
    public long CampaignId { get; set; }
    public long MapId { get; set; }
    public bool ShownToPlayers { get; set; }
    /// <summary>At most one map of a campaign, and only a shown one.</summary>
    public bool OnTable { get; set; }
    /// <summary>Who added it; null once that account is purged.</summary>
    public long? AddedByUserId { get; set; }
    public DateTime AddedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
