using System.Collections.Concurrent;

using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Dice;
using DndMcpAICsharpFun.Features.Encounters;

namespace DndMcpAICsharpFun.Tests.Encounters;

/// <summary>One simulated fight on a fixed dice source: a deterministic log, crits, natural ones, Bless, the round cap and the average fallback.</summary>
public sealed class FightSimulatorTests
{
    /// <summary>The faces in call order; once used up every die shows its minimum (1).</summary>
    private sealed class Faces(params int[] faces) : IRandomSource
    {
        private readonly ConcurrentQueue<int> _q = new(faces);
        public int Next(int minInclusive, int maxExclusive) => _q.TryDequeue(out var f) ? f : minInclusive;
    }

    private static PartyEntry Hero(string name = "Mira", int hp = 11, int ac = 13, string? dice = "1d8+3", double dmg = 7.5, bool blessed = false) =>
        new(new PartyHero(1, name, "Fighter", 5, ac, hp, null, null, [], null, DndVersion.Edition2014, 5, dmg, null, null, 1, dice), blessed);

    private static EncounterMonster Goblin(int hp = 7, int ac = 15) => new("goblin", "Goblin", 1, 0.25, 50, 0, hp, null, ac);

    private static IReadOnlyDictionary<string, MonsterOffence> Offence(string? dice = "1d6+2", double avg = 5.5, int toHit = 4) =>
        new Dictionary<string, MonsterOffence> { ["goblin"] = new([new MonsterAttack(toHit, avg, dice)]) };

    [Fact]
    public void A_fixed_dice_source_gives_a_deterministic_log_and_result()
    {
        // Initiative: Mira 15, Goblin 5 (Mira first). Mira: d20 12 (+5 = 17 vs AC 15 hits), 1d8 = 6 -> 9 damage, goblin (7 HP) down.
        var sim = FightSimulator.Run([Hero()], [5], [Goblin()], Offence(), new Faces(15, 5, 12, 6))!;

        sim.Rounds.Should().ContainSingle();
        sim.Rounds[0].Text.Should().Be("Round 1 — Mira hits Goblin for 9 (Goblin 0/7), Goblin is down");
        sim.Summary.Should().Be("Party wins in round 1; no hero went down");
        sim.Capped.Should().BeFalse();
    }

    [Fact]
    public void A_natural_twenty_crits_and_doubles_the_dice_and_a_natural_one_misses()
    {
        // Mira nat 20: 2d8 (4, 5) + 3 = 12. A goblin with 30 HP lives; its nat 1 misses even with +30.
        var sim = FightSimulator.Run([Hero()], [5], [Goblin(hp: 30)], Offence(toHit: 30), new Faces(15, 5, 20, 4, 5, 1))!;

        sim.Rounds[0].Events.Should().Equal("Mira crits Goblin for 12 (Goblin 18/30)", "Goblin misses Mira");
    }

    [Fact]
    public void Bless_adds_a_d4_to_the_heros_attack_roll()
    {
        // 9 + 5 = 14 misses AC 15; with Bless d4 = 3 it is 17 and hits.
        var plain = FightSimulator.Run([Hero()], [5], [Goblin(hp: 99)], Offence(), new Faces(15, 5, 9, 1, 1, 1))!;
        plain.Rounds[0].Events[0].Should().Be("Mira misses Goblin");

        var blessed = FightSimulator.Run([Hero(blessed: true)], [5], [Goblin(hp: 99)], Offence(), new Faces(15, 5, 9, 3, 6))!;
        blessed.Rounds[0].Events[0].Should().Be("Mira hits Goblin for 9 (Goblin 90/99)");
    }

    [Fact]
    public void An_unknown_damage_dice_uses_the_average_rounded()
    {
        // Hero damage average 7.5 with no dice text -> 8.
        var sim = FightSimulator.Run([Hero(dice: null)], [5], [Goblin(hp: 99)], Offence(), new Faces(15, 5, 12))!;

        sim.Rounds[0].Events[0].Should().Be("Mira hits Goblin for 8 (Goblin 91/99)");
    }

    [Fact]
    public void The_fight_stops_after_twenty_rounds()
    {
        // Every attack is a natural 1 (default face 1 after the initiative rolls): nobody ever drops.
        var sim = FightSimulator.Run([Hero()], [5], [Goblin(hp: 99)], Offence(), new Faces())!;

        sim.Rounds.Should().HaveCount(FightSimulator.MaxRounds);
        sim.Capped.Should().BeTrue();
        sim.Summary.Should().StartWith("Still going after 20 rounds");
    }

    [Fact]
    public void Monsters_focus_the_hero_with_the_lowest_hit_points_and_a_fallen_hero_is_named()
    {
        // Goblin goes first (init 20 vs 1,1). Both heroes AC 10; goblin +4, d20 15 hits, 1d6+2 = 6 on Mira (HP 5, lower than Tok 40) -> down.
        var sim = FightSimulator.Run(
            [Hero("Tok", hp: 40, ac: 10), Hero("Mira", hp: 5, ac: 10)], [5, 5], [Goblin(hp: 99)], Offence(),
            new Faces(1, 1, 20, 15, 4))!;

        sim.Rounds[0].Events[0].Should().Be("Goblin hits Mira for 6 (Mira 0/5), Mira is down");
        sim.Summary.Should().Contain("Mira down in round 1");
    }

    [Fact]
    public void A_hero_whose_attack_is_unknown_is_left_out_and_named()
    {
        var blank = new PartyEntry(new PartyHero(2, "Sela", "Cleric", 3, 12, 20, null, null, [], null, DndVersion.Edition2014), false);
        var sim = FightSimulator.Run([Hero(), blank], [5, 3], [Goblin()], Offence(), new Faces(15, 5, 12, 6))!;

        sim.Summary.Should().Contain("Left out").And.Contain("Sela");
        FightSimulator.Run([blank], [3], [Goblin()], Offence(), new Faces())!.Rounds.Should().BeEmpty();
    }

    [Fact]
    public void Nothing_to_play_without_monsters()
    {
        FightSimulator.Run([Hero()], [5], [], Offence(), new Faces()).Should().BeNull();
    }

    [Fact]
    public void Many_fights_count_wins_rounds_and_downs()
    {
        // Every die shows its maximum: initiative 20 each (hero first), every hit crits; the hero (crit 2d8+3 = 19) drops the goblin in round 1.
        var odds = FightSimulator.RunMany([Hero()], [5], [Goblin()], Offence(), new Max(), 10)!;

        odds.Runs.Should().Be(10);
        odds.PartyWins.Should().Be(10);
        odds.MonsterWins.Should().Be(0);
        odds.AverageWinRounds.Should().Be(1);
        odds.ResultText.Should().Be("Party wins 100% (about 1 round) · monsters win 0%");
        odds.DownText.Should().Be("No hero went down in any fight.");
    }

    [Fact]
    public void Fights_that_never_end_count_as_still_going()
    {
        // Every die shows 1: the hero always misses (nat 1) and the goblin always misses too, so every fight hits the round cap.
        var odds = FightSimulator.RunMany([Hero()], [5], [Goblin()], Offence(), new Faces(), 4)!;
        odds.Undecided.Should().Be(4);
        odds.ResultText.Should().Contain("still going after 20 rounds 100%");
    }

    [Fact]
    public void Many_fights_need_something_to_play() =>
        FightSimulator.RunMany([Hero()], [5], [], Offence(), new Faces(), 5).Should().BeNull();

    private sealed class Max : IRandomSource
    {
        public int Next(int minInclusive, int maxExclusive) => maxExclusive - 1;
    }
}
