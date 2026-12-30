using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Cosmere.Play;

namespace DndMcpAICsharpFun.Features.Cosmere.Fights;

/// <summary>What everyone but the DMs gets of a fight. Made here in C#, since they have no rights on the fights' table: a value
/// is secret until it is added here on purpose. No number of an adversary, and nothing of a hidden one, not even that it
/// is there.</summary>
public sealed record PlayerFight(
    long Id, string Name, int Round, FightPhase Phase, IReadOnlyList<SeenFighter> Fighters, TurnNumbers Turns, IReadOnlyList<SeenAttack> Attacks,
    IReadOnlyList<TokenPlace> Places, IReadOnlyList<TokenSize> Sizes)
{
    /// <param name="own">The reader's own heroes.</param>
    /// <param name="rules">Null when the handbook can't be read: then no attack is shown.</param>
    public static PlayerFight Of(long id, string name, FightState fight, IReadOnlySet<long> own, AttackRules? rules)
    {
        var seen = FightTurns.Seated(fight.Fighters).Where(f => !f.Hidden).ToDictionary(f => f.Id);
        return new(
            id, name, fight.Round, fight.Phase,
            [
                .. seen.Values.Select(f =>
                {
                    var free = fight.Acting is not { } acting || acting == f.Id;
                    return new SeenFighter(
                        f.Id, f.Side, f.Name, f.HeroId, fight.Acting == f.Id, FightTurns.IsDone(fight, f), f.Defeated,
                        Mine(f) ? new(f.Actions, f.Reaction, f.Surprised, free && fight.Acting != f.Id && FightTurns.MayAct(fight, f)) : null,
                        f.Slot ?? 0);
                }),
            ],
            fight.Turns,
            rules is null ? [] :
            [
                .. (fight.Attacks ?? []).Where(a => seen.ContainsKey(a.Attacker))
                    .Select(a => a with { Targets = [.. a.Targets.Where(t => seen.ContainsKey(t.Fighter))] })
                    .Where(a => a.Targets.Count > 0) // one against hidden ones only would tell of them
                    .Select(a => Attack(a, rules)),
            ],
            [.. (fight.Places ?? []).Where(p => seen.ContainsKey(p.Fighter))], fight.Sizes ?? []);

        bool Mine(Fighter f) => f.HeroId is { } hero && own.Contains(hero);

        SeenAttack Attack(FightAttack a, AttackRules by)
        {
            var from = seen[a.Attacker];
            var mine = Mine(from);
            return new(a.Id, from.Name, mine ? new(a.Name, a.Test, a.Damage, FightAttacks.MayBeCritical(from, a, by)) : null,
            [
                .. a.Targets.Select(t =>
                {
                    var target = seen[t.Fighter];
                    // What an adversary really lost would give away its deflect.
                    return new SeenTarget(
                        t.Fighter, target.Name, FightAttacks.Result(a, t, by), t.Taken is not null, target.HeroId is null ? null : t.Taken,
                        mine && t.Taken is null && target.Foe is not null);
                }),
            ]);
        }
    }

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
    int Id, FightSide Side, string Name, long? HeroId, bool Acting, bool Done, bool Defeated, OwnTurn? Mine, int Slot);

/// <summary>An attack as everyone sees it: who attacked whom, and whether it hit.</summary>
/// <param name="Mine">The roll itself, for the attacker's own player only.</param>
public sealed record SeenAttack(int Id, string Attacker, OwnAttack? Mine, IReadOnlyList<SeenTarget> Targets)
{
    /// <summary>Everything, for the DMs. Who left the fight is not in it.</summary>
    public static IReadOnlyList<SeenAttack> ForDm(FightState fight, AttackRules rules)
    {
        var here = fight.Fighters.ToDictionary(f => f.Id);
        return
        [
            .. (fight.Attacks ?? []).Where(a => here.ContainsKey(a.Attacker)).Select(a => new SeenAttack(
                a.Id, here[a.Attacker].Name, new(a.Name, a.Test, a.Damage, FightAttacks.MayBeCritical(here[a.Attacker], a, rules)),
                [
                    .. a.Targets.Where(t => here.ContainsKey(t.Fighter)).Select(t => new SeenTarget(
                        t.Fighter, here[t.Fighter].Name, FightAttacks.Result(a, t, rules), t.Taken is not null, t.Taken, t.Taken is null)),
                ])),
        ];
    }
}

/// <param name="MayBeCritical">An Opportunity can still make a hit of it critical.</param>
public sealed record OwnAttack(string Name, TestRoll Test, DamageDice Damage, bool MayBeCritical);

/// <param name="Result">Null while the plot die is open, or when nobody knows the defense.</param>
/// <param name="Taken">What a hero lost; null for an adversary, whose loss is the DMs' to know.</param>
/// <param name="MayGive">The reader can give the damage.</param>
public sealed record SeenTarget(int Fighter, string Name, AttackResult? Result, bool Given, int? Taken, bool MayGive);

/// <param name="MayAct">The hero can take its turn now.</param>
public sealed record OwnTurn(int Actions, bool Reaction, bool Surprised, bool MayAct);