using System.Text.Json;
using System.Text.Json.Nodes;

using DndMcpAICsharpFun.Domain;

using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;

using ModelContextProtocol;
using ModelContextProtocol.Protocol;
using ModelContextProtocol.Server;

namespace DndMcpAICsharpFun.Features.Mcp;

/// <summary>The companion tools bound to one user and edition (the chat's per-user tools).</summary>
public interface ICompanionTools
{
    /// <param name="explicitEdition">True when the MCP caller passed <c>edition</c>: it then wins over an owned campaign's.</param>
    IReadOnlyList<AITool> CompanionTools(long userId, DndVersion edition, bool explicitEdition = false);
}

/// <summary>
/// The edition a personal-key MCP call resolved to, for lookup tools whose signature has no edition parameter
/// (list_entities). Stored on the HTTP request, so it is per request whichever DI scope the tool is built in.
/// Never set for shared-key or chat callers.
/// </summary>
public sealed class McpRequestEdition(IHttpContextAccessor accessor)
{
    private const string Key = "McpRequestEdition";

    public DndVersion? Edition
    {
        get => accessor.HttpContext?.Items.TryGetValue(Key, out var v) == true && v is DndVersion e ? e : null;
        set { if (accessor.HttpContext is { } c) c.Items[Key] = value; }
    }
}

/// <summary>
/// The MCP tool surface per caller: the shared key sees the six lookup tools unchanged; a personal key also gets
/// the chat's companion tools, acting as the key's user, each with an explicit <c>edition</c> argument.
/// Caller identity is read from the CURRENT request on every list/call, never captured at session initialize.
/// </summary>
public static class McpCallerTools
{
    private static readonly HashSet<string> LookupTools = new()
    {
        "search_dnd", "search_entities", "list_entities", "get_entity", "search_lore", "search_web",
    };

    // Lookup tools whose method already takes `edition`; the resolved value is passed to them.
    private static readonly HashSet<string> LookupsTakingEdition = new() { "search_dnd", "search_entities", "search_lore" };

    public static IMcpServerBuilder AddCallerSurface(this IMcpServerBuilder builder) =>
        builder.WithRequestFilters(f => f
            .AddListToolsFilter(ListFilter)
            .AddCallToolFilter(CallFilter));

    private static bool IsCompanion(string name) =>
        !LookupTools.Contains(name)
        && (McpEditionRules.Required.Contains(name) || McpEditionRules.Optional.Contains(name));

    // The request's own service scope (scoped services such as IMcpCaller read the current HttpContext).
    private static IServiceProvider Scope(IServiceProvider? services) =>
        services?.GetService<IHttpContextAccessor>()?.HttpContext?.RequestServices
        ?? services
        ?? throw new InvalidOperationException("No service provider on the MCP request.");

    private static McpCallerInfo? CurrentCaller(IServiceProvider scope) =>
        scope.GetRequiredService<IMcpCaller>().Current;

    private static McpRequestHandler<ListToolsRequestParams, ListToolsResult> ListFilter(
        McpRequestHandler<ListToolsRequestParams, ListToolsResult> next) =>
        async (ctx, ct) =>
        {
            var result = await next(ctx, ct);
            var scope = Scope(ctx.Services);
            if (CurrentCaller(scope) is not { Kind: McpCallerKind.User, UserId: { } userId })
                return result;

            var tools = new List<Tool>();
            foreach (var tool in result.Tools)
            {
                // Copy: the registered tools' protocol objects are shared with service callers.
                var copy = Clone(tool);
                copy.InputSchema = WithEdition(copy.InputSchema, McpEditionRules.Required.Contains(copy.Name));
                tools.Add(copy);
            }

            foreach (var fn in scope.GetRequiredService<ICompanionTools>()
                         .CompanionTools(userId, DndVersion.Edition2014).OfType<AIFunction>())
            {
                var protocol = McpServerTool.Create(fn).ProtocolTool;
                protocol.InputSchema = WithEdition(protocol.InputSchema, McpEditionRules.Required.Contains(fn.Name));
                tools.Add(protocol);
            }

            return new ListToolsResult { Tools = tools, NextCursor = result.NextCursor, Meta = result.Meta };
        };

