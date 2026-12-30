using System.Text.Json;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Campaigns.Access;
using DndMcpAICsharpFun.Features.Campaigns.Sessions;
using DndMcpAICsharpFun.Features.Campaigns.Writes;
using DndMcpAICsharpFun.Features.Cosmere.Heroes;
using DndMcpAICsharpFun.Features.Cosmere.Search;
using DndMcpAICsharpFun.Features.Live;
using DndMcpAICsharpFun.Infrastructure.Persistence;
using DndMcpAICsharpFun.Infrastructure.Persistence.DbSession;

using Microsoft.EntityFrameworkCore;

namespace DndMcpAICsharpFun.Features.Cosmere.Fights;

/// <param name="IsDm">The reader runs the campaign.</param>
/// <param name="Fight">The whole fight, for the DMs only; null when none runs.</param>
/// <param name="Seen">What everyone else gets of it.</param>
/// <param name="Heroes">What the heroes in it have now: every one for a DM, else the reader's own.</param>
/// <param name="Rules">The handbook's; null when it can't be read, and then nobody can attack.</param>
public sealed record FightPage(bool IsDm, CosmereFight? Fight, PlayerFight? Seen, IReadOnlyList<HeroInFight> Heroes, HeroRules? Rules);

/// <param name="MostHealth">Null when the sheet or the handbook doesn't say.</param>
/// <param name="Attacks">What it can attack with; its secret items are among them.</param>
public sealed record HeroInFight(
    long Id, string Name, int Health, int? MostHealth, int Focus, int? MostFocus, IReadOnlyList<WorkedSkill> Skills,
    IReadOnlyList<AttackChoice> Attacks, Guid? NewestInjury);

