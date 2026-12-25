using Akka.Actor;
using Akka.Hosting;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Auth;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Campaigns.Access;
using DndMcpAICsharpFun.Features.Campaigns.State;
using DndMcpAICsharpFun.Features.Combat.Live;
using DndMcpAICsharpFun.Features.LevelUp;
using DndMcpAICsharpFun.Infrastructure.Persistence.DbSession;

namespace DndMcpAICsharpFun.Features.Dice;

public enum RollRefusal { None, NotAllowed, NotYourHero, NoReroll, Invalid, LookOnly }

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
    IServiceScopeFactory scopes, TimeProvider clock, ILogger<RollService> log, FightTimings? timings = null)
{
    public const int MaxPurposeLength = 100;

    public const string DmName = "DM";
    public const string FreeRollLabel = "Free roll";

    private const int HistoryLookup = 200;
    private const string UnknownAuraName = "Aura";

    private static readonly TimeSpan MinimumWait = TimeSpan.FromMilliseconds(1);

    private TimeSpan Timeout => timings?.RequestTimeout ?? FightService.DefaultTimeout;

    private DateTimeOffset Deadline() => clock.GetUtcNow() + Timeout;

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

        var prepared = isDm ? PrepareDm(request) : await PreparePlayerAsync(info, userId, request);
        if (prepared.Refusal != RollRefusal.None) return Refused(prepared.Refusal);

        if (!TryPool(request, prepared, out var pool, out var payload))
            return Refused(RollRefusal.Invalid);

        // Only a player's roll for a hero and a purpose the buff touches gets its die; the DM and free rolls get none.
        var buffs = !isDm && request.HeroId is not null
            ? RollBuffs.Applicable(request.Buffs, purpose.Kind)
            : [];
        var reply = await AskAsync<RollReply>(
            new RollDice(campaignId, new FightCaller(userId, info.Role), pool, payload, prepared.Label, deadline, buffs), deadline);
        return new RollOutcome(reply.Refusal, reply.EntryId);
    }


    /// <summary>
    /// A roll off the table (the scratchpad): the caller's own hero (any campaign or none) or a free roll, bonuses by
    /// <paramref name="edition"/>. The faces come from the server's random source; nothing is saved, no actor is asked and
    /// nothing is announced. The entry returned is only for the page to show; its id is 0 and it exists nowhere else.
    /// </summary>
    public async Task<UnsavedRollOutcome> RollUnsavedAsync(long userId, RollRequest request, DndVersion edition, CampaignLogEntry? again = null)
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
            hero = (await heroes.GetAllByUserAsync(userId)).Select(h => h.Hero).FirstOrDefault(h => h.Id == heroId && h.UserId == userId);
            if (hero is null) return new(RollRefusal.NotYourHero, null);
            if (purpose.Kind == RollPurposeKind.Free) prepared = new Prepared(RollRefusal.None, 0, hero.Name, null, FreeRollLabel);
            else if (!RollBonuses.HasKnownName(purpose)) return new(RollRefusal.Invalid, null);
            else
            {
                var text = PurposeText(purpose);
                prepared = new Prepared(RollRefusal.None, await BonusAsync(hero, edition, null, purpose, request.OneWeaponInHand), hero.Name, text, text,
                    ExhaustionOf(hero, edition, purpose.Kind));
            }
        }

        // A reroll keeps what the first roll had, whatever the hero's level is now.
        if (again is not null) prepared = prepared with { Exhaustion = KeptExhaustion(PayloadOf(again)) };

        if (!TryPool(request, prepared, out var pool, out var payload))
            return new(RollRefusal.Invalid, null);

        var buffs = hero is not null ? RollBuffs.Applicable(request.Buffs, purpose.Kind) : [];

        PoolResult result;
        using (var scope = scopes.CreateScope())
            result = scope.ServiceProvider.GetRequiredService<DiceRoller>().Roll(pool, buffs);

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
        RollRefusal Refusal, int? Bonus, string? Roller, string? Purpose, string Label, ExhaustionOnRoll? Exhaustion = null);

    /// <summary>What the hero's exhaustion does to this roll. The level is the one read with the hero just now, as the
    /// user, never a page's; a hero without a state row has used nothing up.</summary>
    private static ExhaustionOnRoll? ExhaustionOf(Hero hero, DndVersion edition, RollPurposeKind kind) =>
        ExhaustionRules.ForRoll(edition, hero.State?.Exhaustion ?? 0, kind);

    private static ExhaustionOnRoll? KeptExhaustion(RollLogPayload? first) =>
        first?.Exhaustion is { } level
            ? new ExhaustionOnRoll(level, first.ExhaustionPenalty == 0, first.ExhaustionPenalty)
            : null;

    /// <summary>The pool and the log payload of a roll. Only a roll with exactly one d20 is a check, attack or save, so
    /// only that one takes exhaustion: the penalty joins the bonus, and disadvantage meets the chosen mode.</summary>
    private static bool TryPool(RollRequest request, Prepared prepared, out DicePool pool, out RollLogPayload payload)
    {
        var exhaustion = request.Counts.GetValueOrDefault(DicePool.D20) == 1 ? prepared.Exhaustion : null;
        var mode = request.Mode;
        var cancels = false;
        if (exhaustion is { Disadvantage: true })
        {
            cancels = mode == RollMode.Advantage;
            mode = cancels ? RollMode.Normal : RollMode.Disadvantage;
        }
        var penalty = exhaustion?.Penalty ?? 0;
        payload = new RollLogPayload(
            string.Empty, string.Empty, 0, [], [], mode.ToString(),
            Roller: prepared.Roller, Purpose: prepared.Purpose, BonusUnknown: prepared.Bonus is null, HeroId: request.HeroId,
            Exhaustion: exhaustion?.Level, ExhaustionPenalty: penalty, AdvantageCancelled: cancels);
        return DicePool.TryCreate(request.Counts, mode, (prepared.Bonus ?? 0) - penalty, out pool, out _);
    }

    private static Prepared PrepareDm(RollRequest request)
    {
        // The DM has no hero and no bonus: the roll is a plain pool with a free text.
        if (request.HeroId is not null || request.Purpose.Kind is not (RollPurposeKind.Dm or RollPurposeKind.Free))
            return Fail(RollRefusal.Invalid);
        var text = request.Purpose.Kind == RollPurposeKind.Dm ? request.Purpose.Name?.Trim() : null;
        var shown = string.IsNullOrEmpty(text) ? null : text;
        return new Prepared(RollRefusal.None, 0, DmName, shown, shown ?? DmName);
    }

    private async Task<Prepared> PreparePlayerAsync(CampaignAccessInfo info, long userId, RollRequest request)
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

        var text = PurposeText(purpose);
        var bonus = await BonusAsync(hero, info.Edition, info, purpose, request.OneWeaponInHand);
        return new Prepared(RollRefusal.None, bonus, hero.Name, text, text, ExhaustionOf(hero, info.Edition, purpose.Kind));
    }

    /// <summary>The caller's own active hero in this campaign, with its latest sheet; null when it is someone else's,
    /// elsewhere, dead, former or gone.</summary>
    private async Task<Hero?> OwnHeroAsync(long campaignId, long userId, long heroId) =>
        (await heroes.GetPartyAsync(campaignId, userId)).FirstOrDefault(h => h.Id == heroId && h.UserId == userId);

    /// <summary>The paladin whose aura covers the hero, read as the roller: the party's sheets and the table's aura states.
    /// When either cannot be read the source has no modifier, so the save shows "bonus unknown" and the roll is still made.</summary>
    private async Task<AuraSource?> AuraAsync(CampaignAccessInfo info, long userId, Hero hero)
    {
        try
        {
            var party = (await heroes.GetPartyAsync(info.CampaignId, userId))
                .Select(h => new AuraMember(h.Id, h.Name, h.LatestSnapshot?.Sheet)).ToList();
            var states = await auras.ForCampaignAsync(info.CampaignId, CancellationToken.None);
            return AuraRules.Covering(hero.Id, party, states);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            log.LogWarning(ex, "Reading the table's aura for a save failed; the roll shows bonus unknown");
            return new AuraSource(UnknownAuraName, null);
        }
    }

    // info is null off the table (the scratchpad): there is no campaign, so no paladin's aura covers the hero.
    private async Task<int?> BonusAsync(Hero hero, DndVersion edition, CampaignAccessInfo? info, RollPurpose purpose, bool? oneWeaponInHand)
    {
        if (hero.LatestSnapshot?.Sheet is not { } sheet) return null;
        var aura = purpose.Kind == RollPurposeKind.Save && info is not null ? await AuraAsync(info, hero.UserId, hero) : null;

        WeaponInfo? weapon = null;
        if (purpose.Kind is RollPurposeKind.WeaponAttack or RollPurposeKind.WeaponDamage)
        {
            using var scope = scopes.CreateScope();
            if (scope.ServiceProvider.GetService<WeaponLookup>() is { } lookup)
            {
                var known = await lookup.ForEquipmentAsync(sheet.Equipment, edition, CancellationToken.None);
                weapon = known.FirstOrDefault(w => string.Equals(w.Name, purpose.Name, StringComparison.OrdinalIgnoreCase));
            }
        }
        var items = purpose.Kind is RollPurposeKind.Save or RollPurposeKind.Skill or RollPurposeKind.Ability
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
            foreach (var name in sheet.Equipment.Select(e => e.Trim()).Where(e => e.Length > 0).Distinct(StringComparer.OrdinalIgnoreCase))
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

    private static string PurposeText(RollPurpose purpose) => purpose.Kind switch
    {
        RollPurposeKind.Skill => purpose.Name ?? string.Empty,
        RollPurposeKind.Save => $"{purpose.Name} save",
        RollPurposeKind.Ability => $"{purpose.Name} check",
        RollPurposeKind.Initiative => "Initiative",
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
        return info is { IsArchived: false, CanSee: true } ? info : null;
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