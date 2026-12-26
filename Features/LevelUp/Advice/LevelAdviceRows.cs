using DndMcpAICsharpFun.Domain;

namespace DndMcpAICsharpFun.Features.LevelUp.Advice;

/// <summary>One level of the list: the class, the picks the conversation gave and what is still open.</summary>
/// <param name="ClassLevel">The level in that class the picks were read for.</param>
/// <param name="Picks">Answers by <see cref="ChoiceKeys"/> key, as the level-up page stores them.</param>
/// <param name="Shown">The same picks under the labels of their choices.</param>
/// <param name="Open">The labels of the choices with nothing, or not enough, to fill in.</param>
/// <param name="Blocked">Why this level is left to the player; null otherwise.</param>
/// <param name="Needs">What a picked feat asks of the hero, for the player to check.</param>
public sealed record AdvisedLevel(
    int Level, string Class, int ClassLevel, IReadOnlyDictionary<string, string> Picks,
    IReadOnlyList<(string Label, string Value)> Shown, IReadOnlyList<string> Open, string? Blocked = null,
    IReadOnlyList<string>? Needs = null);

/// <summary>When a row of the list still counts and when it may be saved without asking, all pure. "Take these levels"
/// saves exactly what the list shows, and a row counts only while the hero is as the row expects it.</summary>
public static class LevelAdviceRows
{
    /// <summary>The rows still to take. A level taken as its row says leaves the list; a row that no longer fits (another
    /// class or class level, a level taken otherwise or missing) ends it, and <c>Dropped</c> says so.</summary>
    public static (IReadOnlyList<AdvisedLevel> Rows, bool Dropped) Standing(
        IReadOnlyList<AdvisedLevel> rows, CharacterSheet sheet)
    {
        var classLevels = sheet.Classes.ToDictionary(c => c.Class, c => c.Level, StringComparer.OrdinalIgnoreCase);
        var kept = new List<AdvisedLevel>();
        var next = sheet.Level + 1;
        foreach (var row in rows.OrderBy(r => r.Level))
        {
            if (row.Level <= sheet.Level)
            {
                var step = sheet.LevelHistory.FirstOrDefault(s => s.Level == row.Level);
                if (row.Blocked is not null || step is null || !Same(step.Class, row.Class) || step.ClassLevel != row.ClassLevel)
                    return (kept, true);
                continue;
            }

            if (row.Level != next++) return (kept, true);
            // A level left to the player, and those after it, are only there to be read.
            if (row.Blocked is null && kept.All(k => k.Blocked is null))
            {
                var classLevel = classLevels.GetValueOrDefault(row.Class) + 1;
                if (row.ClassLevel != classLevel) return (kept, true);
                classLevels[row.Class] = classLevel;
            }

            kept.Add(row);
        }

        return (kept, false);
    }

    private static bool Fits(AdvisedLevel row, StepPlan plan) =>
        row.Blocked is null && row.Level == plan.Level && row.ClassLevel == plan.ClassLevel && Same(row.Class, plan.Class);

    /// <summary>The level as planned now may be saved with these answers: they are the row's picks, all of them and
    /// nothing more, and neither the row nor the plan leaves a choice open. The hit die is not a pick.</summary>
    public static bool MayTake(AdvisedLevel row, StepPlan plan, IReadOnlyDictionary<string, string> answers) =>
        Fits(row, plan)
        && row.Open.Count == 0
        && answers.Keys.All(k => k == ChoiceKeys.HpRoll || row.Picks.ContainsKey(k))
        && row.Picks.All(p => answers.GetValueOrDefault(p.Key) == p.Value && plan.Choices.Any(c => c.Key == p.Key))
        && plan.Choices.All(c => row.Picks.ContainsKey(c.Key) && !LevelAdvicePicks.IsOpen(c, answers.GetValueOrDefault(c.Key)));

    /// <summary>Whether "Take these levels" may start, and what the page says when the player's own doing stops it.</summary>
    /// <param name="handClass">The class the player picked by hand; null when none.</param>
    /// <param name="ownAnswers">The open level holds answers the player chose.</param>
    public static (bool May, string? Why) CanStart(AdvisedLevel? next, string? handClass, bool ownAnswers)
    {
        if (next is not { Blocked: null }) return (false, null);
        if (ownAnswers) return (false, $"Level {next.Level} holds your own choices: press \"Take level {next.Level}\" to save them first.");
        if (handClass is not null && !Same(handClass, next.Class))
            return (false, $"You picked {handClass} for level {next.Level}; the list has {next.Class}.");
        return (true, null);
    }

    private static bool Same(string a, string b) => string.Equals(a, b, StringComparison.OrdinalIgnoreCase);
}