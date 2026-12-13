using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;

namespace DndMcpAICsharpFun.Features.Bastions;

/// <summary>Persists Bastions, their hero links and turn log; every read and write is scoped by the owning user.
/// Another user's id behaves as not found.</summary>
public sealed class BastionRepository(IDbContextFactory<AppDbContext> dbf, TimeProvider time)
{
    public async Task<Bastion> CreateAsync(long userId, string name, int funLevel = 0)
    {
        await using var db = await dbf.CreateDbContextAsync();
        var bastion = new Bastion { UserId = userId, Name = name, FunLevel = funLevel, CreatedAt = time.GetUtcNow().UtcDateTime };
        db.Bastions.Add(bastion);
        await db.SaveChangesAsync();
        return bastion;
    }

    public async Task<List<Bastion>> ListAsync(long userId)
    {
        await using var db = await dbf.CreateDbContextAsync();
        var list = await db.Bastions.AsNoTracking()
            .Where(b => b.UserId == userId)
            .OrderBy(b => b.Name).ThenBy(b => b.Id)
            .ToListAsync();
        await DropOrphanPicksAsync(db, list);
        return list;
    }

    public async Task<Bastion?> GetAsync(long id, long userId)
    {
        await using var db = await dbf.CreateDbContextAsync();
        var bastion = await db.Bastions.AsNoTracking().FirstOrDefaultAsync(b => b.Id == id && b.UserId == userId);
        if (bastion is not null) await DropOrphanPicksAsync(db, [bastion]);
        return bastion;
    }

    /// <summary>The heroes linked to a Bastion (ids), empty when the Bastion is not the user's.</summary>
    public async Task<List<long>> ListHeroIdsAsync(long id, long userId)
    {
        await using var db = await dbf.CreateDbContextAsync();
        return await db.BastionHeroes.AsNoTracking()
            .Where(l => l.BastionId == id && db.Bastions.Any(b => b.Id == id && b.UserId == userId))
            .Select(l => l.HeroId).OrderBy(h => h).ToListAsync();
    }

    /// <summary>Saves the editable fields (name, fun level/ticks, turn length, day, layout, stores, gold). The campaign is
    /// changed only through <see cref="SetCampaignAsync"/>. False when the Bastion is not the user's.</summary>
    public async Task<bool> SaveAsync(Bastion bastion, long userId)
    {
        await using var db = await dbf.CreateDbContextAsync();
        var row = await db.Bastions.FirstOrDefaultAsync(b => b.Id == bastion.Id && b.UserId == userId);
        if (row is null) return false;
        row.Name = bastion.Name;
        row.FunLevel = bastion.FunLevel;
        row.FunTicks = bastion.FunTicks;
        row.TurnDays = bastion.TurnDays;
        row.Day = bastion.Day;
        row.Layout = bastion.Layout;
        row.Stores = bastion.Stores;
        row.StoreGold = bastion.StoreGold;
        row.History = bastion.History;
        await db.SaveChangesAsync();
        return true;
    }

    /// <summary>Deletes the Bastion with its links and turns (FK cascade). Heroes and campaigns stay.</summary>
    public async Task DeleteAsync(long id, long userId)
    {
        await using var db = await dbf.CreateDbContextAsync();
        await db.Bastions.Where(b => b.Id == id && b.UserId == userId).ExecuteDeleteAsync();
    }

    public async Task<LinkResult> LinkHeroAsync(long id, long heroId, long userId)
    {
        await using var db = await dbf.CreateDbContextAsync();
        var bastion = await db.Bastions.AsNoTracking().FirstOrDefaultAsync(b => b.Id == id && b.UserId == userId);
        if (bastion is null) return LinkResult.NotFound;
        var row = await (from h in db.Heroes.AsNoTracking()
                         join c in db.Campaigns.AsNoTracking() on h.CampaignId equals c.Id into cs
                         from c in cs.DefaultIfEmpty()
                         where h.Id == heroId && h.UserId == userId
                         select new { h.CampaignId, CampaignEdition = (DndVersion?)c.Edition, h.PracticeEdition })
            .FirstOrDefaultAsync();
        if (row is null) return LinkResult.NotFound;
        if ((row.CampaignEdition ?? row.PracticeEdition) != DndVersion.Edition2024) return LinkResult.WrongEdition;
        if (bastion.CampaignId is not null && row.CampaignId != bastion.CampaignId) return LinkResult.OtherCampaign;
        if (await db.BastionHeroes.AnyAsync(l => l.BastionId == id && l.HeroId == heroId)) return LinkResult.Ok;
        db.BastionHeroes.Add(new BastionHero(id, heroId));
        await db.SaveChangesAsync();
        return LinkResult.Ok;
    }

