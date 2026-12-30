using DndMcpAICsharpFun.Features.Chat;

namespace DndMcpAICsharpFun.Domain;

public sealed class ChatTurn
{
    public long Id { get; set; }
    public long UserId { get; set; }
    public long? CampaignId { get; set; }
    public long? HeroId { get; set; }
    /// <summary>The game of the chat tab the message belongs to.</summary>
    public GameSystem GameSystem { get; set; }
    public string Role { get; set; } = string.Empty;   // "user" | "assistant"
    public string Content { get; set; } = string.Empty;
    /// <summary>The book pages an assistant answer cites; null for user turns and turns saved before this existed.</summary>
    public List<ChatSource>? Sources { get; set; }
    /// <summary>The ids of the entries an assistant answer shows as cards; null for user turns and turns saved before this existed.</summary>
    public List<string>? Cards { get; set; }
    /// <summary>The Langfuse trace id (32 hex) of the question an assistant answer replies to; null for user turns and untraced turns.</summary>
    public string? TraceId { get; set; }
    public DateTime CreatedAt { get; set; }
}