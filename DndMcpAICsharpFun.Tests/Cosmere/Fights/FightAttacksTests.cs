using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Cosmere.Fights;
using DndMcpAICsharpFun.Features.Cosmere.Heroes;
using DndMcpAICsharpFun.Features.Cosmere.Play;
using DndMcpAICsharpFun.Tests.Combat.Live;
using DndMcpAICsharpFun.Tests.Cosmere.Heroes;

namespace DndMcpAICsharpFun.Tests.Cosmere.Fights;

/// <summary>What an attack does by the book: hit, miss, graze, critical hit and deflect.</summary>
public sealed class FightAttacksTests
{
    private const int Tarn = 1, Wolf = 2, Rat = 3;

    private static readonly AttackRules Rules = MadeUpRulebook.Fight.Attacks;

    private static FightState Fight(bool hidden = false) => FightState.Begin(
    [
        new(0, FightSide.Hero, "Tarn", HeroId: 71),
        new(0, FightSide.Enemy, "Wolf", Foe: new("a.wolf", AdversaryRole.Rival, 30, 30, 1, 3, 0, 0, 2, null, 12, 15, 9), Hidden: hidden),
        new(0, FightSide.Enemy, "Rat", Foe: new("a.rat", AdversaryRole.Minion, 5, 5, 0, 0, 0, 0, 0, null, 14, 14, 14)),
    ], new(2, 3, 1));

    /// <summary>Tarn's attack with 2d6 and a skill of +3 against both, whose test comes to the face and 3.</summary>
    private static FightAttack Attack(int face, string type = "soak", CosmereNumber against = CosmereNumber.PhysicalDefense)
    {
        var fight = Fight();
        return FightAttacks.Roll(
            new(Tarn, [Wolf, Rat], "Oar", "Climbing", 0, 2, 6, 0, type, against), 3, 0, false,
            id => FightAttacks.DefenseOf(fight.Fighters.Single(f => f.Id == id).Foe!, against), MadeUpRulebook.Play, Rules, new ScriptedRandom(face, 4, 5));
    }

    private static GivenDamage Give(FightAttack attack, int target, bool graze = false, int? typed = null, int focus = 2, bool hidden = false)
    {
        var fight = FightAttacks.Add(Fight(hidden), attack);
        return FightAttacks.Give(
            fight, fight.Attacks!.Single().Id, target, graze, typed, fight.Fighters.Single(f => f.Id == target).Foe?.Deflect ?? 2, focus, Rules);
    }

    private static int Health(GivenDamage given, int of) => given.Next!.Fighters.Single(f => f.Id == of).Foe!.Health;

    [Fact]
    public void One_roll_is_compared_with_each_defense_and_deflect_lessens_only_some_damage()
    {
        using var scope = new AssertionScope();
        var attack = Attack(face: 10); // 13 against 12 and 14
        attack.Targets.Select(t => FightAttacks.Result(attack, t, Rules)).Should().Equal(AttackResult.Hit, AttackResult.Miss);
        FightAttacks.Result(Attack(9), Attack(9).Targets[0], Rules).Should().Be(AttackResult.Hit, "an equal result succeeds");
        FightAttacks.Result(attack, new(Wolf, null), Rules).Should().BeNull("a defense nobody knows is not guessed");
        var spirit = Attack(10, against: CosmereNumber.CognitiveDefense);
        FightAttacks.Result(spirit, spirit.Targets[0], Rules).Should().Be(AttackResult.Miss);

        Health(Give(attack, Wolf), Wolf).Should().Be(30 - (4 + 5 + 3 - 2));
        Health(Give(Attack(10, "chill"), Wolf), Wolf).Should().Be(30 - (4 + 5 + 3));
        Give(attack, Rat).Problem.Should().Be(CosmereAttacks.NoDamage, "a miss does nothing");
        Health(Give(attack, Rat, typed: 2), Rat).Should().Be(3, "the DM's number is taken as it is");
    }

    [Fact]
    public void A_graze_costs_focus_and_deals_the_dice_alone()
    {
        using var scope = new AssertionScope();
        var given = Give(Attack(2), Wolf, graze: true); // 5 against 12
        (Health(given, Wolf), given.AttackerPays).Should().Be((30 - (4 + 5 - 2), 1));
        Give(Attack(2), Wolf, graze: true, focus: 0).Problem.Should().Be(CosmereAttacks.NoFocus);
        Give(Attack(10), Wolf, graze: true).Problem.Should().Be(CosmereAttacks.NoGraze, "it hit");

        // An adversary pays from the fight, a hero from its own state.
        var fight = FightAttacks.Add(Fight(), Attack(2) with { Attacker = Wolf, Targets = [new(Tarn, 12)] });
        var hurt = FightAttacks.Give(fight, fight.Attacks!.Single().Id, Tarn, true, null, 2, 1, Rules);
        (hurt.HeroLoses, hurt.AttackerPays, hurt.Next!.Fighters.Single(f => f.Id == Wolf).Foe!.Focus).Should().Be((7, 0, 0));
    }

