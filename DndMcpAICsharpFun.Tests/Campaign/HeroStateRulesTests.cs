using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns.State;

using Xunit;

namespace DndMcpAICsharpFun.Tests.Campaign;

/// <summary>The pure rules of a hero's current state: what is shown, and what one step does to it.</summary>
public sealed class HeroStateRulesTests
{
    private static readonly HeroBooks Dice = new(new Dictionary<string, int?>
    {
        ["Fighter"] = 10, ["Wizard"] = 6, ["Sorcerer"] = 6, ["Warlock"] = 8, ["Paladin"] = 10, ["Homebrew"] = null,
    }, [], DndVersion.Edition2014);

    private static CharacterSheet Sheet(int maxHp = 20, int[]? slots = null, params (string Class, int Level)[] classes) => new()
    {
        MaxHitPoints = maxHp,
        SpellSlots = slots ?? new int[9],
        Classes = classes.Select(c => new ClassLevel { Class = c.Class, Level = c.Level }).ToList(),
    };

    private static int[] Slots(params int[] first) => [.. first, .. new int[9 - first.Length]];

    private static HeroState State(int hp = 20, int temp = 0) => new() { HeroId = 1, CurrentHp = hp, TempHp = temp };

    private static (HeroState Next, StepRefusal Refusal) Apply(CharacterSheet sheet, HeroState state, HeroStep step) =>
        HeroStateRules.Apply(sheet, state, step, Dice);

    [Fact]
    public void Two_classes_have_two_pools_of_hit_dice_largest_first()
    {
        var now = HeroStateRules.Read(Sheet(classes: [("Wizard", 2), ("fighter", 3)]), State(), Dice);

        now.HitDice.Should().Equal(new HitDiceLeft(10, 3, 3), new HitDiceLeft(6, 2, 2));
        now.ClassesWithoutHitDie.Should().BeEmpty();
    }

    [Fact]
    public void Classes_with_the_same_die_share_a_pool()
    {
        var state = State();
        state.SpentHitDice[10] = 2;

        var now = HeroStateRules.Read(Sheet(classes: [("Fighter", 3), ("Paladin", 2)]), state, Dice);

        now.HitDice.Should().Equal(new HitDiceLeft(10, 3, 5));
    }

    [Fact]
    public void A_class_without_a_die_is_named_and_no_size_is_guessed()
    {
        var sheet = Sheet(classes: [("Homebrew", 3), ("Unheard Of", 1), ("Wizard", 1)]);

        var now = HeroStateRules.Read(sheet, State(), Dice);

        now.HitDice.Should().Equal(new HitDiceLeft(6, 1, 1));
        now.ClassesWithoutHitDie.Should().Equal("Homebrew", "Unheard Of");
    }

    [Fact]
    public void Warlock_slots_are_counted_apart_from_the_others()
    {
        // Sorcerer 3 gives 4 and 2; Warlock 3 adds two level 2 slots to the sheet's array.
        var sheet = Sheet(slots: Slots(4, 4), classes: [("Warlock", 3), ("Sorcerer", 3)]);

        var now = HeroStateRules.Read(sheet, State(), Dice);

        now.Pact.Should().Be(new SlotsLeft(2, 2, 2));
        now.Slots.Should().Equal(new SlotsLeft(1, 4, 4), new SlotsLeft(2, 2, 2));
    }

    [Fact]
    public void Fewer_typed_slots_than_pact_magic_gives_leave_no_negative_normal_slots()
    {
        var sheet = Sheet(slots: Slots(0, 1), classes: [("Warlock", 3)]);

        var now = HeroStateRules.Read(sheet, State(), Dice);

        now.Pact.Should().Be(new SlotsLeft(2, 1, 1));
        now.Slots.Should().BeEmpty();
    }

    [Fact]
    public void A_warlock_without_slots_on_the_sheet_has_no_pact_line()
    {
        HeroStateRules.Read(Sheet(classes: [("Warlock", 3)]), State(), Dice).Pact.Should().BeNull();
    }

    [Fact]
    public void A_lowered_maximum_shows_at_most_the_maximum_and_nothing_below_zero()
    {
        var state = State(hp: 30, temp: 2);
        state.UsedSlots[0] = 4;
        state.UsedSlots[1] = 2;
        state.UsedPactSlots = 3;
        state.SpentHitDice[6] = 5;
        state.Exhaustion = 2;
        var sheet = Sheet(maxHp: 12, slots: Slots(3, 1), classes: [("Warlock", 1), ("Wizard", 1)]);
        sheet.SpellSlots = Slots(4);

        var now = HeroStateRules.Read(sheet, state, Dice);

        now.CurrentHp.Should().Be(12);
        now.MaxHp.Should().Be(12);
        now.TempHp.Should().Be(2);
        now.Slots.Should().Equal(new SlotsLeft(1, 0, 3));
        now.Pact.Should().Be(new SlotsLeft(1, 0, 1));
        now.HitDice.Should().Equal(new HitDiceLeft(8, 1, 1), new HitDiceLeft(6, 0, 1));
        now.Exhaustion.Should().Be(2);
    }

