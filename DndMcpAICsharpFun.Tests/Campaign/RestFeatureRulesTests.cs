using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Campaigns.Rests;
using DndMcpAICsharpFun.Features.Campaigns.State;
using DndMcpAICsharpFun.Features.Entities;
using DndMcpAICsharpFun.Features.Resolution;

using Xunit;

using static DndMcpAICsharpFun.Tests.Campaign.UseBuilders;

namespace DndMcpAICsharpFun.Tests.Campaign;

/// <summary>What rests do to counters, the choices of a short rest and the extra die.</summary>
public sealed class RestFeatureRulesTests
{
    private const DndVersion Old = DndVersion.Edition2014;
    private const DndVersion New = DndVersion.Edition2024;

    private static readonly FeatureUse SecondWind =
        Use("fighter.second-wind", "Fighter", Number(2), name: "Second Wind", shortRest: new(Number: 1), longRest: All);

    private static readonly FeatureUse Rage =
        Use("barbarian.rage", "Barbarian", Number(3), name: "Rage", longRest: All);

    private static readonly FeatureUse[] Inspiration =
    [
        Use("bard.bardic-inspiration", "Bard", Number(3), name: "Bardic Inspiration", longRest: All),
        Use("bard.font-of-inspiration", "Bard", level: 5, kind: FeatureUseKind.Change, shortRest: All,
            changes: "bard.bardic-inspiration"),
    ];

    private static readonly FeatureUse Points = Use("sorcerer.sorcery-points", "Sorcerer", new UseCount(PerLevel: 1),
        2, name: "Sorcery Points", longRest: All);

    private static readonly FeatureUse Restoration2014 = Use("sorcerer.sorcerous-restoration", "Sorcerer", level: 20,
        kind: FeatureUseKind.Change, shortRest: new(Number: 4), changes: "sorcerer.sorcery-points");

    private static readonly FeatureUse Restoration2024 = Recovery(
        Use("sorcerer.sorcerous-restoration", "Sorcerer", Number(1), 5, name: "Sorcerous Restoration", longRest: All),
        points: "sorcerer.sorcery-points");

    private static readonly FeatureUse Arcane = Recovery(
        Use("wizard.arcane-recovery", "Wizard", Number(1), name: "Arcane Recovery", longRest: All), slotsUpTo: 5);

    private static readonly FeatureUse Natural = Recovery(
        Use("land.natural-recovery", "Circle of the Land", Number(1), 2, EntityType.Subclass, "Druid",
            "Natural Recovery", longRest: All), slotsUpTo: 5);

    private static readonly FeatureUse Tireless =
        Use("ranger.tireless", "Ranger", level: 10, kind: FeatureUseKind.ShortRestExhaustion);

    private static readonly FeatureUse Song = Die(
        Use("bard.song-of-rest", "Bard", level: 2, name: "Song of Rest", kind: FeatureUseKind.ShortRestDie),
        new() { [2] = 6, [9] = 8, [13] = 10, [17] = 12 });

    private static readonly FeatureUse Meal = Die(
        Use("chef.replenishing-meal", "Chef", name: "Replenishing Meal", kind: FeatureUseKind.ShortRestDie,
            type: EntityType.Feat),
        new() { [1] = 8 });

    private static FeatureUse Recovery(FeatureUse use, int? slotsUpTo = null, string? points = null) =>
        use with { Use = use.Use with { RecoversSlotsUpTo = slotsUpTo, RecoversHalfLevelOf = points } };

    private static FeatureUse Die(FeatureUse use, Dictionary<int, int> die) => use with { Use = use.Use with { Die = die } };

    private static CharacterSheet Caster(int[] slots, params (string Class, int Level, string Subclass)[] classes)
    {
        var sheet = Sheet(classes);
        sheet.SpellSlots = [.. slots, .. new int[9 - slots.Length]];
        return sheet;
    }

    private static HeroState State(params (string Key, int Used)[] used) => new()
    {
        HeroId = 1, CurrentHp = 20, UsedFeatures = used.ToDictionary(u => u.Key, u => new FeatureSpent(u.Used)),
    };

