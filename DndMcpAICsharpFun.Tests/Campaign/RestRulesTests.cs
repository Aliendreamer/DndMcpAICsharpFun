using System.Text.Json;

using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Campaigns.Rests;
using DndMcpAICsharpFun.Features.Campaigns.State;
using DndMcpAICsharpFun.Features.Resolution;

using Xunit;

namespace DndMcpAICsharpFun.Tests.Campaign;

/// <summary>The pure rules of short and long rests in both editions.</summary>
public sealed class RestRulesTests
{
    private const DndVersion Old = DndVersion.Edition2014;
    private const DndVersion New = DndVersion.Edition2024;

    private static readonly HeroBooks Dice = new(new Dictionary<string, int?>
    {
        ["Fighter"] = 10,
        ["Wizard"] = 6,
        ["Sorcerer"] = 6,
        ["Warlock"] = 8,
        ["Homebrew"] = null,
    }, [], Old);

    private static CharacterSheet Sheet(int maxHp = 44, int con = 14, int[]? slots = null, params (string Class, int Level)[] classes) => new()
    {
        MaxHitPoints = maxHp,
        Constitution = con,
        SpellSlots = slots ?? new int[9],
        Classes = (classes.Length > 0 ? classes : [("Fighter", 5)])
            .Select(c => new ClassLevel { Class = c.Class, Level = c.Level }).ToList(),
    };

    private static int[] Slots(params int[] first) => [.. first, .. new int[9 - first.Length]];

    private static HeroState State(int hp = 44, int temp = 0, int exhaustion = 0, params (int Size, int Spent)[] spent) => new()
    {
        HeroId = 1,
        CurrentHp = hp,
        TempHp = temp,
        Exhaustion = exhaustion,
        SpentHitDice = spent.ToDictionary(s => s.Size, s => s.Spent),
    };

    private static HeroState Open(HeroState state, params RolledHitDie[] rolls)
    {
        state.ShortRest = new OpenShortRest(new DateTime(2026, 12, 23, 10, 0, 0, DateTimeKind.Utc), rolls, 7);
        return state;
    }

    private static RestOutcome Long(CharacterSheet sheet, HeroState state, DndVersion edition, LongRestOptions? options = null) =>
        RestRules.Long(sheet, state, Dice with { Edition = edition }, edition, options ?? new LongRestOptions());

    private static (HeroState Next, RolledHitDie? Roll, RestRefusal Refusal) Roll(
        CharacterSheet sheet, HeroState state, DndVersion edition, int size, int face) =>
        RestRules.RollHitDie(sheet, state, Dice, edition, size, face);

    private static RestOutcome Finish(CharacterSheet sheet, HeroState state) =>
        RestRules.FinishShort(sheet, state, Dice, Old, new ShortRestOptions(), 0, 0);

    private static RestRefusal CanStart(RestKind kind, HeroState state, DndVersion edition) =>
        RestRules.CanStart(kind, HeroStateRules.Read(Sheet(), state, Dice), edition);

    [Fact]
    public void Which_rest_can_start_at_0_hit_points_and_at_exhaustion_6()
    {
        (RestKind Kind, DndVersion Edition, RestRefusal AtZero)[] rows =
        [
            (RestKind.Long, Old, RestRefusal.NoHitPoints),
            (RestKind.Short, Old, RestRefusal.None),
            (RestKind.Long, New, RestRefusal.NoHitPoints),
            (RestKind.Short, New, RestRefusal.NoHitPoints),
        ];

        using var _ = new AssertionScope();
        foreach (var (kind, edition, refusal) in rows)
        {
            var row = $"for a {kind} rest of {edition}";
            CanStart(kind, State(hp: 0), edition).Should().Be(refusal, $"that is the answer at 0 {row}");
            CanStart(kind, State(hp: 1), edition).Should().Be(RestRefusal.None, $"1 hit point is enough {row}");
            CanStart(kind, State(exhaustion: 6), edition).Should().Be(RestRefusal.Dead, $"exhaustion 6 is death {row}");
        }
    }

    [Fact]
    public void A_refused_long_rest_gives_nothing_and_leaves_the_state()
    {
        var state = State(hp: 0, temp: 3, spent: (10, 2));

        var outcome = Long(Sheet(), state, Old);

        outcome.Refusal.Should().Be(RestRefusal.NoHitPoints);
        outcome.Gains.Nothing.Should().BeTrue();
        outcome.Next.Should().BeEquivalentTo(state);
        Long(Sheet(), State(exhaustion: 6), New).Refusal.Should().Be(RestRefusal.Dead);
    }

