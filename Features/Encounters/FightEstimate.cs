using System.Globalization;

namespace DndMcpAICsharpFun.Features.Encounters;

/// <summary>How the rough fight estimate reads: who is ahead.</summary>
public enum FightVerdict { Unknown, PartyWins, Close, PartyLikelyLoses }

/// <summary>The hero a focused monster side would drop first, and in which round.</summary>
public sealed record AtRiskHero(string Name, int Hp, int Ac, int Round);

/// <summary>
/// A second opinion next to the book rating: roughly how many rounds the fight lasts and which hero is most at risk.
/// Pure and deterministic (no dice): both sides deal their expected damage per round at full strength.
/// <list type="bullet">
/// <item>Hit chance is (21 + to-hit - AC) / 20, never below 5% (a natural 20 hits) nor above 95% (a natural 1 misses). Critical hits are not
/// counted extra, and saving-throw attacks and spells are not counted at all.</item>
/// <item>A hero attacks as often as the sheet says (one, or more with Extra Attack) with the main weapon against the monsters' average AC;
/// Bless adds 2.5 on average to the hero's attack rolls. A hero whose weapon attack cannot be read has "offence unknown" and adds nothing.</item>
/// <item>A monster uses its best attack routine from the stat block (Multiattack when readable); when it cannot be read the DMG's
/// "monster statistics by CR" table gives its attack bonus and damage per round, and the monster is named in the notes.</item>
/// <item>A quick party (levels only) uses the default hero of <see cref="QuickHero"/>, named as a default.</item>
/// </list>
/// Nothing is made up: an input that cannot be read is listed in <see cref="Unknowns"/> and what needs it is left out.
/// </summary>
public sealed record FightEstimate(
    FightVerdict Verdict,
    int? PartyRounds,
    int? MonsterRounds,
    AtRiskHero? MostAtRisk,
    IReadOnlyList<string> Assumptions,
    IReadOnlyList<string> Unknowns)
{
    /// <summary>The party wins when it needs at most this share of the rounds the monsters need.</summary>
    public const double WinRatio = 0.7;

    /// <summary>The party likely loses when it needs at least this many times the rounds the monsters need.</summary>
    public const double LoseRatio = 1.3;

    public const double BlessAverage = 2.5;
    public const double MinHitChance = 0.05;
    public const double MaxHitChance = 0.95;

    /// <summary>A default hero of a quick party (levels only): to-hit is proficiency + 3.</summary>
    public sealed record QuickHero(int Attacks, int ToHit, double Damage, int Ac, int Hp);

    // Default per level band: attacks per round, damage per hit, AC. Hit points are 10 + 7 per level after the first.
    private static readonly (int FromLevel, int Attacks, double Damage, int Ac)[] QuickBands =
        [(1, 1, 8, 14), (5, 2, 9, 16), (11, 3, 11, 17), (17, 4, 13, 18)];

    public static QuickHero QuickHeroFor(int level)
    {
        var l = Math.Clamp(level, 1, 20);
        var band = QuickBands.Last(b => l >= b.FromLevel);
        return new QuickHero(band.Attacks, 2 + (l - 1) / 4 + 3, band.Damage, band.Ac, 10 + 7 * (l - 1));
    }

    /// <summary>The chance one attack hits: (21 + to-hit + bonus - AC) / 20 between <see cref="MinHitChance"/> and <see cref="MaxHitChance"/>.</summary>
    public static double HitChance(double toHit, double ac) => Math.Clamp((21 + toHit - ac) / 20.0, MinHitChance, MaxHitChance);

    public static FightVerdict VerdictFor(double partyRounds, double monsterRounds)
    {
        var ratio = partyRounds / monsterRounds;
        return ratio <= WinRatio ? FightVerdict.PartyWins : ratio >= LoseRatio ? FightVerdict.PartyLikelyLoses : FightVerdict.Close;
    }

    /// <summary>A hero as the estimate and the simulation read it; null numbers are unknown.</summary>
    internal sealed record Fighter(
        string Name, int? Hp, int? Ac, int Attacks, int? ToHit, double? Damage, bool Blessed, string? Dice = null, int Init = 0);

    /// <summary>One monster (a count of 3 is three of these).</summary>
    internal sealed record Foe(string Name, int Ac, int Hp, IReadOnlyList<MonsterAttack> Attacks, int Init = 0);

    internal sealed record Scenario(List<Fighter> Party, List<Foe> Foes, List<string> Assumptions, List<string> Unknowns);

    /// <summary>Reads the party and the monsters into what both the estimate and the simulation use; null with no monsters or no party.</summary>
    internal static Scenario? Build(
        IReadOnlyList<PartyEntry>? entries, IReadOnlyList<int> levels, IReadOnlyList<EncounterMonster> lines,
        IReadOnlyDictionary<string, MonsterOffence> offences)
    {
        if (lines.Count == 0) return null;
        var assumptions = new List<string>();
        var unknowns = new List<string>();

        List<Fighter> party;
        if (entries is { Count: > 0 })
        {
            party = [.. entries.Select(e => new Fighter(
                e.Hero.Name, e.Hero.MaxHp, e.Hero.Ac, Math.Max(1, e.Hero.AttacksPerRound), e.Hero.WeaponToHit, e.Hero.WeaponDamageAverage,
                e.Blessed, e.Hero.WeaponDamageDice, e.Hero.InitiativeMod))];
            foreach (var f in party)
            {
                if (f.ToHit is null || f.Damage is null) unknowns.Add($"{f.Name}: offence unknown (no readable weapon attack)");
                if (f.Hp is null) unknowns.Add($"{f.Name}: HP unknown");
                if (f.Ac is null) unknowns.Add($"{f.Name}: AC unknown");
            }
            assumptions.Add("one weapon attack per hero (more only with Extra Attack on the sheet)");
        }
        else if (levels.Count > 0)
        {
            party = [.. levels.Select((l, i) =>
            {
                var d = QuickHeroFor(l);
                return new Fighter($"Hero {i + 1} (level {l})", d.Hp, d.Ac, d.Attacks, d.ToHit, d.Damage, false);
            })];
            assumptions.Add("quick party uses a default hero per level (to-hit proficiency + 3, 8-13 damage a hit, 1-4 attacks, AC 14-18)");
        }
        else
        {
            return null;
        }

        var foes = new List<Foe>();
        var fallback = new List<string>();
        foreach (var line in lines)
        {
            var row = CrStatistics.For(line.Cr);
            IReadOnlyList<MonsterAttack> attacks;
            if (offences.TryGetValue(line.Id, out var offence) && offence.Attacks.Count > 0) attacks = offence.Attacks;
            else
            {
                attacks = [new MonsterAttack(row.AttackBonus, row.DamagePerRoundMid)];
                fallback.Add(line.Name);
            }
            var ac = line.Ac ?? row.ArmorClass;
            var hp = line.AverageHp > 0 ? line.AverageHp : row.HitPointsMid;
            if (line.Ac is null) assumptions.Add($"{line.Name} AC from the CR table");
            if (line.AverageHp <= 0) assumptions.Add($"{line.Name} HP from the CR table");
            var count = Math.Max(1, line.Count);
            for (var i = 1; i <= count; i++)
                foes.Add(new Foe(count > 1 ? $"{line.Name} {i}" : line.Name, ac, hp, attacks, line.InitiativeModifier));
        }
        if (fallback.Count > 0) assumptions.Add($"attacks of {string.Join(", ", fallback)} from the DMG CR table (stat block not readable)");
        assumptions.Add("both sides at full strength, no critical hits, saving-throw attacks and spells not counted");
        return new Scenario(party, foes, assumptions, unknowns);
    }

    /// <summary>The estimate, or null with no monsters or no party.</summary>
    /// <param name="entries">The real heroes, or null/empty for a quick party.</param>
    /// <param name="levels">One level per hero (the quick party's levels).</param>
    /// <param name="offences">Parsed attack routines by monster id; a monster without one uses the CR table.</param>
    public static FightEstimate? Compute(
        IReadOnlyList<PartyEntry>? entries, IReadOnlyList<int> levels, IReadOnlyList<EncounterMonster> lines,
        IReadOnlyDictionary<string, MonsterOffence> offences)
    {
        if (Build(entries, levels, lines, offences) is not { } scenario) return null;
        var (party, foes, assumptions, unknowns) = scenario;

        var monsterHp = foes.Sum(f => f.Hp);
        var monsterAc = foes.Average(f => (double)f.Ac);

        // The party's damage per round: every hero with a readable weapon attack, against the monsters' average AC.
        var armed = party.Where(f => f.ToHit is not null && f.Damage is not null).ToList();
        double? partyDpr = armed.Count == 0
            ? null
            : armed.Sum(f => f.Attacks * HitChance(f.ToHit!.Value + (f.Blessed ? BlessAverage : 0), monsterAc) * f.Damage!.Value);
        if (party.Any(f => f.Blessed)) assumptions.Add("Bless adds 2.5 to its heroes' attack rolls");

        // The monsters' damage per round against a given AC.
        double MonsterDpr(double ac) => foes.Sum(f => f.Attacks.Sum(a => HitChance(a.ToHit, ac) * a.Damage));

        var withHp = party.Where(f => f.Hp is not null).ToList();
        var withAc = party.Where(f => f.Ac is not null).ToList();
        double? monsterDpr = withAc.Count == 0 ? null : MonsterDpr(withAc.Average(f => (double)f.Ac!.Value));
        var partyHp = withHp.Sum(f => f.Hp!.Value);

        int? partyRounds = partyDpr is { } p and > 0 ? Rounds(monsterHp / p) : null;
        int? monsterRounds = monsterDpr is { } m and > 0 && withHp.Count > 0 ? Rounds(partyHp / m) : null;
        if (partyDpr is null) unknowns.Add("no hero has a readable weapon attack: rounds to win unknown");
        if (withHp.Count < party.Count && withHp.Count > 0) assumptions.Add($"rounds to drop the party count the {withHp.Count} heroes whose HP is known");

        var verdict = partyRounds is { } pr && monsterRounds is { } mr ? VerdictFor(pr, mr) : FightVerdict.Unknown;

        AtRiskHero? risk = null;
        var best = double.MaxValue;
        foreach (var f in party.Where(f => f.Hp is not null && f.Ac is not null))
        {
            var focused = MonsterDpr(f.Ac!.Value);
            if (focused <= 0) continue;
            var rounds = f.Hp!.Value / focused;
            if (rounds < best)
            {
                best = rounds;
                risk = new AtRiskHero(f.Name, f.Hp.Value, f.Ac.Value, Rounds(rounds));
            }
        }

        return new FightEstimate(verdict, partyRounds, monsterRounds, risk, assumptions.Distinct().ToList(), unknowns);
    }

    private static int Rounds(double rounds) => (int)Math.Max(1, Math.Ceiling(rounds - 1e-9));

    public string VerdictText => Verdict switch
    {
        FightVerdict.PartyWins => $"Party wins in ~{PartyRounds} {(PartyRounds == 1 ? "round" : "rounds")}",
        FightVerdict.Close => "Close fight",
        FightVerdict.PartyLikelyLoses => "Party likely loses",
        _ => "Not enough data to call it",
    };

    public string RoundsText
    {
        get
        {
            var win = PartyRounds is { } p ? $"Party needs ~{p.ToString(CultureInfo.InvariantCulture)} rounds to drop the monsters" : "Rounds to drop the monsters unknown";
            var lose = MonsterRounds is { } m ? $"monsters need ~{m.ToString(CultureInfo.InvariantCulture)} to drop the party" : "rounds to drop the party unknown";
            return $"{win} · {lose}";
        }
    }

    public string? AtRiskText => MostAtRisk is { } r
        ? $"Most at risk: {r.Name} (HP {r.Hp}, AC {r.Ac}) — could drop in round {r.Round} if focused"
        : null;

    /// <summary>Assumptions and unknown inputs on one muted line.</summary>
    public string NotesText
    {
        get
        {
            var parts = new List<string>();
            if (Unknowns.Count > 0) parts.Add("Unknown: " + string.Join("; ", Unknowns));
            if (Assumptions.Count > 0) parts.Add("Assumes " + string.Join("; ", Assumptions));
            return string.Join(" · ", parts);
        }
    }

    /// <summary>The lines the advisor is told (numbers from code only).</summary>
    public string AdvisorText =>
        $"Fight estimate (rough, computed by the app): {VerdictText}. {RoundsText}." + (AtRiskText is { } a ? " " + a + "." : "")
        + (Unknowns.Count > 0 ? " Unknown: " + string.Join("; ", Unknowns) + "." : "");
}
