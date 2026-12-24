using DndMcpAICsharpFun.Features.Auth;
using DndMcpAICsharpFun.Features.Auth.ViewAs;
using DndMcpAICsharpFun.Infrastructure.Persistence.DbSession;

using Microsoft.AspNetCore.SignalR;

namespace DndMcpAICsharpFun.Features.Live;

/// <summary>
/// Tells open pages that a campaign changed. It offers no way to change data: only join and leave. Calls run as the
/// connection's user through <see cref="LiveHubFilter"/>.
/// </summary>
public sealed partial class LiveHub(
    LiveConnections connections, ILiveAccessCheck access, CampaignPresence presence, ILogger<LiveHub> log) : Hub
{
    public override async Task OnConnectedAsync()
    {
        var user = Context.User ?? new System.Security.Claims.ClaimsPrincipal();
        var (userId, isAdmin, readOnly) = DbSessionPrincipal.From(user);
        var view = readOnly ? ViewingPrincipal.Read(user) : null;
        // A view whose claims do not parse is refused.
        if (userId is null || (readOnly && view is null))
        {
            Context.Abort();
            return;
        }

        var subject = user.FindFirst(KeycloakSignIn.SubjectMarkerClaim)?.Value;
        connections.Add(new LiveConnection(Context.ConnectionId, userId.Value, isAdmin, Context.Abort, view, subject));
        await Groups.AddToGroupAsync(Context.ConnectionId, LiveConnections.UserGroup(userId.Value));
        await base.OnConnectedAsync();
    }

    public override Task OnDisconnectedAsync(Exception? exception)
    {
        // Its campaigns are read before the connection goes, and it goes before the presence looks who is left.
        var me = connections.Get(Context.ConnectionId);
        var campaigns = me?.Campaigns() ?? [];
        connections.Remove(Context.ConnectionId);
        foreach (var campaignId in campaigns) presence.Gone(campaignId, me!.UserId);
        return base.OnDisconnectedAsync(exception);
    }

    /// <summary>False when refused: no access, too many campaigns on this connection, or the check could not be made.</summary>
    public async Task<bool> JoinCampaign(long campaignId)
    {
        var me = connections.Get(Context.ConnectionId);
        if (me is null) return false;

        // Registered first, so a removal announced from here on finds this connection and drops it.
        if (!me.TryAddCampaign(campaignId, LiveConnections.MaxCampaignsPerConnection)) return false;
        try
        {
            if (!await access.CanSeeAsync(me.UserId, me.IsAdmin, campaignId, Context.ConnectionAborted))
            {
                // This connection may have joined earlier, while its user still had access: leave the group as well.
                await LeaveQuietlyAsync(me, campaignId);
                return false;
            }

            await Groups.AddToGroupAsync(Context.ConnectionId, LiveConnections.CampaignGroup(campaignId));

            // A removal between the first check and the group add would have missed the group: look again.
            if (await access.CanSeeAsync(me.UserId, me.IsAdmin, campaignId, Context.ConnectionAborted))
            {
                presence.Arrived(campaignId, me.UserId);
                return true;
            }
        }
        catch (Exception ex) when (!Context.ConnectionAborted.IsCancellationRequested)
        {
            LogJoinFailed(log, campaignId, ex);
        }

        await LeaveQuietlyAsync(me, campaignId);
        return false;
    }

    public async Task LeaveCampaign(long campaignId)
    {
        var me = connections.Get(Context.ConnectionId);
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, LiveConnections.CampaignGroup(campaignId));
        if (me?.RemoveCampaign(campaignId) == true) presence.Gone(campaignId, me.UserId);
    }

    private async Task LeaveQuietlyAsync(LiveConnection me, long campaignId)
    {
        try
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, LiveConnections.CampaignGroup(campaignId));
            if (me.RemoveCampaign(campaignId)) presence.Gone(campaignId, me.UserId);
        }
        catch (Exception ex)
        {
            // Could not leave the group: close the connection, so it cannot stay in a campaign it was refused.
            LogJoinFailed(log, campaignId, ex);
            Context.Abort();
        }
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "Joining live campaign {CampaignId} failed")]
    private static partial void LogJoinFailed(ILogger logger, long campaignId, Exception ex);
}
