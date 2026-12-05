namespace DndMcpAICsharpFun.Features.Chat;

/// <summary>
/// Reads whether a player's message asks about a creature's or place's lore (behaviour, history, ecology, society)
/// rather than its numbers. The one list of phrases; the named-entity backstop asks get_entity for the lore on a match.
/// </summary>
public static class LoreQuestions
{
    /// <summary>
    /// Lower-case phrases; a <c>*</c> stands for any words between the parts, which must appear in this order.
    /// </summary>
    internal static readonly string[] Phrases =
    [
        "lore", "history", "behaviour", "behavior", "ecology", "society", "culture", "tell me about",
        "what is * like", "what do * want", "where do * live",
    ];

    public static bool IsLoreQuestion(string? message)
    {
        if (string.IsNullOrWhiteSpace(message)) return false;
        return Phrases.Any(p => Matches(message, p));
    }

    private static bool Matches(string message, string phrase)
    {
        var at = 0;
        foreach (var part in phrase.Split('*', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries))
        {
            var found = message.IndexOf(part, at, StringComparison.OrdinalIgnoreCase);
            if (found < 0) return false;
            at = found + part.Length;
        }
        return true;
    }
}
