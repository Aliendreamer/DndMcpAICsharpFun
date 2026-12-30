using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Campaigns.Access;
using DndMcpAICsharpFun.Features.Campaigns.Writes;
using DndMcpAICsharpFun.Features.Cosmere.Heroes;
using DndMcpAICsharpFun.Features.Cosmere.Play;
using DndMcpAICsharpFun.Features.Dice;
using DndMcpAICsharpFun.Features.Live;
using DndMcpAICsharpFun.Infrastructure.Persistence;
using DndMcpAICsharpFun.Infrastructure.Persistence.DbSession;

using Microsoft.EntityFrameworkCore;

namespace DndMcpAICsharpFun.Features.Cosmere.Fights;

/// <summary>
/// The attacks of a running fight, and the only way pages reach them: rolling, another face, spending what the test gave, and
/// giving the damage. The faces come from the server. A DM attacks with anyone, a player with their own hero against those
/// they see. Like the fight's own steps, a player's run in system mode, and this class is their guard. A write that takes
/// the fight and heroes holds the fight first, then the heroes by id. Never logs a face, a name or an amount.
/// </summary>
public sealed class CosmereAttacks(
    IDbContextFactory<AppDbContext> dbf, CampaignAccess access, DbSessionContext session, CosmereHeroRepository heroes, CosmereHeroes books,
    TableStakes stakes, IRandomSource random, TimeProvider clock, ILiveAnnouncer? live = null)
{
    public const string NotYours = "You attack with your own hero only, and only someone you see in the fight.";
    public const string Impossible = "That attack can't be rolled. Look at what is picked.";
    public const string GivenAlready = "The damage of this attack was given already, or it isn't there any more.";
    public const string NoGraze = "This attack didn't miss, so there is nothing to graze.";
    public const string NoFocus = "Not enough focus to graze.";
    public const string NoDamage = "This attack does no damage that the app knows. A DM can type it.";
    public const string NoCritical = "Only a hit can become a critical hit, and never a minion's.";
    public const string HeroGone = "This hero isn't in the campaign any more.";

    private const string Reason = "cosmere attack";

    private readonly CampaignWriter _write = new(dbf, live);

    /// <summary>The caller at this fight, read before any write that no longer asks who it is.</summary>
    /// <param name="Party">The active heroes, as the caller may read them.</param>
    private sealed record Table(long CampaignId, long UserId, bool IsDm, HeroRulebook Book, IReadOnlyDictionary<long, CosmereHero> Party)
    {
        public AttackRules Rules => Book.Rules.Fight.Attacks;

        public bool Owns(Fighter? fighter) => fighter?.HeroId is { } id && Party.TryGetValue(id, out var hero) && hero.Hero.UserId == UserId;

        public WorkedSheet? Worked(long? hero) =>
            hero is { } id && Party.TryGetValue(id, out var found) && !found.Version.Sheet.Unreadable
                ? CosmereSheetRules.Work(found.Version.Sheet, Book)
                : null;
    }

    /// <summary>What a step makes of the fight and of the heroes it holds.</summary>
    /// <param name="Next">Null when nothing changes; <paramref name="Problem"/> says why.</param>
    private sealed record Outcome(FightState? Next, string? Problem = null, IReadOnlyList<HeroChange>? Heroes = null);

    private sealed record HeroChange(long Hero, int Health = 0, int Focus = 0, int MostFocus = 0);

    private async Task<(Table? Table, string? Problem)> TableAsync(long campaignId, long userId, CancellationToken ct)
    {
        if (await access.ForAsync(campaignId, userId, ct) is not
            {
                Game: GameSystem.Cosmere, IsArchived: false, Role: CampaignRole.Owner or CampaignRole.CoDm or CampaignRole.Player,
            } info) return (null, CosmereFightService.NotAllowed);
        await using var db = await dbf.CreateDbContextAsync(ct);
        var world = await db.Campaigns.AsNoTracking().Where(c => c.Id == campaignId).Select(c => c.World).FirstOrDefaultAsync(ct);
        if (world is not { } known || await books.RulebookAsync(known, ct) is not { } book) return (null, CosmereHeroes.NoBook);
        var party = (await heroes.InCampaignAsync(campaignId, ct)).Where(h => h.Hero.Standing == HeroStanding.Active).ToDictionary(h => h.Hero.Id);
        return (new(campaignId, userId, info.Role != CampaignRole.Player, book, party), null);
    }

    /// <summary>Rolls the test and the damage dice of an attack. Nobody loses anything by it yet.</summary>
    /// <returns>Why nothing was rolled; null when it was.</returns>
    public async Task<string?> RollAsync(long campaignId, long userId, long fightId, AttackAsk ask, CancellationToken ct)
    {
        var (table, problem) = await TableAsync(campaignId, userId, ct);
        if (table is null) return problem;
        if (!FightAttacks.IsPossible(ask, table.Rules)) return Impossible;

        using var system = table.IsDm ? null : session.EnterSystemMode(Reason, quiet: true);
        if (await FightAsync(campaignId, fightId, ct) is not { } fight) return CosmereFightService.Gone;
        if (Refusal(fight, ask, table) is { } refusal) return refusal;
        var attacker = Of(fight, ask.Attacker)!;
        var worked = table.Worked(attacker.HeroId);
        var skill = worked?.Skills.FirstOrDefault(s => s.Name == ask.Skill);
        if (ask.Skill is not null && skill is null) return Impossible;

        var hero = attacker.HeroId is { } id ? table.Party.GetValueOrDefault(id) : null;
        var tired = hero is null ? 0 : AilmentRules.Exhausted(hero.State.Play, table.Book.Rules.Play, hero.Day);
        var attack = FightAttacks.Roll(
            ask, skill?.Modifier ?? 0, tired, stakes.Raised(campaignId), Defense, table.Book.Rules.Play, table.Rules, random);
        return await ChangeAsync(table, fightId, [],
            (now, _) => Refusal(now, ask, table) is { } late ? new(null, late) : new(FightAttacks.Add(now, attack)), ct);

        int? Defense(int target) => Of(fight, target) switch
        {
            { Foe: { } foe } => FightAttacks.DefenseOf(foe, ask.Against),
            { HeroId: var its } => table.Worked(its)?.Numbers[ask.Against].Amount,
            _ => null,
        };
    }

    private static Fighter? Of(FightState fight, int id) => fight.Fighters.FirstOrDefault(f => f.Id == id);

    // A hidden one is refused in the same words as one that isn't there.
    private static string? Refusal(FightState fight, AttackAsk ask, Table table)
    {
        var attacker = Of(fight, ask.Attacker);
        var targets = ask.Targets.Select(t => Of(fight, t)).ToList();
        if (!table.IsDm && (!table.Owns(attacker) || targets.Any(t => t is null or { Hidden: true }))) return NotYours;
        return attacker is null || targets.Contains(null) || ask.Targets.Contains(ask.Attacker) ? Impossible : null;
    }

    /// <summary>Keeps another face of a die that was rolled twice, while no damage of the attack was given.</summary>
    public Task<string?> KeepAsync(long campaignId, long userId, long fightId, int attackId, TestDie die, int place, CancellationToken ct) =>
        TestAsync(campaignId, userId, fightId, attackId, (table, fight, attack) =>
        {
            var edge = die == TestDie.D20 ? attack.Test.D20.Edge : attack.Test.Plot?.Edge ?? Edge.None;
            if (!TestRights.MayKeep(table.IsDm, table.Owns(Of(fight, attack.Attacker)), edge)) return new(null, NotYours);
            return FightAttacks.WithTest(fight, attackId, t => CosmereDice.Keep(t, die, place)) is { } next ? new(next) : new(null, GivenAlready);
        }, ct);

    /// <summary>Spends an Opportunity or a Complication of the attack's test, with what it does to the attacker's focus.</summary>
    public Task<string?> SpendAsync(long campaignId, long userId, long fightId, int attackId, TestDie die, string id, CancellationToken ct) =>
        TestAsync(campaignId, userId, fightId, attackId, (table, fight, attack) =>
        {
            var attacker = Of(fight, attack.Attacker);
            if (attack.Test.Total is null || attack.Test.Sides.FirstOrDefault(s => s.Die == die) is not { } side) return new(null, GivenAlready);
            if (!TestRights.MaySpend(table.IsDm, table.Owns(attacker), side.Kind)) return new(null, NotYours);
            var play = table.Book.Rules.Play;
            if ((side.Kind == PlotKind.Opportunity ? play.Opportunities : play.Complications).FirstOrDefault(s => s.Id == id) is not { } way)
                return new(null, Impossible);

            var critical = side.Kind == PlotKind.Opportunity && id == table.Rules.CriticalHit;
            if (critical && !FightAttacks.MayBeCritical(attacker, attack, table.Rules)) return new(null, NoCritical);
            // Damage that was given stays as it is, so only what doesn't change it can still be bought.
            if (FightAttacks.WithTest(fight, attackId, t => CosmereDice.Spend(t, die, id), evenIfGiven: !critical) is not { } next)
                return new(null, GivenAlready);
            if (way.Focus == 0 || attacker is null) return new(next);
            if (attacker.Foe is not null) return new(FightTurns.Apply(next, new ChangeNumber(attacker.Id, CosmereNumber.Focus, way.Focus)));
            return new(next, Heroes: [new(attacker.HeroId!.Value, Focus: way.Focus, MostFocus: MostFocus(table, attacker))]);
        }, ct);

    private static int MostFocus(Table table, Fighter fighter) => table.Worked(fighter.HeroId)?.Numbers[CosmereNumber.Focus].Amount ?? 0;

    private async Task<string?> TestAsync(
        long campaignId, long userId, long fightId, int attackId, Func<Table, FightState, FightAttack, Outcome> step, CancellationToken ct)
    {
        var (table, problem) = await TableAsync(campaignId, userId, ct);
        if (table is null) return problem;
        using var system = table.IsDm ? null : session.EnterSystemMode(Reason, quiet: true);
        if (await FightAsync(campaignId, fightId, ct) is not { } fight) return CosmereFightService.Gone;
        var attacker = Of(fight, Attack(fight)?.Attacker ?? 0);
        if (!table.IsDm && !table.Owns(attacker)) return NotYours;
        return await ChangeAsync(table, fightId, [attacker?.HeroId],
            (now, _) => Attack(now) is { } attack ? step(table, now, attack) : new(null, GivenAlready), ct);

        FightAttack? Attack(FightState of) => of.Attacks?.FirstOrDefault(a => a.Id == attackId);
    }

    /// <summary>Gives an attack's damage to one target, once. A player gives their own hero's to adversaries; what hurts a hero is
    /// a DM's to give.</summary>
    /// <param name="graze">The attacker pays focus to graze a target it missed.</param>
    /// <param name="typed">A DM's own number instead, deflect included.</param>
    public async Task<string?> GiveAsync(
        long campaignId, long userId, long fightId, int attackId, int target, bool graze, int? typed, CancellationToken ct)
    {
        var (table, problem) = await TableAsync(campaignId, userId, ct);
        if (table is null) return problem;
        if (typed is < 0 or > FightAttacks.MostDamage || typed is not null && (graze || !table.IsDm)) return Impossible;

        using var system = table.IsDm ? null : session.EnterSystemMode(Reason, quiet: true);
        if (await FightAsync(campaignId, fightId, ct) is not { } fight) return CosmereFightService.Gone;
        var attacker = Of(fight, fight.Attacks?.FirstOrDefault(a => a.Id == attackId)?.Attacker ?? 0);
        var hurt = Of(fight, target);
        if (!table.IsDm && !table.Owns(attacker)) return NotYours;
        return await ChangeAsync(table, fightId, [graze ? attacker?.HeroId : null, hurt?.HeroId], (now, states) =>
        {
            if (!table.IsDm && Of(now, target) is not { Foe: not null, Hidden: false }) return new(null, NotYours);
            var focus = Of(now, attacker?.Id ?? 0) switch
            {
                { Foe: { } foe } => foe.Focus,
                { HeroId: { } its } when states.TryGetValue(its, out var state) => state.Focus,
                _ => 0,
            };
            var deflect = hurt?.Foe?.Deflect ?? table.Worked(hurt?.HeroId)?.Numbers[CosmereNumber.Deflect].Amount ?? 0;
            var given = FightAttacks.Give(now, attackId, target, graze, typed, deflect, focus, table.Rules);
            var changes = new List<HeroChange>();
            if (given.HeroLoses > 0) changes.Add(new(hurt!.HeroId!.Value, Health: -given.HeroLoses));
            if (given.AttackerPays > 0) changes.Add(new(attacker!.HeroId!.Value, Focus: -given.AttackerPays));
            return new(given.Next, given.Problem, changes);
        }, ct);
    }

    private async Task<FightState?> FightAsync(long campaignId, long fightId, CancellationToken ct)
    {
        await using var db = await dbf.CreateDbContextAsync(ct);
        return (await db.CosmereFights.AsNoTracking()
            .SingleOrDefaultAsync(f => f.Id == fightId && f.CampaignId == campaignId && f.EndedAt == null, ct))?.State;
    }

    private sealed record Changed(IReadOnlyList<long> Heroes);

    /// <param name="touched">The heroes whose health or focus may change; one no longer in the campaign refuses the change.</param>
    private async Task<string?> ChangeAsync(
        Table table, long fightId, IReadOnlyList<long?> touched,
        Func<FightState, IReadOnlyDictionary<long, CosmereHeroState>, Outcome> step, CancellationToken ct)
    {
        string? problem = null;
        var ids = touched.OfType<long>().Distinct().Order().ToList();
        if (ids.Any(id => !table.Party.ContainsKey(id))) return HeroGone;
        var saved = await _write.RunOnceInTransactionAsync(
            async db =>
            {
                problem = CosmereFightService.Gone;
                if (await CosmereFightService.LockedAsync(db, table.CampaignId, fightId, ct) is not { } fight) return Change.Nothing<Changed>();
                var states = new Dictionary<long, CosmereHeroState>();
                foreach (var id in ids)
                {
                    if (await CosmereHeroRepository.LockedStateAsync(db, id, ct) is not { } state)
                    {
                        problem = HeroGone;
                        return Change.Nothing<Changed>();
                    }

                    states[id] = state;
                }

                var done = step(fight.State, states);
                problem = done.Problem;
                if (done.Next is not { } next) return Change.Nothing<Changed>();
                await db.CosmereFights.Where(f => f.Id == fightId).ExecuteUpdateAsync(s => s.SetProperty(f => f.State, next), ct);
                var now = clock.GetUtcNow().UtcDateTime;
                foreach (var change in done.Heroes ?? [])
                {
                    var state = states[change.Hero];
                    var health = Math.Max(0, state.Health + change.Health);
                    // More than the most is kept, but nothing is added to it.
                    var focus = Math.Max(0, Math.Min(Math.Max(change.MostFocus, state.Focus), state.Focus + change.Focus));
                    await db.CosmereHeroStates.Where(s => s.HeroId == change.Hero).ExecuteUpdateAsync(s => s
                        .SetProperty(x => x.Health, health).SetProperty(x => x.Focus, focus).SetProperty(x => x.UpdatedAt, now), ct);
                }

                return Change.Done(new Changed([.. (done.Heroes ?? []).Select(h => h.Hero)]));
            },
            done =>
            [
                LiveSignal.Campaign(table.CampaignId, CampaignPart.Combat),
                .. done.Heroes.Select(h => LiveSignal.Campaign(table.CampaignId, CampaignPart.Party, h)),
            ], ct);
        return saved is Saved<Changed> or NothingToChange ? problem : CosmereFightService.NotAllowed;
    }
}