namespace DndMcpAICsharpFun.CompanionUI.Pages;

/// <summary>Turns the comma-separated "allowed picks" text of a build row into a list and back.</summary>
public static class BuildRowPicks
{
    /// <summary>Names in order, trimmed, blanks dropped; null when nothing is left.</summary>
    public static IReadOnlyList<string>? ParsePicks(string? text)
    {
        if (string.IsNullOrWhiteSpace(text)) return null;
        var names = text.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
        return names.Length == 0 ? null : names;
    }

    public static string FormatPicks(IReadOnlyList<string>? picks) =>
        picks is null ? string.Empty : string.Join(", ", picks);
}
