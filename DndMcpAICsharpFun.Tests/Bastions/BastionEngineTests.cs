using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Bastions;

using Xunit;

namespace DndMcpAICsharpFun.Tests.Bastions;

public sealed class BastionEngineTests
{
    private static readonly BastionRules Rules = new(
        [new SlotRow(5, 2), new SlotRow(9, 4), new SlotRow(13, 5), new SlotRow(17, 6)],
        new Dictionary<FacilitySpace, GpDays>
        {
            [FacilitySpace.Cramped] = new(500, 20), [FacilitySpace.Roomy] = new(1000, 45), [FacilitySpace.Vast] = new(3000, 125),
        },
        [new EnlargeRow(FacilitySpace.Cramped, FacilitySpace.Roomy, 500, 25), new EnlargeRow(FacilitySpace.Roomy, FacilitySpace.Vast, 2000, 80)],
        new Dictionary<string, GpDays>(), []);

    private static FacilityData Special(string name, params Prerequisite[] pre) =>
        new(name, FacilityType.Special, 5, pre, [FacilitySpace.Roomy], 1, [], [], "", "XDMG", 1);

    private static FacilityData Basic(string name, bool multiple = false) =>
        new(name, FacilityType.Basic, 0, [], [FacilitySpace.Cramped, FacilitySpace.Roomy, FacilitySpace.Vast], 0, [], [], "", "XDMG", 1, multiple);

    private static readonly FacilityData ArcaneStudy = Special(
        "Arcane Study", new Prerequisite(PrerequisiteKind.Focus, [FocusKind.Arcane, FocusKind.Tool], false, "Spellcasting focus"));
    private static readonly FacilityData Armory = Special("Armory");
    private static readonly FacilityData Gym = Special("Gym", new Prerequisite(PrerequisiteKind.FightingStyle, [], false, ""));
    private static readonly FacilityData Lab = Special("Laboratory", new Prerequisite(PrerequisiteKind.Expertise, [], false, ""));
    private static readonly FacilityData Garden = Special("Garden", new Prerequisite(PrerequisiteKind.Focus, [FocusKind.Druid], false, ""));
    private static readonly FacilityData Pub = Special("Pub", new Prerequisite(PrerequisiteKind.Focus, [], true, ""));
    private static readonly FacilityData Oddity = Special("Oddity", new Prerequisite(PrerequisiteKind.Other, [], false, "weird"));

    private static readonly IReadOnlyList<FacilityData> All =
        [ArcaneStudy, Armory, Gym, Lab, Garden, Pub, Oddity, Basic("Bedroom"), Basic("Storage"), Basic("Kitchen")];

    private static ContributorFacts Hero(int level, params FocusKind[] foci) =>
        new(1, "Hero", level, new HashSet<FocusKind>(foci), false, false);

    private static BastionLayout Layout(IEnumerable<SpecialPick>? special = null, IEnumerable<BasicPick>? basic = null) =>
        new() { Special = [.. special ?? []], Basic = [.. basic ?? []] };

    private static BastionPlan PlanFor(BastionLayout l, params ContributorFacts[] c) => BastionEngine.Plan(l, c, All, Rules);

    [Theory]
    [InlineData(4, 0)]
    [InlineData(5, 2)]
    [InlineData(8, 2)]
    [InlineData(9, 4)]
    [InlineData(13, 5)]
    [InlineData(17, 6)]
    [InlineData(20, 6)]
    public void Slots_follow_the_acquisition_table(int level, int expected) =>
        PlanFor(Layout(), Hero(level)).Slots.Single().Total.Should().Be(expected);

    [Fact]
    public void Fighter_without_focus_gets_the_arcane_study_reason()
    {
        var plan = PlanFor(Layout(), Hero(5));
        var option = plan.Options.Single(o => o.Facility == "Arcane Study");
        option.Qualifies.Should().BeFalse();
        option.Reason.Should().Contain("spellcasting focus").And.Contain("arcane");
    }

    [Fact]
    public void Wizard_qualifies_for_arcane_study()
    {
        var sheet = new CharacterSheet { Classes = [new ClassLevel { Class = "Wizard", Level = 5 }] };
        var plan = PlanFor(Layout(), ContributorFacts.FromSheet(1, "Merlin", sheet));
        plan.Options.Single(o => o.Facility == "Arcane Study").Qualifies.Should().BeTrue();
        plan.Options.Single(o => o.Facility == "Pub").Qualifies.Should().BeTrue();
        plan.Options.Single(o => o.Facility == "Garden").Qualifies.Should().BeFalse();
    }

