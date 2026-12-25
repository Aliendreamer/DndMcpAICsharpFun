namespace DndMcpAICsharpFun.Domain;

/// <summary>
/// A story that was saved in a campaign, known by the hash of its normalised text so that the same text is not saved
/// twice by mistake. The text itself is not stored.
/// </summary>
public sealed class CampaignStoryPaste
{
    public long CampaignId { get; set; }
    /// <summary>SHA-256 in hex.</summary>
    public string Hash { get; set; } = string.Empty;
    public DateTime PastedAt { get; set; }
}