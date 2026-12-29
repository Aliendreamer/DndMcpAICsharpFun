using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;

namespace DndMcpAICsharpFun.Features.Cosmere.Fights;

/// <summary>What everyone but the DMs gets of a fight. Made here in C#, since they have no rights on the fights' table: a value
/// is secret until it is added here on purpose. No number of an adversary, and nothing of a hidden one, not even that it
/// is there.</summary>
public sealed record PlayerFight(long Id, string Name, int Round, FightPhase Phase, IReadOnlyList<SeenFighter> Fighters)
{
    /// <param name="own">The reader's own heroes.</param>
    public static PlayerFight Of(long id, string name, FightState fight, IReadOnlySet<long> own) => new(
        id, name, fight.Round, fight.Phase,
        [
            .. fight.Fighters.Where(f => !f.Hidden).Select(f =>
            {
                var mine = f.HeroId is { } hero && own.Contains(hero);
                var free = fight.Acting is not { } acting || acting == f.Id;
                return new SeenFighter(
                    f.Id, f.Side, f.Name, f.HeroId, fight.Acting == f.Id, FightTurns.IsDone(fight, f), f.Defeated,
                    mine ? new(f.Actions, f.Reaction, f.Surprised, free && fight.Acting != f.Id && FightTurns.MayAct(fight, f)) : null);
            }),
        ]);

    /// <summary>The ended fight for the campaign's log, which every member and watcher reads.</summary>
    public static CombatLogPayload Log(string name, FightState fight) => new(
        name, nameof(GameSystem.Cosmere), fight.Round,
        [.. fight.Fighters.Where(f => !f.Hidden).Select(f => new CombatCombatantLog(f.Name, f.HeroId is not null, null, null, null))],
        [
            .. fight.Lines.Where(l => !l.Secret).GroupBy(l => l.Round).OrderBy(g => g.Key)
                .Select(g => new CombatRoundLog(g.Key, [.. g.Select(l => l.Text)])),
        ]);
}

/// <param name="Done">It has had its turns of this round.</param>
/// <param name="Mine">Null for everyone but the reader's own hero.</param>
public sealed record SeenFighter(
    int Id, FightSide Side, string Name, long? HeroId, bool Acting, bool Done, bool Defeated, OwnTurn? Mine);

/// <param name="MayAct">The hero can take its turn now.</param>
public sealed record OwnTurn(int Actions, bool Reaction, bool Surprised, bool MayAct);