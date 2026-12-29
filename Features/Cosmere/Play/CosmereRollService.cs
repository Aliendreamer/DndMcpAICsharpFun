using System.Text.Json;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Campaigns.Access;
using DndMcpAICsharpFun.Features.Campaigns.Writes;
using DndMcpAICsharpFun.Features.Cosmere.Heroes;
using DndMcpAICsharpFun.Features.Dice;
using DndMcpAICsharpFun.Features.Live;
using DndMcpAICsharpFun.Infrastructure.Persistence;
using DndMcpAICsharpFun.Infrastructure.Persistence.DbSession;

using Microsoft.EntityFrameworkCore;

namespace DndMcpAICsharpFun.Features.Cosmere.Play;

/// <summary><c>Gone</c>: the roll isn't there any more, or what was asked of it is done already.</summary>
public enum TestRefusal { None, NotAllowed, NotYourHero, Invalid, LookOnly, NoBook, Gone }

/// <param name="EntryId">The roll's entry in the log; null when nothing was rolled.</param>
public sealed record TestOutcome(TestRefusal Refusal, long? EntryId = null);

/// <summary>What a page asks for. It holds no face, no modifier and no total: those are the server's.</summary>
/// <param name="HeroId">Null for a test of nobody on the sheet list, whose bonus is typed.</param>
/// <param name="Note">What the roll is for, in the words of who rolls.</param>
public sealed record CosmereTest(
    long? HeroId, string? Skill, int Bonus = 0, bool Stakes = false, Edge D20 = Edge.None, Edge Plot = Edge.None,
    int MoreOpportunity = 0, int MoreComplication = 0, string? Note = null);

/// <summary>A hero the caller can roll for.</summary>
/// <param name="Skills">Empty when the sheet or the handbook can't be read.</param>
/// <param name="Conditions">What the hero has, to think of before a roll: the app counts only the one with a number.</param>
public sealed record TestHero(long Id, string Name, IReadOnlyList<WorkedSkill> Skills, IReadOnlyList<ConditionView> Conditions);

/// <param name="History">The newest first.</param>
/// <param name="Stakes">A DM has raised the stakes for the table.</param>
/// <param name="Rules">Null when the handbook isn't there or can't be read.</param>
public sealed record CosmereRolls(
    IReadOnlyList<CampaignLogEntry> History, bool Stakes, bool IsDm, bool CanRoll, IReadOnlyList<TestHero> Heroes, PlayRules? Rules);

