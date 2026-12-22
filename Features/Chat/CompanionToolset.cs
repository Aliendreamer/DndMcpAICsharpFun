using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Chat.Tools;
using DndMcpAICsharpFun.Features.Downtime;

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
    DndMcpAICsharpFun.Features.Lore.SettingLoreService settingLoreService,
    DndMcpAICsharpFun.Features.Rules.RulesAdjudicationService rulesAdjudicationService,
    DowntimeService downtimeService,
    DndMcpAICsharpFun.Features.Npc.NpcGenerationService npcGenerationService,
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

        toolList.Add(AIFunctionFactory.Create(
            async (string question, string? setting = null, long? campaignId = null,
                CancellationToken toolCt = default) =>
            {
                if (campaignId is not { } id)
                    return await settingLoreService.AskAsync(setting, question, toolCt);
                try
                {
                    return await settingLoreService.AskForUserAsync(uid, id, question, version: null, toolCt);
                }
                catch (UnauthorizedAccessException)
                {
                    // Not the caller's campaign (the model often makes an id up): answer from the books
                    // alone. Nothing of any campaign is read.
                    return await settingLoreService.AskAsync(setting, question, toolCt);
                }
            },
            name: "ask_setting_lore",
            description: "Answer a lore/worldbuilding question about a SETTING (e.g. Eberron, Ravenloft) " +
                "from its source books. Pass the question, and the setting name if the question names " +
                "one. Pass campaignId ONLY when the user gave you the id of a campaign they run or play in — never " +
                "make one up. Returns cited passages. Compose your answer STRICTLY from the returned " +
                "passages and CITE each (source book + section); if no passages are returned, say the " +
                "sources don't cover it — never invent world lore."));

        toolList.Add(AIFunctionFactory.Create(
            async (string question, string[]? ruleTopics = null, CancellationToken toolCt = default) =>
                // Every topic's passages are in Passages too; sending both doubled the text in the 8k context.
                (await rulesAdjudicationService.AskAsync(question, ruleTopics, edition, toolCt)) with { Topics = [] },
            name: "ask_rules",
            description: "Answer a D&D RULES question (including multi-rule interactions like " +
                "'can I grapple a creature that's already prone?'). Identify the DISTINCT rules the " +
                "question involves and pass them as ruleTopics (e.g. [\"grappling\", \"prone condition\"]) " +
                "so each rule is grounded on its own retrieval; omit ruleTopics for a simple single-rule " +
                "question. Returns cited rule passages retrieved ONLY from the core rulebooks, the best-matching " +
                "rule or class text first. Compose your ruling STRICTLY from the returned passages: NAME each rule you " +
                "combine and CITE it (source book + section); where the rules don't explicitly resolve an " +
                "interaction, say so and distinguish rules-as-written from a DM ruling; if no passages are " +
                "returned, say the rules don't directly cover it — never invent a rule. Not tied to any " +
                "campaign or character."));

        toolList.Add(AIFunctionFactory.Create(
            (string activity, CancellationToken toolCt = default) =>
                downtimeService.PlanAsync(activity, null, toolCt),
            name: "plan_downtime",
            description: "Plan a D&D DOWNTIME activity (crafting an item, training, carousing, running a " +
                "business, scribing a spell scroll, research, etc.). Pass the activity as free text (e.g. " +
                "'craft plate armor', 'run a tavern for a month'). Returns cited rule passages retrieved ONLY " +
                "from the downtime rulebooks (Xanathar's + DMG). Compose a downtime plan STRICTLY from the " +
                "returned passages — the activity's TIME cost, GOLD cost, and outcome — and CITE each (source " +
                "book + section); if no passages are returned, say the rules don't detail this activity — never " +
                "invent times or costs. Not tied to any campaign or character."));

        toolList.Add(craftingTool.Create(ctx));

        toolList.Add(AIFunctionFactory.Create(
            (string concept, string archetype, double? maxCr = null, string? setting = null,
                long? campaignId = null, CancellationToken toolCt = default) =>
                npcGenerationService.GenerateWithSettingAsync(
                    uid, setting, campaignId, concept, archetype, maxCr, edition, toolCt),
            name: "generate_npc",
            description: "Generate an NPC for a scene from a concept (e.g. 'a shifty Sharn dockworker'). " +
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
                "Not tied to any campaign or character."));

        toolList.Add(AIFunctionFactory.Create(
            (string theme, string? setting = null, long? campaignId = null, CancellationToken toolCt = default) =>
                npcGenerationService.GeneratePartyWithSettingAsync(
                    uid, setting, campaignId, theme, edition, toolCt),
            name: "generate_npc_party",
            description: "Generate a themed CAST of NPCs for a scene from a single theme string (e.g. " +
                "'a Sharn heist crew', 'a temple cult', 'the city watch'). Returns an ENSEMBLE — a leader plus " +
                "supporting members — each anchored to a REAL Monster stat block (CR/HP/abilities + rendered " +
                "block). Compose each member's name, personality, and hook to fit the theme, but take ALL " +
                "mechanical stats from the returned blocks and CITE them (source book); NEVER invent stat " +
                "numbers. If a member says archetypeInCorpus false, drop or replace it. " +
                "Pass setting (e.g. Eberron) or a campaignId of a campaign the user runs or plays in — never make " +
                "one up — to also get cited setting passages: take the names, ties and hooks from them " +
                "and cite each; never invent world lore. Not tied to any " +
                "campaign or character."));

        toolList.Add(sessionPrepTool.Create(ctx));

        return toolList;
    }
}
