using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Bastions;

using Xunit;

namespace DndMcpAICsharpFun.Tests.Bastions;

public sealed class BastionEngineTests
{
    private static readonly BastionRules Rules = new(
        [new SlotRow(5, 2), new SlotRow(9, 4), new SlotRow(13, 5), new SlotRow(17, 6)],
        new Dictionary<string, GpDays>
        {
            ["Cramped"] = new(500, 20), ["Roomy"] = new(1000, 45), ["Vast"] = new(3000, 125),
        },
        [new EnlargeRow("Cramped", "Roomy", 500, 25), new EnlargeRow("Roomy", "Vast", 2000, 80)],
        new Dictionary<string, GpDays>(), []);

    private static FacilityData Special(string name, params Prerequisite[] pre) =>
        new(name, "special", 5, pre, ["Roomy"], 1, [], [], "", "XDMG", 1);

    private static FacilityData Basic(string name, bool multiple = false) =>
        new(name, "basic", 0, [], ["Cramped", "Roomy", "Vast"], 0, [], [], "", "XDMG", 1, multiple);

    private static readonly FacilityData ArcaneStudy = Special(
        "Arcane Study", new Prerequisite("focus", ["arcane", "tool"], "Spellcasting focus"));
    private static readonly FacilityData Armory = Special("Armory");
    private static readonly FacilityData Gym = Special("Gym", new Prerequisite("fightingStyle", [], ""));
    private static readonly FacilityData Lab = Special("Laboratory", new Prerequisite("expertise", [], ""));
    private static readonly FacilityData Garden = Special("Garden", new Prerequisite("focus", ["druid"], ""));
    private static readonly FacilityData Pub = Special("Pub", new Prerequisite("focus", ["any"], ""));
    private static readonly FacilityData Oddity = Special("Oddity", new Prerequisite("other", [], "weird"));

    private static readonly IReadOnlyList<FacilityData> All =
        [ArcaneStudy, Armory, Gym, Lab, Garden, Pub, Oddity, Basic("Bedroom"), Basic("Storage"), Basic("Kitchen")];

