using DndMcpAICsharpFun.Features.Campaigns.Access;
using DndMcpAICsharpFun.Infrastructure.Persistence.DbSession;

namespace DndMcpAICsharpFun.Features.Live;

/// <summary>"May this user see this campaign right now?", asked for the connection's own user. Throws when it cannot tell.</summary>
public interface ILiveAccessCheck
{
    Task<bool> CanSeeAsync(long userId, bool isAdmin, long campaignId, CancellationToken ct);
}

/// <summary>The campaign access gate, run as the connection's user so row-level security answers for that user.</summary>
public sealed class CampaignAccessCheck(CampaignAccess access, DbSessionContext session) : ILiveAccessCheck
{
    public async Task<bool> CanSeeAsync(long userId, bool isAdmin, long campaignId, CancellationToken ct)
    {
        using (session.RunAsUser(userId, isAdmin))
            return (await access.ForAsync(campaignId, userId, ct))?.CanSee == true;
    }
}
