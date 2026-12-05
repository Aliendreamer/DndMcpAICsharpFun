namespace DndMcpAICsharpFun.Domain;

/// <summary>A personal, revocable MCP API key that identifies a user to the /mcp server. Only the SHA-256 hash is stored.</summary>
public sealed class McpApiKey
{
    public long Id { get; set; }
    public long UserId { get; set; }
    public string Name { get; set; } = "";
    public string KeyHash { get; set; } = "";
    public string Prefix { get; set; } = "";
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset? LastUsedAt { get; set; }
    public DateTimeOffset? RevokedAt { get; set; }
}