    [Fact]
    public void A_long_rest_gives_item_charges_back_as_the_book_says_and_a_short_rest_none()
    {
        // item, maximum, what comes back, spent, gone; what the rest gives (null: nothing) and leaves spent
        (string Item, int Max, string? Regain, int Spent, bool Gone, int? Back, int After)[] rows =
        [
            ("Wand", 7, "1d6+1", 6, false, 5, 1),
            ("Cape", 5, "all", 4, false, 4, 0),
            ("Horn", 3, "2", 3, false, 2, 1),
            ("Drum", 3, "2", 1, false, 1, 0), // never above the maximum
            ("Staff", 9, "1d6+1", 2, false, 2, 0), // nor with dice
            ("Ring", 3, null, 2, false, null, 2), // never
            ("Orb", 3, "all", 3, true, null, 3), // destroyed
            ("Flute", 3, "all", 0, false, null, 0), // full
        ];
        var books = Dice with
        {
            Items = new ItemChargeBook(rows.Select(r => new ItemChargeRow
            {
                Name = r.Item,
                Edition = "Edition2014",
                SourceBook = "DMG",
                RuleJson = JsonSerializer.Serialize(new CanonicalItemCharge("x", r.Max, ["It has charges."], r.Regain)),
            })),
        };
        var sheet = Sheet();
        sheet.Equipment = [.. rows.Select(r => new EquipmentLine(r.Item))];
        var state = State();
        state.ItemCharges =
            [.. rows.Where(r => r.Spent > 0).Select(r => new ItemChargeState(r.Item, false, [new(r.Spent, r.Gone)]))];
        string Spent(HeroState s, string item) =>
            $"{s.ItemCharges.SingleOrDefault(e => e.Name == item)?.Copies[0].Spent ?? 0}";

        var preview = RestRules.Long(sheet, state, books, Old, new LongRestOptions());
        var rest = RestRules.Long(sheet, state, books, Old, new LongRestOptions(), dice => dice == "1d6+1" ? 5 : 99);
        var shortRest = Finish(sheet, Open(HeroStateRules.Copy(state)));

        using var _ = new AssertionScope();
        foreach (var row in rows)
        {
            var given = rest.Gains.Items.SingleOrDefault(i => i.Name == row.Item);
            var named = preview.Gains.Items.SingleOrDefault(i => i.Name == row.Item);
            given?.Back.Should().Be(row.Back, row.Item);
            (given is null).Should().Be(row.Back is null, row.Item);
            Spent(rest.Next, row.Item).Should().Be($"{row.After}", row.Item);
            // A preview has the same items; what takes dice has no number and stays spent.
            (named is null).Should().Be(row.Back is null, row.Item);
            if (row.Regain?.Contains('d') == true)
            {
                named!.Back.Should().BeNull(row.Item);
                Spent(preview.Next, row.Item).Should().Be($"{row.Spent}", row.Item);
            }
            else
            {
                named?.Back.Should().Be(row.Back, row.Item);
            }
        }

        rest.Gains.Nothing.Should().BeFalse();
        shortRest.Gains.Items.Should().BeEmpty();
        shortRest.Next.ItemCharges.Should().BeEquivalentTo(state.ItemCharges);
    }

    [Fact]
    public void A_hit_die_gives_the_roll_and_the_constitution_modifier()
    {
        (DndVersion Edition, int Con, int Face, int Gained)[] rows =
        [
            (Old, 14, 7, 9),
            (New, 14, 7, 9),
            (Old, 6, 1, 0),
            (New, 6, 1, 1),
            (Old, 6, 2, 0),
            (New, 6, 2, 1),
            (Old, 0, 4, 4),
            (New, 0, 4, 4),
        ];

        using var _ = new AssertionScope();
        foreach (var (edition, con, face, gained) in rows)
        {
            var row = $"of {edition}, Constitution {con}, face {face}";
            var (next, roll, refusal) = Roll(Sheet(con: con), Open(State(hp: 21)), edition, 10, face);

            refusal.Should().Be(RestRefusal.None, $"that is the answer {row}");
            roll.Should().Be(new RolledHitDie(10, face, gained), $"that is the die {row}");
            next.CurrentHp.Should().Be(21 + gained, $"those are the hit points {row}");
            next.SpentHitDice[10].Should().Be(1, $"one die is spent {row}");
            next.ShortRest!.Rolls.Should().Equal([roll], $"the roll is kept {row}");
            next.ShortRest.LogEntryId.Should().Be(7, $"the entry stays {row}");
        }
    }

