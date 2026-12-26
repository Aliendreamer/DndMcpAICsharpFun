using System.Text.RegularExpressions;

namespace DndMcpAICsharpFun.Features.LevelUp.Advice;

/// <summary>What "Talk it over in the chat" puts in the message box, and how it is found again in the conversation. The
/// player may add words around it; the part that names the hero and the levels says which talk it is.</summary>
public static class LevelChatOpening
{
    private const string Start = "Help me plan the level-up of ";
    private const string Middle = " from level ";

    public static string For(string heroName, int level, int target, long snapshotId, IReadOnlyList<string> asks) =>
        $"{Start}{heroName}{Middle}{level} to {target} (hero snapshot {snapshotId}). "
        + (asks.Count > 0 ? $"What each level asks: {string.Join("; ", asks)}. " : "")
        + "Recommend picks and explain why.";

    /// <summary>The app's opening in a message: the hero it names and the snapshot (null when the player cut that part);
    /// null when the message holds none.</summary>
    public static (string Hero, long? Snapshot)? Read(string message)
    {
        var m = Regex.Match(
            message,
            Regex.Escape(Start) + @"(?<hero>[^\n]+?)" + Regex.Escape(Middle)
            + @"\d+(?: to \d+ \(hero snapshot (?<snapshot>\d+)\))?",
            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
        if (!m.Success) return null;
        return (m.Groups["hero"].Value,
            long.TryParse(m.Groups["snapshot"].Value, out var snapshot) ? snapshot : null);
    }
}
