using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.CharacterAdvice;
using DndMcpAICsharpFun.Features.LevelUp;
using DndMcpAICsharpFun.Features.LevelUp.Advice;

using Xunit;

namespace DndMcpAICsharpFun.Tests.LevelUp;

/// <summary>When a row of the picks from the chat still counts, and when it is saved without asking.</summary>
public sealed class LevelAdviceRowsTests
{
    private static AdvisedLevel Row(
        int level, string cls, int classLevel, string picks = "", string open = "", string? blocked = null) => new(
        level, cls, classLevel,
        picks.Split(';', StringSplitOptions.RemoveEmptyEntries).Select(p => p.Split('=')).ToDictionary(p => p[0], p => p[1]),
        [], open.Length > 0 ? [open] : [], blocked);

    /// <summary>A sheet with these classes taken in this order, one level each.</summary>
    private static CharacterSheet Sheet(params string[] classes)
    {
        var sheet = new CharacterSheet();
        foreach (var (cls, i) in classes.Select((c, i) => (c, i)))
        {
            var classLevel = classes.Take(i + 1).Count(c => c == cls);
            sheet.LevelHistory.Add(new LevelStep { Level = i + 1, Class = cls, ClassLevel = classLevel });
            sheet.Classes.RemoveAll(c => c.Class == cls);
            sheet.Classes.Add(new ClassLevel { Class = cls, Level = classLevel });
        }
        return sheet;
    }

    [Fact]
    public void A_row_counts_only_while_the_hero_is_as_the_row_expects_it()
    {
        AdvisedLevel[] rows = [Row(3, "Fighter", 3), Row(4, "Fighter", 4), Row(5, "Cleric", 1)];

        using var _ = new AssertionScope();
        foreach (var (why, list, sheet, left, dropped) in new (string, AdvisedLevel[], CharacterSheet, string, bool)[]
                 {
                     ("nothing taken", rows, Sheet("Fighter", "Fighter"), "3,4,5", false),
                     ("taken as listed", rows, Sheet("Fighter", "Fighter", "Fighter"), "4,5", false),
                     ("taken in another class", rows, Sheet("Fighter", "Fighter", "Cleric"), "", true),
                     ("an earlier level changed class", rows, Sheet("Fighter", "Cleric"), "", true),
                     ("a level was removed", rows, Sheet("Fighter"), "", true),
                     ("a level is missing", [rows[0], rows[2]], Sheet("Fighter", "Fighter"), "3", true),
                     ("blocked rows stay to be read", [rows[0], Row(4, "Sorcerer", 0, blocked: "no"), Row(5, "Sorcerer", 0, blocked: "no")],
                         Sheet("Fighter", "Fighter"), "3,4,5", false),
                     ("a blocked level passed by hand", [Row(3, "Sorcerer", 0, blocked: "no")], Sheet("Fighter", "Fighter", "Fighter"), "", true),
                 })
        {
            var standing = LevelAdviceRows.Standing(list, sheet);
            string.Join(",", standing.Rows.Select(r => r.Level)).Should().Be(left, why);
            standing.Dropped.Should().Be(dropped, why);
        }
    }

    [Fact]
    public void Only_what_the_list_shows_is_saved_without_asking()
    {
        var choice = new StepChoice(
            ChoiceKeys.Subclass, OpenChoiceKind.Subclass, "Subclass", 1,
            [new CitedOption("1", "Champion", "PHB"), new CitedOption("2", "Battle Master", "PHB")], false);
        var plan = new StepPlan(3, "Fighter", 3, 6, [], [choice], [], 10);
        var row = Row(3, "Fighter", 3, "subclass=Champion");
        Dictionary<string, string> filled = new() { ["subclass"] = "Champion", [ChoiceKeys.HpRoll] = "4" };

        using var _ = new AssertionScope();
        foreach (var (why, r, p, answers, may) in new (string, AdvisedLevel, StepPlan, Dictionary<string, string>, bool)[]
                 {
                     ("the row's picks", row, plan, filled, true),
                     ("another class", row, plan with { Class = "Cleric" }, filled, false),
                     ("another class level", row, plan with { ClassLevel = 4 }, filled, false),
                     ("another level", row, plan with { Level = 4 }, filled, false),
                     ("a choice the row lists as open, filled by a build", Row(3, "Fighter", 3, open: "Subclass"), plan, filled, false),
                     ("a shown pick that was not filled in", row, plan, new(), false),
                     ("an answer that is not the row's", row, plan, new() { ["subclass"] = "Battle Master" }, false),
                     ("a pick the level no longer asks for", row, plan with { Choices = [] }, new(), false),
                     ("nothing to ask", Row(3, "Fighter", 3), plan with { Choices = [] }, new(), true),
                     ("a level left to the player", Row(3, "Fighter", 3, blocked: "no"), plan with { Choices = [] }, new(), false),
                 })
        {
            LevelAdviceRows.MayTake(r, p, answers).Should().Be(may, why);
        }

        LevelAdviceRows.CanStart(row, null, false).May.Should().BeTrue();
        LevelAdviceRows.CanStart(row, "fighter", false).May.Should().BeTrue("the list's own class");
        LevelAdviceRows.CanStart(row, "Cleric", false).Should().Match<(bool May, string? Why)>(c => !c.May && c.Why!.Contains("Cleric"));
        LevelAdviceRows.CanStart(row, null, true).Should().Match<(bool May, string? Why)>(c => !c.May && c.Why!.Contains($"Take level {row.Level}"));
        LevelAdviceRows.CanStart(null, null, false).May.Should().BeFalse("no row for the next level");
    }
}