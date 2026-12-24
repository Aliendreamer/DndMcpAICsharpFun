using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Campaigns.Rests;
using DndMcpAICsharpFun.Features.Campaigns.State;
using DndMcpAICsharpFun.Features.Resolution;

using Xunit;

using static DndMcpAICsharpFun.Tests.Campaign.UseBuilders;

namespace DndMcpAICsharpFun.Tests.Campaign;

/// <summary>Short forms of the book entries the counter tests need.</summary>
internal static class UseBuilders
{
    public static readonly UsesBack All = new(All: true);
    public static readonly UsesBack None = new();

    public static UseCount Number(int n) => new(Number: n);

    public static UseCount ByLevel(params (int Level, int Uses)[] levels) =>
        new(ByLevel: levels.ToDictionary(l => l.Level, l => l.Uses));

    public static FeatureUse Use(
        string key, string entity, UseCount? count = null, int level = 1, EntityType type = EntityType.Class,
        string? className = null, string? name = null, FeatureUseKind kind = FeatureUseKind.Counter,
        UsesBack? shortRest = null, UsesBack? longRest = null, string? changes = null, string? pool = null,
        string? waitDice = null, int? waitDays = null) =>
        new(new CanonicalFeatureUse(
                key, "id", name ?? key, level, kind, [], count, shortRest, longRest, changes, pool,
                WaitDice: waitDice, WaitDays: waitDays),
            type, entity, className);

    public static CharacterSheet Sheet(params (string Class, int Level, string Subclass)[] classes) => new()
    {
        Strength = 10, Dexterity = 10, Constitution = 10, Intelligence = 10, Wisdom = 10, Charisma = 10,
        MaxHitPoints = 20,
        Classes = classes.Select(c => new ClassLevel { Class = c.Class, Level = c.Level, Subclass = c.Subclass }).ToList(),
    };

    public static HeroBooks Books(params FeatureUse[] uses) =>
        new(new Dictionary<string, int?>(), uses, DndVersion.Edition2014);
}

/// <summary>The counters a sheet and the book list give, and what a step does to them.</summary>
public sealed class FeatureUseRulesTests
{
    private static HeroState State() => new() { HeroId = 1 };

    private static HeroCounter One(CharacterSheet sheet, FeatureUse use, HeroState? state = null) =>
        FeatureUseRules.Read(sheet, state ?? State(), [use]).Counters.Should().ContainSingle().Subject;

    private static (HeroState Next, StepRefusal Refusal) Apply(
        CharacterSheet sheet, HeroState state, HeroStep step, params FeatureUse[] uses) =>
        HeroStateRules.Apply(sheet, state, step, Books(uses));

    [Fact]
    public void A_count_by_ability_is_the_modifier_and_at_least_one()
    {
        (int Wisdom, int Uses)[] rows =
        [
            (16, 3),
            (10, 1),
            (8, 1),
            (0, 1), // a score nobody filled in
        ];
        var use = Use("gloom-stalker.dread-ambusher", "Gloom Stalker", new UseCount(Ability: "wis"), 3,
            EntityType.Subclass, "Ranger");

        using var _ = new AssertionScope();
        foreach (var (wisdom, uses) in rows)
        {
            var sheet = Sheet(("Ranger", 3, "Gloom Stalker"));
            sheet.Wisdom = wisdom;

            One(sheet, use).Max.Should().Be(uses, $"that is the count with Wisdom {wisdom}");
        }
    }

    [Fact]
    public void A_count_by_proficiency_follows_the_heros_level()
    {
        var use = Use("orc.adrenaline-rush", "Orc", new UseCount(Proficiency: 1), type: EntityType.Race);

        using var _ = new AssertionScope();
        foreach (var (level, uses) in new[] { (1, 2), (5, 3), (17, 6) })
        {
            var sheet = Sheet(("Fighter", level, ""));
            sheet.Race = "Orc";

            One(sheet, use).Max.Should().Be(uses, $"that is the count at level {level}");
        }
    }

