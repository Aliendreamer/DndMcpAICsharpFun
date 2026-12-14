using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Combat;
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
    ILogger<UserPurgeService> log)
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
        typeof(Hero),
        typeof(Campaign),
        typeof(CampaignMember),
        typeof(User),
        // Removed through the FK cascade from the user row.
        typeof(McpApiKey),
        typeof(BookReadingPosition),
        // No UserId of their own: removed through their owner (combat, bastion or hero).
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
        typeof(Bm25TermStat), // retrieval corpus statistics
        typeof(Bm25CorpusStat), // retrieval corpus statistics
        typeof(Bm25BookStat), // retrieval per-book statistics
        typeof(PopularBuild), // shared build catalog
        typeof(SeededBuildSlug), // shared build catalog bookkeeping
        typeof(Eval.EvalRun), // admin eval history (StartedByUserId is only an audit pointer, no personal data)
        typeof(Eval.EvalCaseResult), // rows of an eval run
    };

    /// <summary>
    /// Purges one soft-deleted user whose purge date has passed. False (nothing deleted anywhere) when the user is
    /// unknown, not Deleted, not yet due, or the Keycloak delete failed (they stay Deleted locally and the next run retries).
    /// </summary>
    public async Task<bool> PurgeAsync(long userId, CancellationToken ct)
    {
        // Background work with no signed-in user: row-level security lets only system mode reach every user's rows.
        using var system = session.EnterSystemMode("user-purge");
        await using var db = await dbf.CreateDbContextAsync(ct);
        var strategy = db.Database.CreateExecutionStrategy();
        var purged = await strategy.ExecuteAsync(async () =>
        {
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

            await db.ChatTurns.Where(t => t.UserId == userId).ExecuteDeleteAsync(ct);
            await db.ChatNotes.Where(n => n.UserId == userId).ExecuteDeleteAsync(ct);
            await db.Notes.Where(n => n.UserId == userId).ExecuteDeleteAsync(ct);
            await db.CampaignLogEntries.Where(x => x.UserId == userId).ExecuteDeleteAsync(ct);
            await db.Combatants.Where(x => db.Combats.Any(c => c.Id == x.CombatId && c.UserId == userId))
                .ExecuteDeleteAsync(ct);
            await db.Combats.Where(c => c.UserId == userId).ExecuteDeleteAsync(ct);
            // Turns and hero links cascade from the Bastion row.
            await db.Bastions.Where(b => b.UserId == userId).ExecuteDeleteAsync(ct);
            await db.HeroSnapshots.Where(s => db.Heroes.Any(h => h.Id == s.HeroId && h.UserId == userId))
                .ExecuteDeleteAsync(ct);
            await db.Heroes.Where(h => h.UserId == userId).ExecuteDeleteAsync(ct);
            // The user's memberships in other people's campaigns (their own campaigns' rows cascade below).
            await db.CampaignMembers.Where(m => m.UserId == userId).ExecuteDeleteAsync(ct);
            await db.Campaigns.Where(c => c.UserId == userId).ExecuteDeleteAsync(ct);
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
        }

        return purged;
    }
}