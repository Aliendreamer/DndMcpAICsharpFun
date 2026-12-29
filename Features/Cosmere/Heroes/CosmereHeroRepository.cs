using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Campaigns.Writes;
using DndMcpAICsharpFun.Features.Live;
using DndMcpAICsharpFun.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;

namespace DndMcpAICsharpFun.Features.Cosmere.Heroes;

/// <param name="CampaignName">Null for a hero in no campaign.</param>
public sealed record CosmereHero(Hero Hero, string? CampaignName, CosmereHeroVersion Version, CosmereHeroState State);

/// <summary>What a hero has at a moment.</summary>
public sealed record HeroValues(int Health, int Focus, int Investiture, decimal Money);

/// <summary>
/// Cosmere heroes: their versions and what they have now. Row-level security decides who reads and writes; a hero the
/// caller may not see reads as not found.
/// </summary>
public sealed class CosmereHeroRepository(IDbContextFactory<AppDbContext> dbf, TimeProvider time, ILiveAnnouncer? live = null)
{
    public const string FirstLabel = "Created";

    private sealed record Put(HeroValues Values, long? Campaign);

    private readonly CampaignWriter _write = new(dbf, live);

    private DateTime Now => time.GetUtcNow().UtcDateTime;

    /// <summary>Makes a hero in no campaign, with its first version and what it has.</summary>
    public async Task<long> CreateAsync(
        long userId, string name, CosmereWorld world, int? era, CosmereSheet sheet, HeroValues values, CancellationToken ct)
    {
        var made = await _write.RunInTransactionAsync(
            async db =>
            {
                var hero = new Hero(0, null, name, Now) { UserId = userId, Game = GameSystem.Cosmere, World = world, Era = era };
                db.Add(hero);
                await db.SaveChangesAsync(ct);
                db.Add(new CosmereHeroVersion(0, hero.Id, FirstLabel, sheet.Level, Now, sheet));
                db.Add(State(hero.Id, values));
                await db.SaveChangesAsync(ct);
                return Change.Done(hero.Id);
            },
            _ => LiveSignal.None("a hero in no campaign is nobody else's business"),
            ct);
        return made is Saved<long> saved ? saved.Value : throw new UnauthorizedAccessException("The hero can't be saved.");
    }

    /// <summary>The user's own heroes, by campaign and name.</summary>
    public Task<IReadOnlyList<CosmereHero>> MineAsync(long userId, CancellationToken ct) => ReadAsync(h => h.UserId == userId, ct);

    public async Task<CosmereHero?> GetAsync(long heroId, CancellationToken ct) =>
        (await ReadAsync(h => h.Id == heroId, ct)).SingleOrDefault();

    /// <summary>All versions, the newest first.</summary>
    public async Task<IReadOnlyList<CosmereHeroVersion>> VersionsAsync(long heroId, CancellationToken ct)
    {
        await using var db = await dbf.CreateDbContextAsync(ct);
        return await db.CosmereSheets.AsNoTracking().Where(s => s.HeroId == heroId).OrderByDescending(s => s.Id).ToListAsync(ct);
    }

    /// <summary>Saves a new version made from <paramref name="basedOn"/>.</summary>
    /// <param name="values">What the hero has after the change, worked out from what is stored at that moment.</param>
    /// <returns>False when the caller may not change the hero.</returns>
    /// <exception cref="HeroChangedException">Someone saved another version since.</exception>
    /// <exception cref="UnreadableSheetException">The newest version can't be read.</exception>
    public async Task<bool> SaveAsync(
        long heroId, long basedOn, CosmereSheet sheet, string label, Func<HeroValues, HeroValues> values, CancellationToken ct) =>
        await PutAsync(heroId, async (db, state) =>
        {
            // The state's row is held, so no other save comes between this look and the new version.
            var newest = await db.CosmereSheets.AsNoTracking().Where(s => s.HeroId == heroId).OrderByDescending(s => s.Id).FirstAsync(ct);
            if (newest.Sheet.Unreadable) throw new UnreadableSheetException();
            if (newest.Id != basedOn) throw new HeroChangedException();
            db.Add(new CosmereHeroVersion(0, heroId, label, sheet.Level, Now, sheet));
            return values(Values(state));
        }, ct) is not null;