    private static McpRequestHandler<CallToolRequestParams, CallToolResult> CallFilter(
        McpRequestHandler<CallToolRequestParams, CallToolResult> next) =>
        async (ctx, ct) =>
        {
            var name = ctx.Params?.Name ?? "";
            var scope = Scope(ctx.Services);
            var caller = CurrentCaller(scope);

            if (caller is not { Kind: McpCallerKind.User, UserId: { } userId })
                return IsCompanion(name) ? Error($"unknown tool: {name}") : await next(ctx, ct);

            if (!McpEditionRules.Required.Contains(name) && !McpEditionRules.Optional.Contains(name))
                return await next(ctx, ct);

            var args = ctx.Params!.Arguments is { } a
                ? new Dictionary<string, JsonElement>(a)
                : new Dictionary<string, JsonElement>();
            var resolution = await scope.GetRequiredService<McpEditionRules>()
                .ResolveAsync(name, args, userId, ct);
            if (resolution is EditionError editionError) return Error(editionError.Message);
            DndVersion? edition = resolution switch
            {
                ResolvedEdition resolved => resolved.Edition,
                NoEdition => null,
                EditionError => null,
            };

            if (!IsCompanion(name))
            {
                if (edition is { } e)
                {
                    // Tools whose signature has no edition (list_entities) read it from the request holder.
                    scope.GetRequiredService<McpRequestEdition>().Edition = e;
                    if (LookupsTakingEdition.Contains(name))
                        args["edition"] = JsonSerializer.SerializeToElement(e == DndVersion.Edition2024 ? "2024" : "2014");
                }
                if (!LookupsTakingEdition.Contains(name)) args.Remove("edition");
                ctx.Params.Arguments = args;
                return await next(ctx, ct);
            }

            var explicitEdition = args.TryGetValue("edition", out var given)
                && given.ValueKind is not (JsonValueKind.Null or JsonValueKind.Undefined);
            args.Remove("edition");
            var fn = scope.GetRequiredService<ICompanionTools>()
                .CompanionTools(userId, edition ?? DndVersion.Edition2014, explicitEdition)
                .OfType<AIFunction>().FirstOrDefault(f => f.Name == name);
            if (fn is null) return Error($"unknown tool: {name}");

            ctx.Params.Arguments = args;
            return await McpServerTool.Create(fn).InvokeAsync(ctx, ct);
        };

    private static CallToolResult Error(string message) =>
        new() { IsError = true, Content = [new TextContentBlock { Text = message }] };

    private static Tool Clone(Tool tool) =>
        JsonSerializer.Deserialize<Tool>(
            JsonSerializer.Serialize(tool, McpJsonUtilities.DefaultOptions), McpJsonUtilities.DefaultOptions)!;

    /// <summary>The schema plus an <c>edition</c> string property ("2014" | "2024"), listed in required when asked.</summary>
    internal static JsonElement WithEdition(JsonElement schema, bool required)
    {
        var root = JsonNode.Parse(schema.GetRawText())!.AsObject();
        var props = root["properties"] as JsonObject ?? new JsonObject();
        root["properties"] = props;
        props["edition"] = new JsonObject
        {
            ["type"] = "string",
            ["enum"] = new JsonArray("2014", "2024"),
            ["description"] = "D&D edition to answer for: \"2014\" or \"2024\".",
        };
        if (required)
        {
            var req = root["required"] as JsonArray ?? new JsonArray();
            if (!req.Any(n => n?.GetValue<string>() == "edition")) req.Add("edition");
            root["required"] = req;
        }
        return JsonSerializer.SerializeToElement(root);
    }
}
