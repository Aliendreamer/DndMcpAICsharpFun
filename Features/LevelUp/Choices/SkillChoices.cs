using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.CharacterAdvice;
using DndMcpAICsharpFun.Features.Resolution;

namespace DndMcpAICsharpFun.Features.LevelUp.Choices;

/// <summary>The class skills of the hero's very first level.</summary>
internal sealed class SkillsChoice : ILevelChoice
{
    public string Key => ChoiceKeys.Skills;

    public Task<ChoiceOffer> OfferAsync(LevelChoiceContext ctx, CancellationToken ct)
    {
        var (count, from) = ctx.Sheet.Level == 0 ? ctx.ClassSkills() : (0, []);
        if (count <= 0) return Task.FromResult(ChoiceOffer.None);
        var choice = new StepChoice(Key, OpenChoiceKind.ClassSpecific, $"Choose {count} class skills", count,
            [.. from.Select(s => new CitedOption(s.ToLowerInvariant(), BookTitle.Case(s), $"{ctx.Class.Name} class skills"))],
            from.Count == 0, SkillPicks.Held(ctx.Sheet));
        return Task.FromResult(new ChoiceOffer(choice, []));
    }

    public string? Refuse(StepChoice choice, string answer) => SkillPicks.Refuse(choice, answer);

    public Task ApplyAsync(ApplyContext ctx, StepChoice choice, string answer, CancellationToken ct)
    {
        foreach (var s in SheetEdits.Split(answer)) SheetEdits.AddUnique(ctx.Sheet.SkillProficiencies, s);
        return Task.CompletedTask;
    }
}

/// <summary>The skills of a class taken while the hero already has another one.</summary>
internal sealed class MulticlassSkillsChoice : ILevelChoice
{
    public string Key => ChoiceKeys.MulticlassSkills;

    public Task<ChoiceOffer> OfferAsync(LevelChoiceContext ctx, CancellationToken ct)
    {
        if (ctx.Multiclassing()?.Skills is not { Count: > 0 } pick) return Task.FromResult(ChoiceOffer.None);
        var name = ctx.Class.Name;
        var choice = new StepChoice(Key, OpenChoiceKind.ClassSpecific,
            $"Choose {pick.Count} skill{(pick.Count == 1 ? "" : "s")} (multiclassing into {name})", pick.Count,
            [.. pick.From.Select(s => new CitedOption(s.ToLowerInvariant(), BookTitle.Case(s), $"{name} multiclass skills"))],
            pick.From.Count == 0, SkillPicks.Held(ctx.Sheet));
        return Task.FromResult(new ChoiceOffer(choice, []));
    }

    public string? Refuse(StepChoice choice, string answer) => SkillPicks.Refuse(choice, answer);

    public Task ApplyAsync(ApplyContext ctx, StepChoice choice, string answer, CancellationToken ct)
    {
        var skills = ctx.Sheet.SkillProficiencies;
        foreach (var s in SheetEdits.Split(answer))
        {
            if (choice.Options.Count > 0 && !choice.Options.Any(o => string.Equals(o.Name, s, StringComparison.OrdinalIgnoreCase)))
                ctx.Dropped.Add(new DroppedChoice(ctx.Level, Key, s, $"{s} is not a skill {ctx.ClassLevel.Class} offers when multiclassing"));
            else if (skills.Contains(s, StringComparer.OrdinalIgnoreCase))
                ctx.Dropped.Add(new DroppedChoice(ctx.Level, Key, s, $"{s} is already a skill of the hero; pick another"));
            else SheetEdits.AddUnique(skills, s);
        }
        return Task.CompletedTask;
    }
}

/// <summary>The tools of a class taken while the hero already has another one. They are typed.</summary>
internal sealed class MulticlassToolsChoice : ILevelChoice
{
    public string Key => ChoiceKeys.MulticlassTools;

    public Task<ChoiceOffer> OfferAsync(LevelChoiceContext ctx, CancellationToken ct)
    {
        var picks = ctx.Multiclassing()?.ToolPicks ?? [];
        var count = picks.Sum(p => p.Count);
        if (count <= 0) return Task.FromResult(ChoiceOffer.None);
        var held = ctx.Sheet.ToolProficiencies.Concat(ctx.Sheet.Origin?.Tools ?? []).Distinct(StringComparer.OrdinalIgnoreCase);
        var choice = new StepChoice(Key, OpenChoiceKind.ClassSpecific,
            $"Choose {count} {string.Join(" / ", picks.Select(p => p.Kind))} (multiclassing into {ctx.Class.Name})", count, [], true,
            [.. held]);
        return Task.FromResult(new ChoiceOffer(choice, []));
    }

    // The books say how many, though there is no list on file.
    public string? Refuse(StepChoice choice, string answer) =>
        PickRules.Refuse(choice, answer, name => $"{name} is already on the hero; pick another.", alwaysCounted: true);

    public Task ApplyAsync(ApplyContext ctx, StepChoice choice, string answer, CancellationToken ct)
    {
        foreach (var s in SheetEdits.Split(answer)) SheetEdits.AddUnique(ctx.Sheet.ToolProficiencies, s);
        return Task.CompletedTask;
    }
}

/// <summary>What both lists of skills share.</summary>
file static class SkillPicks
{
    public static IReadOnlyList<string> Held(CharacterSheet sheet) =>
        sheet.SkillProficiencies.Concat(sheet.Origin?.Skills ?? []).Distinct(StringComparer.OrdinalIgnoreCase).ToList();

    public static string? Refuse(StepChoice choice, string answer) =>
        PickRules.Refuse(choice, answer, name => $"{name} is already granted by your background or species; pick another.");
}
