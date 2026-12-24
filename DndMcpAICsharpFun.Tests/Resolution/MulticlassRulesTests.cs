using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities.Fields;
using DndMcpAICsharpFun.Features.Resolution;

namespace DndMcpAICsharpFun.Tests.Resolution;

/// <summary>The multiclass rules are read from the class data (real 5etools shapes), never from code tables.</summary>
public sealed class MulticlassRulesTests
{
    private const DndVersion E14 = DndVersion.Edition2014;
    private const DndVersion E24 = DndVersion.Edition2024;

    private static CharacterSheet Sheet(int str = 10, int dex = 10, int con = 10,
        int intel = 10, int wis = 10, int cha = 10) =>
        new()
        {
            Strength = str,
            Dexterity = dex,
            Constitution = con,
            Intelligence = intel,
            Wisdom = wis,
            Charisma = cha
        };

    private static MulticlassRules.PrereqResult Can(string cls, CharacterSheet sheet, DndVersion edition) =>
        MulticlassRules.CanMulticlassInto(cls, sheet, MulticlassFixtures.Rules(edition));

    private static IReadOnlyList<string> Profs(string cls, DndVersion edition) =>
        MulticlassRules.Proficiencies(MulticlassFixtures.Info(cls, edition)!);

    [Fact]
    public void Prerequisites_come_from_the_books_of_the_edition()
    {
        var rows = new (string Class, DndVersion Edition, CharacterSheet Sheet, bool Allowed)[]
        {
            ("Rogue", E14, Sheet(dex: 12), false),
            ("Rogue", E14, Sheet(dex: 13), true),
            ("Fighter", E14, Sheet(str: 13, dex: 8), true),
            ("Fighter", E14, Sheet(str: 8, dex: 13), true),
            ("Fighter", E14, Sheet(str: 8, dex: 8), false),
            ("Paladin", E14, Sheet(str: 13, cha: 12), false),
            ("Paladin", E14, Sheet(str: 13, cha: 13), true),
            ("Ranger", E24, Sheet(dex: 8, wis: 13), false),
            ("Ranger", E24, Sheet(dex: 13, wis: 13), true),
        };

        using var _ = new AssertionScope();
        foreach (var r in rows)
            Can(r.Class, r.Sheet, r.Edition).Allowed.Should().Be(r.Allowed, $"{r.Class} {r.Edition}, row {Array.IndexOf(rows, r)}");

        Can("Rogue", Sheet(dex: 12), E14).Reason.Should().Contain("Dexterity 13");
        MulticlassRules.Requirement(MulticlassFixtures.Info("Fighter", E14)!).Should().Be("Strength 13 or Dexterity 13");
        MulticlassRules.Requirement(MulticlassFixtures.Info("Paladin", E14)!).Should().Be("Strength 13 and Charisma 13");
        MulticlassRules.Requirement(MulticlassFixtures.Info("Ranger", E24)!).Should().Be("Dexterity 13 and Wisdom 13");
    }

    [Fact]
    public void The_current_classes_prerequisites_are_required_too()
    {
        // Both editions (PHB p.163 for 2014).
        var sheet = Sheet(dex: 13, str: 8);
        sheet.Classes = [new ClassLevel { Class = "Barbarian", Level = 3 }];
        var r = Can("Rogue", sheet, E24);
        r.Allowed.Should().BeFalse();
        r.Reason.Should().Contain("Strength 13");
        Can("Rogue", sheet, E14).Allowed.Should().BeFalse();

        sheet.Strength = 12;
        var old = Can("Rogue", sheet, E14);
        old.Allowed.Should().BeFalse();
        old.Reason.Should().Contain("Strength 13").And.Contain("Barbarian");
        sheet.Strength = 13;
        Can("Rogue", sheet, E14).Allowed.Should().BeTrue();

        // A current class without rules is not guessed about.
        var homebrew = Sheet(dex: 13);
        homebrew.Classes = [new ClassLevel { Class = "Homebrew", Level = 2 }];
        MulticlassRules.CanMulticlassInto("Rogue", homebrew,
            n => n == "Rogue" ? MulticlassFixtures.Info("Rogue", E14) : null).Allowed.Should().BeTrue();
    }

    [Fact]
    public void Multiclass_proficiency_subsets_follow_the_source()
    {
        var fighter = Profs("Fighter", E14);
        fighter.Should().Contain(["light armor", "medium armor", "shields", "simple weapons", "martial weapons"]);
        fighter.Should().NotContain("heavy armor");
        fighter.Should().NotContain(p => p.Contains("saving throw"));
        // The 2014 shortswords tag is cleaned and the Druid's shield object is read.
        Profs("Monk", E14).Should().Equal("simple weapons", "shortswords");
        Profs("Druid", E14).Should().Contain(["light armor", "medium armor", "shields"]);
        Profs("Druid", E24).Should().Equal("light armor", "shields");
        Profs("Barbarian", E24).Should().Equal("shields", "martial weapons");
        Profs("Warlock", E24).Should().Equal("light armor");
        Profs("Monk", E24).Should().BeEmpty();
    }

