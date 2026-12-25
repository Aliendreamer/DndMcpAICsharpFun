using System.Text.Json;

using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities.Fields;
using DndMcpAICsharpFun.Features.Encounters;

namespace DndMcpAICsharpFun.Tests.Encounters;

/// <summary>The pure fight estimate: hit chance, both sides' damage per round, the verdict, who is at risk, and what it admits not to know.</summary>
public sealed class FightEstimateTests
{
    private static PartyEntry Hero(
        string name = "Brann", int? ac = 15, int? hp = 40, int? toHit = 5, double? damage = 7.5, bool blessed = false, int attacks = 1) =>
        new(new PartyHero(1, name, "Fighter", 5, ac, hp, null, null, [], null, DndVersion.Edition2014, toHit, damage, null, null, attacks), blessed);

    private static EncounterMonster Goblin(int count = 1, int ac = 13, int hp = 30, double cr = 1) =>
        new("goblin", "Goblin", count, cr, 200, 0, hp, null, ac);

    private static readonly IReadOnlyDictionary<string, MonsterOffence> Offences = new Dictionary<string, MonsterOffence>
    {
        ["goblin"] = new([new MonsterAttack(3, 5)]),
    };

    private static readonly IReadOnlyDictionary<string, MonsterOffence> None = new Dictionary<string, MonsterOffence>();

    [Fact]
    public void Hit_chance_clamps_between_a_natural_one_and_a_natural_twenty()
    {
        foreach (var (toHit, ac, expected) in new[] { (30, 10, 0.95), (-10, 25, 0.05), (5, 13, 0.65) })
            FightEstimate.HitChance(toHit, ac).Should().BeApproximately(expected, 1e-9, $"+{toHit} against AC {ac}");
    }

    [Fact]
    public void A_longsword_hero_drops_a_goblin_in_the_rounds_its_damage_per_round_says()
    {
        // +5 against AC 13 hits 65%: 0.65 x 7.5 = 4.875 a round; 30 HP / 4.875 = 6.2 -> 7 rounds.
        var e = FightEstimate.Compute([Hero()], [5], [Goblin()], Offences)!;

        e.PartyRounds.Should().Be(7);
        // The goblin: +3 vs AC 15 hits 45% x 5 = 2.25 a round; 40 HP / 2.25 = 17.8 -> 18 rounds.
        e.MonsterRounds.Should().Be(18);
        e.Verdict.Should().Be(FightVerdict.PartyWins);
        e.VerdictText.Should().Be("Party wins in ~7 rounds");
    }

    [Fact]
    public void Bless_adds_two_and_a_half_to_the_attack_roll()
    {
        // (21 + 7.5 - 13) / 20 = 0.775 x 7.5 = 5.81 a round; 30 / 5.81 = 5.2 -> 6 rounds instead of 7.
        var e = FightEstimate.Compute([Hero(blessed: true)], [5], [Goblin()], Offences)!;

        e.PartyRounds.Should().Be(6);
        e.Assumptions.Should().Contain(a => a.Contains("Bless"));
    }

    [Fact]
    public void Extra_attacks_multiply_the_heros_damage()
    {
        FightEstimate.Compute([Hero(attacks: 2)], [5], [Goblin()], Offences)!.PartyRounds.Should().Be(4);
    }

    [Fact]
    public void A_multiattack_stat_block_reads_as_its_two_attacks()
    {
        var fields = Fields("""
            {"action":[
              {"name":"Multiattack","entries":["The bear makes two attacks: one with its bite and one with its claws."]},
              {"name":"Bite","entries":["{@atk mw} {@hit 7} to hit, reach 5 ft., one target. {@h}8 ({@damage 1d8+4}) piercing damage."]},
              {"name":"Claws","entries":["{@atk mw} {@hit 6} to hit, reach 5 ft., one target. {@h}11 ({@damage 2d6+4}) slashing damage."]}]}
            """);

        var offence = MonsterOffenceParser.Parse(fields)!;

        offence.Attacks.Should().Equal(new MonsterAttack(7, 8.5, "1d8+4"), new MonsterAttack(6, 11, "2d6+4"));
    }

