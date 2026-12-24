using DndMcpAICsharpFun.Features.Live;

namespace DndMcpAICsharpFun.Features.Campaigns.Writes;

/// <summary>Whom a saved write tells; <see cref="CampaignWriter"/> sends it after the commit.</summary>
public abstract record LiveSignal
{
    private LiveSignal()
    {
    }

    public static LiveSignal Campaign(long campaignId, CampaignPart part, long? itemId = null) =>
        new CampaignSignal(campaignId, part, itemId);

    /// <summary>Something private to <paramref name="userId"/> changed, a note: nobody else is told.</summary>
    public static LiveSignal CampaignFor(long userId, long campaignId, CampaignPart part) =>
        new OwnSignal(userId, campaignId, part);

    public static LiveSignal Invites(long userId) => new InvitesSignal(userId);

    /// <summary>The write tells nobody; <paramref name="reason"/> says why, for whoever reads the code.</summary>
    public static IReadOnlyList<LiveSignal> None(string reason) => [];

    internal abstract void Send(ILiveAnnouncer live);

    private sealed record CampaignSignal(long CampaignId, CampaignPart Part, long? ItemId) : LiveSignal
    {
        internal override void Send(ILiveAnnouncer live) => live.CampaignChanged(CampaignId, Part, ItemId);
    }

    private sealed record OwnSignal(long UserId, long CampaignId, CampaignPart Part) : LiveSignal
    {
        internal override void Send(ILiveAnnouncer live) => live.CampaignChangedFor(UserId, CampaignId, Part);
    }

    private sealed record InvitesSignal(long UserId) : LiveSignal
    {
        internal override void Send(ILiveAnnouncer live) => live.InvitesChanged(UserId);
    }
}
