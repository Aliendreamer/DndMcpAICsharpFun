using System.Threading.Channels;

namespace DndMcpAICsharpFun.Features.Live;

/// <summary>One queued announcement. Ids and the kind of change only.</summary>
public abstract record LiveMessage;

public sealed record CampaignChangedMessage(long CampaignId, CampaignPart Part, long? ItemId) : LiveMessage;

public sealed record InvitesChangedMessage(long UserId) : LiveMessage;

/// <summary>
/// Writes to an unbounded queue that <see cref="LiveWorker"/> reads in order. No caller identity flows into the worker,
/// so a save by one user never runs a reload as that user.
/// </summary>
public sealed class LiveAnnouncer : ILiveAnnouncer
{
    private readonly Channel<LiveMessage> _queue = Channel.CreateUnbounded<LiveMessage>(
        new UnboundedChannelOptions { SingleReader = true });

    public ChannelReader<LiveMessage> Reader => _queue.Reader;

    public void CampaignChanged(long campaignId, CampaignPart part, long? itemId = null) =>
        Write(new CampaignChangedMessage(campaignId, part, itemId));

    public void InvitesChanged(long userId) => Write(new InvitesChangedMessage(userId));

    private void Write(LiveMessage message)
    {
        // An unbounded channel only refuses once completed (shutdown); a lost announcement must never fail a save.
        _queue.Writer.TryWrite(message);
    }
}
