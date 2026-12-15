using DndMcpAICsharpFun.Features.Campaigns.Access;
using DndMcpAICsharpFun.Infrastructure.Persistence.DbSession;

using Microsoft.AspNetCore.SignalR;

namespace DndMcpAICsharpFun.Features.Live;

/// <summary>
/// Tells open pages that a campaign changed. It offers no way to change data: only join and leave. Calls run as the
/// connection's user through <see cref="LiveHubFilter"/>.
/// </summary>
public sealed class LiveHub(LiveConnections connections, CampaignAccess access) : Hub
{
    public override async Task OnConnectedAsync()
    {
        var (userId, isAdmin) = DbSessionPrincipal.From(Context.User ?? new System.Security.Claims.ClaimsPrincipal());
        if (userId is null)
        {
            Context.Abort();
            return;
        }

        connections.Add(new LiveConnection(Context.ConnectionId, userId.Value, isAdmin, Context.Abort));
        await Groups.AddToGroupAsync(Context.ConnectionId, LiveConnections.UserGroup(userId.Value));
        await base.OnConnectedAsync();
    }

    public override Task OnDisconnectedAsync(Exception? exception)
    {
        connections.Remove(Context.ConnectionId);
        return base.OnDisconnectedAsync(exception);
    }

    /// <summary>False when refused: no access, or too many campaigns on this connection.</summary>
    public async Task<bool> JoinCampaign(long campaignId)
    {
        var me = connections.Get(Context.ConnectionId);
        if (me is null) return false;

        // Registered first, so a removal announced from here on finds this connection and drops it.
        if (!me.TryAddCampaign(campaignId, LiveConnections.MaxCampaignsPerConnection)) return false;
        if (!await CanSeeAsync(me, campaignId))
        {
            me.RemoveCampaign(campaignId);
            return false;
        }

        var group = LiveConnections.CampaignGroup(campaignId);
        await Groups.AddToGroupAsync(Context.ConnectionId, group);

        // A removal between the first check and the group add would have missed the group: look again.
        if (!await CanSeeAsync(me, campaignId))
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, group);
            me.RemoveCampaign(campaignId);
            return false;
        }

        return true;
    }

    public async Task LeaveCampaign(long campaignId)
    {
        var me = connections.Get(Context.ConnectionId);
        me?.RemoveCampaign(campaignId);
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, LiveConnections.CampaignGroup(campaignId));
    }

    private async Task<bool> CanSeeAsync(LiveConnection me, long campaignId)
    {
        var info = await access.ForAsync(campaignId, me.UserId, Context.ConnectionAborted);
        return info?.CanSee == true;
    }
}
