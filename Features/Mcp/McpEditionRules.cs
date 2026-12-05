using System.Text.Json;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;

namespace DndMcpAICsharpFun.Features.Mcp;

/// <summary>
/// Which tools need an explicit edition over MCP, how the value is read, and where a missing one may come
/// from (the caller's own campaign). Chat tool schemas are untouched; this is the MCP-only layer.
/// </summary>
public sealed class McpEditionRules(CampaignRepository campaigns, HeroRepository heroes)
{
    public const string RequiredError = "edition is required: \"2014\" or \"2024\"";
    public const string BadValueError = "edition must be the string \"2014\" or \"2024\"";

    /// <summary>Core-book tools: a missing edition is an error (unless an owned campaign supplies it).</summary>
    public static IReadOnlySet<string> Required { get; } = new HashSet<string>
    {
        "ask_rules", "search_dnd", "search_entities", "list_entities", "build_encounter", "rate_encounter",
        "plan_level_up", "recommend_build", "critique_build", "resolve_character_feature",
        "multiclass_prerequisites", "generate_npc", "generate_npc_party", "prep_session",
        "calculate_crafting",
    };

    /// <summary>Edition-neutral tools: the edition may be omitted.</summary>
    public static IReadOnlySet<string> Optional { get; } = new HashSet<string>
    {
        "ask_setting_lore", "search_lore", "get_entity", "search_web",
        // Downtime sources (XGE, DMG) are 2014-only and the chat passes no edition, so none is required.
        "plan_downtime",
    };

    /// <summary>Only JSON strings "2014" / "2024"; never numbers and never enum names.</summary>
    public static bool TryParse(JsonElement? value, out DndVersion edition, out string? error)
    {
        edition = default;
        error = null;
        if (value is not { } v || v.ValueKind is JsonValueKind.Undefined or JsonValueKind.Null)
        {
            error = RequiredError;
            return false;
        }

        if (v.ValueKind == JsonValueKind.String)
        {
            switch (v.GetString())
            {
                case "2014": edition = DndVersion.Edition2014; return true;
                case "2024": edition = DndVersion.Edition2024; return true;
            }
        }

        error = BadValueError;
        return false;
    }

    /// <summary>
    /// The edition a call runs in: the explicit argument, else the caller's own campaign's (from
    /// <c>campaignId</c> or the campaign of <c>heroSnapshotId</c>), else an error for a required tool, else null.
    /// </summary>
    public async Task<(DndVersion? Edition, string? Error)> ResolveAsync(
        string toolName, IReadOnlyDictionary<string, JsonElement> args, long userId, CancellationToken ct)
    {
        if (args.TryGetValue("edition", out var raw) && raw.ValueKind is not (JsonValueKind.Null or JsonValueKind.Undefined))
        {
            return TryParse(raw, out var explicitEdition, out var error) ? (explicitEdition, null) : (null, error);
        }

        if (args.TryGetValue("campaignId", out var cid) && cid.ValueKind == JsonValueKind.Number && cid.TryGetInt64(out var campaignId))
        {
            var campaign = await campaigns.GetByIdAsync(campaignId, userId);
            if (campaign is not null) return (campaign.Edition, null);
        }

        if (args.TryGetValue("heroSnapshotId", out var sid) && sid.ValueKind == JsonValueKind.Number && sid.TryGetInt64(out var snapshotId))
        {
            var found = await heroes.GetSnapshotWithEditionForUserAsync(snapshotId, userId);
            if (found is { } f) return (f.Edition, null);
        }

        return Required.Contains(toolName) ? (null, RequiredError) : (null, null);
    }
}