    [Fact]
    public void Class_focus_mapping_covers_each_class()
    {
        static ContributorFacts Of(string cls) => ContributorFacts.FromSheet(
            1, "h", new CharacterSheet { Classes = [new ClassLevel { Class = cls, Level = 5 }] });
        Of("Cleric").Foci.Should().BeEquivalentTo([FocusKind.Holy]);
        Of("Ranger").Foci.Should().BeEquivalentTo([FocusKind.Druid]);
        Of("Artificer").Foci.Should().BeEquivalentTo([FocusKind.Tool]);
        Of("Fighter").Foci.Should().BeEmpty();
    }

    [Fact]
    public void Expertise_and_fighting_style_come_from_features_or_ticks()
    {
        var sheet = new CharacterSheet
        {
            Classes = [new ClassLevel { Class = "Rogue", Level = 5 }],
            Features = [new CharacterFeature { Name = "Expertise: Stealth" }, new CharacterFeature { Name = "Unarmored Defense" }],
        };
        var facts = ContributorFacts.FromSheet(1, "r", sheet);
        facts.Expertise.Should().BeTrue();
        facts.FightingStyle.Should().BeTrue();

        var none = PlanFor(Layout(), Hero(5)).Options;
        none.Single(o => o.Facility == "Laboratory").Qualifies.Should().BeFalse();
        none.Single(o => o.Facility == "Gym").Qualifies.Should().BeFalse();

        var ticked = PlanFor(Layout(), ContributorFacts.FromTicks(5, new FocusTicks(Expertise: true, FightingStyle: true))).Options;
        ticked.Single(o => o.Facility == "Laboratory").Qualifies.Should().BeTrue();
        ticked.Single(o => o.Facility == "Gym").Qualifies.Should().BeTrue();
    }

    [Fact]
    public void Same_facility_twice_is_refused()
    {
        var layout = Layout([new SpecialPick("Armory", 1, FacilitySpace.Roomy)]);
        var two = new[] { Hero(5), new ContributorFacts(2, "Second", 5, new HashSet<FocusKind>(), false, false) };
        BastionEngine.CanAdd(layout, two, All, Rules, 2, "Armory").Should().Be("Already in this Bastion");
        BastionEngine.CanAdd(layout, two, All, Rules, 2, "Garden").Should().Contain("spellcasting focus");
        BastionEngine.CanAdd(Layout(), two, All, Rules, 2, "Armory").Should().BeNull();
    }

    [Fact]
    public void Add_refused_when_no_slot_left()
    {
        var layout = Layout([new SpecialPick("Armory", 1, FacilitySpace.Roomy), new SpecialPick("Pub", 1, FacilitySpace.Roomy)]);
        BastionEngine.CanAdd(layout, [Hero(5, FocusKind.Arcane)], All, Rules, 1, "Arcane Study").Should().Contain("slot");
    }

    [Fact]
    public void Hero_now_level_5_with_four_picks_flags_two()
    {
        var layout = Layout([
            new SpecialPick("Armory", 1, FacilitySpace.Roomy), new SpecialPick("Pub", 1, FacilitySpace.Roomy),
            new SpecialPick("Gym", 1, FacilitySpace.Roomy), new SpecialPick("Laboratory", 1, FacilitySpace.Roomy)]);
        var plan = PlanFor(layout, new ContributorFacts(1, "Hero", 5, new HashSet<FocusKind> { FocusKind.Arcane }, true, true));
        plan.Picks.Count(p => p.Unqualified).Should().Be(2);
        plan.Picks.Where(p => p.Unqualified).Select(p => p.Facility).Should().BeEquivalentTo(["Gym", "Laboratory"]);
        plan.Slots.Single().Used.Should().Be(2, "only qualifying picks use a slot");
    }

    [Fact]
    public void Flagged_picks_do_not_use_slots_so_a_free_slot_still_allows_adding()
    {
        // Level 9: 4 slots. Two qualifying picks, two flagged ones (no Fighting Style, no Expertise).
        var layout = Layout([
            new SpecialPick("Armory", 1, FacilitySpace.Roomy), new SpecialPick("Pub", 1, FacilitySpace.Roomy),
            new SpecialPick("Gym", 1, FacilitySpace.Roomy), new SpecialPick("Laboratory", 1, FacilitySpace.Roomy)]);
        var hero = new ContributorFacts(1, "Hero", 9, new HashSet<FocusKind> { FocusKind.Druid }, false, false);

        var plan = PlanFor(layout, hero);
        plan.Slots.Single().Used.Should().Be(2);
        plan.Slots.Single().Total.Should().Be(4);
        plan.Picks.Count(p => p is { Special: true, Unqualified: true }).Should().Be(2);

        BastionEngine.CanAdd(layout, [hero], All, Rules, 1, "Garden").Should().BeNull();
    }

