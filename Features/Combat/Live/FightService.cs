using Akka.Actor;
using Akka.Hosting;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns.Access;
using DndMcpAICsharpFun.Features.Encounters;

namespace DndMcpAICsharpFun.Features.Combat.Live;

/// <summary>The DM's view of the running fight: fresh copies, safe for a page to hold and change.</summary>
public sealed record DmFight(Combat Combat, IReadOnlyList<Combatant> Combatants);

/// <summary>
/// The only way pages reach the fight actors, so the only place that decides who may do what: every call asks
/// <see cref="CampaignAccess"/> first (no cache), and the actors trust the role this puts in the message. A user with no
/// access, or in an archived campaign, gets nothing and changes nothing; a role that can never make a change is refused
/// here, before any actor is asked. Never logs a command, a state or a view: they hold secrets.
/// </summary>
public sealed class FightService(IRequiredActor<TablesActor> tables, CampaignAccess access, FightTimings? timings = null)
{
    public static readonly TimeSpan DefaultTimeout = TimeSpan.FromSeconds(5);

    private const string TimeoutText = "The fight did not answer in time.";
    private const string FailureText = "The fight could not be reached.";

    private TimeSpan Timeout => timings?.RequestTimeout ?? DefaultTimeout;

    /// <summary>The whole fight for the Owner and Co-DM; null for anyone else, or when no fight runs.</summary>
    public async Task<DmFight?> GetForDmAsync(long campaignId, long userId)
    {
        var info = await LiveAsync(campaignId, userId);
        if (info is null || !IsDm(info.Role)) return null;

        var reply = await AskAsync<FightReply>(new GetFight(campaignId));
        return reply.State is { } state ? ToDmFight(state) : null;
    }

    /// <summary>The masked fight for anyone who can see a live campaign (the DM too); null when no fight runs.</summary>
    public async Task<PlayerFightView?> GetForPlayerAsync(long campaignId, long userId)
    {
        var info = await LiveAsync(campaignId, userId);
        if (info is null) return null;

        var reply = await AskAsync<FightReply>(new GetFight(campaignId));
        return reply.State is { } state ? PlayerFightViews.For(state, new FightCaller(userId, info.Role)) : null;
    }

    public async Task<FightRefusal> SendAsync(long campaignId, long userId, FightCommand command)
    {
        var info = await LiveAsync(campaignId, userId);
        if (info is null || !(IsDm(info.Role) || info.Role == CampaignRole.Player)) return FightRefusal.NotAllowed;

        var reply = await AskAsync<FightReply>(new ChangeFight(campaignId, new FightCaller(userId, info.Role), command));
        return reply.Refusal;
    }

    public Task<FightRefusal> StartAsync(long campaignId, long userId, string name, DndVersion edition) =>
        DmChangeAsync(campaignId, userId, caller => new StartFight(campaignId, caller, name, edition));

    public Task<FightRefusal> AddPartyAsync(long campaignId, long userId) =>
        DmChangeAsync(campaignId, userId, caller => new AddParty(campaignId, caller));

    public Task<FightRefusal> AddMonstersAsync(
        long campaignId, long userId, IReadOnlyList<MonsterRef> monsters, bool rollHp, bool hidden) =>
        DmChangeAsync(campaignId, userId, caller => new AddMonsters(campaignId, caller, monsters, rollHp, hidden));

    public Task<FightRefusal> AddFighterAsync(
        long campaignId, long userId, string name, int maxHp, bool isPlayer, string? playerName, bool hidden) =>
        DmChangeAsync(campaignId, userId, caller =>
            new AddFighter(campaignId, caller, name, maxHp, isPlayer, playerName, hidden));

    public async Task<FightEnded> EndAsync(long campaignId, long userId, IReadOnlyDictionary<long, int> approvedHp)
    {
        var info = await LiveAsync(campaignId, userId);
        if (info is null || !IsDm(info.Role)) return new FightEnded(FightRefusal.NotAllowed, []);

        return await AskAsync<FightEnded>(new EndFight(campaignId, new FightCaller(userId, info.Role), approvedHp));
    }

    private async Task<FightRefusal> DmChangeAsync(long campaignId, long userId, Func<FightCaller, ITableMessage> message)
    {
        var info = await LiveAsync(campaignId, userId);
        if (info is null || !IsDm(info.Role)) return FightRefusal.NotAllowed;

        var reply = await AskAsync<FightReply>(message(new FightCaller(userId, info.Role)));
        return reply.Refusal;
    }

    /// <summary>The caller's access to a campaign that is not archived and that they can see; null otherwise.</summary>
    private async Task<CampaignAccessInfo?> LiveAsync(long campaignId, long userId)
    {
        var info = await access.ForAsync(campaignId, userId);
        return info is { IsArchived: false, CanSee: true } ? info : null;
    }

    private static bool IsDm(CampaignRole? role) => role is CampaignRole.Owner or CampaignRole.CoDm;

    /// <summary>
    /// Asks the table actors. The timeout and any failure become plain exceptions with a fixed text: the actor's own
    /// text can name the message, and a message holds names and numbers the DM keeps secret.
    /// </summary>
    private async Task<T> AskAsync<T>(ITableMessage message)
    {
        var actor = await tables.GetAsync();
        try
        {
            return await actor.Ask<T>(message, Timeout);
        }
        catch (Exception ex) when (ex is TimeoutException or TaskCanceledException or AskTimeoutException)
        {
            throw new TimeoutException(TimeoutText);
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException(FailureText, ex);
        }
    }

    private static DmFight ToDmFight(FightState state)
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
        }).ToList();
        return new DmFight(combat, combatants);
    }
}