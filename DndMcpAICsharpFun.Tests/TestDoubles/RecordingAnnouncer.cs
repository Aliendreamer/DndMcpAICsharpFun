using DndMcpAICsharpFun.Features.Live;

namespace DndMcpAICsharpFun.Tests.TestDoubles;

/// <summary>Records what a save announced, for the tests of the repositories and services that announce.</summary>
public sealed class RecordingAnnouncer : ILiveAnnouncer
{
    public List<(long CampaignId, CampaignPart Part, long? ItemId)> Campaigns { get; } = [];

    public List<long> Invites { get; } = [];

    public void CampaignChanged(long campaignId, CampaignPart part, long? itemId = null) =>
        Campaigns.Add((campaignId, part, itemId));

    public void InvitesChanged(long userId) => Invites.Add(userId);
}
