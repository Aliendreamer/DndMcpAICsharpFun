using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;

namespace DndMcpAICsharpFun.Features.Campaigns;

public sealed class HeroRepository(IDbContextFactory<AppDbContext> dbf, TimeProvider time)
{
    public async Task<List<Hero>> GetByCampaignAsync(long campaignId)
    {
        await using var db = await dbf.CreateDbContextAsync();
        var heroes = await db.Heroes.AsNoTracking()
            .Where(h => h.CampaignId == campaignId)
            .OrderBy(h => h.CreatedAt)
            .ToListAsync();
        await AttachLatestSnapshotsAsync(db, heroes);
        return heroes;
    }

    public async Task<List<HeroWithCampaign>> GetAllByUserAsync(long userId)
    {
        await using var db = await dbf.CreateDbContextAsync();
        var rows = await (from h in db.Heroes.AsNoTracking()
                          join c in db.Campaigns.AsNoTracking() on h.CampaignId equals c.Id into cs
                          from c in cs.DefaultIfEmpty()
                          where h.UserId == userId
                          orderby c.Name, h.Name
                          select new { Hero = h, CampaignName = c.Name, CampaignEdition = (DndVersion?)c.Edition }).ToListAsync();
        var heroes = rows.Select(r => r.Hero).ToList();
        await AttachLatestSnapshotsAsync(db, heroes);
        return rows.Select(r => new HeroWithCampaign(r.Hero, r.CampaignName, r.CampaignEdition ?? r.Hero.PracticeEdition)).ToList();
    }

    public async Task<Hero?> GetByIdAsync(long id)
    {
        await using var db = await dbf.CreateDbContextAsync();
        var hero = await db.Heroes.AsNoTracking().FirstOrDefaultAsync(h => h.Id == id);
        if (hero is null) return null;
        hero.LatestSnapshot = await LatestSnapshotAsync(db, hero.Id);
        return hero;
    }

    /// <summary>The snapshots of a hero owned by <paramref name="userId"/>; empty for another user's hero.</summary>
    public async Task<List<HeroSnapshotMeta>> GetSnapshotsAsync(long userId, long heroId)
    {
        await using var db = await dbf.CreateDbContextAsync();
        return await db.HeroSnapshots.AsNoTracking()
            .Where(s => s.HeroId == heroId && db.Heroes.Any(h => h.Id == heroId && h.UserId == userId))
            .OrderByDescending(s => s.CreatedAt)
            .Select(s => new HeroSnapshotMeta(s.Id, s.HeroId, s.SessionNumber, s.SessionLabel, s.Level, s.CreatedAt))
            .ToListAsync();
    }

    public async Task<HeroSnapshot?> GetSnapshotAsync(long snapshotId)
    {
        await using var db = await dbf.CreateDbContextAsync();
        return await db.HeroSnapshots.AsNoTracking().FirstOrDefaultAsync(s => s.Id == snapshotId);
    }

    /// <summary>Loads a snapshot only if its hero is owned by <paramref name="userId"/>;
    /// returns null otherwise (used to enforce per-user access to character-scoped resolution).</summary>
    public async Task<HeroSnapshot?> GetSnapshotForUserAsync(long snapshotId, long userId)
    {
        await using var db = await dbf.CreateDbContextAsync();
        return await (
            from s in db.HeroSnapshots.AsNoTracking()
            join h in db.Heroes.AsNoTracking() on s.HeroId equals h.Id
            where s.Id == snapshotId && h.UserId == userId
            select s).FirstOrDefaultAsync();
    }

    /// <summary>Like <see cref="GetSnapshotForUserAsync"/>, plus the owning campaign's edition.</summary>
    public async Task<(HeroSnapshot Snapshot, DndVersion Edition)?> GetSnapshotWithEditionForUserAsync(long snapshotId, long userId)
    {
        await using var db = await dbf.CreateDbContextAsync();
        var row = await (
            from s in db.HeroSnapshots.AsNoTracking()
            join h in db.Heroes.AsNoTracking() on s.HeroId equals h.Id
            join c in db.Campaigns.AsNoTracking() on h.CampaignId equals c.Id into cs
            from c in cs.DefaultIfEmpty()
            where s.Id == snapshotId && h.UserId == userId
            select new { Snapshot = s, CampaignEdition = (DndVersion?)c.Edition, h.PracticeEdition }).FirstOrDefaultAsync();
        if (row is null) return null;
        var edition = row.CampaignEdition ?? row.PracticeEdition;
        return edition is null ? null : (row.Snapshot, edition.Value);
    }