    [Fact]
    public void A_count_per_level_uses_the_level_of_the_class()
    {
        var use = Use("paladin.lay-on-hands", "Paladin", new UseCount(PerLevel: 5));

        One(Sheet(("Fighter", 3, ""), ("Paladin", 5, "")), use).Max.Should().Be(25);
    }

    [Fact]
    public void Parts_of_a_count_add_up()
    {
        var sheet = Sheet(("Paladin", 1, ""));
        sheet.Charisma = 16;
        var use = Use("paladin.divine-sense", "Paladin", new UseCount(Number: 1, Ability: "cha"));

        One(sheet, use).Max.Should().Be(4);

        sheet.Charisma = 6;
        One(sheet, use).Max.Should().Be(1);
    }

    [Fact]
    public void Rage_goes_from_two_to_three_at_level_three_and_the_used_ones_stay_used()
    {
        var rage = Use("barbarian.rage", "Barbarian", ByLevel((1, 2), (3, 3), (20, -1)));
        var state = State();
        state.UsedFeatures["barbarian.rage"] = new FeatureSpent(2);

        One(Sheet(("Barbarian", 2, "")), rage, state).Should().Match<HeroCounter>(c => c.Left == 0 && c.Max == 2);
        One(Sheet(("Barbarian", 3, "")), rage, state).Should().Match<HeroCounter>(c => c.Left == 1 && c.Max == 3);
    }

    [Fact]
    public void An_unlimited_counter_has_no_maximum_and_nothing_to_spend()
    {
        var rage = Use("barbarian.rage", "Barbarian", ByLevel((1, 2), (20, -1)));
        var sheet = Sheet(("Barbarian", 20, ""));

        One(sheet, rage).Max.Should().BeNull();

        var (next, refusal) = Apply(sheet, State(), new HeroStep.SpendUse("barbarian.rage"), rage);
        refusal.Should().Be(StepRefusal.None);
        next.UsedFeatures.Should().BeEmpty();
    }

    [Fact]
    public void A_feature_of_a_higher_level_or_another_hero_has_no_counter()
    {
        var uses = new[]
        {
            Use("fighter.action-surge", "Fighter", Number(1), 2),
            Use("barbarian.rage", "Barbarian", Number(2)),
            Use("champion.x", "Champion", Number(1), 1, EntityType.Subclass, "Fighter"),
            Use("lucky.luck-points", "Lucky", Number(3), type: EntityType.Feat),
            Use("orc.rush", "Orc", Number(1), type: EntityType.Race),
        };

        var features = FeatureUseRules.Read(Sheet(("Fighter", 1, "Battle Master")), State(), uses);

        features.Counters.Should().BeEmpty();
        features.WithoutCount.Should().BeEmpty();
    }

    [Fact]
    public void A_subclass_counts_only_in_its_own_class_and_at_that_classs_level()
    {
        var use = Use("battle-master.dice", "Battle Master", Number(4), 3, EntityType.Subclass, "Fighter");

        FeatureUseRules.Read(Sheet(("Fighter", 2, "Battle Master"), ("Wizard", 5, "")), State(), [use])
            .Counters.Should().BeEmpty();
        FeatureUseRules.Read(Sheet(("Fighter", 1, ""), ("Wizard", 5, "Battle Master")), State(), [use])
            .Counters.Should().BeEmpty();
        One(Sheet(("Fighter", 3, "battle master ")), use).Max.Should().Be(4);
    }

    [Fact]
    public void Names_typed_by_hand_are_found()
    {
        (string ClassName, string Origin, string Race)[] rows =
        [
            ("wizard ", "", ""),
            ("Wizard", "Dwarf (Hill Dwarf)", ""),
            ("Wizard", "", "Dwarf (Hill Dwarf)"),
            ("Wizard", "", " hill dwarf "),
        ];

        using var _ = new AssertionScope();
        foreach (var (className, origin, race) in rows)
        {
            var sheet = Sheet((className, 3, ""));
            sheet.Race = race;
            if (origin.Length > 0) sheet.Origin = new HeroOrigin { Species = origin };
            var uses = new List<FeatureUse> { Use("wizard.arcane-recovery", "Wizard", Number(1)) };
            if (origin.Length + race.Length > 0) uses.Add(Use("dwarf.stonecunning", "Dwarf", Number(2), type: EntityType.Race));

            FeatureUseRules.Read(sheet, State(), uses).Counters.Should()
                .HaveCount(uses.Count, $"that is what '{className}', '{origin}', '{race}' finds");
        }
    }

