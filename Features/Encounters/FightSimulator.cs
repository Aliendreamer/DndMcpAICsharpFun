using System.Globalization;
using System.Text.RegularExpressions;

using DndMcpAICsharpFun.Features.Dice;

namespace DndMcpAICsharpFun.Features.Encounters;

/// <summary>One attack in a simulated fight: the d20, the total to-hit (with Bless), the target's AC, the damage and the
/// target's HP after it.</summary>
public sealed record SimulatedAttack(
    string Actor, bool ActorIsHero, string Target, int D20, int Bless, int ToHit, int TargetAc, bool Hit, bool Crit,
    int Damage, int TargetHp, int TargetMaxHp)
{
    public int Total => D20 + ToHit + Bless;
    public bool Downed => Hit && TargetHp == 0;

    public string Text => !Hit
        ? $"{Actor} misses {Target}"
        : $"{Actor} {(Crit ? "crits" : "hits")} {Target} for {Damage} ({Target} {TargetHp}/{TargetMaxHp}){(Downed ? $", {Target} is down" : "")}";
}

/// <summary>One combatant's place in the initiative order: the d20 plus the modifier.</summary>
public sealed record SimulatedInitiative(string Name, bool IsHero, int D20, int Modifier)
{
    public int Total => D20 + Modifier;
}

/// <summary>One round of a simulated fight: its number and every attack, in initiative order.</summary>
public sealed record SimulatedRound(int Number, IReadOnlyList<SimulatedAttack> Attacks)
{
    public IReadOnlyList<string> Events => [.. Attacks.Select(a => a.Text)];
    public string Text => $"Round {Number} — {string.Join(" · ", Events)}";
}

/// <summary>A simulated fight: the rounds, the one-line result, whether the round cap ended it, who won (null: nobody yet, or
/// nothing could be played) and the heroes that went down.</summary>
public sealed record FightSimulation(
    IReadOnlyList<SimulatedRound> Rounds, string Summary, bool Capped, bool? PartyWon = null, IReadOnlyList<string>? HeroesDown = null,
    IReadOnlyList<SimulatedInitiative>? Initiative = null);

/// <summary>Many simulated fights of the same encounter: how often each side won, the average length of a party win and how
/// often each hero went down (each as a share of <see cref="Runs"/>).</summary>
public sealed record FightOdds(int Runs, int PartyWins, int MonsterWins, int Undecided, double? AverageWinRounds,
    IReadOnlyList<(string Hero, int Downs)> HeroDowns)
{
    private string Pct(int n) => $"{Math.Round(100.0 * n / Runs, MidpointRounding.AwayFromZero).ToString(CultureInfo.InvariantCulture)}%";

    public string ResultText
    {
        get
        {
            var win = $"Party wins {Pct(PartyWins)}";
            if (AverageWinRounds is { } r) win += $" (about {r.ToString("0.#", CultureInfo.InvariantCulture)} {(r == 1 ? "round" : "rounds")})";
            var text = $"{win} · monsters win {Pct(MonsterWins)}";
            return Undecided > 0 ? $"{text} · still going after {FightSimulator.MaxRounds} rounds {Pct(Undecided)}" : text;
        }
    }

    public string DownText => HeroDowns.Count == 0 || HeroDowns.All(h => h.Downs == 0)
        ? "No hero went down in any fight."
        : "Hero down at least once: " + string.Join(", ", HeroDowns.Where(h => h.Downs > 0).Select(h => $"{h.Hero} {Pct(h.Downs)}"));
}

/// <summary>
/// Plays ONE fight round by round with real dice from an <see cref="IRandomSource"/> (a fixed source in tests). Nothing is
/// saved or logged; no fight actor is involved. Same per-attacker numbers as <see cref="FightEstimate"/>:
/// initiative is d20 + the modifier (a hero's Dexterity modifier from the sheet, else 0; a monster's from its data), then each
/// combatant in order makes its attacks: d20 (+1d4 for a Blessed hero) against the target's AC; a natural 1 misses and a natural 20
/// hits and doubles the damage dice. Damage is rolled from the dice text when it is known, else the average rounded.
/// Monsters focus the hero with the lowest current HP, heroes the monster with the lowest current HP (everyone is in reach).
/// A hero whose weapon attack, HP or AC cannot be read is left out and named in the summary. It stops when a side has no one
/// standing or after <see cref="MaxRounds"/> rounds.
/// </summary>
public static partial class FightSimulator
{
    public const int MaxRounds = 20;
    private const int D20 = 20;
    private const int BlessDie = 4;