    /// <summary>Changes what the hero has; two changes at once count both.</summary>
    /// <returns>What it has then; null when the caller may not change it.</returns>
    public Task<HeroValues?> ChangeAsync(long heroId, Func<HeroValues, HeroValues> change, CancellationToken ct) =>
        PutAsync(heroId, (_, state) => Task.FromResult(change(Values(state))), ct);

    /// <summary>False when the hero isn't the caller's to delete.</summary>
    public async Task<bool> DeleteAsync(long heroId, CancellationToken ct) =>
        await _write.RunAsync(
            async db =>
            {
                var campaign = await CampaignAsync(db, heroId, ct);
                // Campaigns where this hero is asked for: the request goes with the hero, and their DMs are told.
                var asked = await db.HeroRequests.Where(r => r.HeroId == heroId).Select(r => r.CampaignId).ToListAsync(ct);
                IReadOnlyList<long> told = [.. asked.Concat(campaign is { } id ? [id] : []).Distinct()];
                return Change.Rows(await db.CosmereHeroes.Where(h => h.Id == heroId).ExecuteDeleteAsync(ct), told);
            },
            told => told.Count == 0
                ? LiveSignal.None("no campaign knew the hero")
                : [.. told.Select(c => LiveSignal.Campaign(c, CampaignPart.Party, heroId))],
            ct) is Saved<IReadOnlyList<long>>;

    private async Task<HeroValues?> PutAsync(
        long heroId, Func<AppDbContext, CosmereHeroState, Task<HeroValues>> change, CancellationToken ct)
    {
        var saved = await _write.RunInTransactionAsync(
            async db =>
            {
                // Someone who may not change the hero gets no row.
                var state = (await db.CosmereHeroStates
                        .FromSql($"""SELECT * FROM "CosmereHeroStates" WHERE "HeroId" = {heroId} FOR UPDATE""")
                        .AsNoTracking().ToListAsync(ct))
                    .SingleOrDefault();
                if (state is null) return Change.Nothing<Put>();
                var values = await change(db, state);
                db.Update(State(heroId, values));
                await db.SaveChangesAsync(ct);
                return Change.Done(new Put(values, await CampaignAsync(db, heroId, ct)));
            },
            done => done.Campaign is { } campaign
                ? [LiveSignal.Campaign(campaign, CampaignPart.Party, heroId)]
                : LiveSignal.None("a hero in no campaign is nobody else's business"),
            ct);
        return saved is Saved<Put> done ? done.Value.Values : null;
    }

    private async Task<IReadOnlyList<CosmereHero>> ReadAsync(
        System.Linq.Expressions.Expression<Func<Hero, bool>> which, CancellationToken ct)
    {
        await using var db = await dbf.CreateDbContextAsync(ct);
        var rows = await (from h in db.CosmereHeroes.AsNoTracking().Where(which)
                          join s in db.CosmereHeroStates.AsNoTracking() on h.Id equals s.HeroId
                          join c in db.Campaigns.AsNoTracking() on h.CampaignId equals c.Id into cs
                          from c in cs.DefaultIfEmpty()
                          let version = db.CosmereSheets.Where(v => v.HeroId == h.Id).Max(v => v.Id)
                          join v in db.CosmereSheets.AsNoTracking() on version equals v.Id
                          orderby c.Name, h.Name, h.Id
                          select new { Hero = h, CampaignName = (string?)c.Name, Version = v, State = s }).ToListAsync(ct);
        return [.. rows.Select(r => new CosmereHero(r.Hero, r.CampaignName, r.Version, r.State))];
    }

    private static Task<long?> CampaignAsync(AppDbContext db, long heroId, CancellationToken ct) =>
        db.CosmereHeroes.Where(h => h.Id == heroId).Select(h => h.CampaignId).FirstOrDefaultAsync(ct);

    private CosmereHeroState State(long heroId, HeroValues v) => new(heroId, v.Health, v.Focus, v.Investiture, v.Money, Now);

    private static HeroValues Values(CosmereHeroState s) => new(s.Health, s.Focus, s.Investiture, s.Money);
}