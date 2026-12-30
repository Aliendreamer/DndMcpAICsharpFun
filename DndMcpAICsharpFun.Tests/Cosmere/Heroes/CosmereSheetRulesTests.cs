using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Cosmere.Heroes;

using static DndMcpAICsharpFun.Tests.Cosmere.Heroes.MadeUpRulebook;

namespace DndMcpAICsharpFun.Tests.Cosmere.Heroes;

public sealed class CosmereSheetRulesTests
{
    private static int? Number(CosmereSheet sheet, CosmereNumber number) =>
        CosmereSheetRules.Work(sheet, Book).Numbers.TryGetValue(number, out var worked) ? worked.Amount : null;

    [Fact]
    public void Numbers_follow_the_book_from_attributes_level_talents_and_form()
    {
        using var scope = new AssertionScope();
        static void Is(string what, CosmereSheet sheet, CosmereNumber number, int? expected) => Number(sheet, number).Should().Be(expected, what);

        Is("two attributes on a base", Hero(), CosmereNumber.PhysicalDefense, 11);
        Is("health at level 1", Hero(), CosmereNumber.Health, 9);
        Is("Strength counts again where the table says so", Hero(3), CosmereNumber.Health, 18);
        Is("the last row holds for later levels", Hero(6), CosmereNumber.Health, 21);
        Is("a bonus per level counts for all levels", Hero(3, Sturdy), CosmereNumber.Health, 24);
        Is("a bonus per tier", Hero(3, Calm), CosmereNumber.Focus, 7);
        Is("no access, no Investiture", Hero(), CosmereNumber.Investiture, 0);
        Is("the higher of two attributes", Hero(1, Glow), CosmereNumber.Investiture, 4);
        Is("a row of a table with a bonus", Hero(1, Sturdy), CosmereNumber.Movement, 15);
        Is("a row in words has no number", Hero(), CosmereNumber.Senses, null);
        Is("a form's Strength counts for the health of every level", Hero(3) with { Form = BarkForm }, CosmereNumber.Health, 20);
        Is("what holds only at times is not counted", Hero(1, Guarded), CosmereNumber.PhysicalDefense, 11);
        Is("a change by hand stays a difference",
            Hero(3) with { Adjustments = new Dictionary<CosmereNumber, int> { [CosmereNumber.Health] = -4 } }, CosmereNumber.Health, 14);

        CosmereSheetRules.Work(Hero(1, Guarded), Book).Reminders.Should().Equal("Behind a wall you are safer.");
        CosmereSheetRules.Work(Hero(), Book).Numbers[CosmereNumber.Senses].Text.Should().Be("Sees everything");
        CosmereSheetRules.Work(Hero(1, Sturdy), Book).Numbers[CosmereNumber.Movement].Text.Should().Be("15 paces");
    }

    [Fact]
    public void A_forms_deflect_and_armour_do_not_add_up()
    {
        static CosmereSheet Wearing(string? form, params string[] armour) => Hero() with
        {
            Form = form,
            Equipment = [.. armour.Select(a => new CosmereItem(a, Worn: true, RecordId: a))],
        };

        using var scope = new AssertionScope();
        Number(Wearing(null), CosmereNumber.Deflect).Should().Be(0);
        Number(Wearing(null, LeatherCoat), CosmereNumber.Deflect).Should().Be(1);
        Number(Wearing(BarkForm, LeatherCoat), CosmereNumber.Deflect).Should().Be(2);
        Number(Wearing(BarkForm, PlateCoat), CosmereNumber.Deflect).Should().Be(3);
        Number(Hero() with { Equipment = [new(PlateCoat, RecordId: PlateCoat)] }, CosmereNumber.Deflect).Should().Be(0, "it is carried, not worn");
    }

    [Fact]
    public void Skills_count_bought_studied_and_gained_ranks()
    {
        var studied = CosmereSheetRules.Work(
            Hero(1, Learned, Glow) with { StudiedSkills = ["Riddles"], StudiedExpertises = [new(ExpertiseKind.Cultural, "Islands")] }, Book);
        var spoken = CosmereSheetRules.Work(
            Hero(1, Glow) with { Ideals = 1, StudiedSkills = ["Riddles"], SkillRanks = new Dictionary<string, int> { ["Glowing"] = 1 } }, Book);

        using var scope = new AssertionScope();
        studied.Skills.Should().BeEquivalentTo(
            [new WorkedSkill("Climbing", CosmereAttribute.Strength, 2, 4, 2), new WorkedSkill("Riddles", CosmereAttribute.Intellect, 1, 2, 0)]);
        studied.Expertises.Should().BeEquivalentTo(
            [new CosmereExpertise(ExpertiseKind.Utility, "Kites"), new CosmereExpertise(ExpertiseKind.Cultural, "Islands")]);
        spoken.Skills.Should().BeEquivalentTo(
        [
            new WorkedSkill("Climbing", CosmereAttribute.Strength, 0, 2, 0),
            new WorkedSkill("Riddles", CosmereAttribute.Intellect, 0, 1, 0), // nothing lets this hero study it any more
            new WorkedSkill("Glowing", CosmereAttribute.Presence, 2, 2, 2),
        ]);
    }
}