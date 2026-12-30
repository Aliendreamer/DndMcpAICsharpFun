namespace DndMcpAICsharpFun.Domain;

/// <summary>Rolling summary notes of a chat conversation; one row per (user, game, campaign, hero) scope.</summary>
public sealed class ChatNotes
{
    public long Id { get; set; }
    public long UserId { get; set; }
    public long? CampaignId { get; set; }
    public long? HeroId { get; set; }
    public GameSystem GameSystem { get; set; }
    public string Notes { get; set; } = "";
    public int CoveredMessages { get; set; }
    public DateTime UpdatedAt { get; set; }
}