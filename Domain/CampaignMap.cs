namespace DndMcpAICsharpFun.Domain;

/// <summary>A campaign's map: the Owner and Co-DMs see every one, everyone else only those shown to players.</summary>
public sealed class CampaignMap
{
    public long Id { get; set; }
    public long CampaignId { get; set; }
    public string Name { get; set; } = string.Empty;
    /// <summary>Names the pictures in the store, under the campaign's id.</summary>
    public Guid ImageKey { get; set; }
    public long Bytes { get; set; }
    public int Width { get; set; }
    public int Height { get; set; }
    public MapSource Source { get; set; }
    public bool ShownToPlayers { get; set; }
    /// <summary>At most one map of a campaign, and only a shown one.</summary>
    public bool OnTable { get; set; }
    /// <summary>Who added it; null once that account is purged (the map stays).</summary>
    public long? CreatedByUserId { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
