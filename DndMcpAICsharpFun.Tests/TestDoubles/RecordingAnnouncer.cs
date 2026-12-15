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

    /// <summary>The extra-id lookups that failed (what was being read).</summary>
    public List<string> LookupFailures { get; } = [];

    public void LookupFailed(string what, Exception error) => LookupFailures.Add(what);
}
