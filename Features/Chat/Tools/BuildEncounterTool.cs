using DndMcpAICsharpFun.Features.Encounters;

using Microsoft.Extensions.AI;

namespace DndMcpAICsharpFun.Features.Chat.Tools;

public sealed class BuildEncounterTool(EncounterDesignService encounterService, ToolEditions editions) : ICompanionTool
{
    public const string Name = "build_encounter";

    public const string Description = "Build a combat encounter for a target difficulty " +
        "(Trivial/Easy/Medium/Hard/Deadly) and optional theme, for the signed-in user's " +
        "party (from campaignId, a campaign the user runs or plays in). Builds swarms — a strong anchor plus " +
        "multiples of cheaper monsters — returned grouped as {monster, count} (e.g. one " +
        "hobgoblin leading eight goblins). Rated by the same math as rate_encounter, so a " +
        "built encounter and a subsequent rate_encounter call agree on its difficulty. " +
        "Optional maxCr/minCr constrain the candidate " +
        "monsters' CR range; when omitted, a sensible CR ceiling/floor is derived from the " +
        "target difficulty band.";

    public AIFunction Create(CompanionToolContext ctx) => AIFunctionFactory.Create(
        async (string difficulty, long? campaignId = null, string? theme = null,
            double? maxCr = null, double? minCr = null, CancellationToken toolCt = default) =>
            await InvokeAsync(ctx, difficulty, campaignId, theme, maxCr, minCr, toolCt),
        name: Name,
        description: Description);

    public async Task<BuiltEncounterView> InvokeAsync(
        CompanionToolContext ctx, string difficulty, long? campaignId, string? theme, double? maxCr, double? minCr,
        CancellationToken ct)
    {
        var built = await encounterService.BuildForUserAsync(
            ctx.UserId, campaignId, partyLevels: null, ToolDifficulty.Parse(difficulty),
            await editions.ForAsync(ctx, campaignId),
            theme, crLte: maxCr, crGte: minCr, ct);
        var a = built.Assessment;
        return new BuiltEncounterView(
            a.Difficulty, a.TotalMonsterXp, a.AdjustedXp, built.FullyMatched, built.Note,
            built.PartyLevels, MonsterGrouping.Group(a.Monsters));
    }
}
