using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Infrastructure.Persistence;
using DndMcpAICsharpFun.Infrastructure.Persistence.DbSession;

using Microsoft.EntityFrameworkCore;

namespace DndMcpAICsharpFun.Features.Campaigns.Access;

/// <summary>What one user may do in one campaign, answered by <see cref="CampaignPermissions"/> so the app and the database agree.</summary>
public sealed record CampaignAccessInfo(
    long CampaignId, long OwnerUserId, CampaignRole? Role, bool IsAdmin,
    bool IsPublic, bool IsArchived, DndVersion Edition, bool UsesBastions)
{
    public CampaignViewer Viewer => new(Role, IsAdmin);

    public bool CanSee => Role is not null || IsAdmin;

    public bool IsFrozen => IsArchived;

    public bool CanEdit(CampaignTable table, RowOwner row) =>
        CampaignPermissions.Allows(Viewer, table, CampaignAction.Change, row, IsArchived);

    public bool CanUseInChat => Role is CampaignRole.Owner or CampaignRole.CoDm or CampaignRole.Player;

    public bool CanRunSessionPrep => Role is CampaignRole.Owner or CampaignRole.CoDm;
}

/// <summary>
/// The gate pages, repositories, chat and MCP ask "what may this user do in this campaign?". The role is read on every
/// call (no cache), so a removed member loses access at once.
/// </summary>
public sealed class CampaignAccess(IDbContextFactory<AppDbContext> dbf, DbSessionContext session)
{
    /// <summary>Null when the campaign does not exist or is hidden from the caller (row-level security reads as not found).</summary>
    public async Task<CampaignAccessInfo?> ForAsync(long campaignId, long userId, CancellationToken ct = default)
    {
        await using var db = await dbf.CreateDbContextAsync(ct);
        var row = await db.Campaigns.AsNoTracking()
            .Where(c => c.Id == campaignId)
            .Select(c => new
            {
                c.UserId,
                c.IsPublic,
                c.ArchivedAt,
                c.Edition,
                c.UsesBastions,
                Role = db.CampaignMembers
                    .Where(m => m.CampaignId == c.Id && m.UserId == userId && m.Status == MembershipStatus.Accepted)
                    .Select(m => (CampaignRole?)m.Role)
                    .FirstOrDefault(),
            })
            .FirstOrDefaultAsync(ct);
        if (row is null) return null;

        // A public campaign shows a non-member as a Viewer.
        var role = row.Role ?? (row.IsPublic ? CampaignRole.Viewer : null);
        var isAdmin = session.Current?.IsAdmin == true;
        return new CampaignAccessInfo(campaignId, row.UserId, role, isAdmin, row.IsPublic, row.ArchivedAt is not null,
            row.Edition, row.UsesBastions);
    }

    /// <summary>The snapshot's hero is the caller's own, or the caller is Owner or Co-DM of the hero's campaign.</summary>
    public async Task<bool> CanUseHeroSnapshotAsync(long snapshotId, long userId, CancellationToken ct = default)
    {
        await using var db = await dbf.CreateDbContextAsync(ct);
        var hero = await db.HeroSnapshots.AsNoTracking()
            .Where(s => s.Id == snapshotId)
            .Join(db.Heroes, s => s.HeroId, h => h.Id, (_, h) => new { h.UserId, h.CampaignId })
            .FirstOrDefaultAsync(ct);
        if (hero is null) return false;
        if (hero.UserId == userId) return true;
        if (hero.CampaignId is not { } campaignId) return false;

        var info = await ForAsync(campaignId, userId, ct);
        return info?.CanRunSessionPrep == true;
    }
}