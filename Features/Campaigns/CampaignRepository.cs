using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Retrieval;
using DndMcpAICsharpFun.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;

namespace DndMcpAICsharpFun.Features.Campaigns;




public sealed class CampaignRepository(IDbContextFactory<AppDbContext> dbf, TimeProvider time)
{
    public async Task<List<CampaignSummary>> GetAllAsync(long userId)
    {
        await using var db = await dbf.CreateDbContextAsync();
        return await db.Campaigns.AsNoTracking()
            .Where(c => c.UserId == userId)
            .OrderByDescending(c => c.CreatedAt)
            .Select(c => new CampaignSummary(
                c.Id, c.UserId, c.Name, c.Description, c.CreatedAt,
                db.Heroes.Count(h => h.CampaignId == c.Id)))
            .ToListAsync();
    }

    /// <summary>The user's campaigns of one edition, in one query.</summary>
    public async Task<List<CampaignSummary>> GetByEditionAsync(long userId, DndVersion edition)
    {
        await using var db = await dbf.CreateDbContextAsync();
        return await db.Campaigns.AsNoTracking()
            .Where(c => c.UserId == userId && c.Edition == edition)
            .OrderByDescending(c => c.CreatedAt)
            .Select(c => new CampaignSummary(
                c.Id, c.UserId, c.Name, c.Description, c.CreatedAt,
                db.Heroes.Count(h => h.CampaignId == c.Id)))
            .ToListAsync();
    }

    public async Task<Campaign?> GetByIdAsync(long id, long userId)
    {
        await using var db = await dbf.CreateDbContextAsync();
        return await db.Campaigns.AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id && c.UserId == userId);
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

        await using var db = await dbf.CreateDbContextAsync();
        var now = time.GetUtcNow().UtcDateTime;
        var campaign = new Campaign(0, userId, name, description, now, setting, edition, books);
        // Campaign and its Owner membership land together; the retrying strategy forbids a bare transaction.
        var strategy = db.Database.CreateExecutionStrategy();
        await strategy.ExecuteAsync(async () =>
        {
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
        });
        return campaign.Id;
    }

    public async Task SetBooksAsync(long id, long userId, DndVersion edition, IReadOnlyList<string> allowedBookKeys)
    {
        ValidateEdition(edition);
        ValidateBookKeys(allowedBookKeys);

        await using var db = await dbf.CreateDbContextAsync();
        await db.Campaigns.Where(c => c.Id == id && c.UserId == userId)
            .ExecuteUpdateAsync(s => s
                .SetProperty(c => c.Edition, edition)
                .SetProperty(c => c.UsesBastions, c => edition == DndVersion.Edition2024 && c.UsesBastions)
                .SetProperty(c => c.AllowedBookKeys, allowedBookKeys));
    }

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

    public async Task SetSettingAsync(long id, long userId, string? setting)
    {
        await using var db = await dbf.CreateDbContextAsync();
        await db.Campaigns.Where(c => c.Id == id && c.UserId == userId)
            .ExecuteUpdateAsync(s => s.SetProperty(c => c.Setting, setting));
    }

    /// <summary>Ticks or clears "this campaign uses Bastions". Only the user's own 2024 campaign can be changed; false
    /// (nothing written) for a 2014 campaign, another user's campaign or an unknown id.</summary>
    public async Task<bool> SetUsesBastionsAsync(long id, long userId, bool uses)
    {
        await using var db = await dbf.CreateDbContextAsync();
        var changed = await db.Campaigns
            .Where(c => c.Id == id && c.UserId == userId && c.Edition == DndVersion.Edition2024)
            .ExecuteUpdateAsync(s => s.SetProperty(c => c.UsesBastions, uses));
        return changed > 0;
    }

    public async Task DeleteAsync(long id, long userId)
    {
        await using var db = await dbf.CreateDbContextAsync();
        var owned = await db.Campaigns.AnyAsync(c => c.Id == id && c.UserId == userId);
        if (!owned) return;
        // Wrap the multi-statement delete in the retrying execution strategy: the context is configured
        // with EnableRetryOnFailure, which forbids a raw user-initiated BeginTransactionAsync.
        var strategy = db.Database.CreateExecutionStrategy();
        await strategy.ExecuteAsync(async () =>
        {
            await using var tx = await db.Database.BeginTransactionAsync();
            var heroIds = await db.Heroes.Where(h => h.CampaignId == id).Select(h => h.Id).ToListAsync();
            await db.HeroSnapshots.Where(s => heroIds.Contains(s.HeroId)).ExecuteDeleteAsync();
            await db.Heroes.Where(h => h.CampaignId == id).ExecuteDeleteAsync();
            await db.Notes.Where(n => n.CampaignId == id).ExecuteDeleteAsync();
            await db.CampaignLogEntries.Where(x => x.CampaignId == id).ExecuteDeleteAsync();
            await db.ChatTurns.Where(t => t.CampaignId == id).ExecuteDeleteAsync();
            var combatIds = await db.Combats.Where(c => c.CampaignId == id).Select(c => c.Id).ToListAsync();
            await db.Combatants.Where(x => combatIds.Contains(x.CombatId)).ExecuteDeleteAsync();
            await db.Combats.Where(c => c.CampaignId == id).ExecuteDeleteAsync();
            await db.Campaigns.Where(c => c.Id == id && c.UserId == userId).ExecuteDeleteAsync();
            await tx.CommitAsync();
        });
    }
}