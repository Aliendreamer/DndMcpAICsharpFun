namespace DndMcpAICsharpFun.Domain;

public enum CampaignLogKind
{
    Roll,
    Encounter,
    Combat,
    Rest,
    Gift,
    Reward,
    HandOver,
    Experience,
    Stash,
    /// <summary>A move of the campaign's day, written by <c>app_campaign_move_day</c>.</summary>
    Day,
}

public sealed class CampaignLogEntry
{
    public long Id { get; set; }
    public long CampaignId { get; set; }
    public long UserId { get; set; }
    public CampaignLogKind Kind { get; set; }
    public string? Label { get; set; }
    public bool Hidden { get; set; }
    public DateTime CreatedAt { get; set; }
    public string PayloadJson { get; set; } = "";
    /// <summary>The session it was written in; null for none.</summary>
    public long? SessionId { get; set; }
    /// <summary>Of a hidden entry: the hero whose owner may read it too; null for an entry hidden from all but the DMs.</summary>
    public long? ForHeroId { get; set; }
}