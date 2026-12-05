namespace DndMcpAICsharpFun.Features.Mcp;

public enum McpCallerKind { Service, User }

/// <summary>Who is calling the MCP server: the shared service key, or a user's personal key.</summary>
public sealed record McpCallerInfo(McpCallerKind Kind, long? UserId);

/// <summary>The caller of the current HTTP request, as established by <see cref="McpAuthMiddleware"/>.</summary>
public interface IMcpCaller
{
    McpCallerInfo? Current { get; }
}

public sealed class McpCaller(IHttpContextAccessor accessor) : IMcpCaller
{
    public const string ItemKey = "McpCaller";

    public McpCallerInfo? Current =>
        accessor.HttpContext?.Items.TryGetValue(ItemKey, out var v) == true ? v as McpCallerInfo : null;
}
