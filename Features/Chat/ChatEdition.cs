using System.Text.RegularExpressions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Retrieval;

using Microsoft.Extensions.AI;

namespace DndMcpAICsharpFun.Features.Chat;

/// <summary>Works out which edition of the rules a conversation uses (the newest player message that names
/// one wins, 2014 when none does) and writes the system note that tells the model.</summary>
public static class ChatEdition
{
    private static readonly Regex Year2024 = new(@"(?<![\w.])(2024|2025|5\.5e)(?![\w])", RegexOptions.IgnoreCase | RegexOptions.Compiled);
    private static readonly Regex Year2014 = new(@"(?<![\w.])2014(?![\w])", RegexOptions.Compiled);

    public static DndVersion Resolve(IReadOnlyList<ChatMessage> conversation)
    {
        foreach (var message in conversation.Reverse())
        {
            if (message.Role != ChatRole.User) continue;
            if (Named(message.Text ?? string.Empty) is { } edition) return edition;
        }
        return DndVersion.Edition2014;
    }

    /// <summary>The edition one message names; null when it names none. 2024 wins when both appear.</summary>
    public static DndVersion? Named(string text)
    {
        var core = BookMentions.Find(CapitalKeysOnly(text)).Where(b => b.IsCore).ToList();
        if (Year2024.IsMatch(text) || core.Any(b => b.Version == DndVersion.Edition2024))
            return DndVersion.Edition2024;
        if (Year2014.IsMatch(text) || core.Any(b => b.Version == DndVersion.Edition2014))
            return DndVersion.Edition2014;
        return null;
    }

    // "dmg" is damage and "mm" a unit in ordinary player text: a book key names a book only in capitals.
    private static readonly Regex CoreKey = new(@"\b(PHB|MM|DMG|XPHB|XDMG|XMM)\b", RegexOptions.IgnoreCase | RegexOptions.Compiled);

    private static string CapitalKeysOnly(string text) =>
        CoreKey.Replace(text, m => m.Value == m.Value.ToUpperInvariant() ? m.Value : " ");

    public static string Note(DndVersion edition)
    {
        var e = Year(edition);
        var o = Year(edition == DndVersion.Edition2024 ? DndVersion.Edition2014 : DndVersion.Edition2024);
        return $"Two editions of the D&D rules are loaded: 2014 and 2024. This chat uses the {e} rules. "
            + $"Every search result starts with its edition, [2014] or [2024]. Answer from the [{e}] results. "
            + $"If a [{o}] result shows that the {o} version of the rule you were asked about differs, add one short line saying how. "
            + "Lore (places, gods, history) holds for both editions.";
    }

    public static string Year(DndVersion edition) => EditionOrder.Year(edition);

    public static DndVersion? Parse(string? value) => EditionOrder.Parse(value);
}
