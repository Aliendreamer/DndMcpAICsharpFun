using System.Text.Json;

using Akka.Actor;
using Akka.Hosting;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Auth;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Campaigns.Access;
using DndMcpAICsharpFun.Features.Campaigns.Gifts;
using DndMcpAICsharpFun.Features.Campaigns.State;
using DndMcpAICsharpFun.Features.Combat;
using DndMcpAICsharpFun.Features.Combat.Live;
using DndMcpAICsharpFun.Features.LevelUp;
using DndMcpAICsharpFun.Features.Resolution;
using DndMcpAICsharpFun.Infrastructure.Persistence.DbSession;

namespace DndMcpAICsharpFun.Features.Dice;

/// <summary><c>NotCounted</c>: a death save was rolled and logged, but the fight did not take it. <c>SaveLost</c>: the
/// fight took the turn's death save, but the roll did not come through.</summary>
public enum RollRefusal { None, NotAllowed, NotYourHero, NoReroll, Invalid, LookOnly, NotYourTurn, NoDeathSave, NotCounted, SaveLost }

/// <summary>What the Simulate tab rolls with in place of the hero's own conditions and exhaustion.</summary>
public sealed record SimulatedHero(IReadOnlySet<Condition> Conditions, int Exhaustion);

/// <summary>What a roll would be, without rolling it: the hero's bonus (null = unknown; exhaustion's penalty is not in
/// it), the mode, what the conditions, exhaustion and a heavy load do, and the rules the app cannot apply itself.</summary>
public sealed record RollPreview(
    int? Bonus, RollMode Mode, ConditionsOnRoll Conditions, ExhaustionOnRoll? Exhaustion, IReadOnlyList<string> Reminders,
    bool HeavyLoad = false)
{
    /// <summary>The names of the Bastion boons that give the roll advantage.</summary>
    public IReadOnlyList<string> BoonAdvantage { get; init; } = [];
}

/// <summary>What a page asks for. It holds no faces and no total: only the server rolls.</summary>
public sealed record RollRequest(IReadOnlyDictionary<int, int> Counts, RollMode Mode, RollPurpose Purpose, long? HeroId, bool? OneWeaponInHand = null, IReadOnlySet<RollBuff>? Buffs = null);

public sealed record RollOutcome(RollRefusal Refusal, long? EntryId);

/// <summary>A roll made off the table: kept nowhere, so it has no id.</summary>
public sealed record UnsavedRollOutcome(RollRefusal Refusal, CampaignLogEntry? Entry);

/// <summary>The table's rolls as the reader may see them; <paramref name="RerollAllowedFor"/> holds the entries with an unused allowance.</summary>
public sealed record TableRolls(
    IReadOnlyList<CampaignLogEntry> History, IReadOnlySet<long> RerollAllowedFor, IReadOnlySet<long> AllowableIds);