    [Fact]
    public void A_critical_hit_counts_every_die_at_its_highest()
    {
        var attack = Attack(19);
        using var scope = new AssertionScope();
        FightAttacks.MayBeCritical(Fight().Fighters[0], attack, Rules).Should().BeTrue();
        FightAttacks.MayBeCritical(Fight().Fighters[2], attack, Rules).Should().BeFalse("a minion can't");
        FightAttacks.MayBeCritical(Fight().Fighters[0], Attack(2), Rules).Should().BeFalse("it hit nobody");
        attack = attack with { Test = CosmereDice.Spend(attack.Test, TestDie.D20, Rules.CriticalHit)! };
        Health(Give(attack, Wolf), Wolf).Should().Be(30 - (6 + 6 + 3 - 2));
    }

    [Fact]
    public void Damage_is_given_once_and_holds_the_test_as_it_is()
    {
        using var scope = new AssertionScope();
        var given = Give(Attack(10), Wolf).Next!;
        var id = given.Attacks!.Single().Id;
        FightAttacks.Give(given, id, Wolf, false, null, 2, 2, Rules).Problem.Should().Be(CosmereAttacks.GivenAlready);
        FightAttacks.WithTest(given, id, t => t).Should().BeNull();
        FightAttacks.Give(FightTurns.Apply(given, new Leave(Rat)), id, Rat, false, 1, 0, 2, Rules).Problem.Should().Be(CosmereAttacks.GivenAlready);
    }

    [Fact]
    public void Players_read_no_number_of_an_adversary_and_nothing_of_a_hidden_one()
    {
        using var scope = new AssertionScope();
        var own = new HashSet<long> { 71 };
        var given = Give(Attack(10), Wolf).Next!;
        given.Lines.Where(l => !l.Secret).Select(l => l.Text).Should().Equal("Tarn hits Wolf.");

        var mine = PlayerFight.Of(1, "x", given, own, Rules).Attacks.Single();
        mine.Targets.Should().Equal(
            new SeenTarget(Wolf, "Wolf", AttackResult.Hit, Given: true, Taken: null, MayGive: false),
            new SeenTarget(Rat, "Rat", AttackResult.Miss, Given: false, Taken: null, MayGive: true));
        mine.Mine!.Name.Should().Be("Oar");
        PlayerFight.Of(1, "x", given, new HashSet<long>(), Rules).Attacks.Single().Mine.Should().BeNull("what was used can be a secret item");

        var hidden = Give(Attack(10), Wolf, hidden: true).Next!;
        hidden.Lines.Should().OnlyContain(l => l.Secret);
        PlayerFight.Of(1, "x", hidden, own, Rules).Attacks.Single().Targets.Select(t => t.Name).Should().Equal("Rat");
        var from = FightAttacks.Add(Fight(hidden: true), Attack(10) with { Attacker = Wolf, Targets = [new(Tarn, 12)] });
        PlayerFight.Of(1, "x", from, own, Rules).Attacks.Should().BeEmpty();
    }

    [Fact]
    public void A_hero_attacks_with_its_weapons_and_its_body()
    {
        var special = MadeUpRulebook.Record("weapon.climbing.pole", HeroRecords.Weapon, """{"damage":"As long as it is"}""") with { Name = "Pole" };
        var book = MadeUpRulebook.Book with { Records = MadeUpRulebook.Book.Records.Values.Append(special).ToDictionary(r => r.Id) };
        var sheet = MadeUpRulebook.Whole() with
        {
            Attributes = new Dictionary<CosmereAttribute, int> { [CosmereAttribute.Strength] = 4 },
            Equipment =
            [
                new("Old oar", RecordId: MadeUpRulebook.Oar), new("Pole", RecordId: special.Id), new("Coat", RecordId: MadeUpRulebook.LeatherCoat),
                new("Oar at home", Carried: false, RecordId: MadeUpRulebook.Oar),
            ],
        };

        var choices = FightAttacks.Choices(sheet, CosmereSheetRules.Work(sheet, book), book);

        choices.Select(c => (c.Name, c.Skill, c.Dice, c.Size, c.Types.FirstOrDefault(), c.Text)).Should().Equal(
            ("Old oar", "Climbing", 1, 6, "soak", null), ("Pole", "Climbing", 0, 0, null, "As long as it is"), ("Unarmed", "Climbing", 1, 4, "soak", null));
    }

    [Theory]
    [InlineData(CosmereWorld.Stormlight, 25)]
    [InlineData(CosmereWorld.Mistborn, 35)]
    public void The_books_weapons_are_read_and_the_others_keep_their_words(CosmereWorld world, int count)
    {
        var book = RealHeroBooks.Rulebook(world);
        var sheet = new CosmereSheet
        {
            Equipment = [.. book.Records.Values.Where(r => r.Kind == HeroRecords.Weapon).Select((r, i) => new CosmereItem($"{i}", RecordId: r.Id))],
        };

        var choices = FightAttacks.Choices(sheet, CosmereSheetRules.Work(sheet, book), book);

        using var scope = new AssertionScope();
        choices.Should().HaveCount(count + 1);
        choices.Count(c => c.Dice == 0).Should().Be(choices.Count(c => c.Text != null)).And.BeLessThanOrEqualTo(4);
        choices.Count(c => c.Skill == null).Should().BeLessThanOrEqualTo(4);
    }
}