using DndMcpAICsharpFun.Features.LevelUp;
using DndMcpAICsharpFun.Features.Resolution;

using Microsoft.Extensions.AI;

namespace DndMcpAICsharpFun.Features.Chat.Tools;

public sealed class MulticlassTool(CharacterResolutionService resolutionService, IClassDataSource classData)
    : ICompanionTool
{
    public const string Name = "multiclass_prerequisites";

    public const string Description = "Check whether the signed-in user's hero snapshot may multiclass into a " +
        "given class (targetClass, e.g. \"Rogue\"). Returns allowed/not-allowed with the " +
        "failed ability-score prerequisite and the reduced proficiency subset the class " +
        "grants. Works for any combination, caster or not. With heroSnapshotId 0 (no saved hero) it " +
        "gives the class's general ability-score prerequisite.";

    public AIFunction Create(CompanionToolContext ctx) => AIFunctionFactory.Create(
        (long heroSnapshotId, string targetClass, CancellationToken toolCt) =>
            InvokeAsync(ctx, heroSnapshotId, targetClass, toolCt),
        name: Name,
        description: Description);

    public Task<ResolvedFact> InvokeAsync(
        CompanionToolContext ctx, long heroSnapshotId, string targetClass, CancellationToken ct) =>
        resolutionService.ResolveMulticlassValidityForUserAsync(
            heroSnapshotId, ctx.UserId, targetClass, ctx.Edition, classData, ct);
}