    [Fact]
    public void A_subrace_is_found_in_brackets_or_as_typed()
    {
        var drow = Use("dark-elf-drow.darkness", "Dark Elf (Drow)", Number(1), type: EntityType.Subrace);
        var sheet = Sheet(("Wizard", 3, ""));

        sheet.Race = "Elf (Dark Elf (Drow))";
        One(sheet, drow).Source.Should().Be("Dark Elf (Drow)");
        sheet.Race = "Dark Elf (Drow)";
        One(sheet, drow).Max.Should().Be(1);
        sheet.Race = "Half-Elf";
        FeatureUseRules.Read(sheet, State(), [Use("elf.x", "Elf", Number(1), type: EntityType.Race)])
            .Counters.Should().BeEmpty();
    }

    [Fact]
    public void A_feature_of_one_lineage_is_hidden_when_the_sheet_names_another()
    {
        (string Species, bool Shown)[] rows =
        [
            ("Gnome", true),
            ("Forest Gnome", true),
            ("Gnome (Forest Gnome)", true),
            ("Gnome (Forest)", true),
            ("Rock Gnome", false),
            ("Gnome (Rock Gnome)", false),
        ];

        using var _ = new AssertionScope();
        foreach (var (species, shown) in rows)
        {
            var sheet = Sheet(("Wizard", 1, ""));
            sheet.Race = species;
            var use = Use("gnome.speak", "Gnome", Number(2), type: EntityType.Race, name: "Speak with Animals (Forest Gnome)");

            FeatureUseRules.Read(sheet, State(), [use]).Counters.Should()
                .HaveCount(shown ? 1 : 0, $"that is what the species {species} gets");
        }
    }

    [Fact]
    public void A_feat_is_found_among_the_features_with_or_without_its_choice()
    {
        var feat = Use("magic-initiate.spell", "Magic Initiate", Number(1), type: EntityType.Feat);

        using var _ = new AssertionScope();
        foreach (var (feature, description) in new[] { ("Magic Initiate", "Feat"), ("magic initiate (Cleric)", "") })
        {
            var sheet = Sheet(("Wizard", 1, ""));
            sheet.Features = [new CharacterFeature { Name = feature, Description = description }];

            One(sheet, feat).Source.Should().Be("Magic Initiate", $"that is what '{feature}' is");
        }
    }

    private static FeatureUse Repeatable()
    {
        var feat = Use("magic-initiate.spell", "Magic Initiate", Number(1), type: EntityType.Feat);
        return feat with
        {
            Use = feat.Use with { Feature = "Magic Initiate: level 1 spell", LongRest = new UsesBack(All: true), Repeats = true },
        };
    }

    [Fact]
    public void A_feat_that_can_be_taken_once_is_one_counter_however_often_it_is_written()
    {
        var sheet = Sheet(("Wizard", 1, ""));
        sheet.Origin = new HeroOrigin { Species = "Human", OriginFeat = "Magic Initiate (Cleric)" };
        sheet.Features = [new CharacterFeature { Name = "Magic Initiate (Wizard)" }];

        One(sheet, Use("magic-initiate.spell", "Magic Initiate", Number(1), type: EntityType.Feat)).Max.Should().Be(1);
    }

