using DndMcpAICsharpFun.Features.CharacterAdvice;

using Microsoft.Extensions.AI;

namespace DndMcpAICsharpFun.Features.Chat.Tools;

public sealed class BuildCritiqueTool(BuildCritiqueService critiqueService) : ICompanionTool
{
    public const string Name = "critique_build";

    public const string Description = "Review a hero snapshot the signed-in user owns and critique the build. Returns " +
        "grounded findings — untaken choices (a subclass not chosen, class features not recorded), " +
        "stat inconsistencies (recorded save DC/attack/slots vs computed), and ability misalignment. " +
        "Frame these into a critique anchored to the findings; do NOT invent problems or free-judge. " +
        "Where a finding suggests it, hand off: an untaken subclass/feature → suggest plan_level_up; " +
        "an ability misalignment → suggest recommend_build.";

    public AIFunction Create(CompanionToolContext ctx) => AIFunctionFactory.Create(
        (long heroSnapshotId, CancellationToken toolCt) => InvokeAsync(ctx, heroSnapshotId, toolCt),
        name: Name,
        description: Description);

    public Task<BuildCritique> InvokeAsync(CompanionToolContext ctx, long heroSnapshotId, CancellationToken ct) =>
        critiqueService.CritiqueForUserAsync(heroSnapshotId, ctx.UserId, ct);
}