    public async Task<long> CreateAsync(long campaignId, string name)
    {
        await using var db = await dbf.CreateDbContextAsync();
        var ownerId = await db.Campaigns.AsNoTracking()
            .Where(c => c.Id == campaignId).Select(c => c.UserId).SingleAsync();
        var hero = new Hero(0, campaignId, name, time.GetUtcNow().UtcDateTime) { UserId = ownerId };
        db.Heroes.Add(hero);
        await db.SaveChangesAsync();
        db.HeroSnapshots.Add(new HeroSnapshot(0, hero.Id, 0, "Created", 0, time.GetUtcNow().UtcDateTime, new CharacterSheet()));
        await db.SaveChangesAsync();
        return hero.Id;
    }

    /// <summary>Creates a hero with no campaign, owned by <paramref name="userId"/>, plus its first snapshot.</summary>
    public async Task<long> CreatePracticeAsync(
        long userId, string name, DndVersion edition, CharacterSheet sheet, string snapshotLabel = "Created", int? buildId = null)
    {
        await using var db = await dbf.CreateDbContextAsync();
        var now = time.GetUtcNow().UtcDateTime;
        var hero = new Hero(0, null, name, now) { UserId = userId, PracticeEdition = edition, BuildId = buildId };
        db.Heroes.Add(hero);
        await db.SaveChangesAsync();
        db.HeroSnapshots.Add(new HeroSnapshot(0, hero.Id, 0, snapshotLabel, sheet.Level, now, sheet));
        await db.SaveChangesAsync();
        return hero.Id;
    }

    /// <summary>Links (or, with null, unlinks) the hero's followed build; false when the hero is not owned by
    /// <paramref name="userId"/>.</summary>
    public async Task<bool> SetBuildAsync(long heroId, long userId, int? buildId)
    {
        await using var db = await dbf.CreateDbContextAsync();
        var rows = await db.Heroes
            .Where(h => h.Id == heroId && h.UserId == userId)
            .ExecuteUpdateAsync(u => u.SetProperty(h => h.BuildId, buildId));
        return rows == 1;
    }

    /// <summary>The hero plus its effective edition (campaign's, else the practice edition), only if owned by
    /// <paramref name="userId"/>; null otherwise.</summary>
    public async Task<(Hero Hero, DndVersion Edition)?> GetForUserAsync(long heroId, long userId)
    {
        await using var db = await dbf.CreateDbContextAsync();
        var row = await (from h in db.Heroes.AsNoTracking()
                         join c in db.Campaigns.AsNoTracking() on h.CampaignId equals c.Id into cs
                         from c in cs.DefaultIfEmpty()
                         where h.Id == heroId && h.UserId == userId
                         select new { Hero = h, CampaignEdition = (DndVersion?)c.Edition }).FirstOrDefaultAsync();
        if (row is null) return null;
        var edition = row.CampaignEdition ?? row.Hero.PracticeEdition;
        if (edition is null) return null;
        row.Hero.LatestSnapshot = await LatestSnapshotAsync(db, row.Hero.Id);
        return (row.Hero, edition.Value);
    }

