using AwesomeAssertions;
using AwesomeAssertions.Execution;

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
        [RollPurposeKind.Save, RollPurposeKind.DeathSave, RollPurposeKind.SpellAttack, RollPurposeKind.WeaponAttack];

    [Fact]
    public void Each_kind_of_roll_gets_what_the_level_gives()
    {
        using var _ = new AssertionScope();
        foreach (var edition in new[] { Old, New })
            foreach (var level in Enumerable.Range(0, 7))
                foreach (var kind in Enum.GetValues<RollPurposeKind>())
                {
                    var d20 = Checks.Contains(kind) || AttacksAndSaves.Contains(kind);
                    var expected = !d20 || level == 0 ? null
                        : edition == New ? new ExhaustionOnRoll(level, false, 2 * level)
                        : Checks.Contains(kind) || level >= 3 ? new ExhaustionOnRoll(level, true, 0)
                        : null;

                    ExhaustionRules.ForRoll(edition, level, kind).Should()
                        .Be(expected, $"that is what {edition} level {level} gives a {kind} roll");
                }
    }

    [Fact]
    public void The_maximum_and_the_speed_follow_the_table_rounded_down()
    {
        (DndVersion Edition, int Level, int SheetMax, int Max, int Speed, int Left)[] rows =
        [
            (Old, 0, 45, 45, 30, 30),
            (Old, 1, 45, 45, 30, 30),
            (Old, 2, 45, 45, 25, 12),
            (Old, 3, 45, 45, 30, 15),
            (Old, 4, 45, 22, 30, 15),
            (Old, 5, 45, 22, 30, 0),
            (Old, 6, 45, 22, 30, 0),
            (New, 0, 45, 45, 30, 30),
            (New, 1, 45, 45, 30, 25),
            (New, 2, 45, 45, 30, 20),
            (New, 3, 45, 45, 25, 10),
            (New, 4, 45, 45, 30, 10),
            (New, 5, 45, 45, 30, 5),
            (New, 6, 45, 45, 25, 0),
        ];

        using var _ = new AssertionScope();
        foreach (var (edition, level, sheetMax, max, speed, left) in rows)
        {
            var row = $"of {edition} level {level}";
            ExhaustionRules.MaxHp(edition, level, sheetMax).Should().Be(max, $"that is the maximum {row}");
            ExhaustionRules.Speed(edition, level, speed).Should().Be(left, $"that is the speed {row}");
            ExhaustionRules.HalvesMaxHp(edition, level).Should().Be(max != sheetMax, $"of the halving {row}");
        }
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

    [Fact]
    public void A_hero_is_read_at_most_at_the_maximum_the_exhaustion_leaves()
    {
        (DndVersion Edition, int Level, int Current, int Max)[] rows =
        [
            (Old, 3, 44, 44),
            (Old, 4, 22, 22),
            (New, 4, 44, 44),
        ];

        using var _ = new AssertionScope();
        foreach (var (edition, level, current, max) in rows)
        {
            var row = $"of {edition} level {level}";
            var state = State(44, level);

            var now = HeroStateRules.Read(Sheet(), state, Books(edition));

            (now.CurrentHp, now.MaxHp).Should().Be((current, max), $"that is what is shown {row}");
            state.CurrentHp.Should().Be(44, $"what is stored is not rewritten {row}");
        }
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

    [Fact]
    public void A_level_from_0_to_6_can_be_set_and_nothing_else()
    {
        (int Level, StepRefusal Refusal, int After)[] rows =
        [
            (0, StepRefusal.None, 0),
            (6, StepRefusal.None, 6),
            (-1, StepRefusal.InvalidAmount, 2),
            (7, StepRefusal.InvalidAmount, 2),
        ];

        using var _ = new AssertionScope();
        foreach (var (level, refusal, after) in rows)
        {
            var row = $"for level {level}";
            var (next, got) = HeroStateRules.Apply(Sheet(), State(44, 2), new HeroStep.SetExhaustion(level), Books(Old));

            got.Should().Be(refusal, $"that is the answer {row}");
            next.Exhaustion.Should().Be(after, $"that is the level {row}");
            next.CurrentHp.Should().Be(44, $"setting a level does not rewrite the hit points {row}");
        }
    }

    // ----- rests -----------------------------------------------------------------------------------------------------

    [Fact]
    public void A_long_rest_fills_to_the_maximum_it_leaves_behind()
    {
        (int Level, bool Fed, int After, int Hp)[] rows =
        [
            (4, true, 3, 44),
            (4, false, 4, 22),
            (5, true, 4, 22),
        ];

        using var _ = new AssertionScope();
        foreach (var (level, fed, after, hp) in rows)
        {
            var row = $"from level {level}, fed {fed}";
            var rest = RestRules.Long(
                Sheet(), State(10, level), Books(Old), Old, new LongRestOptions(AteAndDrank: fed));

            rest.Refusal.Should().Be(RestRefusal.None, $"that is the answer {row}");
            (rest.Next.Exhaustion, rest.Next.CurrentHp).Should().Be((after, hp), $"that is the result {row}");
            rest.Gains.Hp.Should().Be(hp - 10, $"the preview is this same call {row}");
        }
    }

    // ----- cards -----------------------------------------------------------------------------------------------------

    private static Hero CardHero(int exhaustion) => new(1, 7, "Mira", DateTime.UnixEpoch)
    {
        LatestSnapshot = new HeroSnapshot(1, 1, 0, "", 5, DateTime.UnixEpoch, Sheet()),
        State = State(44, exhaustion),
    };

    [Fact]
    public void A_card_shows_the_exhausted_maximum_and_the_fights_numbers_while_the_hero_is_in_one()
    {
        HeroCardHp.Text(CardHero(4), Old, new Dictionary<long, FightHp>()).Should().Be("22 / 22");

        var fight = new Dictionary<long, FightHp> { [1] = new(7, 30) };

        HeroCardHp.Text(CardHero(4), Old, fight).Should().Be("7 / 30");
    }
}