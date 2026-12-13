using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Combat;
using DndMcpAICsharpFun.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;

namespace DndMcpAICsharpFun.Features.Auth.Admin;

/// <summary>
/// Removes everything a soft-deleted user owns, then their Keycloak account. The database part is one
/// transaction under the retrying execution strategy; the Keycloak delete happens only after it commits, and a
/// Keycloak failure is logged (with the subject, for manual cleanup) and not retried, because the user row is gone
/// and the next run will not find them again.
/// </summary>
public sealed class UserPurgeService(
    IDbContextFactory<AppDbContext> dbf,
    IKeycloakAdminClient keycloak,
    UserStatusCache status,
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
        // Removed through the FK cascade from the user row.
        typeof(McpApiKey),
        typeof(BookReadingPosition),
        // No UserId of their own: removed through their owner (combat, bastion or hero).
        typeof(Combatant),
        typeof(BastionTurn),
        typeof(BastionHero),
        typeof(HeroSnapshot),
    };

    /// <summary>Purges one soft-deleted user. False (nothing touched) when the id is unknown or not Deleted.</summary>
    public async Task<bool> PurgeAsync(long userId, CancellationToken ct)
    {
        string? subject;
        await using (var db = await dbf.CreateDbContextAsync(ct))
        {
            var user = await db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == userId, ct);
            if (user is null || user.Status != UserStatus.Deleted) return false;
            subject = user.KeycloakSubject;
        }

        await using (var db = await dbf.CreateDbContextAsync(ct))
        {
            var strategy = db.Database.CreateExecutionStrategy();
            await strategy.ExecuteAsync(async () =>
            {
                await using var tx = await db.Database.BeginTransactionAsync(ct);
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
                await db.Campaigns.Where(c => c.UserId == userId).ExecuteDeleteAsync(ct);
                // MCP keys and reading positions cascade from the user row.
                await db.Users.Where(u => u.Id == userId && u.Status == UserStatus.Deleted).ExecuteDeleteAsync(ct);
                await tx.CommitAsync(ct);
            });
        }

        status.Evict(userId);
        log.LogInformation("Purged user {UserId}", userId);

        if (subject is not null)
        {
            try
            {
                await keycloak.DeleteUserAsync(subject, ct);
            }
            catch (KeycloakAdminException ex)
            {
                log.LogError(ex,
                    "User {UserId} was purged but the Keycloak account {KeycloakSubject} was not deleted; remove it by hand",
                    userId, subject);
            }
        }

        return true;
    }
}