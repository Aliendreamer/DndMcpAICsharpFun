namespace DndMcpAICsharpFun.Features.Live;

/// <summary>
/// Tells open pages that something changed. Call it after the save has committed. It never throws and never waits:
/// the message is queued and a background worker delivers it.
/// </summary>
public interface ILiveAnnouncer
{
    void CampaignChanged(long campaignId, CampaignPart part, long? itemId = null);

    void InvitesChanged(long userId);
}