    [Fact]
    public void A_roll_gains_at_most_what_is_missing_and_keeps_the_earlier_rolls()
    {
        var first = new RolledHitDie(10, 3, 5);

        var (next, roll, _) = Roll(Sheet(), Open(State(hp: 40, spent: (10, 1)), first), Old, 10, 10);

        roll!.Gained.Should().Be(4);
        next.CurrentHp.Should().Be(44);
        next.ShortRest!.Rolls.Should().Equal(first, roll);
        next.SpentHitDice[10].Should().Be(2);
    }

    [Fact]
    public void No_die_is_rolled_at_full_hit_points()
    {
        var (next, roll, refusal) = Roll(Sheet(), Open(State(hp: 44)), New, 10, 5);

        refusal.Should().Be(RestRefusal.FullHp);
        roll.Should().BeNull();
        next.SpentHitDice.Should().BeEmpty();
        next.ShortRest!.Rolls.Should().BeEmpty();
    }

    [Fact]
    public void Without_a_die_of_the_size_left_the_hero_is_told_so_even_at_full_hit_points()
    {
        // The second of two presses for the last die: the first may have filled the hit points.
        foreach (var size in new[] { 10, 6 })
            Roll(Sheet(), Open(State(hp: 44, spent: (10, 5))), Old, size, 3).Refusal.Should().Be(RestRefusal.NoDiceLeft);

        // A class without a known die has none to roll.
        Roll(Sheet(classes: [("Homebrew", 3)]), Open(State(hp: 10)), Old, 8, 3).Refusal.Should().Be(RestRefusal.NoDiceLeft);
    }

    [Fact]
    public void A_hero_brought_to_0_during_the_rest_rolls_only_by_2014()
    {
        Roll(Sheet(), Open(State(hp: 0)), Old, 10, 5).Refusal.Should().Be(RestRefusal.None);
        Roll(Sheet(), Open(State(hp: 0)), New, 10, 5).Refusal.Should().Be(RestRefusal.NoHitPoints);
    }

    [Fact]
    public void Finishing_a_short_rest_gives_the_warlock_slots_and_closes_it()
    {
        var sheet = Sheet(slots: Slots(4, 4), classes: [("Warlock", 3), ("Sorcerer", 3)]);
        var state = Open(State(hp: 30, temp: 4, exhaustion: 2, spent: (8, 1)), new RolledHitDie(8, 5, 7), new RolledHitDie(6, 1, 2));
        state.UsedPactSlots = 2;
        state.UsedSlots[0] = 3;

        var outcome = Finish(sheet, state);

        outcome.Refusal.Should().Be(RestRefusal.None);
        outcome.Gains.Should().BeEquivalentTo(new RestGains(9, 0, [], 2, new Dictionary<int, int>(), 0, [], 0));
        outcome.Next.UsedPactSlots.Should().Be(0);
        outcome.Next.ShortRest.Should().BeNull();
        (outcome.Next.CurrentHp, outcome.Next.TempHp, outcome.Next.Exhaustion).Should().Be((30, 4, 2));
        outcome.Next.UsedSlots[0].Should().Be(3);
        outcome.Next.SpentHitDice[8].Should().Be(1);
    }

    [Fact]
    public void Rolling_and_finishing_need_an_open_rest_and_a_living_hero()
    {
        Roll(Sheet(), State(hp: 10), Old, 10, 5).Refusal.Should().Be(RestRefusal.NotOpen);
        Finish(Sheet(), State()).Refusal.Should().Be(RestRefusal.NotOpen);
        Finish(Sheet(), Open(State(exhaustion: 6))).Refusal.Should().Be(RestRefusal.Dead);
    }

    [Fact]
    public void A_long_rest_gives_back_hit_points_and_all_slots_and_ends_temporary_hit_points()
    {
        var sheet = Sheet(slots: Slots(4, 4), classes: [("Warlock", 3), ("Sorcerer", 3)]);

        using var _ = new AssertionScope();
        foreach (var edition in new[] { Old, New })
        {
            var row = $"of {edition}";
            var state = State(hp: 20, temp: 6, exhaustion: 3);
            state.UsedSlots[0] = 3;
            state.UsedPactSlots = 1;

            var outcome = Long(sheet, state, edition);

            outcome.Refusal.Should().Be(RestRefusal.None, $"that is the answer {row}");
            outcome.Gains.Should().BeEquivalentTo(
                new RestGains(24, 6, [new SlotsLeft(1, 3, 4)], 1, new Dictionary<int, int>(), 1, [], 0),
                $"those are the gains {row}");
            (outcome.Next.CurrentHp, outcome.Next.TempHp, outcome.Next.Exhaustion).Should().Be((44, 0, 2), row);
            outcome.Next.UsedSlots.Should().OnlyContain(u => u == 0, row);
            outcome.Next.UsedPactSlots.Should().Be(0, row);
        }
    }