    // The engine writes the origin feat among the features too: that is one taking, not two.
    [Fact]
    public void A_repeatable_feat_has_a_counter_for_each_taking_named_by_its_choice()
    {
        var sheet = Sheet(("Wizard", 4, ""));
        sheet.Origin = new HeroOrigin { Species = "Human", OriginFeat = "Magic Initiate (Cleric)" };
        sheet.Features =
        [
            new CharacterFeature { Name = "Magic Initiate (Cleric)", Description = "Origin feat" },
            new CharacterFeature { Name = "Magic Initiate (Wizard)", Description = "Feat, Wizard 4" },
        ];

        var counters = FeatureUseRules.Read(sheet, State(), [Repeatable()]).Counters;

        counters.Select(c => (c.Key, c.Name, c.Left)).Should().Equal(
            ("magic-initiate.spell", "Magic Initiate (Cleric): level 1 spell", 1),
            ("magic-initiate.spell#2", "Magic Initiate (Wizard): level 1 spell", 1));
    }

    [Fact]
    public void Takings_without_a_choice_on_the_sheet_are_numbered()
    {
        var sheet = Sheet(("Fighter", 6, ""));
        sheet.Features = [new CharacterFeature { Name = "Magic Initiate", Description = "Origin feat" }];
        One(sheet, Repeatable()).Name.Should().Be("Magic Initiate: level 1 spell");

        sheet.Features.Add(new CharacterFeature { Name = "Magic Initiate", Description = "Feat, Fighter 4" });

        FeatureUseRules.Read(sheet, State(), [Repeatable()]).Counters.Select(c => c.Name).Should().Equal(
            "Magic Initiate 1: level 1 spell", "Magic Initiate 2: level 1 spell");
    }

    [Fact]
    public void Each_taking_is_spent_and_rested_on_its_own()
    {
        var sheet = Sheet(("Wizard", 4, ""));
        sheet.Features = [new CharacterFeature { Name = "Magic Initiate (Cleric)" }, new CharacterFeature { Name = "Magic Initiate (Druid)" }];
        IReadOnlyList<FeatureUse> uses = [Repeatable()];
        var books = new HeroBooks(new Dictionary<string, int?>(), uses, DndVersion.Edition2024);

        var (next, refusal) = HeroStateRules.Apply(sheet, State(), new HeroStep.SpendUse("magic-initiate.spell#2"), books);

        refusal.Should().Be(StepRefusal.None);
        FeatureUseRules.Read(sheet, next, uses).Counters.Select(c => c.Left).Should().Equal(1, 0);

        next.CurrentHp = 1;
        var rested = RestRules.Long(sheet, next, books, DndVersion.Edition2024, new LongRestOptions());
        rested.Refusal.Should().Be(RestRefusal.None);
        rested.Gains.Uses.Should().ContainSingle().Which.Name.Should().Be("Magic Initiate (Druid): level 1 spell");
        FeatureUseRules.Read(sheet, rested.Next, uses).Counters.Select(c => c.Left).Should().Equal(1, 1);
    }

    [Fact]
    public void A_species_trait_with_the_name_of_a_feat_is_no_feat()
    {
        var sheet = Sheet(("Wizard", 1, ""));
        sheet.Features = [new CharacterFeature { Name = "Lucky", Description = "Species trait, Halfling" }];

        FeatureUseRules.Read(sheet, State(), [Use("lucky.points", "Lucky", Number(3), type: EntityType.Feat)])
            .Counters.Should().BeEmpty();
    }

    [Fact]
    public void A_shared_pool_is_one_counter_with_the_higher_maximum()
    {
        var uses = new[]
        {
            Use("cleric.channel-divinity", "Cleric", ByLevel((2, 1), (6, 2)), 2, name: "Channel Divinity", pool: "channel-divinity", shortRest: All, longRest: All),
            Use("paladin.channel-divinity", "Paladin", Number(1), 3, name: "Channel Divinity", pool: "channel-divinity", shortRest: All, longRest: All),
        };

        FeatureUseRules.Read(Sheet(("Paladin", 4, ""), ("Cleric", 6, "")), State(), uses).Counters.Should().Equal(
            new HeroCounter("channel-divinity", "Channel Divinity", "Paladin, Cleric", 2, 2, All, All, false));
        // The key is the pool's with one class too, so a second class keeps what is used.
        FeatureUseRules.Read(Sheet(("Paladin", 4, "")), State(), uses).Counters.Single().Key.Should().Be("channel-divinity");
    }

