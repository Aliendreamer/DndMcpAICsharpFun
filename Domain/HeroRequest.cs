namespace DndMcpAICsharpFun.Domain;

public enum HeroRequestState { Open, Refused }

/// <summary>A person asks the DM to play another hero; at most one per person and campaign.</summary>
public sealed class HeroRequest
{
    public long CampaignId { get; set; }
    public long UserId { get; set; }
    public long HeroId { get; set; }
    public HeroRequestState State { get; set; }
    public DateTime CreatedAt { get; set; }
}