    [Fact]
    public void Pick_failing_prerequisite_is_flagged_and_unlinked_contributor_too()
    {
        var layout = Layout([new SpecialPick("Garden", 1, FacilitySpace.Roomy), new SpecialPick("Armory", 9, FacilitySpace.Roomy)]);
        var plan = PlanFor(layout, Hero(5));
        plan.Picks.Should().OnlyContain(p => p.Unqualified);
    }

    [Fact]
    public void Fun_mode_picks_belong_to_the_null_contributor()
    {
        var layout = Layout([new SpecialPick("Armory", null, FacilitySpace.Roomy)]);
        var plan = PlanFor(layout, ContributorFacts.FromTicks(5, new FocusTicks()));
        plan.Picks.Single().Unqualified.Should().BeFalse();
        plan.Slots.Single().Used.Should().Be(1);
    }

    [Fact]
    public void Two_free_basics_cost_nothing()
    {
        var plan = PlanFor(Layout(basic: [new BasicPick("Bedroom", FacilitySpace.Cramped, true), new BasicPick("Kitchen", FacilitySpace.Roomy, true)]), Hero(5));
        plan.TotalGp.Should().Be(0);
        plan.TotalDays.Should().Be(0);
        plan.GpBreakdown.Should().Be("Free: Bedroom (Cramped), Kitchen (Roomy)");
    }

    [Fact]
    public void Roomy_storage_added_costs_1000_gp_and_45_days()
    {
        var plan = PlanFor(Layout(basic: [new BasicPick("Storage", FacilitySpace.Roomy, false)]), Hero(5));
        plan.TotalGp.Should().Be(1000);
        plan.TotalDays.Should().Be(45);
        plan.GpBreakdown.Should().Be("1,000 GP = Storage (Roomy) 1,000");
        plan.DaysBreakdown.Should().Be("45 days = Storage (Roomy) 45");
    }

    [Fact]
    public void Enlarging_cramped_to_roomy_adds_500_gp_and_25_days_and_breakdown_lists_each_item()
    {
        var plan = PlanFor(Layout(basic: [
            new BasicPick("Storage", FacilitySpace.Roomy, false), new BasicPick("Bedroom", FacilitySpace.Roomy, true, FacilitySpace.Cramped)]), Hero(5));
        plan.TotalGp.Should().Be(1500);
        plan.TotalDays.Should().Be(70);
        plan.GpBreakdown.Should().Be("1,500 GP = Storage (Roomy) 1,000 + Bedroom enlarged Cramped→Roomy 500; free: Bedroom (Cramped)");
        plan.DaysBreakdown.Should().Contain("Bedroom enlarged Cramped→Roomy 25");
    }

    [Fact]
    public void Paid_basic_enlarged_adds_both_prices()
    {
        var plan = PlanFor(Layout(basic: [new BasicPick("Storage", FacilitySpace.Vast, false, FacilitySpace.Cramped)]), Hero(5));
        plan.TotalGp.Should().Be(500 + 500 + 2000);
        plan.TotalDays.Should().Be(20 + 25 + 80);
    }

    [Fact]
    public void Missing_tables_warn_instead_of_throwing()
    {
        var layout = Layout([new SpecialPick("Armory", 1, FacilitySpace.Roomy)], [new BasicPick("Storage", FacilitySpace.Roomy, false)]);
        var plan = BastionEngine.Plan(layout, [Hero(5)], All, BastionRules.Empty);
        plan.Slots.Single().Total.Should().Be(0);
        plan.TotalGp.Should().Be(0);
        plan.Warnings.Should().NotBeEmpty();
    }

    [Fact]
    public void Three_free_basics_warn()
    {
        var plan = PlanFor(Layout(basic: [
            new BasicPick("Bedroom", FacilitySpace.Cramped, true), new BasicPick("Kitchen", FacilitySpace.Roomy, true), new BasicPick("Storage", FacilitySpace.Roomy, true)]), Hero(5));
        plan.Warnings.Should().Contain(w => w.Contains("Only two basic facilities are free"));
    }

