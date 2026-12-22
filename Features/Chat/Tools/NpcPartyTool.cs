using DndMcpAICsharpFun.Features.Npc;

using Microsoft.Extensions.AI;

namespace DndMcpAICsharpFun.Features.Chat.Tools;

public sealed class NpcPartyTool(NpcGenerationService npcGenerationService) : ICompanionTool
{
    public const string Name = "generate_npc_party";

    public const string Description = "Generate a themed CAST of NPCs for a scene from a single theme string (e.g. " +
        "'a Sharn heist crew', 'a temple cult', 'the city watch'). Returns an ENSEMBLE — a leader plus " +
        "supporting members — each anchored to a REAL Monster stat block (CR/HP/abilities + rendered " +
        "block). Compose each member's name, personality, and hook to fit the theme, but take ALL " +
        "mechanical stats from the returned blocks and CITE them (source book); NEVER invent stat " +
        "numbers. If a member says archetypeInCorpus false, drop or replace it. " +
        "Pass setting (e.g. Eberron) or a campaignId of a campaign the user runs or plays in — never make " +
        "one up — to also get cited setting passages: take the names, ties and hooks from them " +
        "and cite each; never invent world lore. Not tied to any " +
        "campaign or character.";

    public AIFunction Create(CompanionToolContext ctx) => AIFunctionFactory.Create(
        (string theme, string? setting = null, long? campaignId = null, CancellationToken toolCt = default) =>
            InvokeAsync(ctx, theme, setting, campaignId, toolCt),
        name: Name,
        description: Description);

    public Task<GeneratedNpcParty> InvokeAsync(
        CompanionToolContext ctx, string theme, string? setting, long? campaignId, CancellationToken ct) =>
        npcGenerationService.GeneratePartyWithSettingAsync(
            ctx.UserId, setting, campaignId, theme, ctx.Edition, ct);
}
