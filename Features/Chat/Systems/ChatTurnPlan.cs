using Microsoft.Extensions.AI;

namespace DndMcpAICsharpFun.Features.Chat.Systems;

/// <summary>How a game wants one turn asked.</summary>
public sealed record ChatTurnPlan
{
    /// <summary>Set when the app answers without the model ("which book?").</summary>
    public string? Reply { get; init; }

    public IReadOnlyList<AskedBook>? AskedBooks { get; init; }

    public required IReadOnlyList<ChatMessage> Conversation { get; init; }

    /// <summary>System messages that follow the conversation notes.</summary>
    public required IReadOnlyList<string> Notes { get; init; }

    public required IReadOnlyList<AITool> Tools { get; init; }

    /// <summary>What the first request offers.</summary>
    public required IReadOnlyList<AITool> Offered { get; init; }

    /// <summary>What the app itself may run.</summary>
    public required IReadOnlyList<AITool> Callable { get; init; }

    /// <summary>Of the request's options.</summary>
    public required IReadOnlyDictionary<string, object?> Properties { get; init; }

    /// <summary>The calls the app makes itself for a question the model answered without a tool.</summary>
    public required Func<string, IReadOnlyList<(string Name, Dictionary<string, object?> Arguments)>> Lookups { get; init; }

    public required Func<string, IReadOnlyList<ToolCallTrace>, (IReadOnlyList<ChatSource> Sources, IReadOnlyList<string> Cards)> Cite { get; init; }

    /// <summary>A plan that is only the app's own answer.</summary>
    public static ChatTurnPlan Answered(
        string reply, IReadOnlyList<AskedBook> books, IReadOnlyList<ChatMessage> conversation) => new()
        {
            Reply = reply,
            AskedBooks = books,
            Conversation = conversation,
            Notes = [],
            Tools = [],
            Offered = [],
            Callable = [],
            Properties = new Dictionary<string, object?>(),
            Lookups = static _ => [],
            Cite = static (_, _) => ([], []),
        };
}