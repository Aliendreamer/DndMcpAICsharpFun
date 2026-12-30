using System.Text.Json;

using DndMcpAICsharpFun.Features.Combat.Live;
using DndMcpAICsharpFun.Features.Campaigns.Sessions;
using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Campaigns.Corrections;
using DndMcpAICsharpFun.Features.Campaigns.Writes;
using DndMcpAICsharpFun.Features.Live;
using DndMcpAICsharpFun.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;

namespace DndMcpAICsharpFun.Features.Cosmere.Heroes;

/// <param name="CampaignName">Null for a hero in no campaign.</param>
public sealed record CosmereHero(Hero Hero, string? CampaignName, CosmereHeroVersion Version, CosmereHeroState State)
{
    /// <summary>The campaign's day; null for a hero in no campaign.</summary>
    public int? Day { get; init; }
}

/// <summary>What a hero has at a moment.</summary>
public sealed record HeroValues(int Health, int Focus, int Investiture, decimal Money)
{
    public HeroPlay Play { get; init; } = HeroPlay.None;
}

/// <param name="Day">The campaign's day; null for a hero in no campaign.</param>
/// <param name="UpdatedAt">When the hero's state was last changed, the stamp a page has shown.</param>
public sealed record PlayNow(HeroValues Values, int? Day, DateTime UpdatedAt);

/// <param name="After">What each changed hero has then.</param>
public sealed record PlayStep(IReadOnlyDictionary<long, HeroValues> After, PlayEntry? Entry = null);

/// <summary>An entry of the campaign's log that goes with a change.</summary>
public sealed record PlayEntry(CampaignLogKind Kind, string Label, string PayloadJson);