    private static HeroState Open(HeroState state, params RolledHitDie[] rolls)
    {
        state.ShortRest = new OpenShortRest(new DateTime(2026, 12, 24, 10, 0, 0, DateTimeKind.Utc), rolls, null);
        return state;
    }

    private static RestOutcome Short(
        CharacterSheet sheet, HeroState state, ShortRestOptions? options = null, int die = 0, int face = 0,
        DndVersion edition = DndVersion.Edition2024, params FeatureUse[] uses) =>
        RestRules.FinishShort(sheet, Open(state), Books(uses), edition, options ?? new ShortRestOptions(), die, face);

    private static RestOutcome Long(CharacterSheet sheet, HeroState state, params FeatureUse[] uses) =>
        RestRules.Long(sheet, state, Books(uses), New, new LongRestOptions());

    private static int LeftOf(CharacterSheet sheet, HeroState state, string key, params FeatureUse[] uses) =>
        FeatureUseRules.Read(sheet, state, uses).Counters.Single(c => c.Key == key).Left;

    private static ShortRestOptions Slots(string key, params (int Level, int Number)[] slots) => new(
        new Dictionary<string, IReadOnlyDictionary<int, int>> { [key] = slots.ToDictionary(s => s.Level, s => s.Number) });

    private static ShortRestOptions PointsOf(params string[] keys) => new(Points: keys);

    [Fact]
    public void A_short_rest_gives_second_wind_one_use_and_a_long_rest_all()
    {
        var sheet = Sheet(("Fighter", 5, ""));
        var state = State(("fighter.second-wind", 2));

        var shortRest = Short(sheet, state, uses: SecondWind);
        var longRest = Long(sheet, State(("fighter.second-wind", 2)), SecondWind);

        shortRest.Gains.Uses.Should().Equal(new CounterBack("fighter.second-wind", "Second Wind", 1));
        LeftOf(sheet, shortRest.Next, "fighter.second-wind", SecondWind).Should().Be(1);
        shortRest.Gains.Nothing.Should().BeFalse();
        longRest.Gains.Uses.Should().Equal(new CounterBack("fighter.second-wind", "Second Wind", 2));
        longRest.Next.UsedFeatures.Should().BeEmpty();
    }

    [Fact]
    public void Font_of_inspiration_gives_bardic_inspiration_back_from_level_5()
    {
        using var _ = new AssertionScope();
        foreach (var (level, back) in new[] { (5, 3), (4, 0) })
        {
            var outcome = Short(Sheet(("Bard", level, "")), State(("bard.bardic-inspiration", 3)), uses: Inspiration);

            outcome.Gains.Uses.Sum(u => u.Back).Should().Be(back, $"that is what level {level} gets back");
        }
    }

    [Fact]
    public void Sorcerous_restoration_of_2014_gives_4_points_on_a_short_rest()
    {
        var sheet = Sheet(("Sorcerer", 20, ""));

        var outcome = Short(sheet, State(("sorcerer.sorcery-points", 10)), edition: Old, uses: [Points, Restoration2014]);

        outcome.Gains.Uses.Should().Equal(new CounterBack("sorcerer.sorcery-points", "Sorcery Points", 4));
        outcome.Next.UsedFeatures["sorcerer.sorcery-points"].Used.Should().Be(6);
    }

    [Fact]
    public void Sorcerous_restoration_of_2024_gives_half_the_level_when_chosen_and_is_then_used()
    {
        (int Spent, int Back)[] rows =
        [
            (10, 3), // half of level 7, rounded down
            (2, 2), // never above what is spent
        ];
        var sheet = Sheet(("Sorcerer", 7, ""));
        var books = Books(Points, Restoration2024);

        using var _ = new AssertionScope();
        foreach (var (spent, back) in rows)
        {
            var row = $"with {spent} spent";
            var state = State(("sorcerer.sorcery-points", spent));

            RestRules.PointChoices(sheet, state, books).Should().Equal(
                [new PointChoice("sorcerer.sorcerous-restoration", "Sorcerous Restoration", "Sorcery Points", back)],
                $"that is the offer {row}");
            var outcome = Short(sheet, state, PointsOf("sorcerer.sorcerous-restoration"), uses: [Points, Restoration2024]);

            outcome.Gains.Uses.Should().Equal(
                [new CounterBack("sorcerer.sorcery-points", "Sorcery Points", back)], $"those come back {row}");
            outcome.Next.UsedFeatures["sorcerer.sorcerous-restoration"].Used.Should().Be(1, $"it is then used {row}");
            RestRules.PointChoices(sheet, State(("sorcerer.sorcery-points", spent), ("sorcerer.sorcerous-restoration", 1)),
                books).Should().BeEmpty($"it is not offered twice {row}");
        }
    }