    [Theory]
    [InlineData(20, 5, 8, 17, 0)]
    [InlineData(20, 5, 3, 20, 2)]
    [InlineData(4, 0, 9, 0, 0)]
    public void Damage_takes_temporary_hit_points_first(int hp, int temp, int damage, int hpAfter, int tempAfter)
    {
        var (next, refusal) = Apply(Sheet(), State(hp, temp), new HeroStep.Damage(damage));

        refusal.Should().Be(StepRefusal.None);
        (next.CurrentHp, next.TempHp).Should().Be((hpAfter, tempAfter));
    }

    [Theory]
    [InlineData(8, 5, 8)]
    [InlineData(3, 5, 5)]
    public void New_temporary_hit_points_replace_the_old_only_when_higher(int temp, int gain, int after)
    {
        var (next, refusal) = Apply(Sheet(), State(10, temp), new HeroStep.GainTempHp(gain));

        refusal.Should().Be(StepRefusal.None);
        (next.TempHp, next.CurrentHp).Should().Be((after, 10));
    }

    [Fact]
    public void Healing_stops_at_the_maximum_and_leaves_temporary_hit_points()
    {
        var (next, refusal) = Apply(Sheet(), State(15, 4), new HeroStep.Heal(50));

        refusal.Should().Be(StepRefusal.None);
        (next.CurrentHp, next.TempHp).Should().Be((20, 4));
        Apply(Sheet(), State(20), new HeroStep.Heal(1)).Refusal.Should().Be(StepRefusal.AlreadyFull);
        Apply(Sheet(), State(25), new HeroStep.Heal(1)).Refusal.Should().Be(StepRefusal.AlreadyFull);
    }