    private static ContributorFacts Hero(int level, params string[] foci) =>
        new(1, "Hero", level, new HashSet<string>(foci), false, false);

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
        Of("Cleric").Foci.Should().BeEquivalentTo(["holy"]);
        Of("Ranger").Foci.Should().BeEquivalentTo(["druid"]);
        Of("Artificer").Foci.Should().BeEquivalentTo(["tool"]);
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
        var layout = Layout([new SpecialPick("Armory", 1, "Roomy")]);
        var two = new[] { Hero(5), new ContributorFacts(2, "Second", 5, new HashSet<string>(), false, false) };
        BastionEngine.CanAdd(layout, two, All, Rules, 2, "Armory").Should().Be("Already in this Bastion");
        BastionEngine.CanAdd(layout, two, All, Rules, 2, "Garden").Should().Contain("spellcasting focus");
        BastionEngine.CanAdd(Layout(), two, All, Rules, 2, "Armory").Should().BeNull();
    }

    [Fact]
    public void Add_refused_when_no_slot_left()
    {
        var layout = Layout([new SpecialPick("Armory", 1, "Roomy"), new SpecialPick("Pub", 1, "Roomy")]);
        BastionEngine.CanAdd(layout, [Hero(5, "arcane")], All, Rules, 1, "Arcane Study").Should().Contain("slot");
    }

    [Fact]
    public void Hero_now_level_5_with_four_picks_flags_two()
    {
        var layout = Layout([
            new SpecialPick("Armory", 1, "Roomy"), new SpecialPick("Pub", 1, "Roomy"),
            new SpecialPick("Gym", 1, "Roomy"), new SpecialPick("Laboratory", 1, "Roomy")]);
        var plan = PlanFor(layout, new ContributorFacts(1, "Hero", 5, new HashSet<string> { "arcane" }, true, true));
        plan.Picks.Count(p => p.Unqualified).Should().Be(2);
        plan.Picks.Where(p => p.Unqualified).Select(p => p.Facility).Should().BeEquivalentTo(["Gym", "Laboratory"]);
        plan.Slots.Single().Used.Should().Be(4);
    }

    [Fact]
    public void Pick_failing_prerequisite_is_flagged_and_unlinked_contributor_too()
    {
        var layout = Layout([new SpecialPick("Garden", 1, "Roomy"), new SpecialPick("Armory", 9, "Roomy")]);
        var plan = PlanFor(layout, Hero(5));
        plan.Picks.Should().OnlyContain(p => p.Unqualified);
    }

    [Fact]
    public void Fun_mode_picks_belong_to_the_null_contributor()
    {
        var layout = Layout([new SpecialPick("Armory", null, "Roomy")]);
        var plan = PlanFor(layout, ContributorFacts.FromTicks(5, new FocusTicks()));
        plan.Picks.Single().Unqualified.Should().BeFalse();
        plan.Slots.Single().Used.Should().Be(1);
    }

    [Fact]
    public void Two_free_basics_cost_nothing()
    {
        var plan = PlanFor(Layout(basic: [new BasicPick("Bedroom", "Cramped", true), new BasicPick("Kitchen", "Roomy", true)]), Hero(5));
        plan.TotalGp.Should().Be(0);
        plan.TotalDays.Should().Be(0);
        plan.GpBreakdown.Should().Be("Free: Bedroom (Cramped), Kitchen (Roomy)");
    }

    [Fact]
    public void Roomy_storage_added_costs_1000_gp_and_45_days()
    {
        var plan = PlanFor(Layout(basic: [new BasicPick("Storage", "Roomy", false)]), Hero(5));
        plan.TotalGp.Should().Be(1000);
        plan.TotalDays.Should().Be(45);
        plan.GpBreakdown.Should().Be("1,000 GP = Storage (Roomy) 1,000");
        plan.DaysBreakdown.Should().Be("45 days = Storage (Roomy) 45");
    }

    [Fact]
    public void Enlarging_cramped_to_roomy_adds_500_gp_and_25_days_and_breakdown_lists_each_item()
    {
        var plan = PlanFor(Layout(basic: [
            new BasicPick("Storage", "Roomy", false), new BasicPick("Bedroom", "Roomy", true, "Cramped")]), Hero(5));
        plan.TotalGp.Should().Be(1500);
        plan.TotalDays.Should().Be(70);
        plan.GpBreakdown.Should().Be("1,500 GP = Storage (Roomy) 1,000 + Bedroom enlarged Cramped→Roomy 500");
        plan.DaysBreakdown.Should().Contain("Bedroom enlarged Cramped→Roomy 25");
    }

    [Fact]
    public void Paid_basic_enlarged_adds_both_prices()
    {
        var plan = PlanFor(Layout(basic: [new BasicPick("Storage", "Vast", false, "Cramped")]), Hero(5));
        plan.TotalGp.Should().Be(500 + 500 + 2000);
        plan.TotalDays.Should().Be(20 + 25 + 80);
    }

    [Fact]
    public void Missing_tables_warn_instead_of_throwing()
    {
        var layout = Layout([new SpecialPick("Armory", 1, "Roomy")], [new BasicPick("Storage", "Roomy", false)]);
        var plan = BastionEngine.Plan(layout, [Hero(5)], All, BastionRules.Empty);
        plan.Slots.Single().Total.Should().Be(0);
        plan.TotalGp.Should().Be(0);
        plan.Warnings.Should().NotBeEmpty();
    }

    [Fact]
    public void Unknown_prerequisite_kind_is_allowed_with_a_warning()
    {
        var plan = PlanFor(Layout([new SpecialPick("Oddity", 1, "Roomy")]), Hero(5));
        plan.Picks.Single().Unqualified.Should().BeFalse();
        plan.Warnings.Should().ContainSingle(w => w.Contains("unknown kind"));
    }
}
