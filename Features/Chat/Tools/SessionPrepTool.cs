using DndMcpAICsharpFun.Features.SessionPrep;

using Microsoft.Extensions.AI;

namespace DndMcpAICsharpFun.Features.Chat.Tools;

public sealed class SessionPrepTool(SessionPrepService sessionPrepService, ToolEditions editions) : ICompanionTool
{
    public const string Name = "prep_session";

    public const string Description = "Prep a game session for a campaign the user runs as DM or co-DM (campaignId). Pass a " +
        "theme (e.g. 'Sharn intrigue'), an optional difficulty (Trivial/Easy/Medium/Hard/Deadly), " +
        "and the NPC stat-block archetype you pick to fit the theme (e.g. Spy, Guard, Cult Fanatic). " +
        "Returns a cohesive packet: an encounter built for the campaign's party, a grounded NPC, and " +
        "setting lore hooks scoped to the campaign's world. The encounter is a party-appropriate " +
        "baseline (built for the party's power level, not filtered by the narrative theme) — RE-SKIN " +
        "it in your session outline to fit the theme (reflavor the monsters' names/descriptions), " +
        "but keep their real stat blocks. Compose a session outline STRICTLY from " +
        "the returned pieces — cite the encounter's monsters, the NPC's real stat block, and the " +
        "lore hooks; if the NPC archetype isn't in the corpus (npc.archetypeInCorpus false), re-pick " +
        "from npc.availableArchetypes. Never invent stat numbers or world lore.";

    public AIFunction Create(CompanionToolContext ctx) => AIFunctionFactory.Create(
        async (long campaignId, string theme, string npcArchetype, string? difficulty = null,
            CancellationToken toolCt = default) =>
            await InvokeAsync(ctx, campaignId, theme, npcArchetype, difficulty, toolCt),
        name: Name,
        description: Description);

    public async Task<SessionPrepPacket> InvokeAsync(
        CompanionToolContext ctx, long campaignId, string theme, string npcArchetype, string? difficulty,
        CancellationToken ct) =>
        await sessionPrepService.PrepForUserAsync(
            ctx.UserId, campaignId, theme, ToolDifficulty.Parse(difficulty), npcArchetype,
            await editions.ForAsync(ctx, campaignId), ct);
}