    [Fact]
    public void Two_free_cramped_warn_and_cramped_plus_roomy_does_not()
    {
        PlanFor(Layout(basic: [new BasicPick("Bedroom", FacilitySpace.Cramped, true), new BasicPick("Kitchen", FacilitySpace.Cramped, true)]), Hero(5))
            .Warnings.Should().Contain(w => w.Contains("one Cramped and one Roomy"));
        PlanFor(Layout(basic: [new BasicPick("Bedroom", FacilitySpace.Cramped, true), new BasicPick("Kitchen", FacilitySpace.Roomy, true)]), Hero(5))
            .Warnings.Should().BeEmpty();
    }

    [Fact]
    public void CanAddBasic_refuses_a_free_one_that_breaks_the_rule()
    {
        var layout = Layout(basic: [new BasicPick("Bedroom", FacilitySpace.Cramped, true)]);
        BastionEngine.CanAddBasic(layout, All, "Kitchen", FacilitySpace.Cramped, true).Should().NotBeNull();
        BastionEngine.CanAddBasic(layout, All, "Kitchen", FacilitySpace.Roomy, true).Should().BeNull();
        BastionEngine.CanAddBasic(layout, All, "Kitchen", FacilitySpace.Cramped, false).Should().BeNull();
        BastionEngine.CanAddBasic(layout, All, "Bedroom", FacilitySpace.Roomy, false).Should().Be("Already in this Bastion");
    }

    [Fact]
    public void Duplicate_special_pick_is_flagged_on_the_second()
    {
        var layout = Layout([new SpecialPick("Armory", 1, FacilitySpace.Roomy), new SpecialPick("Armory", 1, FacilitySpace.Roomy)]);
        var picks = PlanFor(layout, Hero(9)).Picks;
        picks[0].Unqualified.Should().BeFalse();
        picks[1].Unqualified.Should().BeTrue();
        picks[1].Reason.Should().Be("Already in this Bastion");
    }

    [Fact]
    public void Unqualified_earlier_pick_does_not_use_a_slot()
    {
        var layout = Layout([
            new SpecialPick("Garden", 1, FacilitySpace.Roomy), new SpecialPick("Armory", 1, FacilitySpace.Roomy), new SpecialPick("Pub", 1, FacilitySpace.Roomy)]);
        var picks = PlanFor(layout, Hero(5, FocusKind.Arcane)).Picks;
        picks.Select(p => p.Unqualified).Should().Equal(true, false, false);
    }

    [Fact]
    public void Breakdown_lists_free_basics_beside_paid_ones()
    {
        var plan = PlanFor(Layout(basic: [
            new BasicPick("Bedroom", FacilitySpace.Cramped, true), new BasicPick("Kitchen", FacilitySpace.Roomy, true), new BasicPick("Storage", FacilitySpace.Roomy, false)]), Hero(5));
        plan.GpBreakdown.Should().Be("1,000 GP = Storage (Roomy) 1,000; free: Bedroom (Cramped), Kitchen (Roomy)");
    }

    [Fact]
    public void CanAdd_refuses_below_level_and_unknown_contributor()
    {
        BastionEngine.CanAdd(Layout(), [Hero(4)], All, Rules, 1, "Armory").Should().Contain("level 5");
        BastionEngine.CanAdd(Layout(), [Hero(5)], All, Rules, 99, "Armory").Should().Contain("not part");
    }

    [Fact]
    public void Basic_allow_multiple_can_be_added_twice()
    {
        var multi = new[] { Basic("Workshop", multiple: true) };
        var layout = Layout(basic: [new BasicPick("Workshop", FacilitySpace.Cramped, false)]);
        BastionEngine.CanAdd(layout, [Hero(5)], multi, Rules, null, "Workshop").Should().BeNull();
        BastionEngine.CanAddBasic(layout, multi, "Workshop", FacilitySpace.Cramped, false).Should().BeNull();
    }

    [Fact]
    public void No_slot_table_warning_without_contributors()
    {
        BastionEngine.Plan(Layout(), [], All, BastionRules.Empty).Warnings.Should().BeEmpty();
    }

    [Fact]
    public void Unknown_prerequisite_kind_is_allowed_with_a_warning()
    {
        var plan = PlanFor(Layout([new SpecialPick("Oddity", 1, FacilitySpace.Roomy)]), Hero(5));
        plan.Picks.Single().Unqualified.Should().BeFalse();
        plan.Warnings.Should().ContainSingle(w => w.Contains("kind this page does not know"));
    }
}