/// <summary>
/// The only way pages reach the table's rolls, and so the only place that decides who may roll: every call asks
/// <see cref="CampaignAccess"/> first (no cache). The log writes the actor makes skip the database's role checks, so this
/// class is their guard: a user without a rolling role, an archived campaign, a hero that is not the caller's own in this
/// campaign, or a reroll by someone who is no longer a Player all end here, before any actor is asked. Never logs a
/// purpose, a name or a face.
/// </summary>
public sealed class RollService(
    IRequiredActor<TablesActor> tables, CampaignAccess access, DbSessionContext session, HeroRepository heroes, HeroAuraRepository auras, CampaignLogRepository logs, UserRepository users,
    IServiceScopeFactory scopes, TimeProvider clock, ILogger<RollService> log, FightTimings? timings = null,
    IItemWeightSource? weights = null, IBastionBonusSource? bonuses = null)
{
    public const int MaxPurposeLength = 100;

    public const string DmName = "DM";
    public const string FreeRollLabel = "Free roll";
    public const string DeathSaveLabel = "Death save";

    private static readonly ConditionsOnRoll NoConditions = new([], [], []);

    private const int HistoryLookup = 200;
    private const string UnknownAuraName = "Aura";

    private static readonly TimeSpan MinimumWait = TimeSpan.FromMilliseconds(1);

    private TimeSpan Timeout => timings?.RequestTimeout ?? FightService.DefaultTimeout;

    private DateTimeOffset Deadline() => clock.GetUtcNow() + Timeout;

    /// <summary>The books' weights, for what a page says before a roll; null where they aren't to be had.</summary>
    public async Task<WeightBook?> WeightsAsync(CancellationToken ct) =>
        weights is null ? null : await weights.GetAsync(ct);

    /// <summary>Rolls the pool as the caller. Owner and Co-DM roll as the DM; a Player rolls for their own hero or freely.</summary>
    public async Task<RollOutcome> RollAsync(long campaignId, long userId, RollRequest request)
    {
        if (session.IsReadOnly) return Refused(RollRefusal.LookOnly);
        var deadline = Deadline();
        var info = await LiveAsync(campaignId, userId);
        if (info?.Role is not (CampaignRole.Owner or CampaignRole.CoDm or CampaignRole.Player))
            return Refused(RollRefusal.NotAllowed);

        var isDm = info.Role is CampaignRole.Owner or CampaignRole.CoDm;
        var purpose = request.Purpose;
        if (purpose.Name is { Length: > MaxPurposeLength }) return Refused(RollRefusal.Invalid);

        // The running fight is asked at most once, for the aura and the conditions alike.
        var fight = FightFor(campaignId, deadline);
        var prepared = isDm ? PrepareDm(request) : await PreparePlayerAsync(info, userId, request, fight);
        if (prepared.Refusal != RollRefusal.None) return Refused(prepared.Refusal);

        // Read now, on the server: the request has no way to say what the hero's conditions are.
        if (prepared.Hero is { } hero && TakesConditions(request, purpose))
            prepared = await WithConditionsAsync(prepared, hero, info.DndEdition, purpose, fight);
        if (prepared.Hero is { } boonHolder && request.Counts.GetValueOrDefault(DicePool.D20) == 1)
            prepared = prepared with { Boons = await BoonAdvantageAsync(boonHolder, info.Day, purpose) };
        // The sheet, the coins and the campaign's switch as they are now, too.
        if (prepared.Hero is { } carrier && request.Counts.GetValueOrDefault(DicePool.D20) == 1)
            prepared = prepared with
            {
                HeavyLoad = await HinderedByLoadAsync(carrier, info.DndEdition, info.UsesEncumbrance, purpose),
            };

        if (!TryPool(request, prepared, out var pool, out var payload))
            return Refused(RollRefusal.Invalid);

        // Only a player's roll for a hero and a purpose the buff touches gets its die; the DM and free rolls get none.
        var buffs = !isDm && request.HeroId is not null
            ? RollBuffs.Applicable(request.Buffs, purpose.Kind)
            : [];
        var reply = await AskAsync<RollReply>(
            new RollDice(
                campaignId, new FightCaller(userId, info.Role), pool, payload, prepared.Label, deadline, buffs,
                NoDice: payload.FailsFrom is { Count: > 0 }),
            deadline);
        return new RollOutcome(reply.Refusal, reply.EntryId);
    }

    /// <summary>
    /// The death save of a hero in the running fight, rolled for its player or a DM. The fight takes the turn's save
    /// first (refused: nothing is rolled), then the server rolls, then the fight counts the kept d20 and the total. When it
    /// does not, the roll stays in the history and the outcome is <see cref="RollRefusal.NotCounted"/>. Never rerollable.
    /// </summary>
    public async Task<RollOutcome> RollDeathSaveAsync(long campaignId, long userId, long fighterId, IReadOnlySet<RollBuff>? buffs)
    {
        if (session.IsReadOnly) return Refused(RollRefusal.LookOnly);
        var deadline = Deadline();
        var info = await LiveAsync(campaignId, userId);
        if (info?.Role is not (CampaignRole.Owner or CampaignRole.CoDm or CampaignRole.Player))
            return Refused(RollRefusal.NotAllowed);
        var caller = new FightCaller(userId, info.Role);

        var fight = (await AskAsync<FightReply>(new GetFight(campaignId), deadline)).State;
        var fighter = fight?.Fighters.FirstOrDefault(f => f.Id == fighterId);
        if (fighter?.HeroId is not { } heroId) return Refused(RollRefusal.NoDeathSave);
        var hero = (await heroes.GetPartyAsync(campaignId, userId)).FirstOrDefault(h => h.Id == heroId);
        if (hero is null) return Refused(RollRefusal.NoDeathSave);
        if (!FightRules.IsDm(caller) && hero.UserId != userId) return Refused(RollRefusal.NotYourHero);

        // Everything the roll needs is read before the fight takes the save.
        var purpose = new RollPurpose(RollPurposeKind.DeathSave, null);
        var request = new RollRequest(
            new Dictionary<int, int> { [DicePool.D20] = 1 }, RollMode.Normal, purpose, heroId, Buffs: buffs);
        // Who makes a death save is at 0 hit points: its own aura is off, whatever the stored state says.
        var bonus = await BonusAsync(
            hero, info.DndEdition, info, purpose, null, new FightOnce(() => Task.FromResult(fight)),
            new HashSet<Condition> { Condition.Unconscious });
        var prepared = new Prepared(
            RollRefusal.None, bonus, hero.Name, DeathSaveLabel,
            DeathSaveLabel, ExhaustionOf(hero, info.DndEdition, purpose.Kind));
        if (!TryPool(request, prepared, out var pool, out var payload)) return Refused(RollRefusal.Invalid);

        var taken = await AskAsync<FightReply>(
            new ChangeFight(campaignId, caller, new TakeDeathSave(fighterId), deadline), deadline);
        if (taken.Refusal != FightRefusal.None) return Refused(DeathSaveRefusal(taken.Refusal));

        // A hidden fighter's save is the DMs' own: players must not learn of it. Asked of the fight as it is now, because
        // a DM may have hidden the fighter since the first read; not known counts as hidden.
        var hidden = taken.State?.Fighters.FirstOrDefault(f => f.Id == fighterId)?.Hidden ?? true;
        // From here the turn's save is used up: whatever goes wrong, the DM has to set the counts.
        RollReply reply;
        try
        {
            reply = await AskAsync<RollReply>(
                new RollDice(
                    campaignId, caller, pool, payload, DeathSaveLabel, deadline,
                    RollBuffs.Applicable(buffs, purpose.Kind), Final: true, Hidden: hidden),
                deadline);
        }
        catch (Exception ex) when (ex is TimeoutException or InvalidOperationException)
        {
            return Refused(RollRefusal.SaveLost);
        }

        if (reply is not { Refusal: RollRefusal.None, Result: { } result })
            return new RollOutcome(RollRefusal.SaveLost, reply.EntryId);

        var face = result.Dice.First(d => d.Size == DicePool.D20 && d.Kept).Face;
        try
        {
            // Its own deadline: the roll is made, so the count gets its full time.
            var countBy = Deadline();
            var counted = await AskAsync<FightReply>(
                new ChangeFight(campaignId, caller, new CountDeathSave(fighterId, face, result.Total), countBy), countBy);
            return new RollOutcome(counted.Refusal == FightRefusal.None ? RollRefusal.None : RollRefusal.NotCounted, reply.EntryId);
        }
        catch (Exception ex) when (ex is TimeoutException or InvalidOperationException)
        {
            return new RollOutcome(RollRefusal.NotCounted, reply.EntryId);
        }
    }

    private static RollRefusal DeathSaveRefusal(FightRefusal refusal) => refusal switch
    {
        FightRefusal.NotAllowed => RollRefusal.NotAllowed,
        FightRefusal.NotYourTurn => RollRefusal.NotYourTurn,
        FightRefusal.LookOnly => RollRefusal.LookOnly,
        _ => RollRefusal.NoDeathSave,
    };

    /// <summary>What a roll would be for the caller's own hero, without rolling or saving anything; null for any other
    /// hero or a request that names nothing real. Without <paramref name="simulated"/> the hero's own stored state.</summary>
    public async Task<RollPreview?> PreviewAsync(long userId, RollRequest request, DndVersion edition, SimulatedHero? simulated)
    {
        var purpose = request.Purpose;
        if (request.HeroId is not { } heroId || purpose.Name is { Length: > MaxPurposeLength }) return null;
        if (await SimulatedOwnHeroAsync(userId, heroId) is not { } hero) return null;
        if (purpose.Kind != RollPurposeKind.Free && !RollBonuses.HasKnownName(purpose)) return null;

        var marked = simulated?.Conditions ?? StoredConditions(hero, edition);
        // Nothing picked yet counts as the one d20 the purpose asks for.
        var oneD20 = request.Counts.Values.Sum() == 0 || request.Counts.GetValueOrDefault(DicePool.D20) == 1;
        var conditions = oneD20 ? ConditionRules.ForRoll(edition, marked, purpose.Kind, SaveOf(purpose)) : NoConditions;
        var exhaustion = oneD20 ? ExhaustionOf(hero, edition, purpose.Kind, simulated) : null;
        var bonus = purpose.Kind == RollPurposeKind.Free
            ? 0
            : await SimulatedBonusAsync(hero, userId, edition, purpose, request.OneWeaponInHand, simulated);
        var heavy = oneD20 && await SimulatedHinderedByLoadAsync(hero, userId, edition, purpose);
        var boons = oneD20 && conditions.Fails.Count == 0
            ? await BoonAdvantageAsync(hero, await DayAsync(hero, userId), purpose)
            : [];
        return new RollPreview(
            bonus, ModeOf(request.Mode, conditions, exhaustion, heavy, boons.Count > 0).Mode, conditions, exhaustion,
            ConditionRules.RollReminders(edition, marked, purpose.Kind), heavy)
        {
            BoonAdvantage = boons,
        };
    }

    /// <summary>The boons that give this save advantage, by the hero's state as read just now.</summary>
    private async Task<IReadOnlyList<string>> BoonAdvantageAsync(Hero hero, int day, RollPurpose purpose)
    {
        if (bonuses is null || hero.State is not { } state || SaveOf(purpose) is not { } ability) return [];
        return BoonRules.ForSave(state, await bonuses.GetAsync(CancellationToken.None), day, ability);
    }

    /// <summary>The day of the hero's campaign; 1 for a practice hero or one the caller doesn't see.</summary>
    private async Task<int> DayAsync(Hero hero, long userId) =>
        hero.CampaignId is { } campaignId && await access.ForAsync(campaignId, userId) is { CanSee: true } seen
            ? seen.Day
            : 1;

    /// <summary>The sheet with the skill a boon makes the hero proficient in; else as it is.</summary>
    private async Task<CharacterSheet> WithBoonSkillAsync(
        CharacterSheet sheet, Hero hero, long userId, CampaignAccessInfo? info, RollPurpose purpose)
    {
        if (bonuses is null || hero.State is not { Boons.Count: > 0 } state
            || purpose is not { Kind: RollPurposeKind.Skill, Name: { } skill }
            || sheet.SkillProficiencies.Contains(skill, StringComparer.OrdinalIgnoreCase))
            return sheet;

        var day = info?.Day ?? await DayAsync(hero, userId);
        if (BoonRules.ForSkill(state, await bonuses.GetAsync(CancellationToken.None), day, skill).Count == 0)
            return sheet;

        // A copy: the hero's sheet itself is never changed.
        var copy = JsonSerializer.Deserialize<CharacterSheet>(JsonSerializer.Serialize(sheet))!;
        copy.SkillProficiencies.Add(skill);
        return copy;
    }

    private async Task<Hero?> SimulatedOwnHeroAsync(long userId, long heroId) =>
        (await heroes.GetAllByUserAsync(userId)).Select(h => h.Hero).FirstOrDefault(h => h.Id == heroId && h.UserId == userId);


    /// <summary>
    /// A roll off the table (the hero page's Simulate tab): the caller's own hero (any campaign or none) or a free roll, bonuses by
    /// <paramref name="edition"/>. The faces come from the server's random source; nothing is saved, no actor is asked and
    /// nothing is announced. The entry returned is only for the page to show; its id is 0 and it exists nowhere else.
    /// </summary>
    public async Task<UnsavedRollOutcome> RollUnsavedAsync(
        long userId, RollRequest request, DndVersion edition, CampaignLogEntry? again = null, SimulatedHero? simulated = null)
    {
        var rerolled = again is not null;
        var purpose = request.Purpose;
        if (purpose.Name is { Length: > MaxPurposeLength } || purpose.Kind == RollPurposeKind.Dm) return new(RollRefusal.Invalid, null);

        Prepared prepared;
        Hero? hero = null;
        if (request.HeroId is not { } heroId)
        {
            if (purpose.Kind != RollPurposeKind.Free) return new(RollRefusal.Invalid, null);
            prepared = new Prepared(RollRefusal.None, 0, (await users.GetAsync(userId, CancellationToken.None))?.Username, null, FreeRollLabel);
        }
        else
        {
            hero = await SimulatedOwnHeroAsync(userId, heroId);
            if (hero is null) return new(RollRefusal.NotYourHero, null);
            if (purpose.Kind == RollPurposeKind.Free) prepared = new Prepared(RollRefusal.None, 0, hero.Name, null, FreeRollLabel);
            else if (!RollBonuses.HasKnownName(purpose)) return new(RollRefusal.Invalid, null);
            else
            {
                var text = PurposeText(purpose);
                var bonus = await SimulatedBonusAsync(hero, userId, edition, purpose, request.OneWeaponInHand, simulated);
                prepared = new Prepared(RollRefusal.None, bonus, hero.Name, text, text,
                    ExhaustionOf(hero, edition, purpose.Kind, simulated));
                if (again is null && TakesConditions(request, purpose))
                    prepared = prepared with
                    {
                        Conditions = ConditionRules.ForRoll(
                            edition, simulated?.Conditions ?? StoredConditions(hero, edition), purpose.Kind, SaveOf(purpose)),
                    };
                if (again is null && request.Counts.GetValueOrDefault(DicePool.D20) == 1)
                    prepared = prepared with
                    {
                        Boons = await BoonAdvantageAsync(hero, await DayAsync(hero, userId), purpose),
                        HeavyLoad = await SimulatedHinderedByLoadAsync(hero, userId, edition, purpose),
                    };
            }
        }

        // A reroll keeps what the first roll had, whatever the hero's level and conditions are now; a failure is final.
        if (again is not null)
        {
            var first = PayloadOf(again);
            if (first?.FailsFrom is { Count: > 0 }) return new(RollRefusal.NoReroll, null);
            prepared = prepared with
            {
                Exhaustion = KeptExhaustion(first),
                Conditions = new ConditionsOnRoll(first?.AdvantageFrom ?? [], first?.DisadvantageFrom ?? [], []),
                ConditionsUnknown = first?.ConditionsUnknown ?? false,
                HeavyLoad = first?.HeavyLoad ?? false,
                Boons = first?.AdvantageFromBoons,
            };
        }

        if (!TryPool(request, prepared, out var pool, out var payload))
            return new(RollRefusal.Invalid, null);

        var buffs = hero is not null ? RollBuffs.Applicable(request.Buffs, purpose.Kind) : [];

        PoolResult result;
        if (payload.FailsFrom is { Count: > 0 })
            result = new PoolResult(pool, [], pool.Bonus, 0);
        else
        {
            using var scope = scopes.CreateScope();
            result = scope.ServiceProvider.GetRequiredService<DiceRoller>().Roll(pool, buffs);
        }

        var entry = new CampaignLogEntry
        {
            UserId = userId,
            Kind = CampaignLogKind.Roll,
            Label = prepared.Label,
            CreatedAt = clock.GetUtcNow().UtcDateTime,
            PayloadJson = System.Text.Json.JsonSerializer.Serialize(CampaignLogRepository.PayloadWithResult(payload, result, rerolled)),
        };
        return new UnsavedRollOutcome(RollRefusal.None, entry);
    }

    /// <summary>The DM lets the player reroll their latest roll once. Owner and Co-DM only.</summary>
    public async Task<RollRefusal> AllowRerollAsync(long campaignId, long userId, long entryId)
    {
        if (session.IsReadOnly) return RollRefusal.LookOnly;
        var deadline = Deadline();
        var info = await LiveAsync(campaignId, userId);
        if (info?.Role is not (CampaignRole.Owner or CampaignRole.CoDm)) return RollRefusal.NotAllowed;

        var reply = await AskAsync<RollReply>(new AllowReroll(campaignId, new FightCaller(userId, info.Role), entryId, deadline), deadline);
        return reply.Refusal;
    }

    /// <summary>
    /// Rolls the caller's own latest roll again, if the DM allowed it. Asked again here, every time: the caller is still a
    /// Player of this live campaign, the roll is theirs, and the hero it was for is still theirs and still in it.
    /// </summary>
    public async Task<RollOutcome> RerollAsync(long campaignId, long userId, long entryId)
    {
        if (session.IsReadOnly) return Refused(RollRefusal.LookOnly);
        var deadline = Deadline();
        var info = await LiveAsync(campaignId, userId);
        if (info?.Role != CampaignRole.Player) return Refused(RollRefusal.NotAllowed);

        var history = await logs.GetRollsAsync(campaignId, userId, HistoryLookup);
        var entry = history.FirstOrDefault(e => e.Id == entryId && e.UserId == userId);
        if (entry is null) return Refused(RollRefusal.NoReroll);

        if (PayloadOf(entry)?.HeroId is { } heroId && await OwnHeroAsync(campaignId, userId, heroId) is null)
            return Refused(RollRefusal.NotYourHero);

        var reply = await AskAsync<RollReply>(new Reroll(campaignId, new FightCaller(userId, info.Role), entryId, deadline), deadline);
        return new RollOutcome(reply.Refusal, reply.EntryId);
    }

    /// <summary>The rolls the caller may read, newest first, and the entries with an unused allowance; null without access.
    /// A campaign that is archived still shows its rolls, with no allowance.</summary>
    public async Task<TableRolls?> GetAsync(long campaignId, long userId)
    {
        var info = await access.ForAsync(campaignId, userId);
        if (info is not { CanSee: true }) return null;

        var history = await logs.GetRollsAsync(campaignId, userId);
        if (info.IsArchived) return new TableRolls(history, new HashSet<long>(), new HashSet<long>());

        var reply = await AskAsync<RerollsReply>(new GetRerolls(campaignId));
        if (reply.Allowed.Count == 0 && reply.Allowable.Count == 0)
            return new TableRolls(history, reply.Allowed, reply.Allowable);

        // No reroll is offered for a hero that has died or been replaced since it rolled.
        var party = (await heroes.GetPartyAsync(campaignId, userId)).Select(h => h.Id).ToHashSet();
        var gone = history
            .Where(e => PayloadOf(e)?.HeroId is { } heroId && !party.Contains(heroId))
            .Select(e => e.Id).ToHashSet();
        return new TableRolls(history, reply.Allowed.Except(gone).ToHashSet(), reply.Allowable.Except(gone).ToHashSet());
    }

    private sealed record Prepared(
        RollRefusal Refusal, int? Bonus, string? Roller, string? Purpose, string Label, ExhaustionOnRoll? Exhaustion = null,
        Hero? Hero = null, ConditionsOnRoll? Conditions = null, bool ConditionsUnknown = false, bool HeavyLoad = false,
        IReadOnlyList<string>? Boons = null);

    /// <summary>Whether the hero's load gives this roll disadvantage: only in a 2014 campaign with the variant on, and
    /// only when the ability of the roll is known.</summary>
    private async Task<bool> HinderedByLoadAsync(Hero hero, DndVersion edition, bool variant, RollPurpose purpose)
    {
        if (!variant || edition != DndVersion.Edition2014 || weights is null || hero.LatestSnapshot?.Sheet is not { } sheet)
            return false;
        var ability = RollBonuses.AbilityUsed(sheet, purpose, await WeaponAsync(sheet, edition, purpose));
        if (ability is null) return false;
        var load = CarryingRules.For(
            sheet, hero.State?.Coins ?? new Coins(), await weights.GetAsync(CancellationToken.None), edition, variant);
        return CarryingRules.Hinders(load, ability);
    }

    /// <summary>The same for Simulate: the hero's real load, by its own campaign's switch; a practice hero has none.</summary>
    private async Task<bool> SimulatedHinderedByLoadAsync(Hero hero, long userId, DndVersion edition, RollPurpose purpose) =>
        hero.CampaignId is { } campaignId
        && await access.ForAsync(campaignId, userId) is { CanSee: true } seen
        && await HinderedByLoadAsync(hero, edition, seen.UsesEncumbrance, purpose);

    /// <summary>The hero's weapon that a weapon roll names, when the app has its data; null for any other roll.</summary>
    private async Task<WeaponInfo?> WeaponAsync(CharacterSheet sheet, DndVersion edition, RollPurpose purpose)
    {
        if (purpose.Kind is not (RollPurposeKind.WeaponAttack or RollPurposeKind.WeaponDamage)) return null;
        using var scope = scopes.CreateScope();
        if (scope.ServiceProvider.GetService<WeaponLookup>() is not { } lookup) return null;
        var known = await lookup.ForEquipmentAsync(sheet.EquipmentNames, edition, CancellationToken.None);
        return known.FirstOrDefault(w => string.Equals(w.Name, purpose.Name, StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>What the hero's exhaustion does to this roll. The level is the one read with the hero just now, as the
    /// user, never a page's (only an unsaved roll may simulate one); a hero without a state row has used nothing up.</summary>
    private static ExhaustionOnRoll? ExhaustionOf(Hero hero, DndVersion edition, RollPurposeKind kind, SimulatedHero? simulated = null) =>
        ExhaustionRules.ForRoll(edition, simulated?.Exhaustion ?? hero.State?.Exhaustion ?? 0, kind);

    private static Ability? SaveOf(RollPurpose purpose) =>
        purpose.Kind == RollPurposeKind.Save && Enum.TryParse<Ability>(purpose.Name, ignoreCase: true, out var ability)
            ? ability
            : null;

    /// <summary>Only a roll with exactly one d20 takes conditions, and only one they can change.</summary>
    private static bool TakesConditions(RollRequest request, RollPurpose purpose) =>
        request.Counts.GetValueOrDefault(DicePool.D20) == 1 && ConditionRules.CanChange(purpose.Kind, SaveOf(purpose));

    /// <summary>The marked conditions, with Unconscious at 0 hit points of a maximum above 0.</summary>
    private static IReadOnlySet<Condition> Marked(IEnumerable<Condition> conditions, int currentHp, int maxHp)
    {
        var marked = new HashSet<Condition>(conditions);
        if (currentHp == 0 && maxHp > 0) marked.Add(Condition.Unconscious);
        return marked;
    }

    private static IReadOnlySet<Condition> StoredConditions(Hero hero, DndVersion edition) =>
        hero.State is not { } state
            ? new HashSet<Condition>()
            : Marked(state.Conditions, state.CurrentHp,
                ExhaustionRules.MaxHp(edition, state.Exhaustion, hero.LatestSnapshot?.Sheet.MaxHitPoints ?? 0));

    /// <summary>The running fight, asked when first needed and only once.</summary>
    private sealed class FightOnce(Func<Task<FightState?>> ask)
    {
        private Task<FightState?>? _asked;

        public Task<FightState?> GetAsync() => _asked ??= ask();
    }

    /// <summary>The fight gets at most half of the time left, so that a silent one still leaves time for the roll.</summary>
    private FightOnce FightFor(long campaignId, DateTimeOffset deadline) => new(async () =>
    {
        var now = clock.GetUtcNow();
        return (await AskAsync<FightReply>(new GetFight(campaignId), now + (deadline - now) / 2)).State;
    });

    /// <summary>The conditions of the hero now: its fighter's while it is in the running fight and not hidden, else the
    /// stored ones (nothing about a hidden fighter reaches a player).</summary>
    private static IReadOnlySet<Condition> ConditionsNow(Hero hero, DndVersion edition, FightState? fight)
    {
        var fighter = fight?.Fighters.FirstOrDefault(f => f.HeroId == hero.Id && !f.Hidden);
        return fighter is null
            ? StoredConditions(hero, edition)
            : Marked(fighter.Conditions.Select(t => t.Condition), fighter.CurrentHp, fighter.MaxHp);
    }

    /// <summary>A silent fight leaves the roll to say that the conditions are unknown.</summary>
    private static async Task<Prepared> WithConditionsAsync(
        Prepared prepared, Hero hero, DndVersion edition, RollPurpose purpose, FightOnce fight)
    {
        FightState? state;
        try
        {
            state = await fight.GetAsync();
        }
        catch (Exception ex) when (ex is TimeoutException or InvalidOperationException)
        {
            return prepared with { ConditionsUnknown = true };
        }

        return prepared with
        {
            Conditions = ConditionRules.ForRoll(edition, ConditionsNow(hero, edition, state), purpose.Kind, SaveOf(purpose)),
        };
    }

    private static ExhaustionOnRoll? KeptExhaustion(RollLogPayload? first) =>
        first?.Exhaustion is { } level
            ? new ExhaustionOnRoll(level, first.ExhaustionPenalty == 0, first.ExhaustionPenalty)
            : null;

    /// <summary>Advantage from anywhere (picked, conditions) meets disadvantage from anywhere (picked, conditions, 2014
    /// exhaustion, a heavy load): both present give one die. <c>CancelsAdvantage</c>: exhaustion took an advantage
    /// away.</summary>
    private static (RollMode Mode, bool CancelsAdvantage) ModeOf(
        RollMode picked, ConditionsOnRoll conditions, ExhaustionOnRoll? exhaustion, bool heavyLoad, bool boon)
    {
        var tired = exhaustion is { Disadvantage: true };
        var advantage = picked == RollMode.Advantage || conditions.Advantage.Count > 0 || boon;
        var disadvantage = picked == RollMode.Disadvantage || conditions.Disadvantage.Count > 0 || tired || heavyLoad;
        var mode = advantage == disadvantage ? RollMode.Normal
            : advantage ? RollMode.Advantage : RollMode.Disadvantage;
        return (mode, tired && advantage);
    }

    /// <summary>The pool and the log payload of a roll. Only a roll with exactly one d20 is a check, attack or save, so
    /// only that one takes exhaustion and conditions: the penalty joins the bonus, and advantage and disadvantage meet the
    /// chosen mode. An automatic failure has nothing else to name.</summary>
    private static bool TryPool(RollRequest request, Prepared prepared, out DicePool pool, out RollLogPayload payload)
    {
        var oneD20 = request.Counts.GetValueOrDefault(DicePool.D20) == 1;
        var conditions = oneD20 ? prepared.Conditions ?? NoConditions : NoConditions;
        var fails = conditions.Fails.Count > 0;
        var exhaustion = oneD20 && !fails ? prepared.Exhaustion : null;
        var heavy = oneD20 && !fails && prepared.HeavyLoad;
        var boons = oneD20 && !fails && prepared.Boons is { Count: > 0 } ? prepared.Boons : null;
        var (mode, cancels) = ModeOf(request.Mode, conditions, exhaustion, heavy, boons is not null);
        // A mode picked for other than one d20 is left for the pool to refuse.
        if (!oneD20) mode = request.Mode;
        var penalty = exhaustion?.Penalty ?? 0;
        payload = new RollLogPayload(
            string.Empty, string.Empty, 0, [], [], mode.ToString(),
            Roller: prepared.Roller, Purpose: prepared.Purpose, BonusUnknown: prepared.Bonus is null, HeroId: request.HeroId,
            Exhaustion: exhaustion?.Level, ExhaustionPenalty: penalty, AdvantageCancelled: cancels,
            AdvantageFrom: fails ? null : Names(conditions.Advantage),
            DisadvantageFrom: fails ? null : Names(conditions.Disadvantage),
            FailsFrom: Names(conditions.Fails),
            ConditionsUnknown: oneD20 && prepared.ConditionsUnknown, HeavyLoad: heavy, AdvantageFromBoons: boons);
        return DicePool.TryCreate(request.Counts, mode, (prepared.Bonus ?? 0) - penalty, out pool, out _);
    }

    private static IReadOnlyList<Condition>? Names(IReadOnlyList<Condition> conditions) =>
        conditions.Count > 0 ? conditions : null;

    private static Prepared PrepareDm(RollRequest request)
    {
        // The DM has no hero and no bonus: the roll is a plain pool with a free text.
        if (request.HeroId is not null || request.Purpose.Kind is not (RollPurposeKind.Dm or RollPurposeKind.Free))
            return Fail(RollRefusal.Invalid);
        var text = request.Purpose.Kind == RollPurposeKind.Dm ? request.Purpose.Name?.Trim() : null;
        var shown = string.IsNullOrEmpty(text) ? null : text;
        return new Prepared(RollRefusal.None, 0, DmName, shown, shown ?? DmName);
    }

    private async Task<Prepared> PreparePlayerAsync(
        CampaignAccessInfo info, long userId, RollRequest request, FightOnce fight)
    {
        var purpose = request.Purpose;
        if (purpose.Kind == RollPurposeKind.Dm) return Fail(RollRefusal.Invalid);

        if (request.HeroId is not { } heroId)
            return purpose.Kind == RollPurposeKind.Free
                ? new Prepared(RollRefusal.None, 0, (await users.GetAsync(userId, CancellationToken.None))?.Username, null, FreeRollLabel)
                : Fail(RollRefusal.Invalid); // a bonus comes from a hero's sheet; without one only a free roll, under the player's name

        var hero = await OwnHeroAsync(info.CampaignId, userId, heroId);
        if (hero is null) return Fail(RollRefusal.NotYourHero);

        if (purpose.Kind == RollPurposeKind.Free) return new Prepared(RollRefusal.None, 0, hero.Name, null, FreeRollLabel);
        if (!RollBonuses.HasKnownName(purpose)) return Fail(RollRefusal.Invalid); // only the DM writes free text

        var text = await TableTextAsync(hero, info.DndEdition, purpose);
        var bonus = await BonusAsync(hero, info.DndEdition, info, purpose, request.OneWeaponInHand, fight);
        return new Prepared(RollRefusal.None, bonus, hero.Name, text, text, ExhaustionOf(hero, info.DndEdition, purpose.Kind), hero);
    }

    /// <summary>The caller's own active hero in this campaign, with its latest sheet; null when it is someone else's,
    /// elsewhere, dead, former or gone.</summary>
    private async Task<Hero?> OwnHeroAsync(long campaignId, long userId, long heroId) =>
        (await heroes.GetPartyAsync(campaignId, userId)).FirstOrDefault(h => h.Id == heroId && h.UserId == userId);

    /// <summary>The paladin whose aura covers the hero, read as the roller: the party's sheets, the table's aura states
    /// and each paladin's conditions (its fighter's, or the stored ones when the fight does not answer).
    /// <paramref name="own"/> stands for the hero's own conditions where the roll knows better. When the party or the
    /// states cannot be read the source has no modifier, so the save shows "bonus unknown" and the roll is still made.</summary>
    private async Task<AuraSource?> AuraAsync(
        CampaignAccessInfo info, long userId, Hero hero, DndVersion edition, FightOnce fight, IReadOnlySet<Condition>? own)
    {
        try
        {
            var party = (await heroes.GetPartyAsync(info.CampaignId, userId)).ToList();
            // Only Simulate reaches here with a hero that is not at the table now: it still has its own aura.
            if (party.All(h => h.Id != hero.Id)) party.Add(hero);
            var states = await auras.ForCampaignAsync(info.CampaignId, CancellationToken.None);

            FightState? state = null;
            if (party.Any(h => h.LatestSnapshot?.Sheet is { } s && AuraRules.HasAura(s)))
            {
                try
                {
                    state = await fight.GetAsync();
                }
                catch (Exception ex) when (ex is TimeoutException or InvalidOperationException)
                {
                    // The stored state then.
                }
            }

            var members = party.Select(h => new AuraMember(
                h.Id, h.Name, h.LatestSnapshot?.Sheet,
                Incapacitated(h.Id == hero.Id && own is not null ? own : ConditionsNow(h, edition, state)))).ToList();
            return AuraRules.Covering(hero.Id, members, states);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            log.LogWarning(ex, "Reading the table's aura for a save failed; the roll shows bonus unknown");
            return new AuraSource(UnknownAuraName, null);
        }
    }

    private static bool Incapacitated(IReadOnlySet<Condition> marked) =>
        ConditionRules.With(marked, atZeroHp: false).Contains(Condition.Incapacitated);

    /// <summary>Simulate's bonus, with the aura as the table counts it: in the hero's campaign when the caller can see
    /// it, else the hero's own. The simulated conditions say whether that own one is on.</summary>
    private async Task<int?> SimulatedBonusAsync(
        Hero hero, long userId, DndVersion edition, RollPurpose purpose, bool? oneWeaponInHand, SimulatedHero? simulated)
    {
        CampaignAccessInfo? info = null;
        if (purpose.Kind == RollPurposeKind.Save && hero.CampaignId is { } campaignId
            && await access.ForAsync(campaignId, userId) is { CanSee: true } seen)
            info = seen;
        var fight = info is null
            ? new FightOnce(() => Task.FromResult<FightState?>(null))
            : FightFor(info.CampaignId, Deadline());
        return await BonusAsync(hero, edition, info, purpose, oneWeaponInHand, fight, simulated?.Conditions);
    }

    // info is null for a hero in no campaign the caller sees (Simulate): then only its own aura can cover it.
    private async Task<int?> BonusAsync(
        Hero hero, DndVersion edition, CampaignAccessInfo? info, RollPurpose purpose, bool? oneWeaponInHand, FightOnce fight,
        IReadOnlySet<Condition>? own = null)
    {
        if (hero.LatestSnapshot?.Sheet is not { } stored) return null;
        var sheet = await WithBoonSkillAsync(stored, hero, hero.UserId, info, purpose);
        var save = purpose.Kind is RollPurposeKind.Save or RollPurposeKind.DeathSave;
        var aura = !save ? null
            : info is not null ? await AuraAsync(info, hero.UserId, hero, edition, fight, own)
            : AuraRules.Covering(
                hero.Id,
                [new AuraMember(hero.Id, hero.Name, sheet, Incapacitated(own ?? StoredConditions(hero, edition)))],
                new Dictionary<long, AuraState>());

        var weapon = await WeaponAsync(sheet, edition, purpose);
        var items = save || purpose.Kind is RollPurposeKind.Skill or RollPurposeKind.Ability
            ? await RollItemsAsync(sheet, edition)
            : [];
        return RollBonuses.For(sheet, edition, purpose, weapon, items, aura, oneWeaponInHand).Value;
    }

    /// <summary>The hero's magic items that add to saves or ability checks (attuned ones only while attuned), from the item
    /// data of either edition, as the level-up reads them; null when the data cannot be read (the roll is then "bonus
    /// unknown").</summary>
    private async Task<IReadOnlyList<ItemBonus>?> RollItemsAsync(CharacterSheet sheet, DndVersion edition)
    {
        using var scope = scopes.CreateScope();
        if (scope.ServiceProvider.GetService<IClassDataSource>() is not { } data) return null;
        var other = edition == DndVersion.Edition2024 ? DndVersion.Edition2014 : DndVersion.Edition2024;
        try
        {
            var found = new List<ItemBonus>();
            foreach (var name in sheet.EquipmentNames)
            {
                var item = await data.GetMagicItemAsync(name, edition, CancellationToken.None)
                    ?? await data.GetMagicItemAsync(name, other, CancellationToken.None);
                if (item is null || item.SavingThrow == 0 && item.AbilityCheck == 0) continue;
                if (item.RequiresAttunement
                    && !sheet.AttunedItems.Any(a => string.Equals(a.Trim(), name, StringComparison.OrdinalIgnoreCase))) continue;
                found.Add(new ItemBonus(item.Name, item.SavingThrow, item.AbilityCheck));
            }
            return found;
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            log.LogWarning(ex, "Reading the magic items for a roll failed; the roll shows bonus unknown");
            return null;
        }
    }

    /// <summary>What the table reads of a hero's roll: a weapon the hero holds only as a secret item is not named.</summary>
    private async Task<string> TableTextAsync(Hero hero, DndVersion edition, RollPurpose purpose)
    {
        if (purpose.Kind is RollPurposeKind.WeaponAttack or RollPurposeKind.WeaponDamage
            && hero.LatestSnapshot?.Sheet is { } sheet && sheet.Equipment.Any(l => l.Secret)
            && await WeaponAsync(SecretItems.For(sheet, seesSecrets: false), edition, purpose) is null)
            return purpose.Kind == RollPurposeKind.WeaponAttack ? "Weapon attack" : "Weapon damage";
        return PurposeText(purpose);
    }

    private static string PurposeText(RollPurpose purpose) => purpose.Kind switch
    {
        RollPurposeKind.Skill => purpose.Name ?? string.Empty,
        RollPurposeKind.Save => $"{purpose.Name} save",
        RollPurposeKind.Ability => $"{purpose.Name} check",
        RollPurposeKind.Initiative => "Initiative",
        RollPurposeKind.DeathSave => DeathSaveLabel,
        RollPurposeKind.SpellAttack => "Spell attack",
        RollPurposeKind.WeaponAttack => $"{purpose.Name} attack",
        RollPurposeKind.WeaponDamage => $"{purpose.Name} damage",
        _ => purpose.Name ?? FreeRollLabel,
    };

    private static RollLogPayload? PayloadOf(CampaignLogEntry entry)
    {
        try
        {
            return System.Text.Json.JsonSerializer.Deserialize<RollLogPayload>(entry.PayloadJson);
        }
        catch (System.Text.Json.JsonException)
        {
            return null;
        }
    }

    private static Prepared Fail(RollRefusal refusal) => new(refusal, null, null, null, string.Empty);

    private static RollOutcome Refused(RollRefusal refusal) => new(refusal, null);

    /// <summary>The caller's access to a campaign that is not archived and that they can see; null otherwise.</summary>
    private async Task<CampaignAccessInfo?> LiveAsync(long campaignId, long userId)
    {
        var info = await access.ForAsync(campaignId, userId);
        // These are D&D's dice rules.
        return info is { IsArchived: false, CanSee: true, Game: GameSystem.Dnd } ? info : null;
    }

    /// <summary>Asks the table actors; the timeout and any failure become plain exceptions with the fight's fixed texts.</summary>
    private async Task<T> AskAsync<T>(ITableMessage message, DateTimeOffset? deadline = null)
    {
        var actor = await tables.GetAsync();
        try
        {
            var wait = deadline is { } due ? due - clock.GetUtcNow() : Timeout;
            return await actor.Ask<T>(message, wait > MinimumWait ? wait : MinimumWait);
        }
        catch (Exception ex) when (ex is TimeoutException or TaskCanceledException or AskTimeoutException)
        {
            throw new TimeoutException(FightService.TimeoutText);
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException(FightService.FailureText, ex);
        }
    }
}