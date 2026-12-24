namespace DndMcpAICsharpFun.Domain;

public enum CampaignRole { Owner, CoDm, Player, Viewer }

public enum MembershipStatus { Invited, Accepted }

/// <summary>A user's membership of a campaign. The campaign creator holds the single Owner row.</summary>
public sealed class CampaignMember
{
    public long CampaignId { get; set; }
    public long UserId { get; set; }
    public CampaignRole Role { get; set; }
    public MembershipStatus Status { get; set; }
    public DateTime InvitedAt { get; set; }
    public DateTime? RespondedAt { get; set; }

    /// <summary>The player took their active hero out or deleted it, so the next one needs the DM's yes.</summary>
    public bool HeroNeedsYes { get; set; }
}