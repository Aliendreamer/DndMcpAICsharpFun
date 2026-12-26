using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns.State;
using DndMcpAICsharpFun.Features.Combat;

using Xunit;

namespace DndMcpAICsharpFun.Tests.Campaign;

/// <summary>The pure rules of a hero's current state: what is shown, and what one step does to it.</summary>
public sealed class HeroStateRulesTests
{
    private static readonly HeroBooks Dice = new(new Dictionary<string, int?>
    {
        ["Fighter"] = 10,
        ["Wizard"] = 6,
        ["Sorcerer"] = 6,
        ["Warlock"] = 8,
        ["Paladin"] = 10,
        ["Homebrew"] = null,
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
    public void Classes_have_a_pool_of_hit_dice_per_die_size_largest_first()
    {
        var two = HeroStateRules.Read(Sheet(classes: [("Wizard", 2), ("fighter", 3)]), State(), Dice);
        var state = State();
        state.SpentHitDice[10] = 2;
        var shared = HeroStateRules.Read(Sheet(classes: [("Fighter", 3), ("Paladin", 2)]), state, Dice);

        two.HitDice.Should().Equal(new HitDiceLeft(10, 3, 3), new HitDiceLeft(6, 2, 2));
        two.ClassesWithoutHitDie.Should().BeEmpty();
        shared.HitDice.Should().Equal(new HitDiceLeft(10, 3, 5));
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
        // Without slots on the sheet there is no pact line.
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

    [Fact]
    public void Damage_takes_temporary_hit_points_first()
    {
        (int Hp, int Temp, int Damage, int HpAfter, int TempAfter)[] rows =
        [
            (20, 5, 8, 17, 0),
            (20, 5, 3, 20, 2),
            (4, 0, 9, 0, 0),
        ];

        using var _ = new AssertionScope();
        foreach (var (hp, temp, damage, hpAfter, tempAfter) in rows)
        {
            var row = $"for {damage} damage at {hp} with {temp} temporary";
            var (next, refusal) = Apply(Sheet(), State(hp, temp), new HeroStep.Damage(damage));

            refusal.Should().Be(StepRefusal.None, $"that is the answer {row}");
            (next.CurrentHp, next.TempHp).Should().Be((hpAfter, tempAfter), $"those are the hit points {row}");
        }
    }

    [Fact]
    public void New_temporary_hit_points_replace_the_old_only_when_higher()
    {
        using var _ = new AssertionScope();
        foreach (var (temp, gain, after) in new[] { (8, 5, 8), (3, 5, 5) })
        {
            var row = $"for {gain} over {temp}";
            var (next, refusal) = Apply(Sheet(), State(10, temp), new HeroStep.GainTempHp(gain));

            refusal.Should().Be(StepRefusal.None, $"that is the answer {row}");
            (next.TempHp, next.CurrentHp).Should().Be((after, 10), $"those are the hit points {row}");
        }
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

    [Fact]
    public void Amounts_outside_1_to_9999_are_refused()
    {
        using var _ = new AssertionScope();
        foreach (var amount in new[] { 0, -3, 10_000 })
        {
            foreach (HeroStep step in new HeroStep[] { new HeroStep.Damage(amount), new HeroStep.Heal(amount), new HeroStep.GainTempHp(amount) })
            {
                var (next, refusal) = Apply(Sheet(), State(10, 1), step);

                refusal.Should().Be(StepRefusal.InvalidAmount, $"that is the answer for {step}");
                (next.CurrentHp, next.TempHp).Should().Be((10, 1), $"nothing changes for {step}");
            }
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

    [Fact]
    public void A_slot_level_the_hero_has_not_cannot_be_spent()
    {
        var sheet = Sheet(slots: Slots(1), classes: [("Wizard", 1)]);

        using var _ = new AssertionScope();
        foreach (var level in new[] { 0, 2, 10 })
        {
            Apply(sheet, State(), new HeroStep.SpendSlot(level)).Refusal.Should()
                .Be(StepRefusal.NothingLeft, $"there is no level {level} slot to spend");
            Apply(sheet, State(), new HeroStep.RestoreSlot(level)).Refusal.Should()
                .Be(StepRefusal.AlreadyFull, $"there is no level {level} slot to give back");
        }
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
    public void One_condition_is_set_or_cleared_and_the_others_stay_and_exhaustion_is_not_one()
    {
        var state = State();
        state.Conditions = [Condition.Prone];

        var (next, set) = Apply(Sheet(), state, new HeroStep.SetCondition(Condition.Blinded, true));
        var (twice, _) = Apply(Sheet(), next, new HeroStep.SetCondition(Condition.Blinded, true));
        var (cleared, _) = Apply(Sheet(), next, new HeroStep.SetCondition(Condition.Prone, false));
        var (same, refused) = Apply(Sheet(), state, new HeroStep.SetCondition(Condition.Exhaustion, true));

        using var scope = new AssertionScope();
        set.Should().Be(StepRefusal.None);
        twice.Conditions.Should().Equal(Condition.Blinded, Condition.Prone);
        cleared.Conditions.Should().Equal(Condition.Blinded);
        state.Conditions.Should().Equal(Condition.Prone);
        refused.Should().Be(StepRefusal.InvalidAmount);
        same.Conditions.Should().Equal(Condition.Prone);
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
    public void Coins_are_added_and_taken_within_their_limits()
    {
        (int Have, HeroStep Step, StepRefusal Refusal, int After)[] rows =
        [
            (12, new HeroStep.TakeCoins(Coin.Gold, 5), StepRefusal.None, 7),
            (5, new HeroStep.TakeCoins(Coin.Gold, 5), StepRefusal.None, 0),
            (3, new HeroStep.TakeCoins(Coin.Gold, 5), StepRefusal.NotEnough, 3),
            (0, new HeroStep.AddCoins(Coin.Gold, Coins.Max), StepRefusal.None, Coins.Max),
            (1, new HeroStep.AddCoins(Coin.Gold, Coins.Max), StepRefusal.InvalidAmount, 1),
            (1, new HeroStep.AddCoins(Coin.Gold, int.MaxValue), StepRefusal.InvalidAmount, 1),
            (3, new HeroStep.AddCoins(Coin.Gold, 0), StepRefusal.InvalidAmount, 3),
            (3, new HeroStep.TakeCoins(Coin.Gold, -1), StepRefusal.InvalidAmount, 3),
            (3, new HeroStep.AddCoins((Coin)7, 1), StepRefusal.InvalidAmount, 3),
        ];

        using var _ = new AssertionScope();
        foreach (var (have, step, refusal, after) in rows)
        {
            var state = State();
            state.Coins = new Coins(Silver: 4, Gold: have);
            var result = Apply(Sheet(), state, step);

            result.Refusal.Should().Be(refusal, $"that is {step} with {have}");
            result.Next.Coins.Should().Be(new Coins(Silver: 4, Gold: after), $"that is {step} with {have}");
        }
    }

    [Fact]
    public void Hit_points_after_a_new_maximum()
    {
        (int Current, int OldMax, int NewMax, bool Practice, bool LevelUp, int After)[] rows =
        [
            (0, 0, 20, false, false, 20),
            (12, 12, 20, true, false, 20),
            (12, 12, 20, false, false, 12),
            (9, 12, 20, true, false, 9),
            (20, 20, 12, false, false, 12),
            // A level adds what the maximum gained; a hero at 0 is not woken by it.
            (12, 12, 20, false, true, 20),
            (9, 12, 20, false, true, 17),
            (9, 12, 20, true, true, 17),
            (0, 12, 20, false, true, 0),
            (9, 12, 10, false, true, 9),
        ];

        using var _ = new AssertionScope();
        foreach (var (current, oldMax, newMax, practice, levelUp, after) in rows)
            HeroStateRules.HpAfterNewMaximum(current, oldMax, newMax, practice, levelUp).Should()
                .Be(after, $"that is {current} of {oldMax} with a new maximum of {newMax}, practice {practice}, level {levelUp}");
    }
}