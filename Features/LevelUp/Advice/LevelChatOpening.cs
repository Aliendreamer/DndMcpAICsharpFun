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

    /// <summary>The message holds the app's opening for this hero.</summary>
    public static bool IsIn(string message, string heroName) =>
        Regex.IsMatch(
            message, Regex.Escape(Start + heroName + Middle) + @"\d",
            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
}
