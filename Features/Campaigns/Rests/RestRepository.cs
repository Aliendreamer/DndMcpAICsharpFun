using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Bastions;
using DndMcpAICsharpFun.Features.Campaigns.State;
using DndMcpAICsharpFun.Features.Campaigns.Writes;
using DndMcpAICsharpFun.Features.Combat;
using DndMcpAICsharpFun.Features.Dice;
using DndMcpAICsharpFun.Features.LevelUp;
using DndMcpAICsharpFun.Features.Live;
using DndMcpAICsharpFun.Features.Resolution;
using DndMcpAICsharpFun.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;

namespace DndMcpAICsharpFun.Features.Campaigns.Rests;

/// <summary>The outcome of one hero's rest step. <see cref="Now"/> is null only when the change is not allowed.</summary>
public sealed record RestResult(HeroNow? Now, RestRefusal Refusal, RolledHitDie? Roll = null, RestGains? Gains = null);

/// <summary>Who of a party call rested (or has the rest open), and who did not and why.</summary>
public sealed record PartyRestResult(
    IReadOnlyList<long> Rested, IReadOnlyList<(long HeroId, string Name, RestRefusal Reason)> NotRested)
{
    /// <summary>Rested heroes with spent dice and a class whose Hit Die is not known, so some may not have come back.
    /// </summary>
    public IReadOnlyList<(long HeroId, string Name, IReadOnlyList<string> Classes)> UnknownDice { get; init; } = [];
}

/// <summary>One hero as the party card lists it.</summary>
public sealed record PartyRestRead(long HeroId, string Name, HeroRestRead Rest);