    [Fact]
    public void Without_a_pool_each_class_has_its_own_counter()
    {
        var uses = new[]
        {
            Use("cleric.channel-divinity", "Cleric", Number(2), name: "Channel Divinity"),
            Use("paladin.channel-divinity", "Paladin", Number(2), name: "Channel Divinity"),
        };

        FeatureUseRules.Read(Sheet(("Paladin", 4, ""), ("Cleric", 6, "")), State(), uses)
            .Counters.Select(c => c.Source).Should().Equal("Paladin", "Cleric");
    }

    [Fact]
    public void A_change_works_from_its_own_level()
    {
        var uses = new[]
        {
            Use("bard.inspiration", "Bard", Number(3), longRest: All),
            Use("bard.font", "Bard", level: 5, kind: FeatureUseKind.Change, shortRest: All, changes: "bard.inspiration"),
        };

        using var _ = new AssertionScope();
        foreach (var (level, changed) in new[] { (4, false), (5, true) })
        {
            var counter = FeatureUseRules.Read(Sheet(("Bard", level, "")), State(), uses).Counters.Should().ContainSingle().Subject;

            counter.ShortRest.Should().Be(changed ? All : None, $"that is the short rest at level {level}");
            counter.LongRest.Should().Be(All, $"that is the long rest at level {level}");
        }
    }

    [Fact]
    public void Entries_of_an_unknown_count_are_named_and_the_others_without_a_counter_are_not()
    {
        var uses = new[]
        {
            Use("bard.song", "Bard", kind: FeatureUseKind.ShortRestDie),
            Use("bard.tireless", "Bard", kind: FeatureUseKind.ShortRestExhaustion),
            Use("bard.strange", "Bard", name: "Strange Gift", kind: FeatureUseKind.Unknown),
        };

        var features = FeatureUseRules.Read(Sheet(("Bard", 2, "")), State(), uses);

        features.Counters.Should().BeEmpty();
        features.WithoutCount.Should().Equal("Strange Gift");
    }

    [Fact]
    public void Lay_on_hands_spends_seven_of_twenty_five_at_once_and_no_more_than_there_is()
    {
        var hands = Use("paladin.lay-on-hands", "Paladin", new UseCount(PerLevel: 5));
        var sheet = Sheet(("Paladin", 5, ""));

        var (spent, first) = Apply(sheet, State(), new HeroStep.SpendUse(hands.Use.Key, 7), hands);
        var (same, tooMany) = Apply(sheet, spent, new HeroStep.SpendUse(hands.Use.Key, 19), hands);

        first.Should().Be(StepRefusal.None);
        One(sheet, hands, spent).Left.Should().Be(18);
        tooMany.Should().Be(StepRefusal.NothingLeft);
        same.UsedFeatures.Should().BeEquivalentTo(spent.UsedFeatures);
    }

    [Fact]
    public void Spending_and_giving_back_stop_at_the_ends_and_a_full_counter_has_no_entry()
    {
        var wind = Use("fighter.wind", "Fighter", Number(1));
        var sheet = Sheet(("Fighter", 1, ""));

        var (spent, _) = Apply(sheet, State(), new HeroStep.SpendUse("fighter.wind"), wind);
        Apply(sheet, spent, new HeroStep.SpendUse("fighter.wind"), wind).Refusal.Should().Be(StepRefusal.NothingLeft);
        var (back, refusal) = Apply(sheet, spent, new HeroStep.RestoreUse("fighter.wind", 5), wind);

        refusal.Should().Be(StepRefusal.None);
        back.UsedFeatures.Should().BeEmpty();
        Apply(sheet, back, new HeroStep.RestoreUse("fighter.wind"), wind).Refusal.Should().Be(StepRefusal.AlreadyFull);
        Apply(sheet, back, new HeroStep.SpendUse("fighter.wind", 0), wind).Refusal.Should().Be(StepRefusal.InvalidAmount);
        Apply(sheet, back, new HeroStep.RestoreUse("fighter.wind", -1), wind).Refusal.Should().Be(StepRefusal.InvalidAmount);
        Apply(sheet, back, new HeroStep.SpendUse("no.such"), wind).Refusal.Should().Be(StepRefusal.NothingLeft);
    }

