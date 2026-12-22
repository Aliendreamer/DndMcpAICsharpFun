using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Chat.Tools;

using Microsoft.Extensions.AI;

namespace DndMcpAICsharpFun.Features.Chat;

/// <summary>
/// The per-user companion tools (character resolution, encounters, build advice, lore, rules, downtime,
/// NPCs, session prep, crafting), built once here so the chat and the MCP server offer the same tools.
/// Scoped: several of the services it uses are scoped.
/// </summary>
public sealed class CompanionToolset(
    CharacterFeatureTool characterFeatureTool,
    MulticlassTool multiclassTool,
    RateEncounterTool rateEncounterTool,
    BuildEncounterTool buildEncounterTool,
    LevelUpTool levelUpTool,
    BuildRecommendationTool buildRecommendationTool,
    BuildCritiqueTool buildCritiqueTool,
    SettingLoreTool settingLoreTool,
    RulesTool rulesTool,
    DowntimeTool downtimeTool,
    NpcTool npcTool,
    NpcPartyTool npcPartyTool,
    SessionPrepTool sessionPrepTool,
    CraftingTool craftingTool)
    : DndMcpAICsharpFun.Features.Mcp.ICompanionTools
{
    /// <summary>
    /// The lookup tools (minus search_lore, and search_web unless allowed) followed, for a signed-in
    /// caller, by the companion tools. Unauthenticated callers get no companion tool.
    /// </summary>
    public Task<List<AITool>> BuildAsync(
        IReadOnlyList<AITool> lookupTools, long? userId, bool allowWebSearch, DndVersion edition, CancellationToken ct)
    {
        // search_lore reads prose only; search_dnd covers prose and entities together, and the model
        // picks search_lore over it whenever both are offered.
        var toolList = lookupTools.Where(t => t is not AIFunction fn
            || (fn.Name != "search_lore" && (allowWebSearch || fn.Name != "search_web"))).ToList();

        // Character-scoped resolution and per-user encounter design are NOT exposed on the
        // shared-key MCP surface (SEC-08). They are per-user in-process tools that close over the
        // signed-in user's id, so the ownership check in *ForUserAsync is always applied.
        if (userId is { } uid)
            toolList.AddRange(CompanionTools(uid, edition));

        return Task.FromResult(toolList);
    }

    /// <summary>Only the 14 companion functions, bound to <paramref name="uid"/> and <paramref name="edition"/>.</summary>
    public IReadOnlyList<AITool> CompanionTools(long uid, DndVersion edition, bool explicitEdition = false)
    {
        var ctx = new CompanionToolContext(uid, edition, explicitEdition);
        var toolList = new List<AITool>();

        toolList.Add(characterFeatureTool.Create(ctx));

        toolList.Add(multiclassTool.Create(ctx));

        toolList.Add(rateEncounterTool.Create(ctx));

        toolList.Add(buildEncounterTool.Create(ctx));

        toolList.Add(levelUpTool.Create(ctx));

        toolList.Add(buildRecommendationTool.Create(ctx));

        toolList.Add(buildCritiqueTool.Create(ctx));

        toolList.Add(settingLoreTool.Create(ctx));

        toolList.Add(rulesTool.Create(ctx));

        toolList.Add(downtimeTool.Create(ctx));

        toolList.Add(craftingTool.Create(ctx));

        toolList.Add(npcTool.Create(ctx));

        toolList.Add(npcPartyTool.Create(ctx));

        toolList.Add(sessionPrepTool.Create(ctx));

        return toolList;
    }
}
