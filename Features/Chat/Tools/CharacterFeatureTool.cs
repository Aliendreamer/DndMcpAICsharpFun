using DndMcpAICsharpFun.Features.Resolution;

using Microsoft.Extensions.AI;

namespace DndMcpAICsharpFun.Features.Chat.Tools;

public sealed class CharacterFeatureTool(CharacterResolutionService resolutionService) : ICompanionTool
{
    public const string Name = "resolve_character_feature";

    public const string Description = "Compute a character-specific, cited rule fact for a hero snapshot the " +
        "signed-in user owns. Supported features: \"breath weapon\", \"spell slots\" " +
        "(multiclass-aware combined caster level; Warlock pact reported separately), " +
        "\"spell save dc\" (one value per caster class), \"spell attack\" (spell attack " +
        "bonus per caster class), \"class features\" (base-class features by level + " +
        "proficiency bonus, per class), \"subclass spells\" (spells a spellcasting " +
        "subclass grants, up to the character's level). Returns the value plus the rule " +
        "components and their source provenance.";

    public AIFunction Create(CompanionToolContext ctx) => AIFunctionFactory.Create(
        (long heroSnapshotId, string feature, CancellationToken toolCt) =>
            InvokeAsync(ctx, heroSnapshotId, feature, toolCt),
        name: Name,
        description: Description);

    public Task<ResolvedFact> InvokeAsync(
        CompanionToolContext ctx, long heroSnapshotId, string feature, CancellationToken ct) =>
        resolutionService.ResolveForUserAsync(heroSnapshotId, ctx.UserId, feature, ct);
}
