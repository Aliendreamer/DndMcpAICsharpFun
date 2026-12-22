using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.CharacterAdvice;
using DndMcpAICsharpFun.Features.Resolution;

namespace DndMcpAICsharpFun.Features.LevelUp.Choices;

/// <summary>A pick of named options that go on the sheet as features. A name can also be typed.</summary>
internal abstract class NamedPickChoice(string key, string label, ChoiceListKind list) : ILevelChoice
{
    public string Key => key;

    public virtual async Task<ChoiceOffer> OfferAsync(LevelChoiceContext ctx, CancellationToken ct)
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
    public override async Task<ChoiceOffer> OfferAsync(LevelChoiceContext ctx, CancellationToken ct)
    {
        var offer = await base.OfferAsync(ctx, ct);
        if (offer.Choice is not null || !GainsManeuvers(ctx)) return offer;
        var note = $"The number of maneuvers for {ctx.SubclassName} is not on file; none are asked for.";
        return new ChoiceOffer(null, [new ChoiceNote(note, Informational: false)]);
    }

    // The books on file keep the Battle Master's picks in a feature with the subclass's own name.
    private static bool GainsManeuvers(LevelChoiceContext ctx) =>
        ClassFeatureRefParser.Parse(ctx.Subclass?.SubclassFeatures, "subclassFeature")
            .Any(f => f.Level == ctx.ClassLevel
                && (f.Name.Equals("Combat Superiority", StringComparison.OrdinalIgnoreCase)
                    || f.Name.Equals("Battle Master", StringComparison.OrdinalIgnoreCase)
                    || f.Name.EndsWith("Maneuvers", StringComparison.OrdinalIgnoreCase)));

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

internal sealed class MetamagicChoice() : NamedPickChoice(ChoiceKeys.Metamagic, "Metamagic", ChoiceListKind.Metamagic)
{
    // Two options at the class's first Metamagic level; later levels give one in 2014 and two in 2024.
    protected override (int Count, string? ListClass) Due(LevelChoiceContext ctx)
    {
        if (!ctx.Asks("Metamagic")) return (0, null);
        var first = ClassFeatureRefParser.Parse(ctx.Class.Fields.ClassFeatures, "classFeature")
            .Where(f => f.Name.Contains("Metamagic", StringComparison.OrdinalIgnoreCase))
            .Select(f => f.Level).DefaultIfEmpty(ctx.ClassLevel).Min();
        return (ctx.Edition == DndVersion.Edition2024 || ctx.ClassLevel == first ? 2 : 1, null);
    }
}

internal sealed class InvocationsChoice() : NamedPickChoice(ChoiceKeys.Invocations, "Eldritch Invocation", ChoiceListKind.Invocation)
{
    // The class table says how many are known, so the planner's feature marker is not used.
    protected override (int Count, string? ListClass) Due(LevelChoiceContext ctx) =>
        (ctx.Diff(r => r.InvocationsKnown), null);
}