    /// <summary>Removes the link and that hero's special facility picks; the turn log is untouched.</summary>
    public async Task UnlinkHeroAsync(long id, long heroId, long userId)
    {
        await using var db = await dbf.CreateDbContextAsync();
        var bastion = await db.Bastions.FirstOrDefaultAsync(b => b.Id == id && b.UserId == userId);
        if (bastion is null) return;
        await db.BastionHeroes.Where(l => l.BastionId == id && l.HeroId == heroId).ExecuteDeleteAsync();
        bastion.Layout = new BastionLayout
        {
            Special = bastion.Layout.Special.Where(p => p.HeroId != heroId).ToList(),
            Basic = bastion.Layout.Basic,
            Pending = bastion.Layout.Pending,
        };
        await db.SaveChangesAsync();
    }

    /// <summary>Sets or clears (null) the Bastion's campaign. The campaign must be the user's 2024 campaign and every
    /// linked hero must belong to it.</summary>
    public async Task<LinkResult> SetCampaignAsync(long id, long? campaignId, long userId)
    {
        await using var db = await dbf.CreateDbContextAsync();
        var bastion = await db.Bastions.FirstOrDefaultAsync(b => b.Id == id && b.UserId == userId);
        if (bastion is null) return LinkResult.NotFound;
        if (campaignId is not null)
        {
            var campaign = await db.Campaigns.AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == campaignId && c.UserId == userId);
            if (campaign is null) return LinkResult.NotFound;
            if (campaign.Edition != DndVersion.Edition2024) return LinkResult.WrongEdition;
            var foreign = await (from l in db.BastionHeroes.AsNoTracking()
                                 join h in db.Heroes.AsNoTracking() on l.HeroId equals h.Id
                                 where l.BastionId == id && h.CampaignId != campaignId
                                 select l.HeroId).AnyAsync();
            if (foreign) return LinkResult.OtherCampaign;
        }
        bastion.CampaignId = campaignId;
        await db.SaveChangesAsync();
        return LinkResult.Ok;
    }

    /// <summary>Appends a turn to the Bastion's log; null when the Bastion is not the user's.</summary>
    public async Task<BastionTurn?> AddTurnAsync(long id, BastionTurn turn, long userId)
    {
        await using var db = await dbf.CreateDbContextAsync();
        if (!await db.Bastions.AsNoTracking().AnyAsync(b => b.Id == id && b.UserId == userId)) return null;
        turn.Id = 0;
        turn.BastionId = id;
        turn.CreatedAt = time.GetUtcNow().UtcDateTime;
        db.BastionTurns.Add(turn);
        await db.SaveChangesAsync();
        return turn;
    }

    /// <summary>Saves a finished turn and the Bastion's new state (day, layout, stores, gold, history) in one
    /// transaction. Returns an error string (null on success); a turn number that is already taken, because another
    /// turn was saved meanwhile, comes back as an error and nothing is changed.</summary>
    public async Task<string?> SaveTurnAsync(Bastion bastion, BastionTurn turn, long userId, int expectedDay)
    {
        await using var db = await dbf.CreateDbContextAsync();
        // The production context retries on failure, which forbids a bare user transaction: run it in the strategy and
        // read everything inside, so a retry starts clean.
        var strategy = db.Database.CreateExecutionStrategy();
        return await strategy.ExecuteAsync<string?>(async () =>
        {
            db.ChangeTracker.Clear();
            await using var tx = await db.Database.BeginTransactionAsync();
            var row = await LockAsync(db, bastion.Id, userId);
            if (row is null) return "Bastion not found.";
            if (row.Day != expectedDay) return StaleMessage;
            row.Day = bastion.Day;
            row.Layout = bastion.Layout;
            row.Stores = bastion.Stores;
            row.StoreGold = bastion.StoreGold;
            row.History = bastion.History;
            turn.Id = 0;
            turn.BastionId = bastion.Id;
            turn.CreatedAt = time.GetUtcNow().UtcDateTime;
            db.BastionTurns.Add(turn);
            try
            {
                await db.SaveChangesAsync();
                await tx.CommitAsync();
            }
            catch (DbUpdateException ex) when (ex.InnerException is Npgsql.PostgresException { SqlState: "23505" })
            {
                return StaleMessage;
            }
            return null;
        });
    }

    public const string StaleMessage = "This Bastion changed in another tab. Reload and try again.";

    /// <summary>The highest turn number of the Bastion's log (0 when none or not the user's); reads one number, not the turns.</summary>
    public async Task<int> LastTurnNumberAsync(long id, long userId)
    {
        await using var db = await dbf.CreateDbContextAsync();
        return await db.BastionTurns.AsNoTracking()
            .Where(t => t.BastionId == id && db.Bastions.Any(b => b.Id == id && b.UserId == userId))
            .MaxAsync(t => (int?)t.Number) ?? 0;
    }

    /// <summary>The turn log, newest turn first; empty for another user's Bastion.</summary>
    public async Task<List<BastionTurn>> ListTurnsAsync(long id, long userId)
    {
        await using var db = await dbf.CreateDbContextAsync();
        return await db.BastionTurns.AsNoTracking()
            .Where(t => t.BastionId == id && db.Bastions.Any(b => b.Id == id && b.UserId == userId))
            .OrderByDescending(t => t.Number)
            .ToListAsync();
    }

    /// <summary>Takes one unit of a stored item out of the Bastion's Stores (an item left at 0 is removed). Reads the row's
    /// current Stores, so a stale page can't take what is gone. Returns the Stores afterwards, or null when the Bastion is
    /// not the user's or the item is not there.</summary>
    public async Task<List<StoreItem>?> TakeFromStoresAsync(long id, string itemName, long userId)
    {
        await using var db = await dbf.CreateDbContextAsync();
        var strategy = db.Database.CreateExecutionStrategy();
        return await strategy.ExecuteAsync<List<StoreItem>?>(async () =>
        {
            db.ChangeTracker.Clear();
            await using var tx = await db.Database.BeginTransactionAsync();
            var row = await LockAsync(db, id, userId);
            if (row is null) return null;
            var stores = row.Stores.ToList();
            var i = stores.FindIndex(s => s.Name.Equals(itemName, StringComparison.OrdinalIgnoreCase) && s.Quantity > 0);
            if (i < 0) return null;
            if (stores[i].Quantity <= 1) stores.RemoveAt(i);
            else stores[i] = stores[i] with { Quantity = stores[i].Quantity - 1 };
            row.Stores = stores;
            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return stores;
        });
    }

    /// <summary>Reads the Bastion row with a row lock (SELECT ... FOR UPDATE) inside the caller's transaction, so turns and
    /// Stores changes of the same Bastion run one after the other.</summary>
    private static async Task<Bastion?> LockAsync(AppDbContext db, long id, long userId) =>
        (await db.Bastions
            .FromSql($"SELECT * FROM \"Bastions\" WHERE \"Id\" = {id} AND \"UserId\" = {userId} FOR UPDATE")
            .ToListAsync()).FirstOrDefault();

    /// <summary>Puts one unit back into the Stores (used when a give-away could not be completed).</summary>
    public async Task ReturnToStoresAsync(long id, string itemName, long userId)
    {
        await using var db = await dbf.CreateDbContextAsync();
        var strategy = db.Database.CreateExecutionStrategy();
        await strategy.ExecuteAsync(async () =>
        {
            db.ChangeTracker.Clear();
            await using var tx = await db.Database.BeginTransactionAsync();
            var row = await LockAsync(db, id, userId);
            if (row is null) return;
            var stores = row.Stores.ToList();
            var i = stores.FindIndex(s => s.Name.Equals(itemName, StringComparison.OrdinalIgnoreCase));
            if (i < 0) stores.Add(new StoreItem(itemName, 1));
            else stores[i] = stores[i] with { Quantity = stores[i].Quantity + 1 };
            row.Stores = stores;
            await db.SaveChangesAsync();
            await tx.CommitAsync();
        });
    }

    public async Task<List<Bastion>> ListForHeroAsync(long heroId, long userId)
    {
        await using var db = await dbf.CreateDbContextAsync();
        var list = await db.Bastions.AsNoTracking()
            .Where(b => b.UserId == userId && db.BastionHeroes.Any(l => l.BastionId == b.Id && l.HeroId == heroId))
            .OrderBy(b => b.Name).ThenBy(b => b.Id)
            .ToListAsync();
        await DropOrphanPicksAsync(db, list);
        return list;
    }

    public async Task<List<Bastion>> ListForCampaignAsync(long campaignId, long userId)
    {
        await using var db = await dbf.CreateDbContextAsync();
        var list = await db.Bastions.AsNoTracking()
            .Where(b => b.UserId == userId && b.CampaignId == campaignId)
            .OrderBy(b => b.Name).ThenBy(b => b.Id)
            .ToListAsync();
        await DropOrphanPicksAsync(db, list);
        return list;
    }

    // A deleted hero's link row goes by FK cascade, but its picks sit inside the layout JSON. Hide them on read
    // (the next save persists the cleaned layout).
    private static async Task DropOrphanPicksAsync(AppDbContext db, List<Bastion> bastions)
    {
        var withHeroPicks = bastions.Where(b => b.Layout.Special.Any(p => p.HeroId is not null)).Select(b => b.Id).ToList();
        if (withHeroPicks.Count == 0) return;
        var links = (await db.BastionHeroes.AsNoTracking()
            .Where(l => withHeroPicks.Contains(l.BastionId)).ToListAsync())
            .Select(l => (l.BastionId, l.HeroId)).ToHashSet();
        foreach (var b in bastions.Where(b => withHeroPicks.Contains(b.Id)))
        {
            b.Layout = new BastionLayout
            {
                Special = b.Layout.Special.Where(p => p.HeroId is null || links.Contains((b.Id, p.HeroId.Value))).ToList(),
                Basic = b.Layout.Basic,
                Pending = b.Layout.Pending,
            };
        }
    }
}
