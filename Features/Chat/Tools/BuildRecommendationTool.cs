using DndMcpAICsharpFun.Features.CharacterAdvice;

using Microsoft.Extensions.AI;

namespace DndMcpAICsharpFun.Features.Chat.Tools;

public sealed class BuildRecommendationTool(BuildRecommenderService buildRecommender) : ICompanionTool
{
    public const string Name = "recommend_build";

    public const string Description = "Recommend a single-class D&D character build for a text concept (e.g. 'a tanky " +
        "dwarf who controls the battlefield'). YOU pick the class that best fits the concept and " +
        "pass it as className plus the concept; if the result says the class is not in the corpus " +
        "(ClassInCorpus false), pick a different class from its availableClasses list and call again. " +
        "Then recommend a subclass, key feats, and signature spells STRICTLY from the returned cited " +
        "options, plus ability-score priorities from the returned save proficiencies / spellcasting " +
        "ability, and explain why it fits the concept. Never invent a subclass, feat, or spell. " +
        "Single-class only — if the concept implies multiclassing, recommend the primary class and " +
        "note a dip direction.";

    public AIFunction Create(CompanionToolContext ctx) => AIFunctionFactory.Create(
        (string className, string concept, int? targetLevel = null, CancellationToken toolCt = default) =>
            InvokeAsync(ctx, className, concept, targetLevel, toolCt),
        name: Name,
        description: Description);

    public Task<BuildRecommendation> InvokeAsync(
        CompanionToolContext ctx, string className, string concept, int? targetLevel, CancellationToken ct) =>
        buildRecommender.RecommendBuildOptionsAsync(className, concept, targetLevel, ctx.Edition, ct);
}