    /// <summary>Moves a practice hero into one of the user's campaigns of the same edition.</summary>
    public async Task<MoveResult> MoveToCampaignAsync(long heroId, long campaignId, long userId)
    {
        await using var db = await dbf.CreateDbContextAsync();
        var hero = await db.Heroes.FirstOrDefaultAsync(h => h.Id == heroId && h.UserId == userId);
        if (hero is null) return MoveResult.NotFound;
        if (hero.CampaignId is not null) return MoveResult.AlreadyInCampaign;
        var campaign = await db.Campaigns.AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == campaignId && c.UserId == userId);
        if (campaign is null) return MoveResult.NotFound;
        if (campaign.Edition != hero.PracticeEdition) return MoveResult.EditionMismatch;
        var rows = await db.Heroes
            .Where(h => h.Id == heroId && h.UserId == userId && h.CampaignId == null)
            .ExecuteUpdateAsync(u => u
                .SetProperty(h => h.CampaignId, campaignId)
                .SetProperty(h => h.PracticeEdition, (DndVersion?)null));
        if (rows == 1) return MoveResult.Moved;
        var stillThere = await db.Heroes.AsNoTracking().AnyAsync(h => h.Id == heroId && h.UserId == userId);
        return stillThere ? MoveResult.AlreadyInCampaign : MoveResult.NotFound;
    }

    /// <summary>Adds a snapshot to a hero owned by <paramref name="userId"/>; another user's hero id throws
    /// <see cref="UnauthorizedAccessException"/> and saves nothing.</summary>
    public async Task SaveSnapshotAsync(long userId, long heroId, int sessionNumber, string sessionLabel, CharacterSheet sheet)
    {
        await using var db = await dbf.CreateDbContextAsync();
        if (!await db.Heroes.AsNoTracking().AnyAsync(h => h.Id == heroId && h.UserId == userId))
            throw new UnauthorizedAccessException("Hero not found");
        db.HeroSnapshots.Add(new HeroSnapshot(0, heroId, sessionNumber, sessionLabel, sheet.Level, time.GetUtcNow().UtcDateTime, sheet));
        await db.SaveChangesAsync();
    }

    /// <summary>Deletes a hero (and its snapshots) only if it is owned by
    /// <paramref name="userId"/> — mirrors <see cref="CampaignRepository.DeleteAsync"/>'s ownership
    /// scoping so this method is safe to wire up to a future "delete hero" endpoint (audit P3: this
    /// used to take a bare hero id with no ownership check).</summary>
    public async Task DeleteAsync(long id, long userId)
    {
        await using var db = await dbf.CreateDbContextAsync();
        var owned = await db.Heroes.AnyAsync(h => h.Id == id && h.UserId == userId);
        if (!owned) return;
        // Wrap the multi-statement delete in the retrying execution strategy: the context is configured
        // with EnableRetryOnFailure, which forbids a raw user-initiated BeginTransactionAsync.
        var strategy = db.Database.CreateExecutionStrategy();
        await strategy.ExecuteAsync(async () =>
        {
            await using var tx = await db.Database.BeginTransactionAsync();
            await db.HeroSnapshots.Where(s => s.HeroId == id).ExecuteDeleteAsync();
            await db.Heroes.Where(h => h.Id == id).ExecuteDeleteAsync();
            await tx.CommitAsync();
        });
    }

    private static Task<HeroSnapshot?> LatestSnapshotAsync(AppDbContext db, long heroId) =>
        db.HeroSnapshots.AsNoTracking()
            .Where(s => s.HeroId == heroId)
            .OrderByDescending(s => s.CreatedAt)
            .FirstOrDefaultAsync();

    // Load every hero's latest snapshot in ONE query instead of one query per hero (NET-02).
    private static async Task AttachLatestSnapshotsAsync(AppDbContext db, IReadOnlyCollection<Hero> heroes)
    {
        if (heroes.Count == 0) return;
        var heroIds = heroes.Select(h => h.Id).ToList();
        var latest = await db.HeroSnapshots.AsNoTracking()
            .Where(s => heroIds.Contains(s.HeroId))
            .GroupBy(s => s.HeroId)
            .Select(g => g.OrderByDescending(s => s.CreatedAt).First())
            .ToListAsync();
        var byHero = latest.ToDictionary(s => s.HeroId);
        foreach (var h in heroes)
            h.LatestSnapshot = byHero.GetValueOrDefault(h.Id);
    }
}

public enum MoveResult { Moved, NotFound, EditionMismatch, AlreadyInCampaign }