    [Fact]
    public void A_maximum_that_drops_keeps_used_within_it()
    {
        var sense = Use("paladin.sense", "Paladin", new UseCount(Number: 1, Ability: "cha"));
        var sheet = Sheet(("Paladin", 1, ""));
        sheet.Charisma = 8;
        var state = State();
        state.UsedFeatures["paladin.sense"] = new FeatureSpent(4);

        One(sheet, sense, state).Should().Match<HeroCounter>(c => c.Left == 0 && c.Max == 1);
        var (back, _) = Apply(sheet, state, new HeroStep.RestoreUse("paladin.sense"), sense);
        One(sheet, sense, back).Left.Should().Be(1);
    }

    [Fact]
    public void A_wait_in_long_rests_empties_the_counter_once_and_is_given_back_by_hand()
    {
        var uses = new[]
        {
            Use("cleric.intervention", "Cleric", Number(1), 10, longRest: All),
            Use("cleric.greater", "Cleric", level: 20, kind: FeatureUseKind.Change, changes: "cleric.intervention", waitDice: "2d4"),
        };
        var sheet = Sheet(("Cleric", 20, ""));
        FeatureUseRules.Read(sheet, State(), uses).Counters.Single().CanWait.Should().BeTrue();
        FeatureUseRules.Read(Sheet(("Cleric", 19, "")), State(), uses).Counters.Single().CanWait.Should().BeFalse();

        var (waiting, refusal) = Apply(sheet, State(), new HeroStep.StartWait("cleric.intervention", 5), uses);

        refusal.Should().Be(StepRefusal.None);
        FeatureUseRules.Read(sheet, waiting, uses).Counters.Single().Should().Match<HeroCounter>(
            c => c.Left == 0 && c.WaitRests == 5 && c.WaitDays == null && !c.CanWait);
        Apply(sheet, waiting, new HeroStep.StartWait("cleric.intervention", 8), uses).Refusal.Should().Be(StepRefusal.NothingLeft);
        Apply(sheet, waiting, new HeroStep.SpendUse("cleric.intervention"), uses).Refusal.Should().Be(StepRefusal.NothingLeft);
        var (back, _) = Apply(sheet, waiting, new HeroStep.RestoreUse("cleric.intervention"), uses);
        back.UsedFeatures.Should().BeEmpty();
    }

    [Fact]
    public void A_wait_takes_only_what_its_dice_can_roll()
    {
        var use = Use("cleric.intervention", "Cleric", Number(1), waitDice: "2d4");

        foreach (var rests in new[] { 1, 9 })
            Apply(Sheet(("Cleric", 1, "")), State(), new HeroStep.StartWait("cleric.intervention", rests), use)
                .Refusal.Should().Be(StepRefusal.InvalidAmount);
    }

    [Fact]
    public void A_wait_in_days_shows_the_days_and_a_counter_without_a_wait_has_none_to_start()
    {
        var divine = Use("cleric.intervention", "Cleric", Number(1), waitDays: 7);
        var wind = Use("cleric.other", "Cleric", Number(1));
        var sheet = Sheet(("Cleric", 10, ""));

        var (waiting, _) = Apply(sheet, State(), new HeroStep.StartWait("cleric.intervention"), divine);

        One(sheet, divine, waiting).Should().Match<HeroCounter>(c => c.Left == 0 && c.WaitDays == 7 && c.WaitRests == 0);
        Apply(sheet, State(), new HeroStep.StartWait("cleric.other"), wind).Refusal.Should().Be(StepRefusal.NothingLeft);
    }

