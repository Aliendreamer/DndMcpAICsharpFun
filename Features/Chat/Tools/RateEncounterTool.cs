using DndMcpAICsharpFun.Features.Encounters;

using Microsoft.Extensions.AI;

namespace DndMcpAICsharpFun.Features.Chat.Tools;

public sealed class RateEncounterTool(EncounterDesignService encounterService, ToolEditions editions) : ICompanionTool
{
    public const string Name = "rate_encounter";

    public const string Description = "Rate a combat encounter's difficulty (Trivial/Easy/Medium/Hard/Deadly) " +
        "for the signed-in user's party. The party comes from a campaign the user runs or plays in " +
        "(campaignId) or an explicit partyLevels list (one level per party member); " +
        "partyLevels overrides campaignId when supplied. " +
        "monsters is a list of {name, quantity} pairs — name is an entity id or free-text " +
        "name to look up, quantity is how many of it (e.g. eight goblins is one pair " +
        "{name:\"goblin\", quantity:8}).";

    public AIFunction Create(CompanionToolContext ctx) => AIFunctionFactory.Create(
        async (MonsterQuantity[] monsters, long? campaignId = null, int[]? partyLevels = null,
            CancellationToken toolCt = default) =>
            await InvokeAsync(ctx, monsters, campaignId, partyLevels, toolCt),
        name: Name,
        description: Description);

    public async Task<EncounterAssessment> InvokeAsync(
        CompanionToolContext ctx, MonsterQuantity[] monsters, long? campaignId, int[]? partyLevels,
        CancellationToken ct) =>
        await encounterService.RateForUserAsync(
            ctx.UserId, campaignId, partyLevels, monsters,
            await editions.ForAsync(ctx, campaignId), ct);
}
