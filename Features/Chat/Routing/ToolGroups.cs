using DndMcpAICsharpFun.Features.Chat.Tools;

namespace DndMcpAICsharpFun.Features.Chat.Routing;

/// <summary>
/// Static tool-name → group map for the chat query router (chat-query-router). The classifier tags
/// a query to one group; the router then offers only that group's tools plus the always-safe core.
/// A tool name NOT in <see cref="Map"/> is treated as always-offered, so a newly-added chat tool is
/// never silently hidden by an out-of-date map.
/// </summary>
public static class ToolGroups
{
    public const string RetrievalLore = "retrieval-lore";
    public const string StructuredLookup = "structured-lookup";
    public const string CharacterResolution = "character-resolution";
    public const string Calculators = "calculators";
    public const string Generation = "generation";

    public static readonly IReadOnlyDictionary<string, string> Map =
        new Dictionary<string, string>(StringComparer.Ordinal)
        {
            // narrative / lore / rules → prose RAG
            ["search_lore"] = RetrievalLore,
            ["search_dnd"] = RetrievalLore,
            [SettingLoreTool.Name] = RetrievalLore,
            [RulesTool.Name] = RetrievalLore,
            // filter / lookup over structured entities
            ["search_entities"] = StructuredLookup,
            ["list_entities"] = StructuredLookup,
            ["get_entity"] = StructuredLookup,
            // deterministic character-resolution engine
            [CharacterFeatureTool.Name] = CharacterResolution,
            [MulticlassTool.Name] = CharacterResolution,
            // deterministic calculators
            [CraftingTool.Name] = Calculators,
            // generation / advice / design
            [NpcTool.Name] = Generation,
            [NpcPartyTool.Name] = Generation,
            [SessionPrepTool.Name] = Generation,
            [DowntimeTool.Name] = Generation,
            // also offered on top of any group when QuerySignals.IsLevelUp matches (see QueryRouter)
            [LevelUpTool.Name] = Generation,
            [BuildRecommendationTool.Name] = Generation,
            [BuildCritiqueTool.Name] = Generation,
            [RateEncounterTool.Name] = Generation,
            [BuildEncounterTool.Name] = Generation,
        };

    /// <summary>All group keys — used to build the exemplar index and validate options.</summary>
    public static readonly IReadOnlyList<string> All =
        [RetrievalLore, StructuredLookup, CharacterResolution, Calculators, Generation];
}