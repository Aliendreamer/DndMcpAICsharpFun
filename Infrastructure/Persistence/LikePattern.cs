namespace DndMcpAICsharpFun.Infrastructure.Persistence;

/// <summary>Builds <c>ILIKE</c> patterns from user-typed text, so a typed <c>%</c> or <c>_</c> matches itself.</summary>
public static class LikePattern
{
    /// <summary>The escape character to pass as the third argument of <c>EF.Functions.ILike</c>.</summary>
    public const string Escape = "\\";

    /// <summary>A "contains" pattern for <paramref name="text"/> (already trimmed and non-empty).</summary>
    public static string Contains(string text) =>
        "%" + text.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_") + "%";
}