/// <summary>
/// Short and long rests, for one hero or the party. Row-level security decides who may; each call is one transaction
/// that holds the heroes' state rows, so a second press, another rest or joining a fight waits and then sees the outcome.
/// A campaign's finished rest is written to its log in the same transaction. A look-only session throws
/// <c>LookOnlyException</c>.
/// </summary>
public sealed class RestRepository(
    IDbContextFactory<AppDbContext> dbf, IClassDataSource classes, IFeatureUseSource uses, IRandomSource random,
    TimeProvider time, ILiveAnnouncer? live = null, ILogger<RestRepository>? logger = null,
    IItemChargeSource? charges = null, IBastionBonusSource? bonuses = null, IBastionDataSource? bastions = null)
{
    private readonly CampaignWriter _write = new(dbf, live);

    private static readonly PartyRestResult NobodyRested = new([], []);

    /// <summary>For a look at hit points and exhaustion only, which need no books.</summary>
    private static HeroBooks NoBooks(DndVersion edition) => new(new Dictionary<string, int?>(), [], edition);

    /// <summary>Null when the hero is hidden or gone. A hit dice choice that does not add up gives an empty long
    /// preview and <see cref="RestRefusal.WrongDice"/>.</summary>
    public async Task<HeroRestRead?> ReadAsync(long heroId, LongRestOptions options, CancellationToken ct)
    {
        HeroInfo? hero;
        HeroState state;
        bool inFight;
        await using (var db = await dbf.CreateDbContextAsync(ct))
        {
            hero = await HeroStateAccess.HeroAsync(db, heroId, ct);
            if (hero is null) return null;
            state = await HeroStateAccess.StateAsync(db, heroId, ct);
            inFight = await HeroStateAccess.InFightAsync(db, heroId, ct);
        }

        var books = await BooksAsync(hero, ct);
        ExtraDieChoice? extraDie;
        await using (var db = await dbf.CreateDbContextAsync(ct))
            extraDie = await HeroStateAccess.ExtraDieAsync(db, hero, books.Uses, ct);
        return RestReads.Of(hero, state, books, inFight, options, extraDie);
    }

    /// <summary>The books with what a rest asks of the hero's Bastions.</summary>
    private async Task<HeroBooks> BooksAsync(HeroInfo hero, CancellationToken ct)
    {
        var books = await HeroStateAccess.BooksAsync(classes, uses, logger, hero, ct, charges, bonuses);
        if (books.Bonuses is null || bastions is null) return books;
        await using var db = await dbf.CreateDbContextAsync(ct);
        return books with { Facilities = await HeroStateAccess.BastionFacilitiesAsync(db, bastions, logger, hero, ct) };
    }

    // ---- one hero ----

    public Task<RestResult> StartShortAsync(long heroId, CancellationToken ct) => ChangeAsync(heroId, null,
        (hero, row, books) =>
        {
            if (row.ShortRest is not null) return Step.Refused(row, RestRefusal.AlreadyOpen);
            var refusal = RestRules.CanStart(RestKind.Short, HeroStateRules.Read(hero.Sheet, row, books), hero.Edition);
            if (refusal != RestRefusal.None) return Step.Refused(row, refusal);
            var next = HeroStateRules.Copy(row);
            next.ShortRest = new OpenShortRest(Now(), [], null);
            return new Step(next);
        }, ct);

    public Task<RestResult> RollAsync(long heroId, int size, CancellationToken ct) => ChangeAsync(heroId, null,
        (hero, row, books) =>
        {
            // A size that is no die has no pool, which the rules refuse whatever the face.
            var face = size is > 1 and <= 100 ? random.Next(1, size + 1) : 1;
            var (next, roll, refusal) = RestRules.RollHitDie(hero.Sheet, row, books, hero.Edition, size, face);
            return new Step(next, refusal, roll);
        }, ct);

    public async Task<RestResult> FinishShortAsync(long heroId, ShortRestOptions options, CancellationToken ct)
    {
        // The party's sheets are read before the row is locked, as the books are.
        var die = 0;
        if (options.ExtraDie)
        {
            await using var db = await dbf.CreateDbContextAsync(ct);
            if (await HeroStateAccess.HeroAsync(db, heroId, ct) is { } found)
            {
                var list = await uses.ListAsync(found.Edition, ct);
                die = (await HeroStateAccess.ExtraDieAsync(db, found, list, ct))?.Size ?? 0;
            }
        }

        return await ChangeAsync(heroId, RestKind.Short, (hero, row, books) =>
        {
            var face = die > 0 ? random.Next(1, die + 1) : 0;
            var outcome = RestRules.FinishShort(hero.Sheet, row, books, hero.Edition, options, die, face);
            return new Step(
                outcome.Next, outcome.Refusal, Gains: outcome.Refusal == RestRefusal.None ? outcome.Gains : null);
        }, ct);
    }

    /// <summary>Closes the open rest: what was rolled stays, nothing else is given.</summary>
    public Task<RestResult> CancelShortAsync(long heroId, CancellationToken ct) => ChangeAsync(heroId, null,
        (_, row, _) =>
        {
            if (row.ShortRest is null) return Step.Refused(row, RestRefusal.NotOpen);
            var next = HeroStateRules.Copy(row);
            next.ShortRest = null;
            return new Step(next);
        }, ct);

    /// <summary>Takes the long rest the page showed: <paramref name="seenStamp"/> is its
    /// <see cref="HeroRestRead.StateStamp"/>.</summary>
    public Task<RestResult> LongAsync(long heroId, LongRestOptions options, DateTime seenStamp, CancellationToken ct) =>
        ChangeAsync(heroId, RestKind.Long, (hero, row, books) =>
        {
            if (row.UpdatedAt != seenStamp) return Step.Refused(row, RestRefusal.Changed);
            var outcome = RestRules.Long(hero.Sheet, row, books, hero.Edition, options, Roll);
            if (outcome.Refusal != RestRefusal.None) return Step.Refused(row, outcome.Refusal);
            outcome.Next.LastLongRestAt = Now();
            return new Step(outcome.Next, Gains: outcome.Gains);
        }, ct);

    // ---- the party ----

    /// <summary>Every active hero of the campaign the user sees, each as <see cref="ReadAsync"/> with the first choices
    /// reads it, in one query per kind of row.</summary>
    public async Task<IReadOnlyList<PartyRestRead>> PartyReadAsync(long campaignId, CancellationToken ct)
    {
        var heroes = new List<(HeroInfo Hero, HeroState State, bool InFight)>();
        await using (var db = await dbf.CreateDbContextAsync(ct))
        {
            var found = await db.Heroes.AsNoTracking()
                .Where(h => h.CampaignId == campaignId && h.Standing == HeroStanding.Active)
                .OrderBy(h => h.Id).Select(h => new { h.Id, h.Name }).ToListAsync(ct);
            if (found.Count == 0) return [];

            var ids = found.Select(h => h.Id).ToArray();
            var campaign = await db.Campaigns.AsNoTracking().Where(c => c.Id == campaignId)
                .Select(c => new { c.Edition, c.Day }).FirstOrDefaultAsync(ct);
            var edition = campaign?.Edition ?? DndVersion.Edition2014;
            var sheets = (await db.HeroSnapshots
                    .FromSql($"""
                        SELECT DISTINCT ON ("HeroId") * FROM "HeroSnapshots" WHERE "HeroId" = ANY({ids})
                         ORDER BY "HeroId", "CreatedAt" DESC, "Id" DESC
                        """)
                    .AsNoTracking().ToListAsync(ct))
                .ToDictionary(s => s.HeroId, s => s.Sheet);
            var states = await db.HeroStates.AsNoTracking().Where(s => ids.Contains(s.HeroId))
                .ToDictionaryAsync(s => s.HeroId, ct);
            var fighting = (await db.Database
                    .SqlQuery<long>($"""SELECT h AS "Value" FROM unnest({ids}) h WHERE app_hero_in_fight(h)""")
                    .ToListAsync(ct))
                .ToHashSet();
            // The party card shows what a party rest would answer.
            if (await FightRunsAsync(db, campaignId, ct)) fighting.UnionWith(ids);

            var seesSecrets = await HeroStateAccess.SeesSecretsAsync(db, ids, ct);
            heroes.AddRange(found.Select(h => (
                new HeroInfo(h.Id, campaignId, edition, h.Name, sheets.GetValueOrDefault(h.Id) ?? new CharacterSheet(),
                    SeesSecrets: seesSecrets.Contains(h.Id))
                {
                    Day = campaign?.Day ?? 1,
                },
                states.GetValueOrDefault(h.Id) ?? new HeroState { HeroId = h.Id },
                fighting.Contains(h.Id))));
        }

        var party = new List<PartyRestRead>();
        var sheetsOfParty = heroes.Select(h => h.Hero.Sheet).ToList();
        ExtraDieChoice? extraDie = null;
        foreach (var (hero, state, inFight) in heroes)
        {
            var books = await BooksAsync(hero, ct);
            // One campaign, one edition: the same die for everyone.
            if (party.Count == 0) extraDie = RestRules.ExtraDie(sheetsOfParty, books.Uses);
            party.Add(new PartyRestRead(
                hero.Id, hero.Name, RestReads.Of(hero, state, books, inFight, new LongRestOptions(), extraDie)));
        }

        return party;
    }

    /// <summary>A long rest, at once, for those of the campaign's heroes who may take one. <paramref name="seen"/> is the
    /// <see cref="HeroRestRead.StateStamp"/> the page showed for each: a hero that changed since is left out.
    /// <paramref name="inBastion"/> names the heroes that rested in their Bastion.</summary>
    public async Task<PartyRestResult> PartyLongAsync(
        long campaignId, IReadOnlyDictionary<long, DateTime> seen, CancellationToken ct,
        IReadOnlySet<long>? inBastion = null)
    {
        IReadOnlyList<long> heroIds = [.. seen.Keys];
        var books = await PartyBooksAsync(heroIds, ct);
        var unknown = new List<(long, string, IReadOnlyList<string>)>();
        var result = await PartyAsync(campaignId, heroIds, async db =>
        {
            unknown.Clear(); // a try that lost its connection starts again
            var rested = new List<long>();
            var notRested = new List<(long, string, RestRefusal)>();
            var log = new List<(RestLogHero Hero, long? EntryId)>();
            var wrote = false;
            var rows = await LockPartyAsync(db, campaignId, heroIds, ct);
            var fight = await FightRunsAsync(db, campaignId, ct);
            foreach (var row in rows)
            {
                var hero = (await HeroStateAccess.HeroAsync(db, row.HeroId, ct))!;
                if (hero.Standing != HeroStanding.Active) continue; // died or was replaced while this waited for its row
                var found = books.GetValueOrDefault(hero.Id) ?? NoBooks(hero.Edition);
                var refusal = fight || await HeroStateAccess.InFightAsync(db, row.HeroId, ct) ? RestRefusal.InFight
                    : row.UpdatedAt != seen[hero.Id] ? RestRefusal.Changed
                    : RestRefusal.None;
                var outcome = refusal == RestRefusal.None
                    ? RestRules.Long(
                        hero.Sheet, row, found, hero.Edition,
                        new LongRestOptions(InBastion: inBastion?.Contains(hero.Id) == true), Roll)
                    : null;
                if (outcome is null || outcome.Refusal != RestRefusal.None)
                {
                    notRested.Add((hero.Id, hero.Name, outcome?.Refusal ?? refusal));
                    continue;
                }

                // Asked before the save, which changes the row.
                var missing = HeroStateRules.Read(hero.Sheet, row, found).ClassesWithoutHitDie;
                if (missing.Count > 0 && row.SpentHitDice.Values.Any(n => n > 0))
                    unknown.Add((hero.Id, hero.Name, missing));

                outcome.Next.LastLongRestAt = Now();
                await HeroStateAccess.SaveAsync(db, row, outcome.Next, time, ct);
                rested.Add(hero.Id);
                log.Add((new RestLogHero(hero.Id, hero.Name, RestLine.From(outcome.Gains)), null));
            }

            if (log.Count > 0) wrote = await JournalAsync(db, campaignId, RestKind.Long, log, ct);
            return new PartyStep(new PartyRestResult(rested, notRested), rested, wrote);
        }, ct);
        return result.Rested.Count > 0 ? result with { UnknownDice = unknown } : result;
    }

    /// <summary>Opens a short rest for each of the campaign's <paramref name="heroIds"/> who may take one; a rest of
    /// their own that is open already joins, with what was rolled. One that is in a party's entry already stays as it is.
    /// The players roll their own.</summary>
    public Task<PartyRestResult> PartyShortAsync(long campaignId, IReadOnlyList<long> heroIds, CancellationToken ct) =>
        PartyAsync(campaignId, heroIds, async db =>
        {
            var rested = new List<long>();
            var joining = new List<(HeroState Row, HeroInfo Hero)>();
            var notRested = new List<(long, string, RestRefusal)>();
            var rows = await LockPartyAsync(db, campaignId, heroIds, ct);
            var fight = await FightRunsAsync(db, campaignId, ct);
            foreach (var row in rows)
            {
                var hero = (await HeroStateAccess.HeroAsync(db, row.HeroId, ct))!;
                if (hero.Standing != HeroStanding.Active) continue; // died or was replaced while this waited for its row
                var refusal = fight || await HeroStateAccess.InFightAsync(db, row.HeroId, ct) ? RestRefusal.InFight
                    : row.ShortRest is not null ? RestRefusal.None
                    : RestRules.CanStart(
                        RestKind.Short, HeroStateRules.Read(hero.Sheet, row, NoBooks(hero.Edition)), hero.Edition);
                if (refusal != RestRefusal.None)
                {
                    notRested.Add((hero.Id, hero.Name, refusal));
                    continue;
                }

                rested.Add(hero.Id);
                if (row.ShortRest?.LogEntryId is null) joining.Add((row, hero));
            }

            var result = new PartyRestResult(rested, notRested);
            if (joining.Count == 0) return new PartyStep(result, [], false);

            var entry = await AddEntryAsync(db, campaignId, RestKind.Short,
                [.. joining.Select(j => new RestLogHero(j.Hero.Id, j.Hero.Name, null))], ct);
            foreach (var (row, _) in joining)
            {
                var next = HeroStateRules.Copy(row);
                next.ShortRest = (row.ShortRest ?? new OpenShortRest(Now(), [], null)) with { LogEntryId = entry };
                await HeroStateAccess.SaveAsync(db, row, next, time, ct);
            }

            return new PartyStep(result, [.. joining.Select(j => j.Hero.Id)], true);
        }, ct);

    /// <summary>Finishes every open short rest of the campaign's heroes; what a player may choose stays unused.</summary>
    public async Task<PartyRestResult> FinishPartyShortAsync(
        long campaignId, CancellationToken ct, IReadOnlySet<long>? inBastion = null)
    {
        List<long> open;
        await using (var db = await dbf.CreateDbContextAsync(ct))
        {
            open = await db.Heroes.AsNoTracking()
                .Where(h => h.CampaignId == campaignId && h.Standing == HeroStanding.Active).Select(h => h.Id)
                .ToListAsync(ct);
        }

        var books = await PartyBooksAsync(open, ct);
        return await PartyAsync(campaignId, [], async db =>
        {
            // A rest finished or cancelled while this waits for its row is no longer open, and left out.
            var rows = await db.HeroStates
                .FromSql($"""
                    SELECT s.* FROM "HeroStates" s JOIN "Heroes" h ON h."Id" = s."HeroId"
                     WHERE h."CampaignId" = {campaignId} AND h."Standing" = 'Active' AND s."ShortRest" IS NOT NULL
                     ORDER BY s."HeroId" FOR UPDATE OF s
                    """)
                .AsTracking().ToListAsync(ct);
            var rested = new List<long>();
            var notRested = new List<(long, string, RestRefusal)>();
            var log = new List<(RestLogHero Hero, long? EntryId)>();
            var wrote = false;
            foreach (var row in rows)
            {
                var hero = (await HeroStateAccess.HeroAsync(db, row.HeroId, ct))!;
                if (await HeroStateAccess.InFightAsync(db, row.HeroId, ct))
                {
                    notRested.Add((hero.Id, hero.Name, RestRefusal.InFight));
                    continue;
                }

                // A hero made after the books were read would lose its counters; it is left for another press.
                if (!books.TryGetValue(hero.Id, out var found))
                {
                    notRested.Add((hero.Id, hero.Name, RestRefusal.Changed));
                    continue;
                }

                var outcome = RestRules.FinishShort(
                    hero.Sheet, row, found, hero.Edition,
                    new ShortRestOptions(InBastion: inBastion?.Contains(hero.Id) == true), 0, 0);
                if (outcome.Refusal != RestRefusal.None)
                {
                    notRested.Add((hero.Id, hero.Name, outcome.Refusal));
                    continue;
                }

                var entry = row.ShortRest!.LogEntryId;
                await HeroStateAccess.SaveAsync(db, row, outcome.Next, time, ct);
                rested.Add(hero.Id);
                log.Add((new RestLogHero(hero.Id, hero.Name, RestLine.From(outcome.Gains)), entry));
            }

            if (log.Count > 0) wrote = await JournalAsync(db, campaignId, RestKind.Short, log, ct);
            return new PartyStep(new PartyRestResult(rested, notRested), rested, wrote);
        }, ct);
    }

    // ---- shared ----

    /// <summary>What a rule makes of the locked state.</summary>
    private sealed record Step(
        HeroState Next, RestRefusal Refusal = RestRefusal.None, RolledHitDie? Roll = null, RestGains? Gains = null)
    {
        public static Step Refused(HeroState state, RestRefusal refusal) => new(state, refusal);
    }

    private sealed record Told(long? CampaignId, bool Log);

    private DateTime Now() => time.GetUtcNow().UtcDateTime;

    /// <summary>Item charges are rolled here, by the server.</summary>
    private int Roll(string dice) => ItemChargeRules.Roll(dice, size => random.Next(1, size + 1));

    private static IReadOnlyList<LiveSignal> Signals(long campaignId, IReadOnlyList<long> heroIds, bool log)
    {
        var signals = heroIds.Select(id => LiveSignal.Campaign(campaignId, CampaignPart.Party, id)).ToList();
        if (log) signals.Add(LiveSignal.Campaign(campaignId, CampaignPart.Log));
        return signals;
    }

    /// <summary>One hero's locked read-change-save. A step with gains finishes a rest of kind
    /// <paramref name="journal"/>, which a campaign's log keeps.</summary>
    private async Task<RestResult> ChangeAsync(
        long heroId, RestKind? journal,
        Func<HeroInfo, HeroState, HeroBooks, Step> rule, CancellationToken ct)
    {
        var notAllowed = new RestResult(null, RestRefusal.NotAllowed);
        // The books are asked before the row is locked, never while it is.
        HeroBooks books;
        await using (var db = await dbf.CreateDbContextAsync(ct))
        {
            var hero = await HeroStateAccess.HeroAsync(db, heroId, ct);
            if (hero is null) return notAllowed;
            books = await BooksAsync(hero, ct);
        }

        var result = notAllowed;
        var written = await _write.RunInTransactionAsync(
            async db =>
            {
                // Set on every way through, so nothing is left of a try that lost its connection.
                result = notAllowed;

                var row = await HeroStateAccess.LockAsync(db, heroId, ct);
                // A dead hero's row can't be locked by anyone, so the hero is read either way.
                var hero = await HeroStateAccess.HeroAsync(db, heroId, ct);
                if (hero is { Standing: HeroStanding.Dead })
                {
                    var stored = await HeroStateAccess.StateAsync(db, heroId, ct);
                    result = new RestResult(HeroStateRules.Read(hero.Seen, stored, books), RestRefusal.MarkedDead);
                    return Change.Nothing<Told>();
                }

                if (row is null || hero is null) return Change.Nothing<Told>();

                if (await HeroStateAccess.InFightAsync(db, heroId, ct))
                {
                    result = new RestResult(HeroStateRules.Read(hero.Seen, row, books), RestRefusal.InFight);
                    return Change.Nothing<Told>();
                }

                // Read before the save: finishing clears it.
                var entry = row.ShortRest?.LogEntryId;
                var step = rule(hero, row, books);
                result = new RestResult(
                    HeroStateRules.Read(hero.Seen, step.Next, books), step.Refusal, step.Roll, step.Gains);
                if (step.Refusal != RestRefusal.None) return Change.Nothing<Told>();

                if (!await HeroStateAccess.SaveAsync(db, row, step.Next, time, ct)) return Change.Nothing<Told>();

                var log = journal is { } kind && step.Gains is { } gains && hero.CampaignId is { } campaignId
                          && await JournalAsync(db, campaignId, kind,
                              [(new RestLogHero(hero.Id, hero.Name, RestLine.From(gains)),
                                  kind == RestKind.Short ? entry : null)], ct);
                return Change.Done(new Told(hero.CampaignId, log));
            },
            told => told.CampaignId is { } c
                ? Signals(c, [heroId], told.Log)
                : LiveSignal.None("a practice hero has no campaign to tell"),
            ct);

        return written is Refused or Conflict ? notAllowed : result;
    }

    /// <summary>What a party call did: its answer, the heroes it saved and whether the log changed.</summary>
    private sealed record PartyStep(PartyRestResult Result, IReadOnlyList<long> Saved, bool Log);

    /// <summary>A call for the party: one transaction, for the campaign's Owner and Co-DMs only. Anyone else is told
    /// <see cref="RestRefusal.NotAllowed"/> for the named heroes they can see.</summary>
    private async Task<PartyRestResult> PartyAsync(
        long campaignId, IReadOnlyList<long> heroIds, Func<AppDbContext, Task<PartyStep>> rest, CancellationToken ct)
    {
        var result = NobodyRested;
        var written = await _write.RunInTransactionAsync(
            async db =>
            {
                result = NobodyRested;
                if (!await RunsPartyAsync(db, campaignId, ct))
                {
                    result = new PartyRestResult([], await RefusedAsync(db, campaignId, heroIds, ct));
                    return Change.Nothing<PartyStep>();
                }

                var step = await rest(db);
                result = step.Result;
                return step.Saved.Count > 0 ? Change.Done(step) : Change.Nothing<PartyStep>();
            },
            step => Signals(campaignId, step.Saved, step.Log),
            ct);

        return written is Refused or Conflict ? NobodyRested : result;
    }

    /// <summary>The database is asked, as its policies ask it.</summary>
    private static Task<bool> RunsPartyAsync(AppDbContext db, long campaignId, CancellationToken ct) =>
        db.Database.SqlQuery<bool>($"""
            SELECT (NOT app_campaign_archived({campaignId})
                    AND COALESCE(app_campaign_role({campaignId}) IN ('Owner','CoDm'), false)) AS "Value"
            """).SingleAsync(ct);

    /// <summary>A party rests only between fights, also an empty one. Only the Owner and Co-DMs (and admins) see the
    /// fight's row, and they are who may rest the party.</summary>
    private static Task<bool> FightRunsAsync(AppDbContext db, long campaignId, CancellationToken ct) =>
        db.Combats.AnyAsync(c => c.CampaignId == campaignId && c.Status == CombatStatus.Active, ct);

    private static async Task<IReadOnlyList<(long, string, RestRefusal)>> RefusedAsync(
        AppDbContext db, long campaignId, IReadOnlyList<long> heroIds, CancellationToken ct)
    {
        var heroes = await db.Heroes.AsNoTracking()
            .Where(h => h.CampaignId == campaignId && h.Standing == HeroStanding.Active && heroIds.Contains(h.Id))
            .OrderBy(h => h.Id).Select(h => new { h.Id, h.Name }).ToListAsync(ct);
        return [.. heroes.Select(h => (h.Id, h.Name, RestRefusal.NotAllowed))];
    }

    /// <summary>The rows of those heroes that are the campaign's and active, locked in the order of their ids, so two
    /// calls cannot wait for each other.</summary>
    private static Task<List<HeroState>> LockPartyAsync(
        AppDbContext db, long campaignId, IReadOnlyList<long> heroIds, CancellationToken ct)
    {
        var ids = heroIds.ToArray();
        return db.HeroStates
            .FromSql($"""
                SELECT s.* FROM "HeroStates" s JOIN "Heroes" h ON h."Id" = s."HeroId"
                 WHERE h."CampaignId" = {campaignId} AND h."Standing" = 'Active' AND s."HeroId" = ANY({ids})
                 ORDER BY s."HeroId" FOR UPDATE OF s
                """)
            .AsTracking().ToListAsync(ct);
    }

    private async Task<Dictionary<long, HeroBooks>> PartyBooksAsync(
        IReadOnlyList<long> heroIds, CancellationToken ct)
    {
        var heroes = new List<HeroInfo>();
        await using (var db = await dbf.CreateDbContextAsync(ct))
        {
            foreach (var id in heroIds.Distinct())
                if (await HeroStateAccess.HeroAsync(db, id, ct) is { } hero)
                    heroes.Add(hero);
        }

        var books = new Dictionary<long, HeroBooks>();
        foreach (var hero in heroes)
            books[hero.Id] = await BooksAsync(hero, ct);
        return books;
    }

    /// <summary>Writes finished rests to the campaign's log: each into the party entry that names it, the others (and
    /// those whose entry is gone) together into a new one. True: every call writes something.</summary>
    private async Task<bool> JournalAsync(
        AppDbContext db, long campaignId, RestKind kind, IReadOnlyList<(RestLogHero Hero, long? EntryId)> heroes,
        CancellationToken ct)
    {
        var alone = new List<RestLogHero>();
        foreach (var (hero, entry) in heroes)
        {
            if (entry is not { } id || !await AddLineAsync(db, hero, id, ct)) alone.Add(hero);
        }

        if (alone.Count > 0) await AddEntryAsync(db, campaignId, kind, alone, ct);
        return true;
    }

    private static Task<bool> AddLineAsync(AppDbContext db, RestLogHero hero, long entryId, CancellationToken ct)
    {
        var line = RestLog.Write(hero.Gains!);
        return db.Database
            .SqlQuery<bool>($"""SELECT app_rest_log_add({hero.HeroId}, {entryId}, {line}::jsonb) AS "Value" """)
            .SingleAsync(ct);
    }

    /// <summary>A revealed entry, written as the caller.</summary>
    private async Task<long> AddEntryAsync(
        AppDbContext db, long campaignId, RestKind kind, IReadOnlyList<RestLogHero> heroes, CancellationToken ct)
    {
        var entry = new CampaignLogEntry
        {
            CampaignId = campaignId,
            UserId = await db.Database.SqlQuery<long>($"""SELECT app_user_id() AS "Value" """).SingleAsync(ct),
            Kind = CampaignLogKind.Rest,
            CreatedAt = Now(),
            PayloadJson = RestLog.Write(new RestLogPayload(kind, heroes)),
        };
        db.CampaignLogEntries.Add(entry);
        await db.SaveChangesAsync(ct);
        return entry.Id;
    }
}