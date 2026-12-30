using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Combat;
using DndMcpAICsharpFun.Features.Cosmere.Fights;
using DndMcpAICsharpFun.Features.Cosmere.Scenes;
using DndMcpAICsharpFun.Features.Encounters;
using DndMcpAICsharpFun.Features.Live;
using DndMcpAICsharpFun.Infrastructure.Persistence;
using DndMcpAICsharpFun.Infrastructure.Persistence.DbSession;

using Microsoft.EntityFrameworkCore;

namespace DndMcpAICsharpFun.Features.Auth.Admin;

/// <summary>
/// Removes everything a soft-deleted user owns, and their Keycloak account. The database part is one
/// row-locked transaction under the retrying execution strategy. Keycloak is deleted first, inside that
/// transaction; any failure rolls the local deletes back and the account is retried on the next daily pass.
/// </summary>
public sealed class UserPurgeService(
    IDbContextFactory<AppDbContext> dbf,
    IKeycloakAdminClient keycloak,
    UserStatusCache status,
    TimeProvider clock,
    DbSessionContext session,
    ILogger<UserPurgeService> log,
    ILiveAnnouncer? live = null)
{
    /// <summary>
    /// Every entity type that carries a <c>UserId</c> property, plus the ones removed only indirectly. A test checks
    /// that each model entity with a <c>UserId</c> is listed here, so a future per-user table cannot be forgotten.
    /// </summary>
    public static readonly IReadOnlySet<Type> CoveredEntityTypes = new HashSet<Type>
    {
        // Deleted directly by user id.
        typeof(ChatTurn),
        typeof(ChatNotes),
        typeof(Note),
        typeof(CampaignLogEntry),
        typeof(Combat.Combat),
        typeof(Bastion),
        typeof(SavedEncounter),
        typeof(LibraryMap), // their links in every campaign cascade
        typeof(Hero),
        typeof(Campaign),
        typeof(CampaignMember),
        typeof(User),
        // Removed through the FK cascade from the user row.
        typeof(McpApiKey),
        typeof(BookReadingPosition),
        typeof(ViewAsSession), // admin or target; both foreign keys cascade
        typeof(CampaignSessionPlayer), // cascades with the user row; the app may not delete these rows itself
        typeof(HeroRequest), // cascades with the membership row and with the hero
        // No UserId of their own: removed through their owner (combat, bastion or hero).
        typeof(CosmereHeroVersion),
        typeof(CosmereHeroState),
        typeof(Combatant),
        typeof(BastionTurn),
        typeof(BastionHero),
        typeof(HeroSnapshot),
    };

    /// <summary>Entity types that hold no user data (shared catalog, ingestion and retrieval statistics). A new entity must be classified here or in <see cref="CoveredEntityTypes"/>.</summary>
    public static readonly IReadOnlySet<Type> GlobalEntityTypes = new HashSet<Type>
    {
        typeof(IngestionRecord), // book ingestion state
        typeof(StructuredTable), // extracted rule tables
        typeof(StructuredTableRow), // rows of the extracted rule tables
        typeof(ChoiceSetRow), // extracted choice sets
        typeof(FeatureUseRow), // how often the books' features can be used
        typeof(ItemWeightRow), // what the books' items weigh
        typeof(ItemChargeRow), // the books' item charges
        typeof(BastionBonusRow), // what the books' Bastion facilities give
        typeof(StartingEquipmentRow), typeof(MagicItemGuideRow), // what the books give a new hero
        typeof(TreasureTableDbRow), // the books' treasure tables
        typeof(Bm25TermStat), // retrieval corpus statistics
        typeof(Bm25CorpusStat), // retrieval corpus statistics
        typeof(Bm25BookStat), // retrieval per-book statistics
        typeof(PopularBuild), // shared build catalog
        typeof(SeededBuildSlug), // shared build catalog bookkeeping
        typeof(Eval.EvalRun), // admin eval history (StartedByUserId is only an audit pointer, no personal data)
        typeof(Eval.EvalCaseResult), // rows of an eval run
        typeof(HeroAuraState), // two flags per hero, no user id; removed with its hero or campaign (cascade)
        typeof(CampaignHistoryEntry), // the writer is a nulled pointer (CreatedByUserId); the entries stay and go with their campaign (cascade)
        typeof(CampaignEncounter), // a copy kept in a campaign: no user id (the adder is a nulled pointer); removed with its campaign (cascade)
        typeof(HeroSpellLoadout), // spell names per hero, no user id; removed with its hero (cascade)
        typeof(HeroState), // counts per hero, no user id; removed with its hero (cascade)
        typeof(CampaignMap), // no user id (the adder is a nulled pointer); removed with its library map or campaign (cascade)
        typeof(CampaignSession), // the starter is a nulled pointer (CreatedByUserId); sessions stay and go with their campaign (cascade)
        typeof(CampaignSessionEncounter), // no user id; removed with its session or campaign encounter (cascade)
        typeof(CampaignSessionHero), // no user id; removed with its hero or session (cascade)
        typeof(CampaignStoryPaste), // the hash of a story's text, no user id; removed with its campaign (cascade)
        typeof(CampaignStash), // the party's coins, no user id; removed with its campaign (cascade)
        typeof(CampaignStashItem), // the party's items, no user id; removed with its campaign (cascade)
        typeof(CosmereEncounter), typeof(CosmereFight), typeof(CosmereScene), // no user id; removed with their campaign (cascade)
    };

    /// <summary>
    /// Purges one soft-deleted user whose purge date has passed. False (nothing deleted anywhere) when the user is
    /// unknown, not Deleted, not yet due, or the Keycloak delete failed (they stay Deleted locally and the next run retries).
    /// </summary>
    public async Task<bool> PurgeAsync(long userId, CancellationToken ct)
    {
        // Background work with no signed-in user: row-level security lets only system mode reach every user's rows.
        using var system = session.EnterSystemMode("user-purge");
        var belonged = new Belonging([], []);
        var archivedCampaigns = new List<long>();
        var deletedCampaigns = new List<long>();
        var mapCampaigns = new List<long>();
        await using var db = await dbf.CreateDbContextAsync(ct);
        var strategy = db.Database.CreateExecutionStrategy();
        var purged = await strategy.ExecuteAsync(async () =>
        {
            belonged = new Belonging([], []);
            archivedCampaigns.Clear();
            deletedCampaigns.Clear();
            mapCampaigns.Clear();
            await using var tx = await db.Database.BeginTransactionAsync(ct);
            var now = clock.GetUtcNow();
            var deleted = nameof(UserStatus.Deleted);

            // Row lock + re-check: a concurrent restore waits here, and a user restored (or not yet due) is skipped.
            var locked = await db.Users.FromSql(
                    $"""SELECT * FROM "Users" WHERE "Id" = {userId} AND "Status" = {deleted} AND "PurgeAfter" <= {now} FOR UPDATE""")
                .AsNoTracking()
                .ToListAsync(ct);
            if (locked.Count == 0) return false;
            var subject = locked[0].KeycloakSubject;

            // The user is due: read the campaigns (and who is invited to them) before anything is deleted, because afterwards
            // the membership rows are gone. Only now, so a user who is not due costs no extra query.
            belonged = await ReadBelongingAsync(userId, ct);

            // Keycloak first: if the account lingered after the local rows were gone it could sign in afresh.
            // The delete is idempotent (404 = success), so a strategy retry is safe.
            if (subject is not null)
            {
                try
                {
                    await keycloak.DeleteUserAsync(subject, ct);
                }
                catch (Exception ex) when (ex is not OperationCanceledException)
                {
                    log.LogError(ex,
                        "Purge of user {UserId} aborted: deleting Keycloak account {KeycloakSubject} failed; will retry next run",
                        userId, subject);
                    return false;
                }
            }

            // Campaign heroes leave fights and other members' Bastions first, so campaigns that outlive the user stay consistent.
            await db.Database.ExecuteSqlAsync($"SELECT app_purge_release_heroes({userId})", ct);

            await db.ChatTurns.Where(t => t.UserId == userId).ExecuteDeleteAsync(ct);
            await db.ChatNotes.Where(n => n.UserId == userId).ExecuteDeleteAsync(ct);
            // Saved encounters go; the copies kept in campaigns stay (their link to the source is cleared).
            await db.SavedEncounters.Where(x => x.UserId == userId).ExecuteDeleteAsync(ct);
            await db.CampaignEncounters.Where(x => x.AddedByUserId == userId)
                .ExecuteUpdateAsync(s => s.SetProperty(x => x.AddedByUserId, (long?)null), ct);
            // Notes are private to their writer, so all of them go; log lines and history entries stay in campaigns that outlive the user.
            await db.Notes.Where(n => n.UserId == userId).ExecuteDeleteAsync(ct);
            await db.CampaignHistoryEntries.Where(x => x.CreatedByUserId == userId)
                .ExecuteUpdateAsync(s => s.SetProperty(x => x.CreatedByUserId, (long?)null), ct);

            // Their library goes, and with it the maps in every campaign; those campaigns are read first, to tell them.
            mapCampaigns.AddRange(await db.CampaignMaps
                .Where(l => db.LibraryMaps.Any(m => m.Id == l.MapId && m.UserId == userId))
                .Select(l => l.CampaignId).Distinct().ToListAsync(ct));
            await db.LibraryMaps.Where(m => m.UserId == userId).ExecuteDeleteAsync(ct);

            // Each campaign the user owns: archived while other members remain, deleted when nobody else is in it.
            var owned = await db.Campaigns.Where(c => c.UserId == userId).Select(c => c.Id).ToListAsync(ct);
            foreach (var campaignId in owned)
            {
                var hasOthers = await db.CampaignMembers.AnyAsync(m =>
                    m.CampaignId == campaignId && m.UserId != userId && m.Status == MembershipStatus.Accepted, ct);
                if (hasOthers)
                {
                    await db.Campaigns.Where(c => c.Id == campaignId && c.ArchivedAt == null)
                        .ExecuteUpdateAsync(s => s.SetProperty(c => c.ArchivedAt, now.UtcDateTime), ct);
                    archivedCampaigns.Add(campaignId);
                }
                else
                {
                    await db.Database.SqlQuery<bool>($"SELECT app_delete_campaign({campaignId}) AS \"Value\"").SingleAsync(ct);
                    deletedCampaigns.Add(campaignId);
                }
            }

            // Whatever of the user's is left in a campaign that stays (the shared notes and log lines remain, labelled "former member").
            // Fights in the user's own campaigns go with the user. A fight the user started in someone else's campaign
            // belongs to that campaign: it stays and its UserId moves to the campaign's Owner.
            await db.Combatants.Where(x => db.Combats.Any(c => c.Id == x.CombatId && c.UserId == userId
                    && db.Campaigns.Any(k => k.Id == c.CampaignId && k.UserId == userId)))
                .ExecuteDeleteAsync(ct);
            await db.Combats.Where(c => c.UserId == userId && db.Campaigns.Any(k => k.Id == c.CampaignId && k.UserId == userId))
                .ExecuteDeleteAsync(ct);
            await db.Combats.Where(c => c.UserId == userId && db.Campaigns.Any(k => k.Id == c.CampaignId))
                .ExecuteUpdateAsync(s => s.SetProperty(
                    c => c.UserId, c => db.Campaigns.Where(k => k.Id == c.CampaignId).Select(k => k.UserId).First()), ct);
            // Turns and hero links cascade from the Bastion row.
            await db.Bastions.Where(b => b.UserId == userId).ExecuteDeleteAsync(ct);
            await db.HeroSnapshots.Where(s => db.Heroes.Any(h => h.Id == s.HeroId && h.UserId == userId))
                .ExecuteDeleteAsync(ct);
            await db.HeroesOfAnyGame.Where(h => h.UserId == userId).ExecuteDeleteAsync(ct);
            // The user's memberships, except the Owner row of an archived campaign (kept so it stays in step with Campaign.UserId).
            await db.CampaignMembers
                .Where(m => m.UserId == userId
                    && !(m.Role == CampaignRole.Owner
                        && db.Campaigns.Any(c => c.Id == m.CampaignId && c.UserId == userId && c.ArchivedAt != null)))
                .ExecuteDeleteAsync(ct);
            // MCP keys and reading positions cascade from the user row.
            var removed = await db.Users.Where(u => u.Id == userId).ExecuteDeleteAsync(ct);
            if (removed != 1) throw new InvalidOperationException($"Purge of user {userId} removed {removed} user rows");
            await tx.CommitAsync(ct);
            return true;
        });

        if (purged)
        {
            status.Evict(userId);
            log.LogInformation("Purged user {UserId}", userId);
            AnnouncePurge(belonged, archivedCampaigns, deletedCampaigns);
            foreach (var campaignId in mapCampaigns) live?.CampaignChanged(campaignId, CampaignPart.Maps);
        }

        return purged;
    }

    /// <summary>The user's name left every campaign's member list and their heroes and Bastions went from it; a campaign that
    /// outlives its Owner is now archived, and one with nobody else in it is gone.</summary>
    private void AnnouncePurge(Belonging belonged, List<long> archived, List<long> deleted)
    {
        if (live is null) return;
        foreach (var campaignId in belonged.Campaigns.Union(archived).Union(deleted))
        {
            live.CampaignChanged(campaignId, CampaignPart.Members);
            live.CampaignChanged(campaignId, CampaignPart.Party);
            live.CampaignChanged(campaignId, CampaignPart.Bastions);
        }

        foreach (var campaignId in archived) live.CampaignChanged(campaignId, CampaignPart.Settings);
        foreach (var campaignId in deleted)
        {
            live.CampaignChanged(campaignId, CampaignPart.Deleted);
            // Their invite went with the campaign.
            foreach (var invitee in belonged.Invited.Where(i => i.CampaignId == campaignId).Select(i => i.UserId).Distinct())
                live.InvitesChanged(invitee);
        }
    }

    /// <summary>The campaigns a user belonged to, and who has a pending invite to each (those users, apart from the user).</summary>
    private sealed record Belonging(List<long> Campaigns, List<(long CampaignId, long UserId)> Invited);

    /// <summary>The campaigns the user is a member of or owns, with the other users invited to them (system mode, already
    /// entered by the caller). Empty when no announcer is set or the read fails: a lookup never fails the purge.</summary>
    private async Task<Belonging> ReadBelongingAsync(long userId, CancellationToken ct)
    {
        if (live is null) return new Belonging([], []);
        return await LiveLookup.BeforeWriteAsync(async () =>
        {
            await using var read = await dbf.CreateDbContextAsync(ct);
            var member = await read.CampaignMembers.AsNoTracking().Where(m => m.UserId == userId).Select(m => m.CampaignId).ToListAsync(ct);
            var owned = await read.Campaigns.AsNoTracking().Where(c => c.UserId == userId).Select(c => c.Id).ToListAsync(ct);
            var campaigns = member.Union(owned).ToList();
            var invited = await read.CampaignMembers.AsNoTracking()
                .Where(m => campaigns.Contains(m.CampaignId) && m.Status == MembershipStatus.Invited && m.UserId != userId)
                .Select(m => new { m.CampaignId, m.UserId })
                .ToListAsync(ct);
            return new Belonging(campaigns, invited.Select(i => (i.CampaignId, i.UserId)).ToList());
        }, new Belonging([], []), live, "the campaigns of a user");
    }

    /// <summary>
    /// Daily cleanup: deletes every archived campaign that has no accepted member besides its Owner row, through
    /// <c>app_delete_campaign</c>. One failing campaign never stops the rest. Returns how many were deleted.
    /// </summary>
    public async Task<int> CleanupArchivedCampaignsAsync(CancellationToken ct)
    {
        using var system = session.EnterSystemMode("archived-campaign-cleanup");
        await using var db = await dbf.CreateDbContextAsync(ct);
        var ids = await db.Campaigns.AsNoTracking()
            .Where(c => c.ArchivedAt != null
                && !db.CampaignMembers.Any(m =>
                    m.CampaignId == c.Id && m.Status == MembershipStatus.Accepted && m.Role != CampaignRole.Owner))
            .Select(c => c.Id)
            .ToListAsync(ct);
        var deleted = 0;
        foreach (var id in ids)
        {
            try
            {
                // Read before the delete: afterwards the pending invites are gone with the campaign.
                List<long> invitees = live is null
                    ? []
                    : await LiveLookup.BeforeWriteAsync(
                        async () => await db.CampaignMembers.AsNoTracking()
                            .Where(m => m.CampaignId == id && m.Status == MembershipStatus.Invited)
                            .Select(m => m.UserId)
                            .ToListAsync(ct),
                        new List<long>(), live, "the pending invitees of a campaign");
                if (await db.Database.SqlQuery<bool>($"SELECT app_delete_campaign({id}) AS \"Value\"").SingleAsync(ct))
                {
                    deleted++;
                    live?.CampaignChanged(id, CampaignPart.Deleted);
                    foreach (var invitee in invitees) live?.InvitesChanged(invitee);
                }
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                log.LogError(ex, "Cleanup of archived campaign {CampaignId} failed; continuing with the others", id);
            }
        }

        if (deleted > 0) log.LogInformation("Deleted {Count} archived campaigns with no members left", deleted);
        return deleted;
    }
}