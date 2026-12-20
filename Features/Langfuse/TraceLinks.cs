using DndMcpAICsharpFun.Features.Chat;

using DndMcpAICsharpFun.Infrastructure.Langfuse;

using Microsoft.Extensions.AI;

namespace DndMcpAICsharpFun.Features.Langfuse;

/// <summary>Decides the Langfuse trace link a page may show; null means show nothing.</summary>
public static class TraceLinks
{
    public static string? For(LangfuseOptions options, string? traceId) => options.TraceUrl(traceId);

    /// <summary>The link for a chat message that carries a trace id (live or reloaded).</summary>
    public static string? ForMessage(LangfuseOptions options, ChatMessage message) =>
        message.AdditionalProperties?.TryGetValue(ChatTraceLink.Key, out var id) == true
            ? options.TraceUrl(id as string)
            : null;
}