    [Fact]
    public void Hit_points_above_the_maximum_are_brought_down_before_a_step()
    {
        Apply(Sheet(maxHp: 12), State(30), new HeroStep.Damage(2)).Next.CurrentHp.Should().Be(10);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-3)]
    [InlineData(10_000)]
    public void Amounts_outside_1_to_9999_are_refused(int amount)
    {
        foreach (HeroStep step in new HeroStep[] { new HeroStep.Damage(amount), new HeroStep.Heal(amount), new HeroStep.GainTempHp(amount) })
        {
            var (next, refusal) = Apply(Sheet(), State(10, 1), step);
            refusal.Should().Be(StepRefusal.InvalidAmount);
            (next.CurrentHp, next.TempHp).Should().Be((10, 1));
        }

        Apply(Sheet(), State(10), new HeroStep.Damage(HeroStateRules.MaxAmount)).Refusal.Should().Be(StepRefusal.None);
    }

    [Fact]
    public void Slots_are_spent_and_given_back_within_their_number()
    {
        var sheet = Sheet(slots: Slots(1), classes: [("Wizard", 1)]);

        var (spent, first) = Apply(sheet, State(), new HeroStep.SpendSlot(1));
        first.Should().Be(StepRefusal.None);
        spent.UsedSlots[0].Should().Be(1);
        Apply(sheet, spent, new HeroStep.SpendSlot(1)).Refusal.Should().Be(StepRefusal.NothingLeft);

        var (back, restored) = Apply(sheet, spent, new HeroStep.RestoreSlot(1));
        restored.Should().Be(StepRefusal.None);
        back.UsedSlots[0].Should().Be(0);
        Apply(sheet, back, new HeroStep.RestoreSlot(1)).Refusal.Should().Be(StepRefusal.AlreadyFull);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(2)]
    [InlineData(10)]
    public void A_slot_level_the_hero_has_not_cannot_be_spent(int level)
    {
        var sheet = Sheet(slots: Slots(1), classes: [("Wizard", 1)]);

        Apply(sheet, State(), new HeroStep.SpendSlot(level)).Refusal.Should().Be(StepRefusal.NothingLeft);
        Apply(sheet, State(), new HeroStep.RestoreSlot(level)).Refusal.Should().Be(StepRefusal.AlreadyFull);
    }

    [Fact]
    public void Pact_slots_are_spent_apart_from_normal_slots()
    {
        var sheet = Sheet(slots: Slots(4, 4), classes: [("Warlock", 3), ("Sorcerer", 3)]);

        var one = Apply(sheet, State(), new HeroStep.SpendPactSlot()).Next;
        var two = Apply(sheet, one, new HeroStep.SpendPactSlot()).Next;

        two.UsedPactSlots.Should().Be(2);
        two.UsedSlots.Should().OnlyContain(u => u == 0);
        Apply(sheet, two, new HeroStep.SpendPactSlot()).Refusal.Should().Be(StepRefusal.NothingLeft);
        Apply(sheet, two, new HeroStep.RestorePactSlot()).Next.UsedPactSlots.Should().Be(1);
        Apply(sheet, State(), new HeroStep.RestorePactSlot()).Refusal.Should().Be(StepRefusal.AlreadyFull);
        Apply(Sheet(), State(), new HeroStep.SpendPactSlot()).Refusal.Should().Be(StepRefusal.NothingLeft);
    }

    [Fact]
    public void Hit_dice_are_spent_and_given_back_per_size()
    {
        var sheet = Sheet(classes: [("Fighter", 1)]);

        var spent = Apply(sheet, State(), new HeroStep.SpendHitDie(10)).Next;

        spent.SpentHitDice[10].Should().Be(1);
        Apply(sheet, spent, new HeroStep.SpendHitDie(10)).Refusal.Should().Be(StepRefusal.NothingLeft);
        Apply(sheet, State(), new HeroStep.SpendHitDie(12)).Refusal.Should().Be(StepRefusal.NothingLeft);
        Apply(sheet, spent, new HeroStep.RestoreHitDie(10)).Next.SpentHitDice.GetValueOrDefault(10).Should().Be(0);
        Apply(sheet, State(), new HeroStep.RestoreHitDie(10)).Refusal.Should().Be(StepRefusal.AlreadyFull);
    }

    [Fact]
    public void Exhaustion_goes_from_0_to_6()
    {
        var state = State();
        for (var i = 1; i <= HeroStateRules.MaxExhaustion; i++)
        {
            (state, var refusal) = Apply(Sheet(), state, new HeroStep.RaiseExhaustion());
            refusal.Should().Be(StepRefusal.None);
            state.Exhaustion.Should().Be(i);
        }

        Apply(Sheet(), state, new HeroStep.RaiseExhaustion()).Refusal.Should().Be(StepRefusal.AlreadyFull);
        Apply(Sheet(), state, new HeroStep.LowerExhaustion()).Next.Exhaustion.Should().Be(5);
        Apply(Sheet(), State(), new HeroStep.LowerExhaustion()).Refusal.Should().Be(StepRefusal.NothingLeft);
    }

    [Fact]
    public void A_step_never_changes_its_input()
    {
        var sheet = Sheet(slots: Slots(4, 4), classes: [("Warlock", 3), ("Sorcerer", 3)]);
        var state = State(10, 3);

        foreach (HeroStep step in new HeroStep[]
                 {
                     new HeroStep.Damage(5), new HeroStep.SpendSlot(1), new HeroStep.SpendPactSlot(),
                     new HeroStep.SpendHitDie(6), new HeroStep.RaiseExhaustion(),
                 })
            Apply(sheet, state, step).Refusal.Should().Be(StepRefusal.None);

        state.Should().BeEquivalentTo(State(10, 3));
    }

    [Fact]
    public void Only_damage_healing_and_temporary_hit_points_change_hit_points()
    {
        new HeroStep.Damage(1).ChangesHp.Should().BeTrue();
        new HeroStep.Heal(1).ChangesHp.Should().BeTrue();
        new HeroStep.GainTempHp(1).ChangesHp.Should().BeTrue();
        new HeroStep.SpendSlot(1).ChangesHp.Should().BeFalse();
        new HeroStep.SpendHitDie(6).ChangesHp.Should().BeFalse();
        new HeroStep.RaiseExhaustion().ChangesHp.Should().BeFalse();
    }

    [Fact]
    public void Hit_points_after_a_new_maximum()
    {
        (int Current, int OldMax, int NewMax, bool Practice, int After)[] rows =
        [
            (0, 0, 20, false, 20),
            (12, 12, 20, true, 20),
            (12, 12, 20, false, 12),
            (9, 12, 20, true, 9),
            (20, 20, 12, false, 12),
        ];

        using var _ = new AssertionScope();
        foreach (var (current, oldMax, newMax, practice, after) in rows)
            HeroStateRules.HpAfterNewMaximum(current, oldMax, newMax, practice).Should()
                .Be(after, $"that is {current} of {oldMax} with a new maximum of {newMax}, practice {practice}");
    }
}
