using DndMcpAICsharpFun.Features.CharacterAdvice;

namespace DndMcpAICsharpFun.Features.LevelUp.Choices;

/// <summary>A pick of named options that go on the sheet as features. A name can also be typed.</summary>
internal abstract class NamedPickChoice(string key, string label, ChoiceListKind list) : ILevelChoice
{
    public string Key => key;

    public async Task<ChoiceOffer> OfferAsync(LevelChoiceContext ctx, CancellationToken ct)
    {
        var (count, listClass) = Due(ctx);
        if (count <= 0) return ChoiceOffer.None;
        var options = await ctx.OptionsAsync(list, ct, listClass: listClass);
        return new ChoiceOffer(
            new StepChoice(key, OpenChoiceKind.ClassSpecific, label, count, options, FreeText: true, ctx.Owned(options)), []);
    }

    /// <summary>How many picks this level gives, and the class whose list they come from (null: the class taken).</summary>
    protected abstract (int Count, string? ListClass) Due(LevelChoiceContext ctx);

    // A named option the hero already has is shown as taken and refused, unless it can be taken again.
    public string? Refuse(StepChoice choice, string answer) =>
        PickRules.Refuse(choice, answer, name => $"{name} is already on the hero; pick another.");

    public Task ApplyAsync(ApplyContext ctx, StepChoice choice, string answer, CancellationToken ct)
    {
        foreach (var name in SheetEdits.Split(answer))
            SheetEdits.AddFeature(ctx.Sheet, name, $"{choice.Label}, {ctx.Source}");
        return Task.CompletedTask;
    }
}

internal sealed class ManeuversChoice() : NamedPickChoice(ChoiceKeys.Maneuvers, "Maneuvers", ChoiceListKind.Maneuver)
{
    // The subclass table's count wins over the one a feature name stands for.
    protected override (int Count, string? ListClass) Due(LevelChoiceContext ctx)
    {
        if (ctx.SubclassPick("MV:") is { } fromTable) return (fromTable, null);
        return (ctx.Asks("Maneuver") ? ctx.ClassLevel <= 3 ? 3 : 2 : 0, null);
    }
}

internal sealed class FightingStyleChoice() : NamedPickChoice(ChoiceKeys.FightingStyle, "Fighting Style", ChoiceListKind.FightingStyle)
{
    // A style a subclass table gives is listed for the subclass; one a class feature gives, for the class.
    protected override (int Count, string? ListClass) Due(LevelChoiceContext ctx)
    {
        if (ctx.SubclassPick("FS:") is { } fromTable) return (fromTable, ctx.SubclassName);
        return (ctx.Asks("Fighting Style") ? 1 : 0, null);
    }
}
