using DndMcpAICsharpFun.Features.Cosmere.Heroes;

namespace DndMcpAICsharpFun.Features.Cosmere.Fights;

/// <summary>What a handbook says about fights: the part <c>fight</c> of its rules list.</summary>
/// <param name="Threat">One row for each step between the tiers, the highest adversary first.</param>
/// <param name="Difficulties">From the easiest to the hardest.</param>
/// <param name="Proofs">The sentences for the turns and the attacks.</param>
public sealed record FightRules(
    IReadOnlyList<ThreatRow> Threat, IReadOnlyList<FightDifficulty> Difficulties, TurnNumbers Turns, AttackRules Attacks,
    IReadOnlyList<Proof> Proofs);

/// <summary>The actions of a fast and of a slow turn, and how many fewer someone surprised has.</summary>
public sealed record TurnNumbers(int Fast, int Slow, int Surprised);

/// <param name="GrazeFocus">What it costs to graze one target that was missed.</param>
/// <param name="CriticalHit">The way to spend an Opportunity that makes a hit critical.</param>
/// <param name="Unarmed">From the lowest Strength up.</param>
public sealed record AttackRules(
    IReadOnlyList<DamageType> Types, int GrazeFocus, string CriticalHit, string UnarmedSkill, IReadOnlyList<UnarmedRow> Unarmed);

/// <param name="Deflected">A target's deflect takes something off it.</param>
public sealed record DamageType(string Name, bool Deflected, Proof Proof);

/// <param name="Strength">The lowest one of the row.</param>
public sealed record UnarmedRow(int Strength, int Dice, int Size, string Type, Proof Proof);

/// <param name="TiersAbove">How many tiers the adversary is above the party; below zero when the party is above.</param>
public sealed record ThreatRow(int TiersAbove, decimal Minion, decimal Rival, decimal Boss, Proof Proof);

/// <param name="Share">The total threat it stands for, for each hero of the party.</param>
public sealed record FightDifficulty(string Name, decimal Share, Proof Proof);

/// <param name="Name">The nearest difficulty of the book; null when the fight is clearly below the easiest one or above the hardest.</param>
/// <param name="Marks">What each difficulty of the book comes to for this party.</param>
/// <param name="Unrated">The adversaries without a tier or a role, which are not counted.</param>
public sealed record FightRating(
    decimal Total, string? Name, IReadOnlyList<(string Name, decimal Threat)> Marks, IReadOnlyList<string> Unrated)
{
    /// <summary>Null for an empty party, which nothing can be measured against.</summary>
    public static FightRating? Of(IReadOnlyCollection<(Adversary Adversary, int Count)> side, int partyTier, int partySize, FightRules rules)
    {
        if (partySize <= 0) return null;
        var total = 0m;
        var unrated = new List<string>();
        foreach (var (adversary, count) in side)
        {
            if (Threat(adversary, partyTier, rules) is { } threat) total += threat * count;
            else unrated.Add(adversary.Name);
        }

        var marks = rules.Difficulties.Select(d => (d.Name, Threat: d.Share * partySize)).ToList();
        // The benchmarks are "roughly" what a fight comes to, so each one reaches half a step to both sides.
        var half = marks.Count > 1 ? (marks[1].Threat - marks[0].Threat) / 2 : 0;
        var nearest = marks.MinBy(m => Math.Abs(m.Threat - total));
        return new(total, Math.Abs(nearest.Threat - total) <= half ? nearest.Name : null, marks, unrated);
    }

    /// <summary>What one adversary adds; null without a tier or a role.</summary>
    public static decimal? Threat(Adversary adversary, int partyTier, FightRules rules)
    {
        if (adversary is not { Tier: { } tier, Role: { } role }) return null;
        var above = tier - partyTier;
        var row = rules.Threat.MinBy(r => Math.Abs(r.TiersAbove - above))!;
        var threat = role switch
        {
            AdversaryRole.Minion => row.Minion,
            AdversaryRole.Rival => row.Rival,
            AdversaryRole.Boss => row.Boss,
            _ => throw new InvalidOperationException($"No threat for {role}."),
        };
        // Past the table's ends by the book's own way to reckon: doubled or halved for each tier, to the nearest quarter.
        for (var step = row.TiersAbove; step < above; step++) threat *= 2;
        for (var step = row.TiersAbove; step > above; step--) threat = Math.Round(threat * 2, MidpointRounding.ToZero) / 4;
        return threat;
    }
}