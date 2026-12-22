using DndMcpAICsharpFun.Features.Npc;

using Microsoft.Extensions.AI;

namespace DndMcpAICsharpFun.Features.Chat.Tools;

public sealed class NpcTool(NpcGenerationService npcGenerationService) : ICompanionTool
{
    public const string Name = "generate_npc";

    public const string Description = "Generate an NPC for a scene from a concept (e.g. 'a shifty Sharn dockworker'). " +
        "YOU pick the stat-block archetype that best fits the concept and pass it as archetype " +
        "(e.g. Spy, Commoner, Guard, Bandit Captain, Veteran); the tool returns that archetype's " +
        "REAL stat block (CR/HP/ability scores + the rendered block). Compose the NPC's name, " +
        "personality, appearance, and a hook to fit the concept, but take ALL mechanical stats " +
        "from the returned block and CITE it (source book) — NEVER invent stat numbers. If the " +
        "result says the archetype is not in the corpus (archetypeInCorpus false), pick a different " +
        "one from availableArchetypes and call again. Optional maxCr caps the archetype's power. " +
        "Pass setting (e.g. Eberron) or a campaignId of a campaign the user runs or plays in — never make " +
        "one up — to also get cited setting passages: take the NPC's name style, ties and hook from them " +
        "and cite each; never invent world lore. " +
        "Not tied to any campaign or character.";

    public AIFunction Create(CompanionToolContext ctx) => AIFunctionFactory.Create(
        (string concept, string archetype, double? maxCr = null, string? setting = null,
            long? campaignId = null, CancellationToken toolCt = default) =>
            InvokeAsync(ctx, concept, archetype, maxCr, setting, campaignId, toolCt),
        name: Name,
        description: Description);

    public Task<GeneratedNpc> InvokeAsync(
        CompanionToolContext ctx, string concept, string archetype, double? maxCr, string? setting,
        long? campaignId, CancellationToken ct) =>
        npcGenerationService.GenerateWithSettingAsync(
            ctx.UserId, setting, campaignId, concept, archetype, maxCr, ctx.Edition, ct);
}