    [Fact]
    public void The_gains_of_a_long_rest_are_listed_before_anything_changes()
    {
        var state = State(hp: 34);
        state.UsedSlots[0] = 2;

        var outcome = Long(Sheet(slots: Slots(4), classes: [("Wizard", 5)]), state, New);

        outcome.Gains.Hp.Should().Be(10);
        outcome.Gains.Slots.Should().Equal(new SlotsLeft(1, 2, 4));
        (state.CurrentHp, state.UsedSlots[0]).Should().Be((34, 2));
    }

    [Fact]
    public void Hit_dice_come_back_by_half_in_2014_and_all_in_2024()
    {
        (DndVersion Edition, int Level, int Spent, int Back, int Left)[] rows =
        [
            (Old, 8, 6, 4, 2),
            (New, 8, 6, 6, 0),
            (Old, 1, 1, 1, 0),
            (New, 1, 1, 1, 0),
            (Old, 5, 4, 2, 2),
            (Old, 8, 2, 2, 0),
        ];

        using var _ = new AssertionScope();
        foreach (var (edition, level, spent, back, left) in rows)
        {
            var row = $"of {edition} level {level} with {spent} spent";
            var sheet = Sheet(classes: [("Fighter", level)]);
            var state = State(spent: (10, spent));

            RestRules.HitDiceBack(sheet, state, Dice, edition).Should().Be(back, $"that is the number {row}");
            var outcome = Long(sheet, state, edition);

            outcome.Gains.HitDice.Should().Equal(new Dictionary<int, int> { [10] = back }, $"those are the gains {row}");
            outcome.Next.SpentHitDice.GetValueOrDefault(10).Should().Be(left, $"that is what stays spent {row}");
        }
    }

    [Fact]
    public void The_2014_half_counts_levels_without_a_known_die_but_only_known_dice_come_back()
    {
        var sheet = Sheet(classes: [("Fighter", 4), ("Homebrew", 4)]);

        RestRules.HitDiceBack(sheet, State(spent: (10, 4)), Dice, Old).Should().Be(4);
        RestRules.HitDiceBack(Sheet(classes: [("Homebrew", 4)]), State(spent: (10, 4)), Dice, Old).Should().Be(0);
    }

    [Fact]
    public void The_largest_dice_come_back_first_in_2014()
    {
        var outcome = Long(Sheet(classes: [("Wizard", 4), ("Fighter", 4)]), State(spent: [(10, 3), (6, 3)]), Old);

        outcome.Gains.HitDice.Should().Equal(new Dictionary<int, int> { [10] = 3, [6] = 1 });
        outcome.Next.SpentHitDice[10].Should().Be(0);
        outcome.Next.SpentHitDice[6].Should().Be(2);
    }

    [Fact]
    public void A_choice_of_the_same_number_of_dice_is_taken()
    {
        var options = new LongRestOptions(HitDice: new Dictionary<int, int> { [10] = 1, [6] = 3 });

        var outcome = Long(Sheet(classes: [("Wizard", 4), ("Fighter", 4)]), State(spent: [(10, 3), (6, 3)]), Old, options);

        outcome.Refusal.Should().Be(RestRefusal.None);
        outcome.Gains.HitDice.Should().Equal(new Dictionary<int, int> { [10] = 1, [6] = 3 });
        outcome.Next.SpentHitDice[10].Should().Be(2);
        outcome.Next.SpentHitDice[6].Should().Be(0);
    }

    [Fact]
    public void Any_other_choice_of_dice_is_refused()
    {
        (int Tens, int Sixes)[] rows =
        [
            (1, 2), // too few
            (3, 2), // too many
            (0, 4), // more d6 than are spent
            (5, -1), // a negative number
        ];

        using var _ = new AssertionScope();
        foreach (var (tens, sixes) in rows)
        {
            var row = $"for {tens} d10 and {sixes} d6";
            var state = State(hp: 10, spent: [(10, 3), (6, 3)]);
            var options = new LongRestOptions(HitDice: new Dictionary<int, int> { [10] = tens, [6] = sixes });

            var outcome = Long(Sheet(classes: [("Wizard", 4), ("Fighter", 4)]), state, Old, options);

            outcome.Refusal.Should().Be(RestRefusal.WrongDice, $"that is the answer {row}");
            outcome.Next.Should().BeEquivalentTo(state, $"nothing changes {row}");
        }
    }

