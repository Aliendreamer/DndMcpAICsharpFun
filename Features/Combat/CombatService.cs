using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Campaigns.Sessions;
using DndMcpAICsharpFun.Features.Combat.Live;
using DndMcpAICsharpFun.Features.Dice;
using DndMcpAICsharpFun.Features.Encounters;

namespace DndMcpAICsharpFun.Features.Combat;

/// <summary>
/// Cross-aggregate orchestration for combats: drafting combatants from the party, a built encounter,
/// or a manual entry, and ending a combat (DM-approved HP write-back + campaign-log breadcrumb).
/// The thin data gateway is <see cref="CombatRepository"/>; this composes it with the hero, log, and
/// dice services that a repository should not reach into.
/// </summary>
public sealed partial class CombatService(
    CombatRepository combats,
    HeroRepository heroes,
    CampaignLogRepository log,
    DiceRoller roller,
    AttendanceRepository attendance,
    ILogger<CombatService>? logger = null)
{
    private readonly CampaignLogRepository _log = log;

    public int RollInitiative(int modifier) =>
        roller.Roll(new DiceExpression(1, 20, modifier, RollMode.Normal)).Total;

    /// <summary>Adds the heroes in the session, or all of the campaign's without one, that are not in the fight yet.</summary>
    public async Task DraftPartyAsync(long combatId, long campaignId, long userId) =>
        await DraftAsync(combatId, campaignId, userId, await PartyAsync(campaignId, userId));

    /// <summary>Of <paramref name="heroIds"/>, adds those in the session now and not in the fight yet.</summary>
    public async Task AddSessionHeroesAsync(long combatId, long campaignId, long userId, IReadOnlyList<long> heroIds)
    {
        if (await attendance.HeroIdsAsync(campaignId, CancellationToken.None) is not { } inSession) return;
        var party = await heroes.GetPartyAsync(campaignId, userId);
        await DraftAsync(combatId, campaignId, userId,
            party.Where(h => inSession.Contains(h.Id) && heroIds.Contains(h.Id)));
    }

    /// <summary>The heroes who play: the active ones in the open session, or all active ones without one.</summary>
    private async Task<IEnumerable<Hero>> PartyAsync(long campaignId, long userId)
    {
        var inSession = await attendance.HeroIdsAsync(campaignId, CancellationToken.None);
        var party = await heroes.GetPartyAsync(campaignId, userId);
        return inSession is null ? party : party.Where(h => inSession.Contains(h.Id));
    }

    private async Task DraftAsync(long combatId, long campaignId, long userId, IEnumerable<Hero> party)
    {
        var already = (await combats.GetCombatantsAsync(combatId, campaignId, userId))
            .Where(c => c.HeroId is not null).Select(c => c.HeroId!.Value).ToHashSet();
        foreach (var hero in party)
        {
            if (!already.Add(hero.Id)) continue;
            await combats.AddCombatantAsync(combatId, campaignId, userId, PartyFighter(hero));
        }
    }

    /// <summary>
    /// Starts a fight from a campaign encounter: its monsters and the party (<see cref="PartyAsync"/>), all of it or
    /// nothing. The encounter and the heroes are read as the user.
    /// </summary>
    public async Task<(FightRefusal Refusal, long CombatId)> StartEncounterAsync(
        long campaignId, long userId, long encounterId, DndVersion edition, bool hidden)
    {
        if (await combats.GetEncounterAsync(encounterId, campaignId, userId) is not { } encounter)
            return (FightRefusal.EncounterGone, 0);

        var party = (await PartyAsync(campaignId, userId)).Select(PartyFighter).ToList();
        var monsters = MonsterFighters(
            EncounterMonster.Flatten(encounter.Monsters), [.. party.Select(p => p.Name)], hidden);
        return await combats.StartWithFightersAsync(
            userId, campaignId, encounterId, FightNames.ForEncounter(encounter.Name, hidden), edition, [.. monsters, .. party]);
    }

    private static Combatant PartyFighter(Hero hero)
    {
        var sheet = hero.LatestSnapshot?.Sheet;
        return new Combatant
        {
            HeroId = hero.Id,
            Name = hero.Name,
            IsPlayer = true,
            InitiativeRoll = null,
            // Breaks ties on the rolled total; it cannot be edited afterwards.
            InitiativeModifier = sheet?.Initiative ?? 0,
            MaxHp = sheet?.MaxHitPoints ?? 0,
            // CurrentHp comes from the hero's state as the fighter is stored.
            Ac = sheet?.ArmorClass,
        };
    }

    // Numbered apart from the names already there, with initiative rolled and the book's average hit points.
    private List<Combatant> MonsterFighters(
        IReadOnlyList<MonsterRef> monsters, List<string> present, bool hidden)
    {
        var names = MonsterNames.Number(monsters.Select(m => m.Name).ToList(), present);
        return [.. monsters.Select((monster, i) =>
        {
            return new Combatant
            {
                Name = names[i],
                IsPlayer = false,
                InitiativeModifier = monster.InitiativeModifier,
                InitiativeRoll = RollInitiative(monster.InitiativeModifier),
                MaxHp = monster.AverageHp,
                CurrentHp = monster.AverageHp,
                Ac = monster.Ac,
                Hidden = hidden,
            };
        })];
    }

    public async Task AddManualAsync(
        long combatId, long campaignId, long userId,
        string name, int maxHp, int? ac, bool isPlayer, int initiativeModifier,
        string? playerName = null, bool hidden = false)
    {
        await combats.AddCombatantAsync(combatId, campaignId, userId, new Combatant
        {
            Name = name,
            IsPlayer = isPlayer,
            InitiativeModifier = initiativeModifier,
            InitiativeRoll = isPlayer ? null : RollInitiative(initiativeModifier),
            MaxHp = maxHp,
            CurrentHp = maxHp,
            Ac = ac,
            PlayerName = playerName,
            Hidden = hidden,
        });
    }

    /// <summary>
    /// Ends a combat: for each player combatant linked to a hero, sets the hero's current hit points (no new
    /// version of the sheet) to the DM-approved value
    /// (falling back to the combatant's tracked HP if not in the map) and the temporary hit points the fighter has
    /// left; then marks the combat ended and
    /// drops a Combat breadcrumb in the campaign log. Callers invoke this only after the DM approves
    /// the end-combat review — nothing here re-prompts; the approval gate lives in the UI.
    /// The hero also gets the conditions of <paramref name="keptConditions"/> (by fighter id) that its fighter has; a
    /// fighter that is not in it keeps those without a round count.
    /// The Owner and Co-DM set the HP of every hero in the fight, other players' heroes too. Returns the names of
    /// heroes whose HP was not saved (the hero left the fight or the campaign meanwhile).
    /// </summary>
    public async Task<IReadOnlyList<string>> EndCombatAsync(
        long combatId, long campaignId, long userId, IReadOnlyDictionary<long, int> approvedHpByCombatantId,
        bool defeated = false, IReadOnlyDictionary<long, IReadOnlyList<Condition>>? keptConditions = null)
    {
        var combat = await combats.GetByIdAsync(combatId, campaignId, userId);
        if (combat is null) return [];

        var notSaved = new List<string>();

        var combatants = await combats.GetCombatantsAsync(combatId, campaignId, userId);

        var partyById = (await heroes.GetByCampaignAsync(campaignId, userId)).ToDictionary(h => h.Id);
        int ApprovedHp(Combatant c) => approvedHpByCombatantId.TryGetValue(c.Id, out var hp) ? hp : c.CurrentHp;
        // Each hero is a save of its own, and 0 marks it dead: those come last, so that a failure before them kills nobody.
        foreach (var c in combatants.Where(c => c is { IsPlayer: true, HeroId: not null }).OrderBy(c => ApprovedHp(c) <= 0))
        {
            if (!partyById.TryGetValue(c.HeroId!.Value, out var hero)) continue;
            if (hero.LatestSnapshot is null) continue;

            var approvedHp = ApprovedHp(c);
            if (approvedHp <= 0 && c.MaxHp <= 0) continue; // its hit points were never set: that is not dead
            if (!await heroes.SaveFightHpAsync(c.Id, approvedHp, c.TempHp, Kept(c, keptConditions)))
            {
                // The hero left the fight or the campaign meanwhile: say so instead of skipping it silently.
                notSaved.Add(hero.Name);
                if (logger is not null)
                    LogHeroHpNotSaved(logger, hero.Id, combatId, userId);
            }
        }

        await combats.EndAsync(combatId, campaignId, userId, defeated);

        // Made here, once, with the fighters as they are at the end; the log never holds the DM's lines.
        var rounds = FightLineTexts.ForPlayers(FightLineJson.Read(combat.LinesJson), combatants);

        var payload = new CombatLogPayload(
            combat.Name,
            combat.Edition.ToString(),
            combat.Round,
            // The log is read by every member: a hidden fighter is left out, a fighter shows the name players saw, and a
            // monster's HP stays with the DM (also when "show everything" was on).
            CombatantOrder.Sort(combatants.Where(c => !c.Hidden))
                .Select(c => new CombatCombatantLog(
                    c.PlayerName ?? c.Name, c.IsPlayer, c.InitiativeRoll,
                    c.IsPlayer ? c.CurrentHp : null, c.IsPlayer ? c.MaxHp : null))
                .ToList(),
            rounds.Count == 0 ? null : rounds);
        try
        {
            await _log.AddCombatAsync(userId, campaignId, payload, combat.Name);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            // The fight is ended and the HP saved by now; a caller must not run the end again.
            throw new CombatLogFailedException(notSaved, ex);
        }
        return notSaved;
    }

    private static List<Condition> Kept(
        Combatant fighter, IReadOnlyDictionary<long, IReadOnlyList<Condition>>? picked)
    {
        var chosen = picked?.GetValueOrDefault(fighter.Id);
        return [.. fighter.Conditions
            .Where(t => chosen?.Contains(t.Condition) ?? t.RoundsRemaining is null)
            .Select(t => t.Condition)
            .Where(c => c != Condition.Exhaustion)
            .Distinct()
            .Order()];
    }

    [LoggerMessage(Level = LogLevel.Information,
        Message = "Combat {CombatId} ended by user {UserId}: HP of hero {HeroId} not saved")]
    private static partial void LogHeroHpNotSaved(ILogger logger, long heroId, long combatId, long userId);
}