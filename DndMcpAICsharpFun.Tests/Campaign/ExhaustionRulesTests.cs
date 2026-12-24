using AwesomeAssertions;

using DndMcpAICsharpFun.CompanionUI.Live;
using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Campaigns.Rests;
using DndMcpAICsharpFun.Features.Campaigns.State;
using DndMcpAICsharpFun.Features.Combat.Live;
using DndMcpAICsharpFun.Features.Dice;

using Xunit;

namespace DndMcpAICsharpFun.Tests.Campaign;

/// <summary>What exhaustion does in both editions, and every pure place that reads a hero's maximum.</summary>
public sealed class ExhaustionRulesTests
{
    private const DndVersion Old = DndVersion.Edition2014;
    private const DndVersion New = DndVersion.Edition2024;

    private static readonly RollPurposeKind[] Checks =
        [RollPurposeKind.Skill, RollPurposeKind.Ability, RollPurposeKind.Initiative];

    private static readonly RollPurposeKind[] AttacksAndSaves =
        [RollPurposeKind.Save, RollPurposeKind.SpellAttack, RollPurposeKind.WeaponAttack];

    public static TheoryData<DndVersion, int, RollPurposeKind> EveryRoll()
    {
        var data = new TheoryData<DndVersion, int, RollPurposeKind>();
        foreach (var edition in new[] { Old, New })
            foreach (var level in Enumerable.Range(0, 7))
                foreach (var kind in Enum.GetValues<RollPurposeKind>())
                    data.Add(edition, level, kind);
        return data;
    }

    [Theory]
    [MemberData(nameof(EveryRoll))]
    public void Each_kind_of_roll_gets_what_the_level_gives(DndVersion edition, int level, RollPurposeKind kind)
    {
        var d20 = Checks.Contains(kind) || AttacksAndSaves.Contains(kind);
        var expected = !d20 || level == 0 ? null
            : edition == New ? new ExhaustionOnRoll(level, false, 2 * level)
            : Checks.Contains(kind) || level >= 3 ? new ExhaustionOnRoll(level, true, 0)
            : null;

        ExhaustionRules.ForRoll(edition, level, kind).Should().Be(expected);
    }

    [Theory]
    [InlineData(Old, 0, 45, 45, 30, 30)]
    [InlineData(Old, 1, 45, 45, 30, 30)]
    [InlineData(Old, 2, 45, 45, 25, 12)]
    [InlineData(Old, 3, 45, 45, 30, 15)]
    [InlineData(Old, 4, 45, 22, 30, 15)]
    [InlineData(Old, 5, 45, 22, 30, 0)]
    [InlineData(Old, 6, 45, 22, 30, 0)]
    [InlineData(New, 0, 45, 45, 30, 30)]
    [InlineData(New, 1, 45, 45, 30, 25)]
    [InlineData(New, 2, 45, 45, 30, 20)]
    [InlineData(New, 3, 45, 45, 25, 10)]
    [InlineData(New, 4, 45, 45, 30, 10)]
    [InlineData(New, 5, 45, 45, 30, 5)]
    [InlineData(New, 6, 45, 45, 25, 0)]
    public void The_maximum_and_the_speed_follow_the_table_rounded_down(
        DndVersion edition, int level, int sheetMax, int max, int speed, int left)
    {
        ExhaustionRules.MaxHp(edition, level, sheetMax).Should().Be(max);
        ExhaustionRules.Speed(edition, level, speed).Should().Be(left);
        ExhaustionRules.HalvesMaxHp(edition, level).Should().Be(max != sheetMax);
    }

    // ----- the hero's state ------------------------------------------------------------------------------------------

    private static CharacterSheet Sheet(int maxHp = 44) => new()
    {
        MaxHitPoints = maxHp,
        Constitution = 14,
        Speed = 30,
        Classes = [new ClassLevel { Class = "Fighter", Level = 5 }],
    };

    private static HeroBooks Books(DndVersion edition) =>
        new(new Dictionary<string, int?> { ["Fighter"] = 10 }, [], edition);

