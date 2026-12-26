using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Campaigns.Rests;
using DndMcpAICsharpFun.Features.Campaigns.State;
using DndMcpAICsharpFun.Features.Dice;
using DndMcpAICsharpFun.Features.Resolution;

namespace DndMcpAICsharpFun.Tests.Campaign;

public sealed class BoonRulesTests
{
    private static BastionBonus Bonus(
        string key, BonusWhen when, BonusEffect effect, int? days = 7, int? uses = null, bool back = false,
        string facility = "Hall") =>
        new(facility, key, key, when, null, days, uses, effect, false, back, key);

    private static readonly BastionBonus Charm = Bonus(
        "charm", BonusWhen.LongRest, new BonusEffect(BonusEffectKind.Spell, Spell: "Bless"), uses: 1);
    private static readonly BastionBonus Refresh = Bonus(
        "refresh", BonusWhen.ShortRest, new BonusEffect(BonusEffectKind.Slot, MaxSlotLevel: 2, Count: 1),
        days: null, uses: 1, back: true);
    private static readonly BastionBonus Runes = Bonus(
        "runes", BonusWhen.Order, new BonusEffect(BonusEffectKind.TempHp, PerLevel: 5, OnlyInBastion: true));
    private static readonly BastionBonus Rites = Bonus(
        "rites", BonusWhen.Order, new BonusEffect(BonusEffectKind.TempHp, PerLevel: 1, GiversLevel: true));
    private static readonly BastionBonus Calm = Bonus(
        "calm", BonusWhen.Stay, new BonusEffect(BonusEffectKind.Saves, Count: 2, From: ["Wisdom", "Dexterity", "Charisma"]));
    private static readonly BastionBonus Training = Bonus(
        "training", BonusWhen.Order, new BonusEffect(BonusEffectKind.Skill, Count: 1, From: ["Stealth", "Athletics"]));
    private static readonly BastionBonus Words = Bonus(
        "words", BonusWhen.Order, new BonusEffect(BonusEffectKind.Text));

    private static readonly BastionBonusBook Book = new([Charm, Refresh, Runes, Rites, Calm, Training, Words]);

    private static HeroState With(params Boon[] boons) => new() { Boons = [.. boons] };

    private static HeroState Given(BastionBonus bonus, int day = 12, int level = 5, params string[] picks) =>
        BoonRules.Give(new HeroState(), bonus, day, level, picks).Next;

    private static IEnumerable<string> Keys(HeroState state, int day) =>
        BoonRules.Active(state, Book, day).Select(a => a.Boon.Key);

    [Fact]
    public void Each_effect_is_given_used_and_read_by_the_rules()
    {
        using var _ = new AssertionScope();

        var charmed = Given(Charm);
        charmed.Boons.Should().BeEquivalentTo([new Boon("charm", 12, 19, 1, 5, [])]);
        // The end by day: the last day counts, a day set back brings it back, and only an ended one can be had again.
        Keys(charmed, 19).Should().Equal("charm");
        Keys(charmed, 20).Should().BeEmpty();
        Keys(charmed, 18).Should().Equal("charm");
        BoonRules.Give(charmed, Charm, 19, 5).Given.Should().BeFalse("a Charm still held is not had twice");
        BoonRules.Give(charmed, Charm, 20, 5).Next.Boons.Should().ContainSingle().Which.UntilDay.Should().Be(27);

        var (used, refusal) = BoonRules.Use(charmed, "charm", Book, 12);
        refusal.Should().Be(StepRefusal.None);
        used.Boons.Should().BeEmpty();
        BoonRules.Use(charmed, "charm", Book, 20).Refusal.Should().Be(StepRefusal.NothingLeft);
        BoonRules.Use(Given(Words), "words", Book, 12).Refusal.Should().Be(StepRefusal.NothingLeft, "it has no uses");
        BoonRules.Drop(charmed, "charm").Next.Boons.Should().BeEmpty();

        // Back only after a long rest: kept at 0, so it is not had again before.
        var spent = BoonRules.Use(Given(Refresh), "refresh", Book, 12).Next;
        spent.Boons.Should().ContainSingle().Which.UsesLeft.Should().Be(0);
        Keys(spent, 12).Should().BeEmpty();
        BoonRules.Give(spent, Refresh, 40, 5).Given.Should().BeFalse();

        var calm = Given(Calm, picks: ["Wisdom", "Charisma"]);
        BoonRules.ForSave(calm, Book, 12, Ability.Wisdom).Should().Equal("calm");
        BoonRules.ForSave(calm, Book, 12, Ability.Dexterity).Should().BeEmpty();
        BoonRules.ForSave(calm, Book, 20, Ability.Wisdom).Should().BeEmpty();
        var trained = Given(Training, picks: ["Stealth"]);
        BoonRules.ForSkill(trained, Book, 12, "Stealth").Should().Equal("training");
        BoonRules.ForSkill(trained, Book, 12, "Athletics").Should().BeEmpty();
        // Next week's order comes on the last day of this week's: a new one takes the old one's place.
        var again = BoonRules.Give(trained, Training, 19, 5, ["Athletics"]).Next.Boons.Should().ContainSingle().Subject;
        (again.UntilDay, string.Join("+", again.Picks)).Should().Be((26, "Athletics"));
        foreach (var wrong in new string[][] { [], ["Arcana"], ["Stealth", "Athletics"] })
            BoonRules.Give(new HeroState(), Training, 12, 5, wrong).Given.Should().BeFalse("{0} is no pick", wrong);
        BoonRules.Give(new HeroState(), Calm, 12, 5, ["Wisdom", "Wisdom"]).Given.Should().BeFalse();
        // The server's die, rerolled on a duplicate.
        var faces = new Queue<int>([2, 2, 3]);
        BoonRules.RollPicks(Calm.Effect, _ => faces.Dequeue()).Should().Equal("Dexterity", "Charisma");

        // Ended long ago is dropped by the next write; at 20 nothing more is taken.
        var old = With(new Boon("words", 1, 8, null, 5, []));
        BoonRules.Give(old, Charm, 38, 5).Next.Boons.Select(b => b.Key).Should().Equal("words", "charm");
        BoonRules.Give(old, Charm, 39, 5).Next.Boons.Select(b => b.Key).Should().Equal("charm");
        var full = With([.. Enumerable.Range(0, BoonRules.Max).Select(i => new Boon($"k{i}", 1, null, null, 1, []))]);
        BoonRules.Give(full, Charm, 2, 5).Given.Should().BeFalse();
    }