    [Fact]
    public void Points_are_not_offered_or_taken_when_none_are_spent_and_left_alone_when_not_chosen()
    {
        var sheet = Sheet(("Sorcerer", 7, ""));
        RestRules.PointChoices(sheet, State(), Books(Points, Restoration2024)).Should().BeEmpty();

        var nothing = Short(sheet, State(), PointsOf("sorcerer.sorcerous-restoration"), uses: [Points, Restoration2024]);
        var unchosen = Short(sheet, State(("sorcerer.sorcery-points", 4)), uses: [Points, Restoration2024]);

        nothing.Refusal.Should().Be(RestRefusal.WrongSlots);
        unchosen.Next.UsedFeatures.Should().ContainSingle();
        unchosen.Gains.Uses.Should().BeEmpty();
    }

    /// <summary>A level 6 wizard: levels 4 3 3, one first, two second and all third used; three levels come back.</summary>
    private static CharacterSheet Wizard() => Caster([4, 3, 3, 1, 1, 1], ("Wizard", 6, ""));

    private static HeroState Used()
    {
        var state = State();
        state.UsedSlots = [1, 2, 3, 0, 0, 1, 0, 0, 0];
        return state;
    }

    [Fact]
    public void Arcane_recovery_gives_chosen_slots_back_and_is_used()
    {
        RestRules.SlotChoices(Wizard(), Used(), Books(Arcane)).Should().Equal(
            new SlotChoice("wizard.arcane-recovery", "Arcane Recovery", 3, 5));

        var outcome = Short(Wizard(), Used(), Slots("wizard.arcane-recovery", (1, 1), (2, 1)), uses: Arcane);

        outcome.Refusal.Should().Be(RestRefusal.None);
        outcome.Next.UsedSlots.Should().Equal(0, 1, 3, 0, 0, 1, 0, 0, 0);
        outcome.Next.UsedFeatures["wizard.arcane-recovery"].Used.Should().Be(1);
        outcome.Gains.Slots.Should().Equal(new SlotsLeft(1, 1, 4), new SlotsLeft(2, 1, 3));
        outcome.Gains.Uses.Should().BeEmpty();
    }

    [Fact]
    public void A_wrong_slot_choice_is_refused_and_changes_nothing()
    {
        (int Level, int Number)[] rows =
        [
            (2, 2),  // four levels together
            (6, 1),  // level 6
            (1, 2),  // more than used
            (4, 1),  // none used
            (1, -1),
            (0, 1),
            (10, 1),
        ];

        using var _ = new AssertionScope();
        foreach (var (level, number) in rows)
        {
            var row = $"for {number} of level {level}";
            var sheet = level == 6 ? Caster([4, 3, 3, 1, 1, 1], ("Wizard", 11, "")) : Wizard();

            var outcome = Short(sheet, Used(), Slots("wizard.arcane-recovery", (level, number)), uses: Arcane);

            outcome.Refusal.Should().Be(RestRefusal.WrongSlots, $"that is the answer {row}");
            outcome.Next.UsedSlots.Should().Equal([1, 2, 3, 0, 0, 1, 0, 0, 0], $"no slot comes back {row}");
            outcome.Next.UsedFeatures.Should().BeEmpty($"the recovery stays unused {row}");
            outcome.Next.ShortRest.Should().NotBeNull($"the rest stays open {row}");
            outcome.Gains.Nothing.Should().BeTrue($"nothing is gained {row}");
        }
    }