/// <summary>
/// Cosmere heroes: their versions and what they have now. Row-level security decides who reads and writes; a hero the
/// caller may not see reads as not found.
/// </summary>
public sealed class CosmereHeroRepository(
    IDbContextFactory<AppDbContext> dbf, TimeProvider time, ILiveAnnouncer? live = null, IFightLateHeroes? late = null)
{
    public const string FirstLabel = "Created";

    private sealed record Put(HeroValues Values, long? Campaign);

    private readonly CampaignWriter _write = new(dbf, live);
    private readonly LateHeroes _late = new(dbf, late);

    private DateTime Now => time.GetUtcNow().UtcDateTime;

    /// <summary>Makes a hero in no campaign, with its first version and what it has.</summary>
    public async Task<long> CreateAsync(
        long userId, string name, CosmereWorld world, int? era, CosmereSheet sheet, HeroValues values, CancellationToken ct)
    {
        var made = await AddAsync(
            new Hero(0, null, name, Now) { UserId = userId, Game = GameSystem.Cosmere, World = world, Era = era },
            FirstLabel, sheet, values, ct);
        return made is Saved<long> saved ? saved.Value : throw new UnauthorizedAccessException("The hero can't be saved.");
    }

    /// <summary>Makes a new hero in a campaign from another one's sheet; the database checks the campaign, its rules and
    /// the free place there.</summary>
    public async Task<HeroCopyResult> CopyAsync(
        Hero of, long campaignId, string name, CosmereSheet sheet, HeroValues values, CancellationToken ct)
    {
        var made = await _late.TellAsync(campaignId, () => AddAsync(
            new Hero(0, campaignId, name, Now) { UserId = of.UserId, Game = GameSystem.Cosmere, World = of.World, Era = of.Era },
            HeroRepository.CopiedLabel, sheet, values, ct), ct);
        return made switch
        {
            Saved<long> saved => new(saved.Value, HeroCopyRefusal.None),
            Conflict { Constraint: HeroRepository.OneActive } => new(null, HeroCopyRefusal.PlaceTaken),
            Refused { Constraint: OtherRules } => new(null, HeroCopyRefusal.EditionMismatch),
            Refused { Constraint: null } or NothingToChange => new(null, HeroCopyRefusal.NotFound),
            Refused refused => throw WriteRejected.By(refused.Constraint),
            Conflict conflict => throw WriteRejected.By(conflict.Constraint),
        };
    }

    /// <summary>The database's refusal of a hero in a campaign of another game, world or era.</summary>
    private const string OtherRules = "Hero_game";

    private Task<WriteResult<long>> AddAsync(Hero hero, string label, CosmereSheet sheet, HeroValues values, CancellationToken ct) =>
        _write.RunInTransactionAsync(
            async db =>
            {
                var row = hero with { }; // a retry starts from a row without an id
                db.Add(row);
                await db.SaveChangesAsync(ct);
                db.Add(new CosmereHeroVersion(0, row.Id, label, sheet.Level, Now, sheet));
                db.Add(State(row.Id, values));
                await db.SaveChangesAsync(ct);
                return Change.Done(row.Id);
            },
            id => hero.CampaignId is { } campaign
                ? [LiveSignal.Campaign(campaign, CampaignPart.Party, id)]
                : LiveSignal.None("a hero in no campaign is nobody else's business"),
            ct);

    /// <summary>The user's own heroes, by campaign and name.</summary>
    public Task<IReadOnlyList<CosmereHero>> MineAsync(long userId, CancellationToken ct) => ReadAsync(h => h.UserId == userId, ct);

    /// <summary>Every hero of a campaign the caller may see, former and dead ones too, in the order they were made.</summary>
    public async Task<IReadOnlyList<CosmereHero>> InCampaignAsync(long campaignId, CancellationToken ct) =>
        [.. (await ReadAsync(h => h.CampaignId == campaignId, ct)).OrderBy(h => h.Hero.CreatedAt).ThenBy(h => h.Hero.Id)];

    /// <summary>The user's heroes in no campaign that fit this one: made for its world and era.</summary>
    public async Task<IReadOnlyList<CosmereHero>> FreeForAsync(long userId, long campaignId, CancellationToken ct)
    {
        await using var db = await dbf.CreateDbContextAsync(ct);
        var campaign = await db.Campaigns.AsNoTracking().Where(c => c.Id == campaignId && c.Game == GameSystem.Cosmere)
            .Select(c => new { c.World, c.Era }).FirstOrDefaultAsync(ct);
        return campaign is null
            ? []
            : await ReadAsync(
                h => h.UserId == userId && h.CampaignId == null && h.World == campaign.World && h.Era == campaign.Era, ct);
    }

    public async Task<CosmereHero?> GetAsync(long heroId, CancellationToken ct) =>
        (await ReadAsync(h => h.Id == heroId, ct)).SingleOrDefault();

    /// <summary>All versions, the newest first.</summary>
    public async Task<IReadOnlyList<CosmereHeroVersion>> VersionsAsync(long heroId, CancellationToken ct)
    {
        await using var db = await dbf.CreateDbContextAsync(ct);
        return await SeenAsync(
            db, await db.CosmereSheets.AsNoTracking().Where(s => s.HeroId == heroId).OrderByDescending(s => s.Id).ToListAsync(ct), ct);
    }

    /// <summary>
    /// The Owner or a Co-DM corrects the sheet of a hero that is not theirs: a new version, what the hero has and the
    /// History's entries, all or nothing. The database function checks who, the open session and the version.
    /// </summary>
    /// <param name="basedOn">The version the DM opened; another newest one refuses.</param>
    /// <param name="values">What the hero has after the change, worked out from what is stored at that moment.</param>
    /// <param name="day">The DM's own day, the entries' date.</param>
    public async Task<CorrectionResult> CorrectAsync(
        Hero hero, long basedOn, CosmereSheet sheet, Func<HeroValues, HeroValues> values, CorrectionText text, DateOnly day,
        CancellationToken ct)
    {
        ThrowIfFiltered(sheet);
        if (hero.CampaignId is not { } campaign) return CorrectionResult.NotAllowed;
        if (text is { Open: null, Secret: null }) return CorrectionResult.NothingChanged;
        var title = $"Correction: {hero.Name}";
        if (title.Length > HistoryRepository.TitleMax) title = title[..HistoryRepository.TitleMax];

        var refused = CorrectionResult.NotAllowed;
        var saved = await _write.RunOnceInTransactionAsync(
            async db =>
            {
                // The function's own locks, taken before the state's row as it takes them.
                await db.Database.ExecuteSqlAsync($"SELECT pg_advisory_xact_lock(7007, {(int)campaign})", ct);
                await db.Database.ExecuteSqlAsync($"SELECT pg_advisory_xact_lock(7005, {(int)campaign})", ct);
                // No row for who may not change it; the function says why not.
                var now = await LockedStateAsync(db, hero.Id, ct) is { } state ? values(Values(state)) : new HeroValues(0, 0, 0, 0);
                refused = Enum.Parse<CorrectionResult>(await db.Database.SqlQuery<string>(
                    $"""
                     SELECT app_cosmere_correct({hero.Id}, {basedOn}, {JsonSerializer.Serialize(sheet)}::jsonb,
                         {now.Health}, {now.Focus}, {now.Investiture}, {day}, {title}, {text.Open}::text, {text.Secret}::text) AS "Value"
                     """).SingleAsync(ct));
                return refused == CorrectionResult.Changed ? Change.Done(true) : Change.Nothing<bool>();
            },
            _ =>
            [
                LiveSignal.Campaign(campaign, CampaignPart.Party, hero.Id),
                LiveSignal.Campaign(campaign, CampaignPart.History),
            ],
            ct);
        return saved switch
        {
            Saved<bool> => CorrectionResult.Changed,
            NothingToChange => refused,
            _ => CorrectionResult.NotAllowed,
        };
    }

    // It lacks the secret items, so saving it would lose them.
    private static void ThrowIfFiltered(CosmereSheet sheet)
    {
        if (sheet.Filtered) throw new InvalidOperationException("A sheet read without its secret items is never saved.");
    }

    // Someone who may not change the hero gets no row.
    internal static async Task<CosmereHeroState?> LockedStateAsync(AppDbContext db, long heroId, CancellationToken ct) =>
        (await db.CosmereHeroStates
            .FromSql($"""SELECT * FROM "CosmereHeroStates" WHERE "HeroId" = {heroId} FOR UPDATE""")
            .AsNoTracking().ToListAsync(ct))
        .SingleOrDefault();

    /// <summary>Saves a new version made from <paramref name="basedOn"/>.</summary>
    /// <param name="values">What the hero has after the change, worked out from what is stored at that moment.</param>
    /// <returns>False when the caller may not change the hero.</returns>
    /// <exception cref="HeroChangedException">Someone saved another version since.</exception>
    /// <exception cref="UnreadableSheetException">The newest version can't be read.</exception>
    public async Task<bool> SaveAsync(
        long heroId, long basedOn, CosmereSheet sheet, string label, Func<HeroValues, HeroValues> values, CancellationToken ct)
    {
        ThrowIfFiltered(sheet);
        return await PutAsync(heroId, async (db, state) =>
        {
            // The state's row is held, so no other save comes between this look and the new version.
            var newest = await db.CosmereSheets.AsNoTracking().Where(s => s.HeroId == heroId).OrderByDescending(s => s.Id).FirstAsync(ct);
            if (newest.Sheet.Unreadable) throw new UnreadableSheetException();
            if (newest.Id != basedOn) throw new HeroChangedException();
            db.Add(new CosmereHeroVersion(0, heroId, label, sheet.Level, Now, sheet));
            return values(Values(state));
        }, ct) is not null;
    }

    /// <summary>Changes what the hero has; two changes at once count both.</summary>
    /// <returns>What it has then; null when the caller may not change it.</returns>
    public Task<HeroValues?> ChangeAsync(long heroId, Func<HeroValues, HeroValues> change, CancellationToken ct) =>
        PutAsync(heroId, (_, state) => Task.FromResult(change(Values(state))), ct);

    /// <summary>
    /// What play does to one hero, or to several of one campaign: worked out from what is stored at that moment, all or
    /// nothing, with its entry in the campaign's log. A hero in no campaign has no log.
    /// </summary>
    /// <param name="step">What to save; null for nothing. Runs again after a lost connection.</param>
    /// <returns>False when nothing was saved: the caller may not change one of them, or the step said so.</returns>
    public async Task<bool> PlayAsync(
        long userId, IReadOnlyCollection<long> heroIds, Func<IReadOnlyDictionary<long, PlayNow>, PlayStep?> step, CancellationToken ct,
        Func<AppDbContext, long, Task<bool>>? may = null)
    {
        var saved = await _write.RunOnceInTransactionAsync(
            async db =>
            {
                var now = new Dictionary<long, PlayNow>();
                long? campaign = null;
                foreach (var id in heroIds.Order()) // always in one order, so two of these can't wait for each other
                {
                    if (await LockedStateAsync(db, id, ct) is not { } state) return Change.Nothing<Played>();
                    var place = await (from h in db.CosmereHeroes.Where(h => h.Id == id)
                                       join c in db.Campaigns on h.CampaignId equals c.Id into cs
                                       from c in cs.DefaultIfEmpty()
                                       select new { h.CampaignId, Day = (int?)c.Day }).SingleAsync(ct);
                    if (now.Count > 0 && campaign != place.CampaignId) return Change.Nothing<Played>();
                    campaign = place.CampaignId;
                    now[id] = new(Values(state), place.Day, state.UpdatedAt);
                }

                // Asked inside the transaction, with the heroes' rows held: what <paramref name="may"/> reads is still so.
                if (may is not null && campaign is { } asked && !await may(db, asked)) return Change.Nothing<Played>();
                if (step(now) is not { } next) return Change.Nothing<Played>();
                foreach (var (id, values) in next.After) db.Update(State(id, values));
                if (next.Entry is { } entry && campaign is { } its)
                    db.CampaignLogEntries.Add(new CampaignLogEntry
                    {
                        CampaignId = its,
                        UserId = userId,
                        Kind = entry.Kind,
                        Label = entry.Label,
                        CreatedAt = Now,
                        PayloadJson = entry.PayloadJson,
                    });
                await db.SaveChangesAsync(ct);
                return Change.Done(new Played(campaign, [.. next.After.Keys], next.Entry is not null));
            },
            done => done.Campaign is not { } campaign
                ? LiveSignal.None("a hero in no campaign is nobody else's business")
                :
                [
                    .. done.Heroes.Select(id => LiveSignal.Campaign(campaign, CampaignPart.Party, id)),
                    .. done.Logged ? [LiveSignal.Campaign(campaign, CampaignPart.Log)] : Array.Empty<LiveSignal>(),
                ],
            ct);
        return saved is Saved<Played>;
    }

    private sealed record Played(long? Campaign, IReadOnlyList<long> Heroes, bool Logged);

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
                var state = await LockedStateAsync(db, heroId, ct);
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
                          select new { Hero = h, CampaignName = (string?)c.Name, Day = (int?)c.Day, Version = v, State = s }).ToListAsync(ct);
        var versions = await SeenAsync(db, [.. rows.Select(r => r.Version)], ct);
        return [.. rows.Zip(versions, (r, version) => new CosmereHero(r.Hero, r.CampaignName, version, r.State) { Day = r.Day })];
    }

    // The database gives the whole sheet to whoever may read the hero, so secret items are taken off here
    // (CampaignPermissions.SeesSecrets says who sees them).
    private static async Task<IReadOnlyList<CosmereHeroVersion>> SeenAsync(
        AppDbContext db, IReadOnlyList<CosmereHeroVersion> versions, CancellationToken ct)
    {
        var secret = versions.Where(v => v.Sheet.Equipment.Any(i => i.Secret)).Select(v => v.HeroId).Distinct().ToArray();
        if (secret.Length == 0) return versions;
        var sees = await db.Database.SqlQuery<long>(
            $"""
             SELECT h."Id" AS "Value" FROM "Heroes" h
              WHERE h."Id" = ANY({secret}) AND (h."UserId" = app_user_id() OR app_is_admin()
                 OR app_campaign_role(h."CampaignId") IN ('Owner','CoDm'))
             """).ToListAsync(ct);
        return [.. versions.Select(v => v with { Sheet = CosmereSecrets.For(v.Sheet, sees.Contains(v.HeroId)) })];
    }

    private static Task<long?> CampaignAsync(AppDbContext db, long heroId, CancellationToken ct) =>
        db.CosmereHeroes.Where(h => h.Id == heroId).Select(h => h.CampaignId).FirstOrDefaultAsync(ct);

    private CosmereHeroState State(long heroId, HeroValues v) =>
        new(heroId, v.Health, v.Focus, v.Investiture, v.Money, Now) { Play = v.Play };

    private static HeroValues Values(CosmereHeroState s) => new(s.Health, s.Focus, s.Investiture, s.Money) { Play = s.Play };
}