/// <summary>
/// The running fight of a Cosmere campaign, and the only way pages reach it. Every call asks for the caller's role anew.
/// A change holds the fight's row and is worked out from what is stored. The database shows the row to the DMs only, so a
/// player's own step runs in system mode, and this class is its guard. Never logs a fight's content.
/// </summary>
public sealed class CosmereFightService(
    IDbContextFactory<AppDbContext> dbf, CampaignAccess access, DbSessionContext session, CosmereHeroRepository heroes, CosmereHeroes books,
    ICosmereCatalog catalog, AttendanceRepository attendance, TimeProvider clock, ILiveAnnouncer? live = null)
{
    public const int LongestName = CosmereEncounterRepository.LongestName;

    public const string NotAllowed = "Only the Owner and the Co-DMs run a fight, and not in an archived campaign.";
    public const string NotNow = "Your hero can't do that now.";
    public const string Gone = "This fight has ended.";
    public const string Running = "A fight is running already.";
    public const string NoEncounter = "This encounter isn't there any more.";
    public const string Nobody = "Pick someone to add.";
    public const string Full = "A fight has at most 60 fighters.";

    private const string Reason = "cosmere fight";
    private const string OneRunning = "IX_CosmereFights_running";

    private readonly CampaignWriter _write = new(dbf, live);

    /// <summary>Null for who can't see the campaign.</summary>
    public async Task<FightPage?> GetAsync(long campaignId, long userId, CancellationToken ct)
    {
        if (await access.ForAsync(campaignId, userId, ct) is not { CanSee: true, Game: GameSystem.Cosmere } info) return null;
        var dm = Runs(info);
        CosmereFight? fight = null;
        if (!info.IsArchived)
        {
            using var system = dm ? null : session.EnterSystemMode(Reason, quiet: true);
            await using var db = await dbf.CreateDbContextAsync(ct);
            fight = await db.CosmereFights.AsNoTracking().SingleOrDefaultAsync(f => f.CampaignId == campaignId && f.EndedAt == null, ct);
        }

        if (fight is null) return new(dm, null, null, [], null);
        var fighting = fight.State.Fighters.Select(f => f.HeroId).OfType<long>().ToHashSet();
        var here = (await heroes.InCampaignAsync(campaignId, ct))
            .Where(h => fighting.Contains(h.Hero.Id) && (dm || h.Hero.UserId == userId)).ToList();
        var book = await BookAsync(campaignId, ct);
        var now = here.Select(h =>
        {
            var worked = book is null || h.Version.Sheet.Unreadable ? null : CosmereSheetRules.Work(h.Version.Sheet, book);
            return new HeroInFight(h.Hero.Id, h.Hero.Name, h.State.Health, worked?.Numbers[CosmereNumber.Health].Amount,
                h.State.Focus, worked?.Numbers[CosmereNumber.Focus].Amount, worked?.Skills ?? [],
                worked is null ? [] : FightAttacks.Choices(h.Version.Sheet, worked, book!), h.State.Play.Injuries.LastOrDefault()?.Id);
        }).ToList();
        return dm
            ? new(true, fight, null, now, book?.Rules)
            : new(false, null, PlayerFight.Of(fight.Id, fight.Name, fight.State, OwnHeroes(here), book?.Rules.Fight.Attacks), now, book?.Rules);
    }

    private async Task<HeroRulebook?> BookAsync(long campaignId, CancellationToken ct)
    {
        await using var db = await dbf.CreateDbContextAsync(ct);
        var world = await db.Campaigns.AsNoTracking().Where(c => c.Id == campaignId).Select(c => c.World).FirstOrDefaultAsync(ct);
        return world is { } known ? await books.RulebookAsync(known, ct) : null;
    }

    private static bool Runs(CampaignAccessInfo info) => info.Role is CampaignRole.Owner or CampaignRole.CoDm;

    private static HashSet<long> OwnHeroes(IEnumerable<CosmereHero> own) =>
        [.. own.Where(h => h.Hero.Standing == HeroStanding.Active).Select(h => h.Hero.Id)];

    private async Task<CampaignAccessInfo?> LiveAsync(long campaignId, long userId, CancellationToken ct) =>
        await access.ForAsync(campaignId, userId, ct) is { Game: GameSystem.Cosmere, IsArchived: false } info ? info : null;

    /// <summary>Starts a fight with the party: the heroes of the open session, or every active one where none is open.</summary>
    /// <param name="encounterId">A prepared fight whose adversaries join; null for a fight that begins without any.</param>
    /// <param name="hidden">Its adversaries are hidden from the players at first.</param>
    /// <returns>Why nothing was started; null when it was.</returns>
    public async Task<string?> StartAsync(long campaignId, long userId, string name, long? encounterId, bool hidden, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(name)) return CosmereEncounterRepository.NoName;
        if (name.Trim().Length > LongestName) return CosmereEncounterRepository.NameTooLong;
        if (await LiveAsync(campaignId, userId, ct) is not { } info || !Runs(info)) return NotAllowed;

        IReadOnlyList<Fighter> foes = [];
        if (encounterId is { } id)
        {
            await using var db = await dbf.CreateDbContextAsync(ct);
            if (await db.CosmereEncounters.AsNoTracking().SingleOrDefaultAsync(e => e.Id == id && e.CampaignId == campaignId, ct) is not { } encounter)
                return NoEncounter;
            (foes, var problem) = await FoesAsync(campaignId, encounter.Foes, FightSide.Enemy, hidden, ct);
            if (problem is not null) return problem;
        }

        var there = await attendance.HeroIdsAsync(campaignId, ct);
        var party = (await heroes.InCampaignAsync(campaignId, ct))
            .Where(h => h.Hero.Standing == HeroStanding.Active && there?.Contains(h.Hero.Id) != false).Select(AsFighter).ToList();
        if (party.Count + foes.Count > FightTurns.MostFighters) return Full;

        if (await BookAsync(campaignId, ct) is not { } book) return CosmereHeroes.NoBook;
        var state = FightState.Begin([.. party, .. foes], book.Rules.Fight.Turns);
        var saved = await _write.RunAsync(
            async db =>
            {
                db.CosmereFights.Add(new CosmereFight
                {
                    CampaignId = campaignId,
                    Name = name.Trim(),
                    State = state,
                    StartedAt = clock.GetUtcNow().UtcDateTime,
                });
                await db.SaveChangesAsync(ct);
                return Change.Done(true);
            },
            _ => Told(campaignId), ct);
        return saved switch
        {
            Saved<bool> => null,
            Conflict { Constraint: OneRunning } => Running,
            _ => NotAllowed,
        };
    }

    private static Fighter AsFighter(CosmereHero h) => new(0, FightSide.Hero, h.Hero.Name, HeroId: h.Hero.Id);

    /// <summary>The adversaries with the numbers of the books, as the caller may read them; one that can't be read is named.</summary>
    private async Task<(IReadOnlyList<Fighter> Foes, string? Problem)> FoesAsync(
        long campaignId, IReadOnlyList<EncounterFoe> wanted, FightSide side, bool hidden, CancellationToken ct)
    {
        await using var db = await dbf.CreateDbContextAsync(ct);
        var place = await db.Campaigns.AsNoTracking().Where(c => c.Id == campaignId).Select(c => new { c.World, c.Era }).SingleOrDefaultAsync(ct);
        if (place?.World is not { } world) return ([], NotAllowed);
        var known = (await AdversaryBook.ReadAsync(catalog, world, place.Era, ct)).ById;
        var missing = wanted.Where(f => !known.ContainsKey(f.Record)).Select(f => f.Name).ToList();
        if (missing.Count > 0) return ([], $"No stat block you can use for: {string.Join(", ", missing)}. Change the encounter first.");
        return ([
            .. wanted.SelectMany(f => Enumerable.Repeat(
                new Fighter(0, side, known[f.Record].Adversary.Name, Foe: FoeNumbers.Of(known[f.Record].Adversary), Hidden: hidden), f.Count)),
        ], null);
    }

    /// <summary>Adds adversaries of the books, for the enemies or for the heroes' side.</summary>
    public async Task<string?> AddAsync(
        long campaignId, long userId, long fightId, EncounterFoe foe, FightSide side, bool hidden, CancellationToken ct)
    {
        if (side == FightSide.Hero || foe.Count is < 1 or > FightTurns.MostFighters) return Nobody;
        if (await LiveAsync(campaignId, userId, ct) is not { } info || !Runs(info)) return NotAllowed;
        var (foes, problem) = await FoesAsync(campaignId, [foe], side, hidden, ct);
        return problem ?? await JoinAsync(campaignId, fightId, foes, ct);
    }

    /// <summary>Adds a hero who comes late.</summary>
    public async Task<string?> AddHeroAsync(long campaignId, long userId, long fightId, long heroId, CancellationToken ct)
    {
        if (await LiveAsync(campaignId, userId, ct) is not { } info || !Runs(info)) return NotAllowed;
        return await heroes.GetAsync(heroId, ct) is { Hero.Standing: HeroStanding.Active } hero && hero.Hero.CampaignId == campaignId
            ? await JoinAsync(campaignId, fightId, [AsFighter(hero)], ct)
            : Nobody;
    }

    private Task<string?> JoinAsync(long campaignId, long fightId, IReadOnlyList<Fighter> joining, CancellationToken ct) =>
        ChangeAsync(campaignId, fightId,
            fight => fight.Fighters.Count + joining.Count > FightTurns.MostFighters ? Full : null,
            fight => FightTurns.Apply(fight, new Join(joining)), ct);

    /// <summary>One step in the fight: any for a DM, for a player what their own hero may do.</summary>
    /// <returns>Why it wasn't taken; null when it was, also when there was nothing left to change.</returns>
    public Task<string?> StepAsync(long campaignId, long userId, long fightId, FightStep step, CancellationToken ct) =>
        TakeAsync(campaignId, userId, fightId, (fight, own) => FightTurns.PlayerMay(fight, step, own),
            fight => FightTurns.Apply(fight, step), ct);

    /// <summary>Puts a token on a map: a DM any, a player their own hero's.</summary>
    public Task<string?> PlaceTokenAsync(long campaignId, long userId, long fightId, TokenPlace place, CancellationToken ct)
    {
        if (!double.IsFinite(place.X) || !double.IsFinite(place.Y)) return Task.FromResult<string?>(NotNow);
        var kept = place with { X = Math.Clamp(place.X, 0, 1), Y = Math.Clamp(place.Y, 0, 1) };
        return TakeAsync(campaignId, userId, fightId,
            (fight, own) => fight.Fighters.Any(f => f.Id == kept.Fighter && f.HeroId is { } hero && own.Contains(hero)),
            fight => fight.Fighters.Any(f => f.Id == kept.Fighter) ? FightTurns.Put(fight, kept) : fight, ct);
    }

    /// <summary>The size of the tokens on a map, which only a DM sets.</summary>
    public async Task<string?> SizeTokensAsync(long campaignId, long userId, long fightId, TokenSize size, CancellationToken ct) =>
        !double.IsFinite(size.Size) || await LiveAsync(campaignId, userId, ct) is not { } info || !Runs(info)
            ? NotAllowed
            : await ChangeAsync(campaignId, fightId, _ => null, fight => FightTurns.Resize(fight, size), ct);

    private async Task<string?> TakeAsync(
        long campaignId, long userId, long fightId, Func<FightState, IReadOnlySet<long>, bool> playerMay,
        Func<FightState, FightState> step, CancellationToken ct)
    {
        if (await LiveAsync(campaignId, userId, ct) is not { } info) return NotAllowed;
        if (Runs(info)) return await ChangeAsync(campaignId, fightId, _ => null, step, ct);
        if (info.Role != CampaignRole.Player) return NotAllowed;

        // Read as the caller, before the write that no longer asks who it is.
        var own = OwnHeroes((await heroes.InCampaignAsync(campaignId, ct)).Where(h => h.Hero.UserId == userId));
        using var system = session.EnterSystemMode(Reason, quiet: true);
        return await ChangeAsync(campaignId, fightId, fight => playerMay(fight, own) ? null : NotNow, step, ct);
    }

    private async Task<string?> ChangeAsync(
        long campaignId, long fightId, Func<FightState, string?> refusal, Func<FightState, FightState> step, CancellationToken ct)
    {
        string? problem = null;
        var saved = await _write.RunOnceInTransactionAsync(
            async db =>
            {
                problem = null;
                if (await LockedAsync(db, campaignId, fightId, ct) is not { } fight)
                {
                    problem = Gone;
                    return Change.Nothing<bool>();
                }

                problem = refusal(fight.State);
                if (problem is not null) return Change.Nothing<bool>();
                var next = step(fight.State);
                if (ReferenceEquals(next, fight.State)) return Change.Nothing<bool>();
                await db.CosmereFights.Where(f => f.Id == fightId).ExecuteUpdateAsync(s => s.SetProperty(f => f.State, next), ct);
                return Change.Done(true);
            },
            _ => Told(campaignId), ct);
        return saved is Saved<bool> or NothingToChange ? problem : NotAllowed;
    }

    // Someone who may not change it gets no row, nor does one whose fight has ended.
    internal static async Task<CosmereFight?> LockedAsync(AppDbContext db, long campaignId, long fightId, CancellationToken ct) =>
        (await db.CosmereFights
            .FromSql($"""SELECT * FROM "CosmereFights" WHERE "Id" = {fightId} AND "CampaignId" = {campaignId} AND "EndedAt" IS NULL FOR UPDATE""")
            .AsNoTracking().ToListAsync(ct)).SingleOrDefault();

    /// <summary>Ends the fight and writes what everyone may know of it into the log.</summary>
    public async Task<string?> EndAsync(long campaignId, long userId, long fightId, CancellationToken ct)
    {
        if (await LiveAsync(campaignId, userId, ct) is not { } info || !Runs(info)) return NotAllowed;
        var saved = await _write.RunOnceInTransactionAsync(
            async db =>
            {
                if (await LockedAsync(db, campaignId, fightId, ct) is not { } fight) return Change.Nothing<bool>();
                var now = clock.GetUtcNow().UtcDateTime;
                await db.CosmereFights.Where(f => f.Id == fightId).ExecuteUpdateAsync(s => s.SetProperty(f => f.EndedAt, now), ct);
                db.CampaignLogEntries.Add(new CampaignLogEntry
                {
                    CampaignId = campaignId,
                    UserId = userId,
                    Kind = CampaignLogKind.Combat,
                    Label = fight.Name,
                    CreatedAt = now,
                    PayloadJson = JsonSerializer.Serialize(PlayerFight.Log(fight.Name, fight.State)),
                });
                await db.SaveChangesAsync(ct);
                return Change.Done(true);
            },
            _ => [.. Told(campaignId), LiveSignal.Campaign(campaignId, CampaignPart.Log)], ct);
        return saved switch
        {
            Saved<bool> => null,
            NothingToChange => Gone,
            _ => NotAllowed,
        };
    }

    private static IReadOnlyList<LiveSignal> Told(long campaign) => [LiveSignal.Campaign(campaign, CampaignPart.Combat)];
}