    [Fact]
    public void A_used_or_unknown_recovery_is_neither_offered_nor_taken()
    {
        var spent = Used();
        spent.UsedFeatures["wizard.arcane-recovery"] = new FeatureSpent(1);

        RestRules.SlotChoices(Wizard(), spent, Books(Arcane)).Should().BeEmpty();
        RestRules.SlotChoices(Wizard(), State(), Books(Arcane)).Should().BeEmpty();
        Short(Wizard(), spent, Slots("wizard.arcane-recovery", (1, 1)), uses: Arcane).Refusal
            .Should().Be(RestRefusal.WrongSlots);
        Short(Wizard(), Used(), Slots("nobody.recovery", (1, 1)), uses: Arcane).Refusal
            .Should().Be(RestRefusal.WrongSlots);
    }

    [Fact]
    public void A_recovery_counts_its_own_class_level_rounded_up_and_never_pact_slots()
    {
        var sheet = Caster([4, 3, 2], ("Wizard", 3, ""), ("Druid", 5, "Circle of the Land"));
        var state = State();
        state.UsedSlots = [2, 0, 0, 0, 0, 0, 0, 0, 0];

        RestRules.SlotChoices(sheet, state, Books(Arcane, Natural)).Should().BeEquivalentTo(
        [
            new SlotChoice("wizard.arcane-recovery", "Arcane Recovery", 2, 5),
            new SlotChoice("land.natural-recovery", "Natural Recovery", 3, 5),
        ]);

        var warlock = Caster([0, 0, 2], ("Wizard", 1, ""), ("Warlock", 5, ""));
        var pact = State();
        pact.UsedPactSlots = 2;
        RestRules.SlotChoices(warlock, pact, Books(Arcane)).Should().BeEmpty();
    }

    [Fact]
    public void Two_recoveries_cannot_give_one_used_slot_back_twice()
    {
        var sheet = Caster([4, 3, 2], ("Wizard", 3, ""), ("Druid", 5, "Circle of the Land"));
        var state = State();
        state.UsedSlots = [1, 0, 0, 0, 0, 0, 0, 0, 0];
        var one = new Dictionary<int, int> { [1] = 1 };
        var both = new ShortRestOptions(new Dictionary<string, IReadOnlyDictionary<int, int>>
        {
            ["wizard.arcane-recovery"] = one, ["land.natural-recovery"] = one,
        });

        Short(sheet, state, both, uses: [Arcane, Natural]).Refusal.Should().Be(RestRefusal.WrongSlots);
    }

    [Fact]
    public void Tireless_lowers_exhaustion_by_one_on_a_short_rest_from_its_level()
    {
        var tired = State();
        tired.Exhaustion = 2;

        var outcome = Short(Sheet(("Ranger", 10, "")), tired, uses: Tireless);

        outcome.Next.Exhaustion.Should().Be(1);
        outcome.Gains.Exhaustion.Should().Be(1);
        Short(Sheet(("Ranger", 9, "")), tired, uses: Tireless).Next.Exhaustion.Should().Be(2);
        Short(Sheet(("Ranger", 10, "")), State(), uses: Tireless).Gains.Exhaustion.Should().Be(0);
    }

    [Fact]
    public void The_extra_die_needs_a_rolled_hit_die_and_never_passes_the_maximum()
    {
        var sheet = Sheet(("Fighter", 5, ""));
        var tick = new ShortRestOptions(ExtraDie: true);
        var roll = new RolledHitDie(10, 5, 5);
        var hurt = State();
        hurt.CurrentHp = 10;

        var rolled = RestRules.FinishShort(sheet, Open(hurt, roll), Books(), Old, tick, 6, 4);
        var none = RestRules.FinishShort(sheet, Open(hurt), Books(), Old, tick, 6, 4);
        var unticked = RestRules.FinishShort(sheet, Open(hurt, roll), Books(), Old, new ShortRestOptions(), 6, 4);
        hurt.CurrentHp = 19;
        var nearly = RestRules.FinishShort(sheet, Open(hurt, roll), Books(), Old, tick, 6, 4);

        (rolled.Gains.ExtraHp, rolled.Gains.Hp, rolled.Next.CurrentHp).Should().Be((4, 5, 14));
        (none.Gains.ExtraHp, none.Next.CurrentHp).Should().Be((0, 10));
        unticked.Gains.ExtraHp.Should().Be(0);
        (nearly.Gains.ExtraHp, nearly.Next.CurrentHp).Should().Be((1, 20));
        RestLine.From(rolled.Gains).Hp.Should().Be(9);
    }

