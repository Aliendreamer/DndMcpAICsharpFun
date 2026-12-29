using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns.Access;
using DndMcpAICsharpFun.Features.Campaigns.Writes;
using DndMcpAICsharpFun.Features.Combat;
using DndMcpAICsharpFun.Features.Live;
using DndMcpAICsharpFun.Features.Retrieval;
using DndMcpAICsharpFun.Infrastructure.Persistence;
using DndMcpAICsharpFun.Infrastructure.Persistence.DbSession;

using Microsoft.EntityFrameworkCore;

namespace DndMcpAICsharpFun.Features.Campaigns;

/// <summary>A campaign the user belongs to, with the role they hold in it and whether everyone signed in can read it.</summary>
public sealed record MyCampaign(CampaignSummary Campaign, CampaignRole Role, bool IsPublic = false);

/// <summary>Result of an Owner edit of edition, books or Bastions; the blocked values tell the Settings tab why.</summary>
public enum OwnerEditResult { Ok, BlockedByMemberHeroes, BlockedByMemberBastions, BlockedByFight, BlockedByHeroes, NotAllowed }

/// <summary>A public campaign the user may watch; an archived one stays listed, marked.</summary>
public sealed record PublicCampaign(CampaignSummary Campaign, bool IsArchived);

/// <summary>
/// Campaigns behind the access gate. Row-level security hides what the caller may not see (reads as not found) and
/// refuses what they may not change; every write here answers <c>false</c> for "not found or not allowed".
/// </summary>
public sealed partial class CampaignRepository(
    IDbContextFactory<AppDbContext> dbf, TimeProvider time, CampaignAccess access, DbSessionContext? session = null,
    ILogger<CampaignRepository>? log = null, ILiveAnnouncer? live = null)
{
    private readonly CampaignWriter _write = new(dbf, live);

    /// <summary>The campaigns the user belongs to (accepted memberships, any role), newest first.</summary>
    public async Task<List<CampaignSummary>> GetMineAsync(long userId)
    {
        await using var db = await dbf.CreateDbContextAsync();
        return await db.Campaigns.AsNoTracking()
            .Where(c => db.CampaignMembers.Any(m =>
                m.CampaignId == c.Id && m.UserId == userId && m.Status == MembershipStatus.Accepted))
            .OrderByDescending(c => c.CreatedAt)
            .Select(c => new CampaignSummary(
                c.Id, c.UserId, c.Name, c.Description, c.CreatedAt,
                db.HeroesOfAnyGame.Count(h => h.CampaignId == c.Id && h.Standing == HeroStanding.Active)))
            .ToListAsync();
    }

    /// <summary>The whole rows of the campaigns <see cref="GetMineAsync"/> lists, in one query.</summary>
    public async Task<List<Campaign>> GetMineFullAsync(long userId)
    {
        await using var db = await dbf.CreateDbContextAsync();
        return await db.Campaigns.AsNoTracking()
            .Where(c => db.CampaignMembers.Any(m =>
                m.CampaignId == c.Id && m.UserId == userId && m.Status == MembershipStatus.Accepted))
            .ToListAsync();
    }

    /// <summary>The campaigns of one game the user belongs to with their role in each (accepted memberships), newest first,
    /// in one query.</summary>
    public async Task<List<MyCampaign>> GetMineWithRoleAsync(long userId, GameSystem game)
    {
        await using var db = await dbf.CreateDbContextAsync();
        var rows = await db.CampaignMembers.AsNoTracking()
            .Where(m => m.UserId == userId && m.Status == MembershipStatus.Accepted)
            .Join(db.Campaigns.Where(c => c.Game == game), m => m.CampaignId, c => c.Id, (m, c) => new { c, m.Role })
            .OrderByDescending(x => x.c.CreatedAt)
            .ThenByDescending(x => x.c.Id)
            .Select(x => new
            {
                x.Role,
                x.c.IsPublic,
                Summary = new CampaignSummary(
                    x.c.Id, x.c.UserId, x.c.Name, x.c.Description, x.c.CreatedAt,
                    db.HeroesOfAnyGame.Count(h => h.CampaignId == x.c.Id && h.Standing == HeroStanding.Active)),
            })
            .ToListAsync();
        return rows.Select(r => new MyCampaign(r.Summary, r.Role, r.IsPublic)).ToList();
    }

    /// <summary>Live campaigns of one edition where the user may bring a hero (Owner, Co-DM or Player), in one query.</summary>
    public Task<List<CampaignSummary>> GetMovableTargetsAsync(long userId, DndVersion edition) =>
        TargetsAsync(userId, c => c.Edition == edition);

    /// <summary>The same for a Cosmere hero: the campaigns of its world and era.</summary>
    public Task<List<CampaignSummary>> GetCosmereTargetsAsync(long userId, CosmereWorld world, int? era) =>
        TargetsAsync(userId, c => c.World == world && c.Era == era);

    private async Task<List<CampaignSummary>> TargetsAsync(
        long userId, System.Linq.Expressions.Expression<Func<Campaign, bool>> fits)
    {
        await using var db = await dbf.CreateDbContextAsync();
        return await db.Campaigns.AsNoTracking()
            .Where(fits)
            .Where(c => c.ArchivedAt == null
                && db.CampaignMembers.Any(m =>
                    m.CampaignId == c.Id && m.UserId == userId && m.Status == MembershipStatus.Accepted
                    && (m.Role == CampaignRole.Owner || m.Role == CampaignRole.CoDm || m.Role == CampaignRole.Player)))
            .OrderByDescending(c => c.CreatedAt)
            .Select(c => new CampaignSummary(
                c.Id, c.UserId, c.Name, c.Description, c.CreatedAt,
                db.HeroesOfAnyGame.Count(h => h.CampaignId == c.Id && h.Standing == HeroStanding.Active)))
            .ToListAsync();
    }

    /// <summary>Public campaigns of one game the user is not a member of: live ones first, then archived ones (still
    /// viewable), each newest first.</summary>
    public async Task<List<PublicCampaign>> GetPublicAsync(long userId, GameSystem game, int skip, int take)
    {
        await using var db = await dbf.CreateDbContextAsync();
        var rows = await db.Campaigns.AsNoTracking()
            .Where(c => c.IsPublic && c.Game == game
                && !db.CampaignMembers.Any(m =>
                    m.CampaignId == c.Id && m.UserId == userId && m.Status == MembershipStatus.Accepted))
            .OrderBy(c => c.ArchivedAt != null)
            .ThenByDescending(c => c.CreatedAt)
            .ThenByDescending(c => c.Id)
            .Skip(skip)
            .Take(take)
            .Select(c => new
            {
                Archived = c.ArchivedAt != null,
                Summary = new CampaignSummary(
                    c.Id, c.UserId, c.Name, c.Description, c.CreatedAt,
                    db.HeroesOfAnyGame.Count(h => h.CampaignId == c.Id && h.Standing == HeroStanding.Active)),
            })
            .ToListAsync();
        return rows.Select(r => new PublicCampaign(r.Summary, r.Archived)).ToList();
    }

    /// <summary>The campaign when the user holds any role in it (a public watcher counts) or is admin; else null.</summary>
    public async Task<Campaign?> GetByIdAsync(long id, long userId)
    {
        var info = await access.ForAsync(id, userId);
        if (info is not { CanSee: true }) return null;
        await using var db = await dbf.CreateDbContextAsync();
        return await db.Campaigns.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id);
    }

    /// <summary>The campaign when the user may use it in the D&amp;D tools of the chat or MCP (Owner, Co-DM or Player); null
    /// for a Viewer, a public watcher, an admin without a role, or no access.</summary>
    /// <exception cref="OtherGameException">It is a campaign of another game.</exception>
    public async Task<Campaign?> GetForChatAsync(long id, long userId)
    {
        var info = await access.ForAsync(id, userId);
        if (info is not { CanUseInChat: true }) return null;
        if (info.Game != GameSystem.Dnd) throw new OtherGameException(info.Game);
        await using var db = await dbf.CreateDbContextAsync();
        return await db.Campaigns.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id);
    }

    /// <summary>The campaign when the user may run session prep in it (Owner or Co-DM); else null.</summary>
    /// <exception cref="OtherGameException">It is a campaign of another game.</exception>
    public async Task<Campaign?> GetForSessionPrepAsync(long id, long userId)
    {
        var info = await access.ForAsync(id, userId);
        if (info is not { CanRunSessionPrep: true }) return null;
        if (info.Game != GameSystem.Dnd) throw new OtherGameException(info.Game);
        await using var db = await dbf.CreateDbContextAsync();
        return await db.Campaigns.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<long> CreateAsync(
        long userId,
        string name,
        string description,
        string? setting = null,
        DndVersion edition = DndVersion.Edition2014,
        IReadOnlyList<string>? allowedBookKeys = null)
    {
        // No allowlist supplied -> the edition's core rulebooks only; supplements are opt-in. An
        // EXPLICIT list is preserved verbatim, including an explicitly empty one.
        ValidateEdition(edition);
        var books = allowedBookKeys ?? CampaignScopeResolver.CoreBooksFor(edition);
        ValidateBookKeys(books);
        return await InsertAsync(userId, now => new Campaign(0, userId, name, description, now, setting, edition, books));
    }

    /// <summary>Makes a Cosmere campaign; <c>CosmereCampaigns</c> has checked the rules.</summary>
    public Task<long> CreateCosmereAsync(long userId, string name, string description, CosmereRules rules) =>
        InsertAsync(userId, now => new Campaign(0, userId, name, description, now, Edition: null)
        {
            Game = GameSystem.Cosmere,
            World = rules.World,
            Era = rules.Era,
            CosmereBookSlugs = rules.Books,
        });

    private async Task<long> InsertAsync(long userId, Func<DateTime, Campaign> make)
    {
        await using var db = await dbf.CreateDbContextAsync();
        var now = time.GetUtcNow().UtcDateTime;
        // Campaign and its Owner membership land together; the retrying strategy forbids a bare transaction.
        var strategy = db.Database.CreateExecutionStrategy();
        return await strategy.ExecuteAsync(async () =>
        {
            // A second try after a dropped connection starts clean: the first one's rows are gone, their ids too.
            db.ChangeTracker.Clear();
            var campaign = make(now);
            await using var tx = await db.Database.BeginTransactionAsync();
            db.Campaigns.Add(campaign);
            await db.SaveChangesAsync();
            db.CampaignMembers.Add(new CampaignMember
            {
                CampaignId = campaign.Id,
                UserId = userId,
                Role = CampaignRole.Owner,
                Status = MembershipStatus.Accepted,
                InvitedAt = now,
                RespondedAt = now,
            });
            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return campaign.Id;
        });
    }

    /// <summary>Sets the edition and books. Owner of a live campaign only; the edition cannot change while other
    /// members' heroes are in the campaign. False when nothing was changed.</summary>
    public async Task<bool> SetBooksAsync(long id, long userId, DndVersion edition, IReadOnlyList<string> allowedBookKeys) =>
        await TrySetBooksAsync(id, userId, edition, allowedBookKeys) == OwnerEditResult.Ok;

    /// <summary><see cref="SetBooksAsync"/> with the reason when nothing was changed, so the Settings tab can say why.</summary>
    public async Task<OwnerEditResult> TrySetBooksAsync(long id, long userId, DndVersion edition, IReadOnlyList<string> allowedBookKeys)
    {
        ValidateEdition(edition);
        ValidateBookKeys(allowedBookKeys);

        var blocked = OwnerEditResult.NotAllowed;
        var result = await _write.RunAsync(
            async db =>
            {
                // The guards sit in the UPDATE's own WHERE so a member joining in between cannot slip past a check-then-write.
                var changed = await db.Campaigns
                    .Where(c => c.Id == id && c.UserId == userId && c.ArchivedAt == null && c.Game == GameSystem.Dnd
                        && (c.Edition == edition || !db.Heroes.Any(h => h.CampaignId == id && h.UserId != userId))
                        && (c.Edition == edition || !db.Combats.Any(f => f.CampaignId == id && f.Status == CombatStatus.Active))
                        && (edition == DndVersion.Edition2024 || !db.Bastions.Any(b => b.CampaignId == id && b.UserId != userId)))
                    .ExecuteUpdateAsync(s => s
                        .SetProperty(c => c.Edition, edition)
                        .SetProperty(c => c.UsesBastions, c => edition == DndVersion.Edition2024 && c.UsesBastions)
                        .SetProperty(c => c.UsesEncumbrance, c => edition == DndVersion.Edition2014 && c.UsesEncumbrance)
                        .SetProperty(c => c.AllowedBookKeys, allowedBookKeys));
                if (changed > 0) return Change.Done(true);

                // Nothing written: say which guard held it back.
                var row = await db.Campaigns.AsNoTracking()
                    .Where(c => c.Id == id && c.UserId == userId && c.ArchivedAt == null && c.Game == GameSystem.Dnd)
                    .Select(c => new
                    {
                        c.Edition,
                        MemberHeroes = db.Heroes.Any(h => h.CampaignId == id && h.UserId != userId),
                        MemberBastions = db.Bastions.Any(b => b.CampaignId == id && b.UserId != userId),
                        Fight = db.Combats.Any(f => f.CampaignId == id && f.Status == CombatStatus.Active),
                    })
                    .FirstOrDefaultAsync();
                blocked = row switch
                {
                    null => OwnerEditResult.NotAllowed,
                    _ when row.Edition != edition && row.MemberHeroes => OwnerEditResult.BlockedByMemberHeroes,
                    _ when row.Edition != edition && row.Fight => OwnerEditResult.BlockedByFight,
                    _ when edition == DndVersion.Edition2014 && row.MemberBastions => OwnerEditResult.BlockedByMemberBastions,
                    _ => OwnerEditResult.NotAllowed,
                };
                return Change.Nothing<bool>();
            },
            _ => Settings(id),
            CancellationToken.None);
        return OwnerEdit(result, blocked);
    }

    /// <summary>
    /// Sets the world and era of a Cosmere campaign and adds and removes books; <c>CosmereCampaigns</c> has checked them.
    /// Owner of a live campaign only, and the world and era stay while a hero is in it.
    /// </summary>
    public async Task<OwnerEditResult> TrySetCosmereAsync(
        long id, long userId, CosmereWorld world, int? era, IReadOnlyCollection<string> ticked,
        IReadOnlyCollection<string> unticked, CancellationToken ct)
    {
        var blocked = OwnerEditResult.NotAllowed;
        var result = await _write.RunInTransactionAsync(
            async db =>
            {
                blocked = OwnerEditResult.NotAllowed;
                // Two saves at once each add to what the other left.
                var row = (await db.Campaigns
                        .FromSql($"""SELECT * FROM "Campaigns" WHERE "Id" = {id} FOR NO KEY UPDATE""")
                        .AsNoTracking().ToListAsync(ct))
                    .SingleOrDefault();
                if (row is not { Game: GameSystem.Cosmere, ArchivedAt: null } || row.UserId != userId)
                    return Change.Nothing<bool>();
                if ((row.World != world || row.Era != era) && await db.CosmereHeroes.AnyAsync(h => h.CampaignId == id, ct))
                {
                    blocked = OwnerEditResult.BlockedByHeroes;
                    return Change.Nothing<bool>();
                }

                string[] books = [.. row.CosmereBookSlugs.Union(ticked).Except(unticked)];
                return Change.Rows(
                    await db.Campaigns.Where(c => c.Id == id).ExecuteUpdateAsync(
                        s => s.SetProperty(c => c.World, world).SetProperty(c => c.Era, era)
                            .SetProperty(c => c.CosmereBookSlugs, books), ct),
                    true);
            },
            _ => Settings(id),
            ct);
        return OwnerEdit(result, blocked);
    }

    private static IReadOnlyList<LiveSignal> Settings(long campaignId) =>
        [LiveSignal.Campaign(campaignId, CampaignPart.Settings)];

    /// <summary>How an owner edit ended: saved, held back by <paramref name="blocked"/>, or refused by the database.</summary>
    private static OwnerEditResult OwnerEdit(WriteResult<bool> result, OwnerEditResult blocked) => result switch
    {
        Saved<bool> => OwnerEditResult.Ok,
        NothingToChange => blocked,
        _ => OwnerEditResult.NotAllowed,
    };

    /// <summary>The Settings-tab line for a refused owner edit; null for <see cref="OwnerEditResult.Ok"/>.</summary>
    public static string? Describe(OwnerEditResult result) => result switch
    {
        OwnerEditResult.Ok => null,
        OwnerEditResult.BlockedByMemberHeroes => "The edition can't change while other members' heroes are in this campaign.",
        OwnerEditResult.BlockedByMemberBastions => "Bastions can't be switched off while other members' Bastions are in this campaign.",
        OwnerEditResult.BlockedByFight => "A fight is running. Change this when it is over.",
        OwnerEditResult.BlockedByHeroes => "The world and the era can't change while heroes are in this campaign.",
        _ => "That change isn't allowed.",
    };

    /// <summary>Rejects an out-of-range <see cref="DndVersion"/> value, symmetric with
    /// <see cref="ValidateBookKeys"/>. <c>Enum.TryParse</c> (used by the Blazor circuit handlers)
    /// accepts any numeric string, so a crafted value (e.g. "99") would otherwise persist a
    /// permanently-empty <c>MechanicsScope</c> with no error.</summary>
    private static void ValidateEdition(DndVersion edition)
    {
        if (!Enum.IsDefined(edition))
        {
            throw new ArgumentException($"Unknown edition: {edition}. Allowed values come from DndVersion.", nameof(edition));
        }
    }

    /// <summary>Rejects a key that is not in <c>BookCatalog</c>, naming it. Storing an unmatchable key
    /// would silently scope the campaign to nothing downstream — the same class of failure as the
    /// display-name mismatch that hid TCE's blocks from every key-scoped feature.</summary>
    private static void ValidateBookKeys(IReadOnlyList<string> keys)
    {
        ArgumentNullException.ThrowIfNull(keys);

        var unknown = keys.Where(k => !BookCatalog.Keys.Contains(k)).ToList();
        if (unknown.Count > 0)
        {
            throw new ArgumentException(
                $"Unknown source-book key(s): {string.Join(", ", unknown)}. Allowed keys come from BookCatalog.",
                nameof(keys));
        }
    }

    /// <summary>Sets the setting text. Owner of a live campaign only; false when nothing was changed.</summary>
    public async Task<bool> SetSettingAsync(long id, long userId, string? setting) =>
        await _write.RunAsync(
            async db => Change.Rows(
                await db.Campaigns
                    .Where(c => c.Id == id && c.UserId == userId && c.ArchivedAt == null)
                    .ExecuteUpdateAsync(s => s.SetProperty(c => c.Setting, setting)),
                true),
            _ => Settings(id),
            CancellationToken.None) is Saved<bool>;

    /// <summary>Ticks or clears "this campaign uses Bastions". Only the Owner's live 2024 campaign can be changed, and
    /// it cannot be switched off while other members' Bastions are in it; false (nothing written) otherwise.</summary>
    public async Task<bool> SetUsesBastionsAsync(long id, long userId, bool uses) =>
        await TrySetUsesBastionsAsync(id, userId, uses) == OwnerEditResult.Ok;

    /// <summary><see cref="SetUsesBastionsAsync"/> with the reason when nothing was changed.</summary>
    public async Task<OwnerEditResult> TrySetUsesBastionsAsync(long id, long userId, bool uses)
    {
        var blocked = OwnerEditResult.NotAllowed;
        var result = await _write.RunAsync(
            async db =>
            {
                var changed = await db.Campaigns
                    .Where(c => c.Id == id && c.UserId == userId && c.ArchivedAt == null && c.Edition == DndVersion.Edition2024
                        && (uses || !db.Bastions.Any(b => b.CampaignId == id && b.UserId != userId)))
                    .ExecuteUpdateAsync(s => s.SetProperty(c => c.UsesBastions, uses));
                if (changed > 0) return Change.Done(true);

                var heldByBastions = !uses && await db.Campaigns.AsNoTracking().AnyAsync(c =>
                    c.Id == id && c.UserId == userId && c.ArchivedAt == null && c.Edition == DndVersion.Edition2024
                    && db.Bastions.Any(b => b.CampaignId == id && b.UserId != userId));
                blocked = heldByBastions ? OwnerEditResult.BlockedByMemberBastions : OwnerEditResult.NotAllowed;
                return Change.Nothing<bool>();
            },
            _ => Settings(id),
            CancellationToken.None);
        return OwnerEdit(result, blocked);
    }

    /// <summary>Switches the variant Encumbrance. Only the Owner's live 2014 campaign can be changed, and not during a fight.</summary>
    public async Task<OwnerEditResult> TrySetUsesEncumbranceAsync(long id, long userId, bool uses)
    {
        var blocked = OwnerEditResult.NotAllowed;
        var result = await _write.RunAsync(
            async db =>
            {
                var own = db.Campaigns
                    .Where(c => c.Id == id && c.UserId == userId && c.ArchivedAt == null && c.Edition == DndVersion.Edition2014);
                var changed = await own
                    .Where(c => !db.Combats.Any(f => f.CampaignId == id && f.Status == CombatStatus.Active))
                    .ExecuteUpdateAsync(s => s.SetProperty(c => c.UsesEncumbrance, uses));
                if (changed > 0) return Change.Done(true);

                // The row is there and was not changed: the fight held it back.
                blocked = await own.AnyAsync() ? OwnerEditResult.BlockedByFight : OwnerEditResult.NotAllowed;
                return Change.Nothing<bool>();
            },
            _ => Settings(id),
            CancellationToken.None);
        return OwnerEdit(result, blocked);
    }

    /// <summary>
    /// Admin deletes a campaign that has been archived for more than a year, through <c>app_delete_campaign</c> in system
    /// mode. The caller must be the signed-in admin (<c>dnd-admin</c>); false for anyone else, a live campaign or one
    /// archived less than a year ago.
    /// </summary>
    public async Task<bool> AdminDeleteArchivedAsync(long campaignId, long adminUserId)
    {
        if (session?.Current is not { IsAdmin: true, Mode: DbSessionMode.User } current || current.UserId != adminUserId)
        {
            if (log is not null) LogAdminDeleteRefused(log, campaignId, adminUserId, "not admin");
            return false;
        }

        DateTime? archivedAt;
        await using (var read = await dbf.CreateDbContextAsync())
        {
            archivedAt = await read.Campaigns.AsNoTracking().Where(c => c.Id == campaignId).Select(c => c.ArchivedAt).FirstOrDefaultAsync();
        }

        if (archivedAt is null)
        {
            if (log is not null) LogAdminDeleteRefused(log, campaignId, adminUserId, "not archived");
            return false;
        }

        if (archivedAt > time.GetUtcNow().UtcDateTime.AddYears(-1))
        {
            if (log is not null) LogAdminDeleteRefused(log, campaignId, adminUserId, "archived less than a year ago");
            return false;
        }

        using var system = session.EnterSystemMode("admin-delete-archived-campaign");
        var invitees = await PendingInviteesAsync(campaignId);
        await using var db = await dbf.CreateDbContextAsync();
        var deleted = await db.Database.SqlQuery<bool>($"SELECT app_delete_campaign({campaignId}) AS \"Value\"").SingleAsync();
        if (deleted && live is not null)
            foreach (var signal in Deleted(campaignId, invitees)) signal.Send(live);
        if (log is not null)
        {
            if (deleted) LogAdminDeleted(log, campaignId, adminUserId, archivedAt.Value);
            else LogAdminDeleteRefused(log, campaignId, adminUserId, "campaign not found");
        }

        return deleted;
    }

    [LoggerMessage(Level = LogLevel.Information, Message = "Admin {AdminUserId} deleted archived campaign {CampaignId} (archived {ArchivedAt})")]
    private static partial void LogAdminDeleted(ILogger logger, long campaignId, long adminUserId, DateTime archivedAt);

    [LoggerMessage(Level = LogLevel.Warning, Message = "Admin delete of campaign {CampaignId} by user {AdminUserId} refused: {Reason}")]
    private static partial void LogAdminDeleteRefused(ILogger logger, long campaignId, long adminUserId, string reason);

    /// <summary>Makes the campaign public or private. Owner of a live campaign only; false otherwise. Members see the
    /// public notice for as long as the flag is set (derived from <see cref="Campaign.IsPublic"/>, nothing stored).</summary>
    public async Task<bool> SetPublicAsync(long id, long ownerId, bool isPublic) =>
        await _write.RunAsync(
            async db => Change.Rows(
                await db.Campaigns
                    .Where(c => c.Id == id && c.UserId == ownerId && c.ArchivedAt == null)
                    .ExecuteUpdateAsync(s => s.SetProperty(c => c.IsPublic, isPublic)),
                true),
            _ => Settings(id),
            CancellationToken.None) is Saved<bool>;

    /// <summary>Deletes the campaign through <c>app_delete_campaign</c>: other members' heroes return to them as practice
    /// heroes, their Bastions are unassigned, the rest goes. Owner of a live campaign only; false otherwise.</summary>
    public async Task<bool> DeleteAsync(long id, long userId)
    {
        var info = await access.ForAsync(id, userId);
        if (info is not { Role: CampaignRole.Owner } || info.IsArchived) return false;
        // The pending invitees are read before the delete: afterwards their rows are gone.
        var invitees = await PendingInviteesAsync(id);
        return await _write.RunAsync(
            async db => await db.Database.SqlQuery<bool>($"SELECT app_delete_campaign({id}) AS \"Value\"").SingleAsync()
                ? Change.Done(true)
                : Change.Nothing<bool>(),
            _ => Deleted(id, invitees),
            CancellationToken.None) is Saved<bool>;
    }

    /// <summary>The users with a pending invite to the campaign, as far as the session's user may read them (the Owner and
    /// admin read them all). Empty when no announcer is set or the read fails: a lookup never fails the save.</summary>
    private async Task<List<long>> PendingInviteesAsync(long campaignId)
    {
        if (live is null) return [];
        return await LiveLookup.BeforeWriteAsync(async () =>
        {
            await using var read = await dbf.CreateDbContextAsync();
            return await read.CampaignMembers.AsNoTracking()
                .Where(m => m.CampaignId == campaignId && m.Status == MembershipStatus.Invited)
                .Select(m => m.UserId)
                .ToListAsync();
        }, [], live, "the pending invitees of a campaign");
    }

    private static IReadOnlyList<LiveSignal> Deleted(long campaignId, List<long> invitees) =>
        [LiveSignal.Campaign(campaignId, CampaignPart.Deleted), .. invitees.Select(LiveSignal.Invites)];
}