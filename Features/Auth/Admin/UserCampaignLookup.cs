using DndMcpAICsharpFun.Infrastructure.Persistence;
using DndMcpAICsharpFun.Infrastructure.Persistence.DbSession;

using Microsoft.EntityFrameworkCore;

namespace DndMcpAICsharpFun.Features.Auth.Admin;

/// <summary>
/// Lists the campaigns a user is a member of (any status), so open pages can be told when an account is deleted or restored.
/// Administration has no signed-in user inside those campaigns, so the read runs in system mode (named and logged).
/// </summary>
public sealed class UserCampaignLookup(IDbContextFactory<AppDbContext> dbf, DbSessionContext session)
{
    public async Task<List<long>> CampaignIdsAsync(long userId, CancellationToken ct)
    {
        using var system = session.EnterSystemMode("user-campaign-lookup");
        await using var db = await dbf.CreateDbContextAsync(ct);
        return await db.CampaignMembers.AsNoTracking()
            .Where(m => m.UserId == userId)
            .Select(m => m.CampaignId)
            .Distinct()
            .ToListAsync(ct);
    }
}
