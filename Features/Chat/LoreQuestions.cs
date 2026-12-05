using System.Text.RegularExpressions;

namespace DndMcpAICsharpFun.Features.Chat;

/// <summary>
/// Reads whether a player's message asks about a creature's or place's lore (behaviour, history, ecology, society)
/// rather than its numbers. The one list of phrases; the named-entity backstop asks get_entity for the lore on a match.
/// </summary>
public static class LoreQuestions
{
    /// <summary>The most words a <c>*</c> may stand for.</summary>
    private const int MaxGapWords = 4;

    /// <summary>
    /// Lower-case phrases matched as whole words; a <c>*</c> stands for up to <see cref="MaxGapWords"/> words
    /// within one sentence between the parts.
    /// </summary>
    internal static readonly string[] Phrases =
    [
        "lore", "history", "behaviour", "behavior", "ecology", "society", "culture", "tell me about",
        "what is * like", "what do * want", "where do * live",
    ];

    private static readonly Regex[] Patterns = [.. Phrases.Select(ToRegex)];

    public static bool IsLoreQuestion(string? message) =>
        !string.IsNullOrWhiteSpace(message) && Patterns.Any(p => p.IsMatch(message));

    private static Regex ToRegex(string phrase)
    {
        // A gap word holds no sentence punctuation, so a gap cannot cross a full stop, question or exclamation mark.
        var gap = $@"(?:\s+[\w'’-]+){{0,{MaxGapWords}}}\s+";
        var parts = phrase.Split('*', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries)
            .Select(p => Regex.Escape(p).Replace(@"\ ", @"\s+"));
        return new Regex($@"\b{string.Join(gap, parts)}\b",
            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.Compiled, TimeSpan.FromSeconds(1));
    }
}
