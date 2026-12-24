namespace DndMcpAICsharpFun.Features.Live;

/// <summary>
/// Tells open pages that something changed. Call it after the save has committed. It never throws and never waits:
/// the message is queued and a background worker delivers it.
/// </summary>
public interface ILiveAnnouncer
{
    void CampaignChanged(long campaignId, CampaignPart part, long? itemId = null);

    /// <summary>Something private to one user changed: only that user's pages of the campaign are told.</summary>
    void CampaignChangedFor(long userId, long campaignId, CampaignPart part);

    void InvitesChanged(long userId);

    /// <summary>
    /// A save needed an extra id for its announcement and could not read it. The save is unaffected and the page is simply
    /// not told; this only leaves a trace. The default does nothing.
    /// </summary>
    void LookupFailed(string what, Exception error)
    {
    }
}
