namespace DndMcpAICsharpFun.Domain;

/// <summary>
/// An encounter of the campaign's list used in a session; it can come back in several. Seen by the Owner and Co-DMs only.
/// </summary>
public sealed class CampaignSessionEncounter
{
    public long SessionId { get; set; }
    public long CampaignEncounterId { get; set; }
    /// <summary>The campaign of both: the database refuses a pair from two campaigns.</summary>
    public long CampaignId { get; set; }
    public DateTime AddedAt { get; set; }
}
