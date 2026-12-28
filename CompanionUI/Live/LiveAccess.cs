using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns.Access;
using DndMcpAICsharpFun.Features.Live;

namespace DndMcpAICsharpFun.CompanionUI.Live;

/// <summary>Decides whether a page of a campaign must close after a live change, from the access read again.</summary>
public static class LiveAccess
{
    /// <summary>
    /// Where a campaign page goes now, or null to stay. A deleted campaign goes to the deleted notice; a campaign the user
    /// can no longer see (no access row, or neither a role nor the admin right) goes to the closed notice. An admin who
    /// may see every campaign has <see cref="CampaignAccessInfo.CanSee"/> and so is never sent away.
    /// </summary>
    /// <param name="game">The game of the page's campaign, whose list the user goes to.</param>
    public static string? LeaveTarget(CampaignAccessInfo? access, LiveChange change, GameSystem game = GameSystem.Dnd)
    {
        if (change.Part == CampaignPart.Deleted) return $"{CampaignLinks.List(game)}?notice=deleted";
        return access is { CanSee: true } ? null : $"{CampaignLinks.List(game)}?notice=closed";
    }

    /// <summary>
    /// The same for a hero or Bastion page. A row of the user's own does not belong to the campaign: when the campaign
    /// closes it went back to practice, so its page goes to the practice address, not to the campaign list.
    /// </summary>
    public static string? LeaveTargetForRow(CampaignAccessInfo? access, LiveChange change, bool ownRow, string practiceHref)
    {
        var target = LeaveTarget(access, change);
        return target is null ? null : ownRow ? practiceHref : target;
    }
}