    [Fact]
    public void A_die_the_hero_has_not_cannot_be_chosen()
    {
        var options = new LongRestOptions(HitDice: new Dictionary<int, int> { [12] = 1, [10] = 1 });

        Long(Sheet(classes: [("Fighter", 4)]), State(spent: (10, 4)), Old, options).Refusal
            .Should().Be(RestRefusal.WrongDice);
    }

    [Fact]
    public void Exhaustion_goes_down_one_level_and_in_2014_only_with_food()
    {
        (DndVersion Edition, bool Ate, int After)[] rows =
        [
            (Old, true, 1),
            (Old, false, 2),
            (New, true, 1),
            (New, false, 1),
        ];

        using var _ = new AssertionScope();
        foreach (var (edition, ate, after) in rows)
        {
            var row = $"of {edition}, ate and drank {ate}";
            var outcome = Long(Sheet(), State(exhaustion: 2), edition, new LongRestOptions(ate));

            outcome.Next.Exhaustion.Should().Be(after, $"that is the level {row}");
            outcome.Gains.Exhaustion.Should().Be(2 - after, $"that is the gain {row}");
        }

        // A fresh hero has nothing to get back.
        var fresh = Long(Sheet(), State(), Old);
        fresh.Refusal.Should().Be(RestRefusal.None);
        fresh.Gains.Nothing.Should().BeTrue();
    }

    [Fact]
    public void A_long_rest_closes_an_open_short_rest_whatever_was_rolled()
    {
        var state = Open(State(hp: 30, spent: (10, 2)), new RolledHitDie(10, 7, 9));

        var outcome = Long(Sheet(), state, Old);

        outcome.Refusal.Should().Be(RestRefusal.None);
        outcome.Next.ShortRest.Should().BeNull();
        outcome.Gains.Hp.Should().Be(14);
    }

    [Fact]
    public void A_level_removed_during_a_rest_leaves_no_die_above_the_total_and_nothing_negative()
    {
        var sheet = Sheet(maxHp: 20, classes: [("Fighter", 2)]);
        var state = Open(State(hp: 30, spent: (10, 4)), new RolledHitDie(10, 7, 9));

        Roll(sheet, state, Old, 10, 5).Refusal.Should().Be(RestRefusal.NoDiceLeft);
        RestRules.HitDiceBack(sheet, state, Dice, New).Should().Be(2);
        var outcome = Long(sheet, state, Old);

        outcome.Gains.Hp.Should().Be(0);
        outcome.Gains.HitDice.Should().Equal(new Dictionary<int, int> { [10] = 1 });
        outcome.Next.SpentHitDice[10].Should().Be(1);
        outcome.Next.CurrentHp.Should().Be(20);
        Finish(sheet, state).Gains.PactSlots.Should().Be(0);
    }

    [Fact]
    public void A_rest_never_changes_its_input()
    {
        static HeroState Before()
        {
            var state = Open(State(hp: 20, temp: 3, exhaustion: 1, spent: (10, 2)), new RolledHitDie(10, 2, 4));
            state.UsedSlots[0] = 1;
            state.UsedPactSlots = 1;
            return state;
        }

        var sheet = Sheet(slots: Slots(4, 4), classes: [("Warlock", 3), ("Fighter", 3)]);
        var state = Before();

        Long(sheet, state, Old).Refusal.Should().Be(RestRefusal.None);
        Roll(sheet, state, Old, 10, 5).Refusal.Should().Be(RestRefusal.None);
        Finish(sheet, state).Refusal.Should().Be(RestRefusal.None);

        state.Should().BeEquivalentTo(Before());
    }

    [Fact]
    public void A_step_of_the_now_panel_keeps_the_open_rest_and_the_last_long_rest()
    {
        var state = Open(State(hp: 20));
        state.LastLongRestAt = new DateTime(2026, 12, 22, 0, 0, 0, DateTimeKind.Utc);

        var (next, _) = HeroStateRules.Apply(Sheet(), state, new HeroStep.Damage(3), Dice);

        next.ShortRest.Should().Be(state.ShortRest);
        next.LastLongRestAt.Should().Be(state.LastLongRestAt);
    }
}