    private static HeroState State(int hp = 44, int exhaustion = 0) =>
        new() { HeroId = 1, CurrentHp = hp, Exhaustion = exhaustion };

    [Theory]
    [InlineData(Old, 3, 44, 44)]
    [InlineData(Old, 4, 22, 22)]
    [InlineData(New, 4, 44, 44)]
    public void A_hero_is_read_at_most_at_the_maximum_the_exhaustion_leaves(
        DndVersion edition, int level, int current, int max)
    {
        var state = State(44, level);

        var now = HeroStateRules.Read(Sheet(), state, Books(edition));

        (now.CurrentHp, now.MaxHp).Should().Be((current, max));
        state.CurrentHp.Should().Be(44, "what is stored is not rewritten");
    }

    [Fact]
    public void Damage_and_healing_use_the_halved_maximum()
    {
        var books = Books(Old);

        var (hit, _) = HeroStateRules.Apply(Sheet(), State(44, 4), new HeroStep.Damage(2), books);
        var (_, full) = HeroStateRules.Apply(Sheet(), State(44, 4), new HeroStep.Heal(5), books);
        var (healed, _) = HeroStateRules.Apply(Sheet(), State(10, 4), new HeroStep.Heal(50), books);

        hit.CurrentHp.Should().Be(20);
        full.Should().Be(StepRefusal.AlreadyFull);
        healed.CurrentHp.Should().Be(22);
    }

    [Theory]
    [InlineData(0, StepRefusal.None, 0)]
    [InlineData(6, StepRefusal.None, 6)]
    [InlineData(-1, StepRefusal.InvalidAmount, 2)]
    [InlineData(7, StepRefusal.InvalidAmount, 2)]
    public void A_level_from_0_to_6_can_be_set_and_nothing_else(int level, StepRefusal refusal, int after)
    {
        var (next, got) = HeroStateRules.Apply(Sheet(), State(44, 2), new HeroStep.SetExhaustion(level), Books(Old));

        got.Should().Be(refusal);
        next.Exhaustion.Should().Be(after);
        next.CurrentHp.Should().Be(44, "setting a level does not rewrite the hit points");
    }

    // ----- rests -----------------------------------------------------------------------------------------------------

    [Theory]
    [InlineData(4, true, 3, 44)]
    [InlineData(4, false, 4, 22)]
    [InlineData(5, true, 4, 22)]
    public void A_long_rest_fills_to_the_maximum_it_leaves_behind(int level, bool fed, int after, int hp)
    {
        var rest = RestRules.Long(
            Sheet(), State(10, level), Books(Old), Old, new LongRestOptions(AteAndDrank: fed));

        rest.Refusal.Should().Be(RestRefusal.None);
        (rest.Next.Exhaustion, rest.Next.CurrentHp).Should().Be((after, hp));
        rest.Gains.Hp.Should().Be(hp - 10, "the preview is this same call");
    }

    // ----- cards -----------------------------------------------------------------------------------------------------

    private static Hero CardHero(int exhaustion) => new(1, 7, "Mira", DateTime.UnixEpoch)
    {
        LatestSnapshot = new HeroSnapshot(1, 1, 0, "", 5, DateTime.UnixEpoch, Sheet()),
        State = State(44, exhaustion),
    };

    [Theory]
    [InlineData(Old, 4, "22 / 22")]
    [InlineData(Old, 3, "44 / 44")]
    [InlineData(New, 4, "44 / 44")]
    public void A_card_shows_the_maximum_the_exhaustion_leaves(DndVersion edition, int level, string text)
    {
        HeroCardHp.Text(CardHero(level), edition, new Dictionary<long, FightHp>()).Should().Be(text);
    }

    [Fact]
    public void A_card_shows_the_fights_numbers_while_the_hero_is_in_one()
    {
        var fight = new Dictionary<long, FightHp> { [1] = new(7, 30) };

        HeroCardHp.Text(CardHero(4), Old, fight).Should().Be("7 / 30");
    }
}