    [Fact]
    public void The_extra_die_is_the_largest_of_the_partys()
    {
        var bard = Sheet(("Bard", 9, ""));
        var chef = Sheet(("Fighter", 1, ""));
        chef.Features = [new CharacterFeature { Name = "Chef" }];

        RestRules.ExtraDie([Sheet(("Bard", 2, "")), bard], [Song, Meal]).Should().Be(new ExtraDieChoice("Song of Rest", 8));
        RestRules.ExtraDie([Sheet(("Bard", 2, "")), chef], [Song, Meal])
            .Should().Be(new ExtraDieChoice("Replenishing Meal", 8));
        RestRules.ExtraDie([Sheet(("Bard", 1, ""))], [Song, Meal]).Should().BeNull();
    }

    [Fact]
    public void A_waiting_counter_counts_one_long_rest_down_and_is_full_at_zero()
    {
        var sheet = Sheet(("Barbarian", 3, ""));
        var state = State();
        state.UsedFeatures["barbarian.rage"] = new FeatureSpent(3, WaitRests: 2);

        var shortRest = Short(sheet, state, uses: Rage);
        state.ShortRest = null;
        var first = Long(sheet, state, Rage);
        var second = Long(sheet, first.Next, Rage);

        shortRest.Next.UsedFeatures["barbarian.rage"].WaitRests.Should().Be(2);
        first.Gains.Uses.Should().BeEmpty();
        first.Next.UsedFeatures["barbarian.rage"].Should().Be(new FeatureSpent(3, WaitRests: 1));
        second.Gains.Uses.Should().Equal(new CounterBack("barbarian.rage", "Rage", 3));
        second.Next.UsedFeatures.Should().BeEmpty();
    }

    [Fact]
    public void A_long_rest_also_rests_what_was_spent_of_a_counter_the_hero_lacks_now_but_ends_no_wait()
    {
        var state = State();
        state.UsedFeatures["bard.bardic-inspiration"] = new FeatureSpent(2);
        state.UsedFeatures["cleric.divine-intervention"] = new FeatureSpent(1, WaitDays: true);
        state.UsedFeatures["cleric.other"] = new FeatureSpent(1, WaitRests: 3);

        var outcome = Long(Sheet(("Barbarian", 3, "")), state, Rage);

        outcome.Next.UsedFeatures.Keys.Should().BeEquivalentTo("cleric.divine-intervention", "cleric.other");
        outcome.Gains.Uses.Should().BeEmpty();
    }

    [Fact]
    public void A_counter_waiting_days_is_not_given_back_by_a_rest()
    {
        var use = Use("cleric.divine-intervention", "Cleric", Number(1), longRest: All, waitDays: 7);
        var sheet = Sheet(("Cleric", 10, ""));
        var state = State();
        state.UsedFeatures["cleric.divine-intervention"] = new FeatureSpent(1, WaitDays: true);

        var outcome = Long(sheet, state, use);

        outcome.Gains.Uses.Should().BeEmpty();
        outcome.Next.UsedFeatures["cleric.divine-intervention"].WaitDays.Should().BeTrue();
    }

    [Fact]
    public void Own_counters_follow_their_own_rule_and_unlimited_ones_give_nothing()
    {
        var endless = Use("barbarian.rage", "Barbarian", ByLevel((1, FeatureUseColumns.Unlimited)), longRest: All);
        var sheet = Sheet(("Barbarian", 20, ""));
        var state = State(("barbarian.rage", 2));
        state.OwnCounters = [new OwnCounter("o1", "Moon Blessing", 3, new(Number: 1), new(), 3)];

        var shortRest = Short(sheet, state, uses: endless);
        state.ShortRest = null;
        var longRest = Long(sheet, state, endless);

        shortRest.Gains.Uses.Should().Equal(new CounterBack("o1", "Moon Blessing", 1));
        shortRest.Next.OwnCounters.Single().Used.Should().Be(2);
        longRest.Gains.Uses.Should().BeEmpty();
        longRest.Next.OwnCounters.Single().Used.Should().Be(3);
    }
}