    [Fact]
    public void A_multiattack_that_only_counts_uses_the_best_attack_that_often_and_2024_wording_reads_too()
    {
        var counted = Fields("""
            {"action":[
              {"name":"Multiattack","entries":["The knight makes three attacks."]},
              {"name":"Sword","entries":["{@atk mw} {@hit 5} to hit. {@h}7 ({@damage 1d8+3}) slashing damage, or 8 ({@damage 1d10+3}) if used with two hands."]}]}
            """);
        MonsterOffenceParser.Parse(counted)!.Attacks.Should().HaveCount(3).And.OnlyContain(a => a.Damage == 7.5, "the two-handed alternative is not added");

        var modern = Fields("""
            {"action":[
              {"name":"Multiattack","entries":["The goblin makes two Scimitar attacks."]},
              {"name":"Scimitar","entries":["{@atkr m} {@hit 4}, reach 5 ft. {@h}5 ({@damage 1d6+2}) Slashing damage."]}]}
            """);
        MonsterOffenceParser.Parse(modern)!.Attacks.Should().HaveCount(2);
    }

    // The text of our own book files, which has no tags: every monster fell back to the CR table before.
    [Fact]
    public void An_attack_reads_the_way_the_books_print_it()
    {
        var toad = Fields("""
            {"action":[
              {"name":"Bite","entries":["Melee Weapon Attack: +4 to hit, reach 5 ft., one target. Hit: 7 (1d10 + 2) piercing damage plus 5 (1d10) poison damage, and the target is grappled (escape DC 13)."]},
              {"name":"Swallow","entries":["The toad makes one bite attack. The target takes 10 (3d6) acid damage at the start of each of the toad's turns."]}]}
            """);
        var knight = Fields("""
            {"action":[
              {"name":"Multiattack","entries":["The knight makes two Longsword attacks."]},
              {"name":"Longsword","entries":["Melee Weapon Attack: +5 to hit, reach 5 ft., one target. Hit: 7 (1d8 + 3) slashing damage, or 8 (1d10 + 3) slashing damage if used with two hands."]}]}
            """);
        var yuanTi = Fields("""
            {"action":[
              {"name":"Multiattack","entries":["The yuan-ti makes two melee attacks."]},
              {"name":"Scimitar","entries":["Melee Weapon Attack: +3 to hit, reach 5 ft., one target. Hit: 4 (1d6 + 1) slashing damage."]},
              {"name":"Shortbow","entries":["Ranged Weapon Attack: +3 to hit, range 80/320 ft., one target. Hit: 4 (1d6 + 1) piercing damage plus 7 (2d6) poison damage."]}]}
            """);
        var modern = Fields("""
            {"action":[{"name":"Claw","entries":["Melee Attack Roll: +6, reach 5 ft. Hit: 8 (1d8 + 4) Slashing damage."]}]}
            """);

        using var _ = new AssertionScope();
        MonsterOffenceParser.Parse(toad)!.Attacks.Should().Equal(new MonsterAttack(4, 13, "1d10 + 2 + 1d10"));
        MonsterOffenceParser.Parse(knight)!.Attacks.Should().Equal(Enumerable.Repeat(new MonsterAttack(5, 7.5, "1d8 + 3"), 2));
        MonsterOffenceParser.Parse(yuanTi)!.Attacks.Should().Equal(Enumerable.Repeat(new MonsterAttack(3, 4.5, "1d6 + 1"), 2));
        MonsterOffenceParser.Parse(modern)!.Attacks.Should().Equal(new MonsterAttack(6, 8.5, "1d8 + 4"));
    }

    [Fact]
    public void A_stat_block_with_no_attack_roll_is_not_read()
    {
        MonsterOffenceParser.Parse(Fields("""{"action":[{"name":"Breath","entries":["Each creature makes a {@dc 13} saving throw."]}]}""")).Should().BeNull();
        MonsterOffenceParser.Parse(null).Should().BeNull();
    }

