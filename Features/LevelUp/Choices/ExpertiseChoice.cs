using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.CharacterAdvice;
using DndMcpAICsharpFun.Features.Resolution;

namespace DndMcpAICsharpFun.Features.LevelUp.Choices;

internal sealed class ExpertiseChoice : ILevelChoice
{
    private const string FeaturePrefix = "Expertise: ";

    public string Key => ChoiceKeys.Expertise;

    public Task<ChoiceOffer> OfferAsync(LevelChoiceContext ctx, CancellationToken ct)
    {
        if (!ctx.Asks("Expertise")) return Task.FromResult(ChoiceOffer.None);
        var sheet = ctx.Sheet;
        // At level 1 the skills are picked in this same step, so every class skill is listed too.
        var names = sheet.SkillProficiencies.Concat(sheet.Level == 0 ? ctx.ClassSkills().From.Select(BookTitle.Case) : [])
            .Distinct(StringComparer.OrdinalIgnoreCase);
        List<CitedOption> options = [.. names.Select(n => new CitedOption(n.ToLowerInvariant(), n, "Your skill proficiencies"))];
        List<string> taken =
        [
            .. sheet.Features.Where(f => f.Name.StartsWith(FeaturePrefix, StringComparison.OrdinalIgnoreCase))
                .Select(f => f.Name[FeaturePrefix.Length..]),
        ];
        var choice = new StepChoice(Key, OpenChoiceKind.ClassSpecific, "Expertise", 2, options, options.Count == 0, taken);
        return Task.FromResult(new ChoiceOffer(choice, []));
    }

    public string? Refuse(StepChoice choice, string answer) =>
        PickRules.Refuse(choice, answer, name => $"{name} is already on the hero; pick another.");

    public Task ApplyAsync(ApplyContext ctx, StepChoice choice, string answer, CancellationToken ct)
    {
        // The options may list skills the hero did not take, so the real check is against the skills the hero holds
        // once this step's skills were applied.
        foreach (var s in SheetEdits.Split(answer))
        {
            if (!ctx.Sheet.SkillProficiencies.Contains(s, StringComparer.OrdinalIgnoreCase))
                ctx.Dropped.Add(new DroppedChoice(ctx.Level, Key, s, "Expertise needs a skill the hero is proficient in"));
            else SheetEdits.AddFeature(ctx.Sheet, $"{FeaturePrefix}{s}", ctx.Source);
        }
        return Task.CompletedTask;
    }
}
