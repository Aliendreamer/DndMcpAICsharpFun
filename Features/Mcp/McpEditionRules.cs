using System.Text.Json;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;

namespace DndMcpAICsharpFun.Features.Mcp;

/// <summary>An edition was resolved for the call.</summary>
public sealed record ResolvedEdition(DndVersion Edition);

/// <summary>No edition was given or found, and the tool does not require one.</summary>
public sealed record NoEdition;

/// <summary>The edition is missing (required tool) or invalid; <see cref="Message"/> is the tool-error text.</summary>
public sealed record EditionError(string Message);

/// <summary>Result of <see cref="McpEditionRules.ResolveAsync"/>. Switch over it exhaustively.</summary>
public readonly union EditionResolution(ResolvedEdition, NoEdition, EditionError);

/// <summary>
/// Which tools need an explicit edition over MCP, how the value is read, and where a missing one may come
/// from (a campaign the caller has a role in). Chat tool schemas are untouched; this is the MCP-only layer.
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

    public const string Edition2014Text = "2014";
    public const string Edition2024Text = "2024";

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
                case Edition2014Text: edition = DndVersion.Edition2014; return true;
                case Edition2024Text: edition = DndVersion.Edition2024; return true;
            }
        }

        error = BadValueError;
        return false;
    }

    /// <summary>
    /// The edition a call runs in: the explicit argument, else the edition of a campaign the caller has a role in (from
    /// <c>campaignId</c> or the campaign of <c>heroSnapshotId</c>), else an error for a required tool, else null.
    /// </summary>
    public async Task<EditionResolution> ResolveAsync(
        string toolName, IReadOnlyDictionary<string, JsonElement> args, long userId, CancellationToken ct)
    {
        if (args.TryGetValue("edition", out var raw) && raw.ValueKind is not (JsonValueKind.Null or JsonValueKind.Undefined))
        {
            if (TryParse(raw, out var explicitEdition, out var error)) return new ResolvedEdition(explicitEdition);
            return new EditionError(error!);
        }

        if (args.TryGetValue("campaignId", out var cid) && cid.ValueKind == JsonValueKind.Number && cid.TryGetInt64(out var campaignId))
        {
            try
            {
                var campaign = await campaigns.GetForChatAsync(campaignId, userId);
                if (campaign is not null) return new ResolvedEdition(campaign.DndEdition);
            }
            catch (OtherGameException ex)
            {
                return new EditionError(ex.Message);
            }
        }

        if (args.TryGetValue("heroSnapshotId", out var sid) && sid.ValueKind == JsonValueKind.Number && sid.TryGetInt64(out var snapshotId))
        {
            var found = await heroes.GetSnapshotWithEditionForUserAsync(snapshotId, userId);
            if (found is { } f) return new ResolvedEdition(f.Edition);
        }

        if (Required.Contains(toolName)) return new EditionError(RequiredError);
        return new NoEdition();
    }
}