    [GeneratedRegex(@"(\d+)d(\d+)", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex DiceTerm();

    [GeneratedRegex(@"([+\-\u2212])\s*(\d+)(?!\s*d\d)", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex FlatTerm();

    private sealed class Unit(string name, bool hero, int hp, int ac, int init, bool blessed, IReadOnlyList<Swing> swings)
    {
        public string Name { get; } = name;
        public bool Hero { get; } = hero;
        public int Hp { get; set; } = hp;
        public int MaxHp { get; } = hp;
        public int Ac { get; } = ac;
        public int Init { get; } = init;
        public bool Blessed { get; } = blessed;
        public IReadOnlyList<Swing> Swings { get; } = swings;
        public int Roll { get; set; }
        public int RollD20 { get; set; }
        public int DownRound { get; set; }
        public bool Standing => Hp > 0;
    }

    private sealed record Swing(int ToHit, double Average, string? Dice);

    /// <summary>The simulated fight, or null when there is nothing to play (no monsters or no party).</summary>
    public static FightSimulation? Run(
        IReadOnlyList<PartyEntry>? entries, IReadOnlyList<int> levels, IReadOnlyList<EncounterMonster> lines,
        IReadOnlyDictionary<string, MonsterOffence> offences, IRandomSource rng)
    {
        if (FightEstimate.Build(entries, levels, lines, offences) is not { } scenario) return null;

        var left = new List<string>();
        var heroes = new List<Unit>();
        foreach (var f in scenario.Party)
        {
            if (f.ToHit is not { } toHit || f.Damage is not { } avg || f.Hp is not { } hp || f.Ac is not { } ac)
            {
                left.Add(f.Name);
                continue;
            }
            heroes.Add(new Unit(f.Name, true, hp, ac, f.Init, f.Blessed,
                [.. Enumerable.Repeat(new Swing(toHit, avg, f.Dice), f.Attacks)]));
        }
        var monsters = scenario.Foes.Select(f => new Unit(f.Name, false, f.Hp, f.Ac, f.Init, false,
            [.. f.Attacks.Select(a => new Swing(a.ToHit, a.Damage, a.Dice))])).ToList();
        if (heroes.Count == 0) return new FightSimulation([], "No hero has a readable weapon attack, HP and AC to play: " + string.Join(", ", left), false);

        List<Unit> all = [.. heroes, .. monsters];
        foreach (var u in all)
        {
            u.RollD20 = rng.Next(1, D20 + 1);
            u.Roll = u.RollD20 + u.Init;
        }
        // Highest first; on a tie the order they were listed in (heroes first).
        var order = all.Select((u, i) => (u, i)).OrderByDescending(x => x.u.Roll).ThenBy(x => x.i).Select(x => x.u).ToList();

        var rounds = new List<SimulatedRound>();
        var round = 0;
        while (heroes.Any(h => h.Standing) && monsters.Any(m => m.Standing) && round < MaxRounds)
        {
            round++;
            var events = new List<SimulatedAttack>();
            foreach (var actor in order)
            {
                if (!actor.Standing) continue;
                foreach (var swing in actor.Swings)
                {
                    var foes = actor.Hero ? monsters : heroes;
                    var target = foes.Where(t => t.Standing).OrderBy(t => t.Hp).FirstOrDefault();
                    if (target is null) break;
                    events.Add(Attack(actor, swing, target, round, rng));
                }
            }
            rounds.Add(new SimulatedRound(round, events));
        }

        var capped = heroes.Any(h => h.Standing) && monsters.Any(m => m.Standing);
        bool? partyWon = capped ? null : heroes.Any(h => h.Standing);
        return new FightSimulation(rounds, Summary(round, capped, heroes, monsters, left), capped, partyWon,
            [.. heroes.Where(h => h.DownRound > 0).Select(h => h.Name)],
            [.. order.Select(u => new SimulatedInitiative(u.Name, u.Hero, u.RollD20, u.Init))]);
    }

    /// <summary>Plays the same encounter <paramref name="runs"/> times; null when nothing can be played.</summary>
    public static FightOdds? RunMany(
        IReadOnlyList<PartyEntry>? entries, IReadOnlyList<int> levels, IReadOnlyList<EncounterMonster> lines,
        IReadOnlyDictionary<string, MonsterOffence> offences, IRandomSource rng, int runs)
    {
        if (runs < 1) throw new ArgumentOutOfRangeException(nameof(runs), runs, "At least one fight.");
        var results = new List<FightSimulation>(runs);
        for (var i = 0; i < runs; i++)
        {
            if (Run(entries, levels, lines, offences, rng) is not { Rounds.Count: > 0 } sim) return null;
            results.Add(sim);
        }
        var wins = results.Where(r => r.PartyWon == true).ToList();
        var names = results.SelectMany(r => r.HeroesDown ?? []).Distinct().Order(StringComparer.Ordinal).ToList();
        var downs = names
            .Select(n => (n, results.Count(r => r.HeroesDown?.Contains(n) == true)))
            .OrderByDescending(x => x.Item2).ToList();
        return new FightOdds(runs, wins.Count, results.Count(r => r.PartyWon == false), results.Count(r => r.PartyWon is null),
            wins.Count == 0 ? null : wins.Average(w => (double)w.Rounds.Count), downs);
    }

    private static SimulatedAttack Attack(Unit actor, Swing swing, Unit target, int round, IRandomSource rng)
    {
        var d20 = rng.Next(1, D20 + 1);
        var bless = actor.Blessed ? rng.Next(1, BlessDie + 1) : 0;
        var crit = d20 == D20;
        var hit = d20 != 1 && (crit || d20 + swing.ToHit + bless >= target.Ac);
        if (!hit) return new SimulatedAttack(actor.Name, actor.Hero, target.Name, d20, bless, swing.ToHit, target.Ac, false, false, 0, target.Hp, target.MaxHp);

        var damage = Math.Max(0, swing.Dice is { } dice ? Roll(dice, crit, rng) : (int)Math.Round(swing.Average * (crit ? 2 : 1), MidpointRounding.AwayFromZero));
        target.Hp = Math.Max(0, target.Hp - damage);
        if (target.Hp == 0) target.DownRound = round;
        return new SimulatedAttack(actor.Name, actor.Hero, target.Name, d20, bless, swing.ToHit, target.Ac, true, crit, damage, target.Hp, target.MaxHp);
    }

    /// <summary>Rolls "1d8+3 + 1d6"; a critical hit rolls every damage die twice.</summary>
    internal static int Roll(string dice, bool crit, IRandomSource rng)
    {
        var total = 0;
        foreach (Match m in DiceTerm().Matches(dice))
        {
            var count = int.Parse(m.Groups[1].Value, CultureInfo.InvariantCulture) * (crit ? 2 : 1);
            var die = int.Parse(m.Groups[2].Value, CultureInfo.InvariantCulture);
            for (var i = 0; i < count; i++) total += rng.Next(1, die + 1);
        }
        foreach (Match m in FlatTerm().Matches(dice))
        {
            var n = int.Parse(m.Groups[2].Value, CultureInfo.InvariantCulture);
            total += m.Groups[1].Value == "+" ? n : -n;
        }
        return total;
    }

    private static string Summary(int round, bool capped, List<Unit> heroes, List<Unit> monsters, List<string> left)
    {
        var downed = heroes.Where(h => h.DownRound > 0).OrderBy(h => h.DownRound).ToList();
        var result = capped
            ? $"Still going after {MaxRounds} rounds"
            : heroes.Any(h => h.Standing) ? $"Party wins in round {round}" : $"Monsters win in round {round}";
        var down = downed.Count == 0 ? "no hero went down" : string.Join(", ", downed.Select(h => $"{h.Name} down in round {h.DownRound}"));
        var text = $"{result}; {down}";
        return left.Count > 0 ? $"{text}. Left out (attack, HP or AC unknown): {string.Join(", ", left)}" : text;
    }
}