/// <summary>
/// The dice at the table of a Cosmere campaign, and the only way pages reach them. Every call asks for the caller's role
/// and hero anew; the faces come from the server. A player may not change a log entry in the database, so choosing a face
/// and spending write in system mode, and this class is their guard. Never logs a face, a name or a purpose.
/// </summary>
public sealed class CosmereRollService(
    IDbContextFactory<AppDbContext> dbf, CampaignAccess access, DbSessionContext session, CampaignLogRepository logs,
    CosmereHeroRepository heroes, CosmereHeroes books, TableStakes stakes, IRandomSource random, TimeProvider clock,
    ILiveAnnouncer? live = null)
{
    public const string TestLabel = "Skill test";
    public const int MostBonus = 50;
    public const int MostRange = 10;

    private const string Reason = "cosmere roll";

    private sealed record Changed(long? Hero);

    private readonly CampaignWriter _write = new(dbf, live);
    private readonly DiceRoller _dice = new(random);

    /// <summary>What the caller sees at the table's dice; null when they can't see the campaign.</summary>
    public async Task<CosmereRolls?> GetAsync(long campaignId, long userId, CancellationToken ct)
    {
        if (await access.ForAsync(campaignId, userId, ct) is not { CanSee: true } info) return null;
        var history = await logs.GetRollsAsync(campaignId, userId);
        await using var db = await dbf.CreateDbContextAsync(ct);
        var world = await WorldAsync(db, campaignId, ct);
        var book = world is { } known ? await books.RulebookAsync(known, ct) : null;
        var playing = await PlayingAsync(campaignId, userId, ct);
        var mine = playing is null
            ? []
            : (await heroes.InCampaignAsync(campaignId, ct))
                .Where(h => h.Hero.Standing == HeroStanding.Active && (playing.IsDm || h.Hero.UserId == userId))
                .Select(h => new TestHero(
                    h.Hero.Id, h.Hero.Name,
                    book is null || h.Version.Sheet.Unreadable ? [] : CosmereSheetRules.Work(h.Version.Sheet, book).Skills,
                    book is null ? [] : ConditionView.Of(h.State.Play, book, h.Day)))
                .ToList();
        return new(
            history, !info.IsArchived && stakes.Raised(campaignId), playing is { IsDm: true }, playing is not null, mine, book?.Rules.Play);
    }

    private static Task<CosmereWorld?> WorldAsync(AppDbContext db, long campaignId, CancellationToken ct) =>
        db.Campaigns.AsNoTracking().Where(c => c.Id == campaignId).Select(c => c.World).FirstOrDefaultAsync(ct);

    /// <summary>Rolls a test and writes it into the log.</summary>
    public async Task<TestOutcome> TestAsync(long campaignId, long userId, CosmereTest test, CancellationToken ct)
    {
        if (session.IsReadOnly) return new(TestRefusal.LookOnly);
        if (await PlayingAsync(campaignId, userId, ct) is not { } info) return new(TestRefusal.NotAllowed);
        var note = string.IsNullOrWhiteSpace(test.Note) ? null : test.Note.Trim();
        if (Math.Abs(test.Bonus) > MostBonus || test.MoreOpportunity is < 0 or > MostRange || test.MoreComplication is < 0 or > MostRange
            || note?.Length > RollService.MaxPurposeLength || test.HeroId is null && test.Skill is not null)
            return new(TestRefusal.Invalid);

        var world = info.World;
        CosmereHero? hero = null;
        if (test.HeroId is { } heroId)
        {
            hero = await HeroAsync(info, userId, heroId, ct);
            if (hero is null) return new(TestRefusal.NotYourHero);
        }

        if (await books.RulebookAsync(world, ct) is not { } book) return new(TestRefusal.NoBook);
        var tired = hero is null ? 0 : AilmentRules.Exhausted(hero.State.Play, book.Rules.Play, hero.Day);
        var modifier = 0;
        if (test.Skill is not null)
        {
            if (hero!.Version.Sheet.Unreadable
                || CosmereSheetRules.Work(hero.Version.Sheet, book).Skills.FirstOrDefault(s => s.Name == test.Skill) is not { } skill)
                return new(TestRefusal.Invalid);
            modifier = skill.Modifier;
        }

        // The table's stakes are read now: the page may not know yet that a DM raised them.
        var pool = new TestPool(
            modifier, test.Bonus, tired, test.Stakes || stakes.Raised(campaignId), test.D20, test.Plot, test.MoreOpportunity, test.MoreComplication);
        var roll = CosmereDice.Roll(test.Skill, pool, book.Rules.Play, random);
        var label = string.Join(", ", new[] { test.Skill ?? TestLabel, note }.OfType<string>());
        return await AddAsync(info, userId, label, Payload(roll, hero, Roller(info, hero), label), ct);
    }

    /// <summary>Rolls any dice, for nothing the books count.</summary>
    public async Task<TestOutcome> DiceAsync(
        long campaignId, long userId, IReadOnlyDictionary<int, int> counts, int bonus, CancellationToken ct)
    {
        if (session.IsReadOnly) return new(TestRefusal.LookOnly);
        if (await PlayingAsync(campaignId, userId, ct) is not { } info) return new(TestRefusal.NotAllowed);
        if (!DicePool.TryCreate(counts, RollMode.Normal, bonus, out var pool, out _)) return new(TestRefusal.Invalid);
        var empty = new RollLogPayload("", "", 0, [], [], nameof(RollMode.Normal), Roller(info, null));
        return await AddAsync(
            info, userId, RollService.FreeRollLabel, CampaignLogRepository.PayloadWithResult(empty, _dice.Roll(pool), rerolled: false), ct);
    }

    /// <summary>Keeps another face of a die that was rolled twice: the roller or a DM with an advantage, a DM with a disadvantage.</summary>
    public Task<TestRefusal> KeepAsync(long campaignId, long userId, long entryId, TestDie die, int place, CancellationToken ct) =>
        ChangeAsync(campaignId, userId, entryId, (info, entry, test, _) =>
        {
            var edge = die == TestDie.D20 ? test.D20.Edge : test.Plot?.Edge ?? Edge.None;
            if (!TestRights.MayKeep(info.IsDm, entry.UserId == userId, edge)) return (TestRefusal.NotAllowed, null, 0);
            return CosmereDice.Keep(test, die, place) is { } kept ? (TestRefusal.None, kept, 0) : (TestRefusal.Gone, null, 0);
        }, ct);

    /// <summary>Spends an Opportunity (the roller or a DM) or a Complication (a DM), with what it does to the hero's focus.</summary>
    public Task<TestRefusal> SpendAsync(long campaignId, long userId, long entryId, TestDie die, string id, CancellationToken ct) =>
        ChangeAsync(campaignId, userId, entryId, (info, entry, test, rules) =>
        {
            if (test.Total is null || test.Sides.FirstOrDefault(s => s.Die == die) is not { } side) return (TestRefusal.Gone, null, 0);
            if (!TestRights.MaySpend(info.IsDm, entry.UserId == userId, side.Kind)) return (TestRefusal.NotAllowed, null, 0);
            if ((side.Kind == PlotKind.Opportunity ? rules.Opportunities : rules.Complications).FirstOrDefault(s => s.Id == id) is not { } way)
                return (TestRefusal.Invalid, null, 0);
            return CosmereDice.Spend(test, die, id) is { } spent ? (TestRefusal.None, spent, way.Focus) : (TestRefusal.Gone, null, 0);
        }, ct);

    /// <summary>A DM raises the stakes for every test of the table, or lowers them.</summary>
    public async Task<TestRefusal> RaiseAsync(long campaignId, long userId, bool raised)
    {
        if (session.IsReadOnly) return TestRefusal.LookOnly;
        if (await PlayingAsync(campaignId, userId, CancellationToken.None) is not { IsDm: true }) return TestRefusal.NotAllowed;
        if (stakes.Set(campaignId, raised)) live?.CampaignChanged(campaignId, CampaignPart.Rolls);
        return TestRefusal.None;
    }

    private sealed record Playing(long CampaignId, bool IsDm, string Name, CosmereWorld World);

    /// <summary>The caller at this table; null for who doesn't play here, an archived campaign and one of another game.</summary>
    private async Task<Playing?> PlayingAsync(long campaignId, long userId, CancellationToken ct)
    {
        if (await access.ForAsync(campaignId, userId, ct) is not
            {
                Game: GameSystem.Cosmere, IsArchived: false, Role: CampaignRole.Owner or CampaignRole.CoDm or CampaignRole.Player,
            } info) return null;
        await using var db = await dbf.CreateDbContextAsync(ct);
        var world = await WorldAsync(db, campaignId, ct);
        var name = await db.Users.AsNoTracking().Where(u => u.Id == userId).Select(u => u.Username).FirstOrDefaultAsync(ct);
        return world is { } known ? new(campaignId, info.Role != CampaignRole.Player, name ?? "", known) : null;
    }

    /// <summary>An active hero of the campaign: the player's own, or any for a DM.</summary>
    private async Task<CosmereHero?> HeroAsync(Playing info, long userId, long heroId, CancellationToken ct) =>
        await heroes.GetAsync(heroId, ct) is { Hero.Standing: HeroStanding.Active } hero && hero.Hero.CampaignId == info.CampaignId
        && (info.IsDm || hero.Hero.UserId == userId)
            ? hero
            : null;

    private static string Roller(Playing info, CosmereHero? hero) => hero?.Hero.Name ?? (info.IsDm ? RollService.DmName : info.Name);

    private static RollLogPayload Payload(TestRoll roll, CosmereHero? hero, string? roller, string? purpose) => WithTest(
        new RollLogPayload("", "", 0, [], [], nameof(RollMode.Normal), roller, purpose, HeroId: hero?.Hero.Id), roll);

    /// <summary>The test with the fields every reader of the log knows. An open one has no total yet, and its line says so.</summary>
    private static RollLogPayload WithTest(RollLogPayload payload, TestRoll test) => payload with
    {
        Expression = test.Plot is null ? "d20" : "d20 + plot die",
        Breakdown = CosmereDice.Text(test),
        Total = test.Total ?? 0,
        Dice = test.D20.Faces,
        Kept = [test.D20.Face],
        Bonus = test.Modifier + test.Bonus,
        Test = test,
    };

    private async Task<TestOutcome> AddAsync(Playing info, long userId, string label, RollLogPayload payload, CancellationToken ct)
    {
        var saved = await _write.RunAsync(
            async db =>
            {
                var entry = new CampaignLogEntry
                {
                    CampaignId = info.CampaignId,
                    UserId = userId,
                    Kind = CampaignLogKind.Roll,
                    Label = label,
                    CreatedAt = clock.GetUtcNow().UtcDateTime,
                    PayloadJson = JsonSerializer.Serialize(payload),
                };
                db.CampaignLogEntries.Add(entry);
                await db.SaveChangesAsync(ct);
                return Change.Done(entry.Id);
            },
            id => [LiveSignal.Campaign(info.CampaignId, CampaignPart.Rolls, id)],
            ct);
        return saved is Saved<long> done ? new(TestRefusal.None, done.Value) : new(TestRefusal.NotAllowed);
    }

    private delegate (TestRefusal Refusal, TestRoll? Test, int Focus) Step(Playing info, CampaignLogEntry entry, TestRoll test, PlayRules rules);

    /// <summary>One change of a stored test, with the entry's row held, so of two presses the second sees what the first did.</summary>
    private async Task<TestRefusal> ChangeAsync(long campaignId, long userId, long entryId, Step step, CancellationToken ct)
    {
        if (session.IsReadOnly) return TestRefusal.LookOnly;
        if (await PlayingAsync(campaignId, userId, ct) is not { } info) return TestRefusal.NotAllowed;
        if (await books.RulebookAsync(info.World, ct) is not { } book) return TestRefusal.NoBook;
        // Read as the caller, before the writes that no longer ask who it is.
        var party = (await heroes.InCampaignAsync(campaignId, ct)).Where(h => h.Hero.Standing == HeroStanding.Active).ToDictionary(h => h.Hero.Id);

        var refusal = TestRefusal.Gone;
        using var system = session.EnterSystemMode(Reason, quiet: true);
        var saved = await _write.RunInTransactionAsync(
            async db =>
            {
                refusal = TestRefusal.Gone;
                var entry = (await db.CampaignLogEntries
                    .FromSql($"""SELECT * FROM "CampaignLogEntries" WHERE "Id" = {entryId} AND "CampaignId" = {campaignId} AND "Kind" = 'Roll' FOR UPDATE""")
                    .AsNoTracking().ToListAsync(ct)).SingleOrDefault();
                if (entry is null || JsonSerializer.Deserialize<RollLogPayload>(entry.PayloadJson) is not { Test: { } test } payload)
                    return Change.Nothing<Changed>();

                (refusal, var next, var focus) = step(info, entry, test, book.Rules.Play);
                if (next is null) return Change.Nothing<Changed>();
                var json = JsonSerializer.Serialize(WithTest(payload, next));
                await db.CampaignLogEntries.Where(e => e.Id == entryId).ExecuteUpdateAsync(s => s.SetProperty(e => e.PayloadJson, json), ct);

                // A hero that died or left meanwhile keeps what it had.
                if (focus == 0 || payload.HeroId is not { } heroId || !party.TryGetValue(heroId, out var hero) || hero.Version.Sheet.Unreadable)
                    return Change.Done(new Changed(null));
                var most = CosmereSheetRules.Work(hero.Version.Sheet, book).Numbers[CosmereNumber.Focus].Amount ?? 0;
                var now = clock.GetUtcNow().UtcDateTime;
                await db.CosmereHeroStates.Where(s => s.HeroId == heroId).ExecuteUpdateAsync(s => s
                    .SetProperty(x => x.Focus, x => Math.Max(0, Math.Min(Math.Max(most, x.Focus), x.Focus + focus)))
                    .SetProperty(x => x.UpdatedAt, now), ct);
                return Change.Done(new Changed(heroId));
            },
            done => done.Hero is { } hero
                ? [LiveSignal.Campaign(campaignId, CampaignPart.Rolls, entryId), LiveSignal.Campaign(campaignId, CampaignPart.Party, hero)]
                : [LiveSignal.Campaign(campaignId, CampaignPart.Rolls, entryId)],
            ct);
        return saved switch
        {
            Saved<Changed> => TestRefusal.None,
            NothingToChange => refusal,
            _ => TestRefusal.NotAllowed,
        };
    }
}