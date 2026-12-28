using System.Diagnostics;

using Akka.Actor;
using Akka.Hosting;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns.Access;
using DndMcpAICsharpFun.Features.Campaigns.State;
using DndMcpAICsharpFun.Features.Encounters;
using DndMcpAICsharpFun.Infrastructure.Persistence.DbSession;

namespace DndMcpAICsharpFun.Features.Combat.Live;

/// <summary>The DM's view of the running fight: fresh copies, safe for a page to hold and change. The exhaustion is the
/// heroes' own, by hero id, and no part of the fight. The lines are what happened in each round, with the DM's values.</summary>
public sealed record DmFight(
    Combat Combat, IReadOnlyList<Combatant> Combatants, IReadOnlyDictionary<long, int> Exhaustion,
    IReadOnlyList<FightLine> Lines);

/// <summary>
/// The only way pages reach the fight actors, so the only place that decides who may do what: every call asks
/// <see cref="CampaignAccess"/> first (no cache), and the actors trust the role this puts in the message. A user with no
/// access, or in an archived campaign, gets nothing and changes nothing; a role that can never make a change is refused
/// here, before any actor is asked. Never logs a command, a state or a view: they hold secrets.
/// </summary>
public sealed class FightService(
    IRequiredActor<TablesActor> tables, CampaignAccess access, DbSessionContext session, TimeProvider clock,
    IHeroExhaustion levels, FightTimings? timings = null)
{
    public static readonly TimeSpan DefaultTimeout = TimeSpan.FromSeconds(5);

    internal const string TimeoutText = "The fight did not answer in time.";
    internal const string FailureText = "The fight could not be reached.";

    private static readonly TimeSpan MinimumWait = TimeSpan.FromMilliseconds(1);

    /// <summary>The one moment a change is given up on, fixed when the request starts: the caller stops waiting then and the actors stop acting on it.</summary>
    private DateTimeOffset Deadline() => clock.GetUtcNow() + Timeout;

    private TimeSpan Timeout => timings?.RequestTimeout ?? DefaultTimeout;

    /// <summary>The whole fight for the Owner and Co-DM; null for anyone else, or when no fight runs.</summary>
    public async Task<DmFight?> GetForDmAsync(long campaignId, long userId)
    {
        var info = await LiveAsync(campaignId, userId);
        if (info is null || !IsDm(info.Role)) return null;

        var reply = await AskAsync<FightReply>(new GetFight(campaignId));
        return reply.State is { } state ? ToDmFight(state, await LevelsAsync(state.Fighters)) : null;
    }

    /// <summary>The masked fight for anyone who can see a live campaign (the DM too); null when no fight runs.</summary>
    public async Task<PlayerFightView?> GetForPlayerAsync(long campaignId, long userId)
    {
        var info = await LiveAsync(campaignId, userId);
        if (info is null) return null;

        var reply = await AskAsync<FightReply>(new GetFight(campaignId));
        return reply.State is { } state
            ? PlayerFightViews.For(state, new FightCaller(userId, info.Role),
                await LevelsAsync(state.Fighters.Where(f => !f.Hidden)))
            : null;
    }

    // Read as the caller, in one query for all the heroes.
    private Task<IReadOnlyDictionary<long, int>> LevelsAsync(IEnumerable<Fighter> fighters) =>
        levels.ReadAsync(fighters.Select(f => f.HeroId).OfType<long>().ToList());

    /// <summary>
    /// The hit points of the heroes in the running fight, by hero id; empty when none runs. The DM gets every hero, anyone
    /// else those whose numbers their own view of the fight shows.
    /// </summary>
    public async Task<IReadOnlyDictionary<long, FightHp>> HeroHpAsync(long campaignId, long userId)
    {
        var info = await LiveAsync(campaignId, userId);
        if (info is null) return FightHeroHp.None;

        var reply = await AskAsync<FightReply>(new GetFight(campaignId));
        if (reply.State is not { } state) return FightHeroHp.None;

        var shown = IsDm(info.Role)
            ? state.Fighters.Select(f => f.Id).ToHashSet()
            : PlayerFightViews.For(state, new FightCaller(userId, info.Role)).Fighters
                .Where(f => f.CurrentHp is not null).Select(f => f.Id).ToHashSet();
        var hp = new Dictionary<long, FightHp>();
        foreach (var f in state.Fighters)
        {
            if (f.HeroId is not { } hero || !shown.Contains(f.Id)) continue;

            // A typed maximum (and a fight from before this was kept) has no HeroMaxHp.
            var halved = f.HeroMaxHp is { } own && f.MaxHp < own && f.MaxHp == ExhaustionRules.Half(own);
            hp[hero] = new FightHp(f.CurrentHp, f.MaxHp, f.TempHp, halved)
            {
                // The one empty list, so two reads without conditions stay equal.
                // Exhaustion is a level on the hero, not one of these.
                Conditions = f.Conditions.All(t => t.Condition == Condition.Exhaustion)
                    ? []
                    : (IReadOnlyList<Condition>)f.Conditions.Select(t => t.Condition)
                        .Where(c => c != Condition.Exhaustion).ToList(),
            };
        }

        return hp;
    }

    /// <summary>A death save is taken and counted only by <c>RollService</c>, with the server's dice.</summary>
    public async Task<FightRefusal> SendAsync(long campaignId, long userId, FightCommand command) =>
        command is TakeDeathSave or CountDeathSave
            ? FightRefusal.NotAllowed
            : (await ChangeAsync(campaignId, userId, command)).Refusal;

    /// <summary>A hit (negative) or heal, with what it changed so that the DM can take it back with <see cref="UndoHp"/>.</summary>
    public async Task<HpAdjusted> AdjustHpAsync(long campaignId, long userId, long fighterId, int delta)
    {
        var reply = await ChangeAsync(campaignId, userId, new AdjustHp(fighterId, delta));
        return new HpAdjusted(reply.Refusal, reply.Step);
    }

    private async Task<FightReply> ChangeAsync(long campaignId, long userId, FightCommand command)
    {
        if (session.IsReadOnly) return new FightReply(FightRefusal.LookOnly, null);
        var deadline = Deadline();
        var info = await LiveAsync(campaignId, userId);
        if (info is null || !(IsDm(info.Role) || info.Role == CampaignRole.Player))
            return new FightReply(FightRefusal.NotAllowed, null);

        return await AskAsync<FightReply>(new ChangeFight(campaignId, new FightCaller(userId, info.Role), command, deadline), deadline);
    }

    /// <summary>Sets or clears (null or blank) what a fighter concentrates on; the DM for any fighter, a player for their own hero.</summary>
    public Task<FightRefusal> SetConcentrationAsync(long campaignId, long userId, long fighterId, string? spell) =>
        SendAsync(campaignId, userId, new SetConcentration(fighterId, spell));

    /// <summary>
    /// A new fight with the encounter's monsters and the party, all of it or nothing. The only way a page starts a fight:
    /// one fight is one encounter.
    /// </summary>
    public Task<FightRefusal> StartEncounterAsync(
        long campaignId, long userId, long encounterId, DndVersion edition, bool hidden) =>
        DmChangeAsync(campaignId, userId, (caller, deadline) =>
            new StartEncounter(campaignId, caller, encounterId, hidden, edition, deadline));

    public Task<FightRefusal> AddPartyAsync(long campaignId, long userId) =>
        DmChangeAsync(campaignId, userId, (caller, deadline) => new AddParty(campaignId, caller, deadline));

    public Task<FightRefusal> AddFighterAsync(
        long campaignId, long userId, string name, int maxHp, bool isPlayer, string? playerName, bool hidden) =>
        DmChangeAsync(campaignId, userId, (caller, deadline) =>
            new AddFighter(campaignId, caller, name, maxHp, isPlayer, playerName, hidden, deadline));

    /// <summary><paramref name="defeated"/> counts only for a fight started from an encounter.
    /// <paramref name="keptConditions"/> (by fighter id) are those each hero keeps; without it, those without a round
    /// count.</summary>
    public async Task<FightEnded> EndAsync(
        long campaignId, long userId, IReadOnlyDictionary<long, int> approvedHp, bool defeated,
        IReadOnlyDictionary<long, IReadOnlyList<Condition>>? keptConditions = null)
    {
        if (session.IsReadOnly) return new FightEnded(FightRefusal.LookOnly, []);
        var deadline = Deadline();
        var info = await LiveAsync(campaignId, userId);
        if (info is null || !IsDm(info.Role)) return new FightEnded(FightRefusal.NotAllowed, []);

        var end = new EndFight(
            campaignId, new FightCaller(userId, info.Role), approvedHp, deadline, defeated, keptConditions);
        return await AskAsync<FightEnded>(end, deadline);
    }

    private async Task<FightRefusal> DmChangeAsync(long campaignId, long userId, Func<FightCaller, DateTimeOffset, ITableMessage> message)
    {
        if (session.IsReadOnly) return FightRefusal.LookOnly;
        var deadline = Deadline();
        var info = await LiveAsync(campaignId, userId);
        if (info is null || !IsDm(info.Role)) return FightRefusal.NotAllowed;

        var reply = await AskAsync<FightReply>(message(new FightCaller(userId, info.Role), deadline), deadline);
        return reply.Refusal;
    }

    /// <summary>The caller's access to a campaign that is not archived and that they can see; null otherwise.</summary>
    private async Task<CampaignAccessInfo?> LiveAsync(long campaignId, long userId)
    {
        var info = await access.ForAsync(campaignId, userId);
        // This fight has D&D's rules.
        return info is { IsArchived: false, CanSee: true, Game: GameSystem.Dnd } ? info : null;
    }

    private static bool IsDm(CampaignRole? role) => role is CampaignRole.Owner or CampaignRole.CoDm;

    /// <summary>
    /// Asks the table actors. The timeout and any failure become plain exceptions with a fixed text: the actor's own
    /// text can name the message, and a message holds names and numbers the DM keeps secret.
    /// </summary>
    private async Task<T> AskAsync<T>(ITableMessage message, DateTimeOffset? deadline = null)
    {
        var actor = await tables.GetAsync();
        var startedAt = Stopwatch.GetTimestamp();
        var outcome = FightMetrics.Answered;
        try
        {
            // A change is waited for only until its own deadline, the moment the actors stop acting on it.
            var wait = deadline is { } due ? due - clock.GetUtcNow() : Timeout;
            var reply = await actor.Ask<T>(message, wait > MinimumWait ? wait : MinimumWait);
            var refusal = reply switch
            {
                FightReply r => r.Refusal,
                FightEnded e => e.Refusal,
                _ => FightRefusal.None,
            };
            if (refusal != FightRefusal.None) outcome = refusal.ToString();
            return reply;
        }
        catch (Exception ex) when (ex is TimeoutException or TaskCanceledException or AskTimeoutException)
        {
            outcome = FightMetrics.NoAnswer;
            throw new TimeoutException(TimeoutText);
        }
        catch (Exception ex)
        {
            outcome = FightMetrics.Failed;
            throw new InvalidOperationException(FailureText, ex);
        }
        finally
        {
            FightMetrics.Asked(message, outcome, startedAt);
        }
    }

    private static DmFight ToDmFight(FightState state, IReadOnlyDictionary<long, int> exhaustion)
    {
        var combat = new Combat
        {
            Id = state.CombatId,
            CampaignId = state.CampaignId,
            Name = state.Name,
            Edition = state.Edition,
            Status = CombatStatus.Active,
            Round = state.Round,
            CurrentTurnCombatantId = state.CurrentTurnId,
            ShowAllToPlayers = state.ShowAll,
            FirstTurnPassed = state.FirstTurnPassed,
            CampaignEncounterId = state.CampaignEncounterId,
        };
        var combatants = state.Fighters.Select(f => new Combatant
        {
            Id = f.Id,
            CombatId = state.CombatId,
            HeroId = f.HeroId,
            Name = f.Name,
            PlayerName = f.PlayerName,
            Hidden = f.Hidden,
            IsPlayer = f.IsPlayer,
            InitiativeRoll = f.InitiativeRoll,
            InitiativeModifier = f.InitiativeModifier,
            MaxHp = f.MaxHp,
            CurrentHp = f.CurrentHp,
            Ac = f.Ac,
            Conditions = [.. f.Conditions],
            AddedOrder = f.AddedOrder,
            Concentration = f.Concentration,
            TempHp = f.TempHp,
            DeathSuccesses = f.DeathSuccesses,
            DeathFailures = f.DeathFailures,
            DeathSaveRound = f.DeathSaveRound,
        }).ToList();
        return new DmFight(combat, combatants, exhaustion, state.Lines ?? []);
    }
}