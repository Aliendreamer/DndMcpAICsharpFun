namespace DndMcpAICsharpFun.Domain;

/// <summary>One line of a campaign's party stash.</summary>
public sealed class CampaignStashItem
{
    public const int MaxName = 200;
    public const int MaxQuantity = 999;

    /// <summary>The most lines a stash holds.</summary>
    public const int MaxLines = 200;

    public long Id { get; set; }
    public long CampaignId { get; set; }
    public string Name { get; set; } = "";
    public int Quantity { get; set; }
    public DateTime AddedAt { get; set; }
}