    [Fact]
    public void Own_counters_are_added_changed_spent_and_removed()
    {
        var sheet = Sheet(("Fighter", 1, ""));
        var (added, refusal) = Apply(sheet, State(), new HeroStep.AddOwnCounter("  Moon Blessing ", 2, None, All));
        refusal.Should().Be(StepRefusal.None);
        var id = added.OwnCounters.Should().ContainSingle().Subject.Id;
        id.Should().NotBeEmpty();

        var (spent, _) = Apply(sheet, added, new HeroStep.SpendUse(id, 2));
        FeatureUseRules.Read(sheet, spent, []).Counters.Should().Equal(
            new HeroCounter(id, "Moon Blessing", "", 0, 2, None, All, true));
        Apply(sheet, spent, new HeroStep.SpendUse(id)).Refusal.Should().Be(StepRefusal.NothingLeft);

        var (changed, _) = Apply(sheet, spent, new HeroStep.ChangeOwnCounter(id, "Sun", 1, All, All));
        changed.OwnCounters.Single().Should().Be(new OwnCounter(id, "Sun", 1, All, All, 1));
        spent.OwnCounters.Single().Name.Should().Be("Moon Blessing", "a step never changes the state it was given");

        var (restored, _) = Apply(sheet, changed, new HeroStep.RestoreUse(id));
        restored.OwnCounters.Single().Used.Should().Be(0);
        var (removed, _) = Apply(sheet, restored, new HeroStep.RemoveOwnCounter(id));
        removed.OwnCounters.Should().BeEmpty();
        Apply(sheet, removed, new HeroStep.RemoveOwnCounter(id)).Refusal.Should().Be(StepRefusal.NothingLeft);
        Apply(sheet, removed, new HeroStep.ChangeOwnCounter(id, "Sun", 1, All, All)).Refusal.Should().Be(StepRefusal.NothingLeft);
    }

    [Fact]
    public void An_own_counter_needs_a_name_and_one_to_99_uses()
    {
        (string Name, int Max, StepRefusal Refusal)[] rows =
        [
            ("", 1, StepRefusal.BadName),
            ("   ", 1, StepRefusal.BadName),
            ("a\u0000b", 1, StepRefusal.BadName),
            ("1234567890123456789012345678901234567890123456789012345678901", 1, StepRefusal.BadName),
            ("123456789012345678901234567890123456789012345678901234567890", 1, StepRefusal.None),
            ("x", 0, StepRefusal.InvalidAmount),
            ("x", 100, StepRefusal.InvalidAmount),
            ("x", 99, StepRefusal.None),
        ];

        using var _ = new AssertionScope();
        foreach (var (name, max, refusal) in rows)
            Apply(Sheet(), State(), new HeroStep.AddOwnCounter(name, max, None, All)).Refusal.Should()
                .Be(refusal, $"that is the answer for '{name}' with {max} uses");

        // What a rest gives back is 0 to 99 too.
        Apply(Sheet(), State(), new HeroStep.AddOwnCounter("x", 1, new(Number: -1), All)).Refusal.Should().Be(StepRefusal.InvalidAmount);
        Apply(Sheet(), State(), new HeroStep.AddOwnCounter("x", 1, None, new(Number: 100))).Refusal.Should().Be(StepRefusal.InvalidAmount);
    }

    [Fact]
    public void The_twenty_first_own_counter_is_refused()
    {
        var state = State();
        for (var i = 0; i < FeatureUseRules.MaxOwnCounters; i++)
            state = Apply(Sheet(), state, new HeroStep.AddOwnCounter($"c{i}", 1, None, All)).Next;

        var (next, refusal) = Apply(Sheet(), state, new HeroStep.AddOwnCounter("one more", 1, None, All));

        refusal.Should().Be(StepRefusal.TooMany);
        next.OwnCounters.Should().HaveCount(20);
        state.OwnCounters.Select(c => c.Id).Should().OnlyHaveUniqueItems();
    }
}