    [Fact]
    public void Ranger_skill_choose_is_a_pick_not_a_fixed_grant()
    {
        var info = MulticlassFixtures.Info("Ranger", E14)!;
        info.Skills.Should().NotBeNull();
        info.Skills!.Count.Should().Be(1);
        info.Skills.From.Should().Contain(["animal handling", "stealth", "survival"]).And.HaveCount(8);
        MulticlassRules.Proficiencies(info).Should().Contain("one skill of your choice");
        info.Tools.Should().BeEmpty();
    }

    [Fact]
    public void Bard_instrument_is_a_tool_pick_and_rogue_thieves_tools_a_fixed_grant()
    {
        foreach (var edition in new[] { E14, E24 })
        {
            var bard = MulticlassFixtures.Info("Bard", edition)!;
            bard.ToolPicks.Should().ContainSingle().Which.Should().Be(new MulticlassRules.ToolPick("musical instrument", 1));
            bard.Tools.Should().BeEmpty();
            MulticlassRules.Proficiencies(bard).Should().Contain("one musical instrument of your choice");

            MulticlassFixtures.Info("Rogue", edition)!.Tools.Should().Equal("thieves' tools");
        }
    }

    [Fact]
    public void A_class_without_the_fields_has_no_rules_and_says_so()
    {
        var empty = new ClassFields(null, null, null, null, null, null, null);
        MulticlassRules.Parse(empty, E14).Should().BeNull();
        MulticlassRules.Parse(null, E14).Should().BeNull();

        var r = MulticlassRules.CanMulticlassInto("Rogue", Sheet(dex: 18), _ => null);
        r.Allowed.Should().BeFalse();
        r.Reason.Should().Be("Multiclass rules for Rogue aren't in the books on file.");
    }

    [Fact]
    public async Task LoadAsync_reads_rules_from_the_class_data()
    {
        var data = new FakeData(("Rogue", E14), ("Wizard", E14));
        var rules = await MulticlassRules.LoadAsync(data, ["Rogue", "Wizard", "Homebrew"], E14, TestContext.Current.CancellationToken);
        rules("Rogue").Should().NotBeNull();
        rules("rogue").Should().NotBeNull();
        rules("Homebrew").Should().BeNull();
        (await MulticlassRules.LoadAsync(null, ["Rogue"], E14, TestContext.Current.CancellationToken))("Rogue").Should().BeNull();
    }

    private sealed class FakeData : DndMcpAICsharpFun.Features.LevelUp.IClassDataSource
    {
        private readonly (string, DndVersion)[] _classes;

        public FakeData(params (string, DndVersion)[] classes) => _classes = classes;

        public Task<DndMcpAICsharpFun.Features.LevelUp.ClassData?> GetClassAsync(string className, DndVersion edition, CancellationToken ct) =>
            Task.FromResult<DndMcpAICsharpFun.Features.LevelUp.ClassData?>(_classes.Contains((className, edition))
                ? new DndMcpAICsharpFun.Features.LevelUp.ClassData(className, edition, MulticlassFixtures.Fields(className, edition)!, [])
                : null);

        public Task<SubclassFields?> GetSubclassAsync(string subclass, DndVersion edition, CancellationToken ct) =>
            Task.FromResult<SubclassFields?>(null);

        public Task<IReadOnlyList<DndMcpAICsharpFun.Features.CharacterAdvice.CitedOption>> OptionsAsync(
            DndMcpAICsharpFun.Features.LevelUp.ChoiceListKind kind, string className, int spellLevel, DndVersion edition, CancellationToken ct) =>
            Task.FromResult<IReadOnlyList<DndMcpAICsharpFun.Features.CharacterAdvice.CitedOption>>([]);
    }

    [Fact]
    public void Every_known_class_has_book_rules_in_5etools()
    {
        MulticlassRules.KnownClassesFor(E14).Should().BeEquivalentTo(new[]
        {
            "Barbarian", "Bard", "Cleric", "Druid", "Fighter", "Monk", "Paladin",
            "Ranger", "Rogue", "Sorcerer", "Warlock", "Wizard", "Artificer",
        });
        MulticlassRules.KnownClassesFor(E24).Should().HaveCount(12).And.NotContain("Artificer");
        foreach (var edition in new[] { E14, E24 })
            foreach (var c in MulticlassRules.KnownClassesFor(edition))
            {
                MulticlassFixtures.Info(c, edition).Should().NotBeNull($"{c} {edition} carries multiclass rules");
                Can(c, new CharacterSheet(), edition).Reason.Should().NotContain("aren't in the books");
            }
    }

    [Fact]
    public void Edition2024_artificer_is_not_in_the_books_so_has_no_rules()
    {
        MulticlassFixtures.Info("Artificer", E24).Should().BeNull();
        MulticlassFixtures.Info("Artificer", E14).Should().NotBeNull();
        var general = CharacterResolutionService.ResolveMulticlassRequirement("Artificer", null);
        general.Value.Should().Contain("aren't in the books on file");
        var withHero = CharacterResolutionService.ResolveMulticlassValidity(Sheet(intel: 15), "Artificer", MulticlassFixtures.Rules(E24));
        withHero.Value.Should().Contain("aren't in the books on file");
    }

}