    [Fact]
    public void An_unreadable_monster_uses_the_cr_table_and_is_named()
    {
        // CR 1 in the DMG table: +3 to hit, 11.5 damage a round.
        var e = FightEstimate.Compute([Hero()], [5], [Goblin()], None)!;

        // 0.45 x 11.5 = 5.175 a round; 40 / 5.175 = 7.7 -> 8 rounds.
        e.MonsterRounds.Should().Be(8);
        e.Assumptions.Should().Contain(a => a.Contains("Goblin") && a.Contains("CR table"));
        CrStatistics.For(1).AttackBonus.Should().Be(3);
        CrStatistics.For(0.125).ArmorClass.Should().Be(13);
        CrStatistics.For(30).DamagePerRoundMid.Should().Be(311.5);
    }

    [Fact]
    public void The_verdict_follows_the_ratio_of_the_rounds()
    {
        (double Party, double Monsters, FightVerdict Expected)[] rows =
        [
            (3, 10, FightVerdict.PartyWins), (7, 10, FightVerdict.PartyWins), (10, 10, FightVerdict.Close),
            (13, 10, FightVerdict.PartyLikelyLoses), (20, 5, FightVerdict.PartyLikelyLoses),
        ];

        using var _ = new AssertionScope();
        foreach (var (party, monsters, expected) in rows)
            FightEstimate.VerdictFor(party, monsters).Should().Be(expected, $"{party} rounds against {monsters}");
    }

    [Fact]
    public void The_hero_who_drops_first_is_the_most_at_risk()
    {
        var e = FightEstimate.Compute([Hero("Tok", ac: 18, hp: 40), Hero("Mira", ac: 13, hp: 11)], [5, 5], [Goblin(2)], Offences)!;

        // Two goblins +3 vs AC 13: 55% x 5 x 2 = 5.5 a round; 11 / 5.5 = 2 rounds.
        e.MostAtRisk.Should().Be(new AtRiskHero("Mira", 11, 13, 2));
        e.AtRiskText.Should().Be("Most at risk: Mira (HP 11, AC 13) — could drop in round 2 if focused");
    }

    [Fact]
    public void Unknown_inputs_are_listed_not_guessed()
    {
        var caster = Hero("Sela", toHit: null, damage: null);
        var e = FightEstimate.Compute([caster], [3], [Goblin()], Offences)!;

        e.Verdict.Should().Be(FightVerdict.Unknown);
        e.PartyRounds.Should().BeNull();
        e.Unknowns.Should().Contain(u => u.Contains("Sela") && u.Contains("offence unknown"));
        e.NotesText.Should().Contain("offence unknown");

        var noHp = FightEstimate.Compute([Hero("Pip", hp: null)], [3], [Goblin()], Offences)!;
        noHp.MostAtRisk.Should().BeNull();
        noHp.MonsterRounds.Should().BeNull();
        noHp.Unknowns.Should().Contain(u => u.Contains("Pip") && u.Contains("HP unknown"));
    }

    [Fact]
    public void A_quick_party_uses_a_named_default_hero_per_level()
    {
        var e = FightEstimate.Compute(null, [3, 3, 3, 3], [Goblin(2)], Offences)!;

        e.Assumptions.Should().Contain(a => a.Contains("quick party"));
        e.PartyRounds.Should().NotBeNull();
        e.MostAtRisk!.Name.Should().StartWith("Hero ");
        FightEstimate.QuickHeroFor(3).Should().Be(new FightEstimate.QuickHero(1, 5, 8, 14, 24));
        FightEstimate.QuickHeroFor(5).Attacks.Should().Be(2);
    }

    private static MonsterFields Fields(string json) =>
        JsonSerializer.Deserialize<MonsterFields>(json, new JsonSerializerOptions(JsonSerializerDefaults.Web))!;
}