    private static CharacterSheet Sheet => new()
    {
        MaxHitPoints = 30,
        SpellSlots = [4, 3, 2, 0, 0, 0, 0, 0, 0],
        Classes = [new ClassLevel { Class = "Cleric", Level = 5 }],
    };

    private static HeroBooks Books(int day) =>
        new(new Dictionary<string, int?>(), [], DndVersion.Edition2024)
        {
            Bonuses = Book,
            Day = day,
            Facilities = ["Hall"],
        };

    private static RestOutcome Long(HeroState state, int day, bool inBastion) =>
        RestRules.Long(Sheet, state, Books(day), DndVersion.Edition2024, new LongRestOptions(InBastion: inBastion));

    [Fact]
    public void A_long_rest_gives_the_charm_and_the_temporary_hit_points()
    {
        using var _ = new AssertionScope();
        var state = With(
            new Boon("runes", 10, 17, null, 5, []), new Boon("rites", 10, 17, null, 11, []),
            new Boon("refresh", 10, null, 0, 5, []));
        state.CurrentHp = 10;
        state.TempHp = 3;

        var here = Long(state, 12, inBastion: true);
        // Temporary hit points don't add up: the runes give 5 times 5, the rites the giver's 11.
        here.Next.TempHp.Should().Be(25);
        (here.Gains.TempHp, here.Gains.TempHpLost).Should().Be((25, 3));
        here.Next.Boons.Select(b => b.Key).Should().Equal("runes", "rites", "charm");
        here.Gains.Boons.Should().Equal("charm");
        state.Boons.Should().HaveCount(3, "a preview changes nothing");

        // Somewhere else: no Charm, only what follows the hero; the used one is still rested away.
        var away = Long(state, 12, inBastion: false);
        away.Next.TempHp.Should().Be(11);
        away.Next.Boons.Select(b => b.Key).Should().Equal("runes", "rites");

        Long(here.Next, 12, inBastion: true).Gains.Boons.Should().BeEmpty("the Charm is still held");
        var unused = With(new Boon("refresh", 10, null, 1, 5, []));
        unused.CurrentHp = 10;
        Long(unused, 12, inBastion: false).Next.Boons.Should().BeEmpty("a spell slot back is not saved up");
        Long(state, 18, inBastion: true).Next.TempHp.Should().Be(0, "both have ended");

        var short_ = RestRules.FinishShort(
            Sheet, new HeroState { CurrentHp = 10, ShortRest = new OpenShortRest(default, [], null) }, Books(12),
            DndVersion.Edition2024, new ShortRestOptions(InBastion: true), 0, 0);
        short_.Next.Boons.Select(b => b.Key).Should().Equal("refresh");
        short_.Gains.Boons.Should().Equal("refresh");
    }

    [Fact]
    public void Using_a_slot_bonus_gives_back_one_slot_of_a_level_it_reaches()
    {
        using var _ = new AssertionScope();
        var state = Given(Refresh);
        state.UsedSlots[0] = 1;
        state.UsedSlots[2] = 1;

        var (next, refusal) = HeroStateRules.Apply(Sheet, state, new HeroStep.UseBoon("refresh", 1), Books(12));
        refusal.Should().Be(StepRefusal.None);
        (next.UsedSlots[0], next.Boons.Single().UsesLeft).Should().Be((0, 0));

        foreach (var (level, why) in new[] { (3, StepRefusal.InvalidAmount), (2, StepRefusal.AlreadyFull) })
            HeroStateRules.Apply(Sheet, state, new HeroStep.UseBoon("refresh", level), Books(12))
                .Refusal.Should().Be(why, "level {0}", level);
    }
}