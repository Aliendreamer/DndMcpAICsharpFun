namespace DndMcpAICsharpFun.Domain;

/// <summary>A campaign's party stash: the coins that belong to no hero yet. Its items are
/// <see cref="CampaignStashItem"/> rows. Made with the first thing put in.</summary>
public sealed class CampaignStash
{
    public long CampaignId { get; set; }
    public Coins Coins { get; set; } = new();
    public DateTime UpdatedAt { get; set; }
}