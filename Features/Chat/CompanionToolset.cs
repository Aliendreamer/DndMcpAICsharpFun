using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Chat.Tools;
using DndMcpAICsharpFun.Features.Mcp;

using Microsoft.Extensions.AI;

namespace DndMcpAICsharpFun.Features.Chat;

/// <summary>
/// The per-user companion tools (character resolution, encounters, build advice, lore, rules, downtime,
/// NPCs, session prep, crafting), one class each in <c>Tools/</c>, offered to the chat and the MCP server alike.
/// Scoped: several of the services the tools use are scoped.
/// </summary>
public sealed class CompanionToolset(IEnumerable<ICompanionTool> tools) : ICompanionTools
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

    /// <summary>Only the companion functions, bound to <paramref name="uid"/> and <paramref name="edition"/>.</summary>
    public IReadOnlyList<AITool> CompanionTools(long uid, DndVersion edition, bool explicitEdition = false)
    {
        var ctx = new CompanionToolContext(uid, edition, explicitEdition);
        return [.. tools.Select(t => t.Create(ctx))];
    }
}
