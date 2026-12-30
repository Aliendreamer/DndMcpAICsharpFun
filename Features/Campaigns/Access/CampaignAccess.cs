using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Infrastructure.Persistence;
using DndMcpAICsharpFun.Infrastructure.Persistence.DbSession;

using Microsoft.EntityFrameworkCore;

namespace DndMcpAICsharpFun.Features.Campaigns.Access;

/// <summary>What one user may do in one campaign, answered by <see cref="CampaignPermissions"/> so the app and the database agree.</summary>
public sealed record CampaignAccessInfo(
    long CampaignId, long OwnerUserId, CampaignRole? Role, bool IsAdmin,
    bool IsPublic, bool IsArchived, DndVersion? Edition, bool UsesBastions, bool IsMember, bool UsesEncumbrance = false)
{
    public GameSystem Game { get; init; } = GameSystem.Dnd;

    /// <summary>The edition where only a D&amp;D campaign can stand; any other game is a mistake in the code.</summary>
    public DndVersion DndEdition =>
        Edition ?? throw new InvalidOperationException($"Campaign {CampaignId} is no D&D campaign.");

    /// <summary>The campaign's day.</summary>
    public int Day { get; init; } = 1;

    // IsMember: an Accepted membership row exists. A public watcher has Role = Viewer but is no member (cannot leave,
    // gets no members-only notice).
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
public sealed partial class CampaignAccess(
    IDbContextFactory<AppDbContext> dbf, DbSessionContext session, ILogger<CampaignAccess> log)
{
    /// <summary>
    /// The gate answers only for the session's own user: row-level security and the admin flag come from the ambient
    /// session, so asking about anyone else (or with no session scope, where the database shows nothing) would mix identities.
    /// </summary>
    public bool IsSessionUser(long userId)
    {
        var current = session.Current;
        // No scope: the database would hide every campaign anyway; refuse here so the answer is explicit.
        if (current is null)
        {
            LogNoSession(log, userId);
            return false;
        }

        if (current.UserId == userId) return true;
        LogOtherUser(log, current.UserId, userId);
        return false;
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "Campaign access asked about user {AskedUserId} with no database session scope")]
    private static partial void LogNoSession(ILogger logger, long askedUserId);

    [LoggerMessage(Level = LogLevel.Warning, Message = "Campaign access asked about user {AskedUserId} but the session user is {SessionUserId}")]
    private static partial void LogOtherUser(ILogger logger, long? sessionUserId, long askedUserId);

    /// <summary>Null when the campaign does not exist or is hidden from the caller (row-level security reads as not found).</summary>
    public async Task<CampaignAccessInfo?> ForAsync(long campaignId, long userId, CancellationToken ct = default)
    {
        if (!IsSessionUser(userId)) return null;
        await using var db = await dbf.CreateDbContextAsync(ct);
        var row = await db.Campaigns.AsNoTracking()
            .Where(c => c.Id == campaignId)
            .Select(c => new
            {
                c.UserId,
                c.IsPublic,
                c.ArchivedAt,
                c.Game,
                c.Edition,
                c.UsesBastions,
                c.UsesEncumbrance,
                c.Day,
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
            row.Edition, row.UsesBastions, row.Role is not null, row.UsesEncumbrance)
        {
            Game = row.Game,
            Day = row.Day,
        };
    }

    /// <summary>The snapshot's hero is the caller's own, or the caller is Owner or Co-DM of the hero's campaign.</summary>
    public async Task<bool> CanUseHeroSnapshotAsync(long snapshotId, long userId, CancellationToken ct = default)
    {
        if (!IsSessionUser(userId)) return false;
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