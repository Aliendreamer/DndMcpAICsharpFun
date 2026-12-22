using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.CharacterAdvice;
using DndMcpAICsharpFun.Features.Resolution;

namespace DndMcpAICsharpFun.Features.LevelUp.Choices;

internal sealed class SubclassChoice(IClassDataSource data) : ILevelChoice
{
    public string Key => ChoiceKeys.Subclass;

    public async Task<ChoiceOffer> OfferAsync(LevelChoiceContext ctx, CancellationToken ct)
    {
        var open = ctx.Delta.OpenChoices.FirstOrDefault(o => o.Kind == OpenChoiceKind.Subclass);
        if (open is null) return ChoiceOffer.None;
        var options = await ctx.OptionsAsync(ChoiceListKind.Subclass, ct);
        return new ChoiceOffer(
            new StepChoice(Key, OpenChoiceKind.Subclass, open.Label, 1, options, options.Count == 0), []);
    }

    public string? Refuse(StepChoice choice, string answer) =>
        PickRules.Refuse(choice, answer, name => $"{name} is already on the hero; pick another.");

    public async Task ApplyAsync(ApplyContext ctx, StepChoice choice, string answer, CancellationToken ct)
    {
        if (choice.Options.Count > 0 && !choice.Options.Any(o => string.Equals(o.Name, answer, StringComparison.OrdinalIgnoreCase)))
        {
            ctx.Dropped.Add(new DroppedChoice(ctx.Level, Key, answer, $"{answer} is not in the {ctx.Books} books on file"));
            return;
        }

        var (w, cl, source) = (ctx.Sheet, ctx.ClassLevel, ctx.Source);
        cl.Subclass = answer;
        // The generic "<Class> Subclass" placeholder is replaced by the chosen subclass. The subclass's own
        // features of this level were already listed from the plan; the subclass shows once, with its source.
        w.Features.RemoveAll(f => f.Name.EndsWith(" Subclass", StringComparison.OrdinalIgnoreCase)
            && string.Equals(f.Description, source, StringComparison.OrdinalIgnoreCase)
            || string.Equals(f.Name, $"{cl.Class} Subclass", StringComparison.OrdinalIgnoreCase));
        if (!w.Features.Any(f => string.Equals(f.Name, answer, StringComparison.OrdinalIgnoreCase)))
        {
            var sub = await data.GetSubclassAsync(answer, ctx.Edition, ct);
            SheetEdits.AddFeature(w, answer, string.IsNullOrEmpty(sub?.Source) ? $"Subclass, {source}" : $"{sub!.Source}, {source}");
        }
    }
}
