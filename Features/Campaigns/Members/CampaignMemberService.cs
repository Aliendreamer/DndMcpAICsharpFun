using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns.Access;
using DndMcpAICsharpFun.Features.Live;
using DndMcpAICsharpFun.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;

namespace DndMcpAICsharpFun.Features.Campaigns.Members;

public enum InviteResult { Invited, RoleUpdated, NoSuchAccount, NotAllowed, TooManyAttempts }

public sealed record PendingInvite(
    long CampaignId, string CampaignName, string OwnerUsername, CampaignRole Role, bool IsPublic, DateTime InvitedAt,
    GameSystem Game = GameSystem.Dnd);

public sealed record MemberView(long UserId, string Username, CampaignRole Role, MembershipStatus Status);

/// <summary>
/// Invites, answers, leaving, removal and role changes. Each change is one SECURITY DEFINER database function that checks
/// the caller itself (and returns a leaving member's heroes and Bastions), so no row of another member is edited directly.
/// </summary>
public sealed class CampaignMemberService(
    IDbContextFactory<AppDbContext> dbf, CampaignAccess access, ILiveAnnouncer? live = null)
{
    /// <summary>The name shown for a member whose account was purged.</summary>
    public const string FormerMemberLabel = "former member";

    /// <summary>The line to show the Owner for an invite result.</summary>
    public static string Describe(InviteResult result) => result switch
    {
        InviteResult.Invited => "Invite sent.",
        InviteResult.RoleUpdated => "Role updated.",
        InviteResult.NoSuchAccount => "No active account has that email.",
        InviteResult.NotAllowed => "You can't invite to this campaign.",
        InviteResult.TooManyAttempts => "Too many invites in the last hour — try again later.",
        _ => throw new ArgumentOutOfRangeException(nameof(result)),
    };

    /// <summary>Owner only, 20 attempts per rolling hour (misses count). The email is matched exactly (trimmed, any case) against active accounts; every miss reads alike.</summary>
    public async Task<InviteResult> InviteAsync(long campaignId, long ownerId, string email, CampaignRole role, CancellationToken ct)
    {
        if (role == CampaignRole.Owner || string.IsNullOrWhiteSpace(email)) return InviteResult.NotAllowed;
        if (!IsCaller(ownerId)) return InviteResult.NotAllowed;
        var roleName = role.ToString();
        await using var db = await dbf.CreateDbContextAsync(ct);
        var answer = await db.Database
            .SqlQuery<string>($"SELECT app_invite_member({campaignId}, {email}, {roleName}) AS \"Value\"")
            .SingleAsync(ct);
        var result = Enum.TryParse<InviteResult>(answer, out var parsed) ? parsed : InviteResult.NotAllowed;
        if (result is InviteResult.Invited or InviteResult.RoleUpdated)
            await AnnounceInviteAsync(campaignId);
        return result;
    }

    /// <summary>Members changed, and every pending member (the one just invited among them) gets a new invite list. The
    /// function returns only text, so the invitees are read from the member rows the Owner can see. The invite has
    /// committed, so this read takes no request token: a cancelled request must not turn a finished invite into an error.</summary>
    private async Task AnnounceInviteAsync(long campaignId)
    {
        if (live is null) return;
        live.CampaignChanged(campaignId, CampaignPart.Members);
        var pending = await LiveLookup.AfterCommitAsync(async () =>
        {
            await using var read = await dbf.CreateDbContextAsync(CancellationToken.None);
            return await read.CampaignMembers.AsNoTracking()
                .Where(m => m.CampaignId == campaignId && m.Status == MembershipStatus.Invited)
                .Select(m => m.UserId)
                .ToListAsync(CancellationToken.None);
        }, [], live, "the pending invitees of a campaign");
        foreach (var userId in pending) live.InvitesChanged(userId);
    }

    /// <summary>A member joined, left or changed role: the member list, the party and the Bastions of the campaign may all
    /// look different, and the member's own invite list too.</summary>
    private void AnnounceMemberChange(long campaignId, long memberId)
    {
        live?.CampaignChanged(campaignId, CampaignPart.Members);
        live?.CampaignChanged(campaignId, CampaignPart.Party);
        live?.CampaignChanged(campaignId, CampaignPart.Bastions);
        live?.InvitesChanged(memberId);
    }

    /// <summary>The caller's own pending invites (campaign, owner and role come from a definer function).</summary>
    public async Task<IReadOnlyList<PendingInvite>> PendingAsync(long userId, CancellationToken ct)
    {
        if (!IsCaller(userId)) return [];
        await using var db = await dbf.CreateDbContextAsync(ct);
        var rows = await db.Database.SqlQuery<PendingRow>($"""
            SELECT campaign_id AS "CampaignId", campaign_name AS "CampaignName", owner_username AS "OwnerUsername",
                   role AS "Role", is_public AS "IsPublic", invited_at AS "InvitedAt", game AS "Game"
              FROM app_pending_invites()
            """).ToListAsync(ct);
        return rows
            .Select(r => new PendingInvite(
                r.CampaignId, r.CampaignName, r.OwnerUsername, Enum.Parse<CampaignRole>(r.Role), r.IsPublic, r.InvitedAt,
                Enum.Parse<GameSystem>(r.Game)))
            .ToList();
    }

    public async Task<bool> RespondAsync(long campaignId, long userId, bool accept, CancellationToken ct)
    {
        if (!IsCaller(userId)) return false;
        await using var db = await dbf.CreateDbContextAsync(ct);
        var answered = await db.Database
            .SqlQuery<bool>($"SELECT app_respond_invite({campaignId}, {accept}) AS \"Value\"").SingleAsync(ct);
        if (answered)
        {
            live?.CampaignChanged(campaignId, CampaignPart.Members);
            live?.InvitesChanged(userId);
        }
        return answered;
    }

    /// <summary>A member leaves. The Owner cannot. In an archived campaign the frozen hero stays inside.</summary>
    public async Task<bool> LeaveAsync(long campaignId, long userId, CancellationToken ct)
    {
        if (!IsCaller(userId)) return false;
        return await ReleaseAsync(campaignId, userId, ct);
    }

    /// <summary>Owner only; also revokes a pending invite.</summary>
    public async Task<bool> RemoveAsync(long campaignId, long ownerId, long memberId, CancellationToken ct)
    {
        if (ownerId == memberId || !IsCaller(ownerId)) return false;
        return await ReleaseAsync(campaignId, memberId, ct);
    }

    /// <summary>Owner only, never to Owner. A change to Viewer returns the member's heroes and Bastions first.</summary>
    public async Task<bool> ChangeRoleAsync(long campaignId, long ownerId, long memberId, CampaignRole role, CancellationToken ct)
    {
        if (role == CampaignRole.Owner || !IsCaller(ownerId)) return false;
        var roleName = role.ToString();
        await using var db = await dbf.CreateDbContextAsync(ct);
        var changed = await db.Database
            .SqlQuery<bool>($"SELECT app_change_member_role({campaignId}, {memberId}, {roleName}) AS \"Value\"")
            .SingleAsync(ct);
        if (changed) AnnounceMemberChange(campaignId, memberId);
        return changed;
    }

    /// <summary>
    /// What the caller's row-level policy lets them read: every row for Owner, Co-DM and admin, only their own row for a
    /// Player. Soft-deleted users are hidden; usernames are the current ones.
    /// </summary>
    public async Task<IReadOnlyList<MemberView>> ListAsync(long campaignId, long userId, CancellationToken ct)
    {
        if (await access.ForAsync(campaignId, userId, ct) is null) return [];
        await using var db = await dbf.CreateDbContextAsync(ct);
        // A user already purged has no row any more (the Owner row of an archived campaign stays): shown as a former member.
        var rows = await (
                from m in db.CampaignMembers.AsNoTracking()
                where m.CampaignId == campaignId
                join u in db.Users on m.UserId equals u.Id into found
                from u in found.DefaultIfEmpty()
                where u == null || u.Status != UserStatus.Deleted
                select new { m.UserId, Username = u == null ? null : u.Username, m.Role, m.Status })
            .ToListAsync(ct);
        return rows
            .Select(r => new MemberView(r.UserId, r.Username ?? FormerMemberLabel, r.Role, r.Status))
            .OrderBy(v => v.Role).ThenBy(v => v.Username, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    /// <summary>
    /// The usernames of who plays in the campaign (Owner, Co-DMs, Players) by user id, for the hero cards. The database
    /// function gives them to members and admins only: a watcher of a public campaign gets none.
    /// </summary>
    public async Task<IReadOnlyDictionary<long, string>> PlayerNamesAsync(long campaignId, CancellationToken ct)
    {
        await using var db = await dbf.CreateDbContextAsync(ct);
        return (await db.Database.SqlQuery<PlayerRow>(
                $"SELECT user_id AS \"UserId\", name AS \"Name\" FROM app_session_people({campaignId})").ToListAsync(ct))
            .ToDictionary(p => p.UserId, p => p.Name);
    }

    private sealed record PlayerRow(long UserId, string Name);

    private async Task<bool> ReleaseAsync(long campaignId, long memberId, CancellationToken ct)
    {
        await using var db = await dbf.CreateDbContextAsync(ct);
        var released = await db.Database
            .SqlQuery<bool>($"SELECT app_release_member({campaignId}, {memberId}) AS \"Value\"").SingleAsync(ct);
        if (released) AnnounceMemberChange(campaignId, memberId);
        return released;
    }

    /// <summary>The database acts for the session's user only, so a different id is refused up front.</summary>
    private bool IsCaller(long userId) => access.IsSessionUser(userId);

    private sealed class PendingRow
    {
        public long CampaignId { get; set; }
        public string CampaignName { get; set; } = "";
        public string OwnerUsername { get; set; } = "";
        public string Role { get; set; } = "";
        public bool IsPublic { get; set; }
        public DateTime InvitedAt { get; set; }
        public string Game { get; set; } = "";
    }
}