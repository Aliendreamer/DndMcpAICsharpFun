namespace DndMcpAICsharpFun.Domain;

/// <summary>Title case the way the books print names: "Cloak of Protection", "Protection from Evil and Good".</summary>
public static class BookTitle
{
    private static readonly HashSet<string> SmallWords = new(StringComparer.Ordinal)
    {
        "a", "an", "and", "as", "at", "by", "for", "from", "in", "into", "of", "on", "or", "the", "to", "with",
    };

    public static string Case(string name) => string.Join(' ', name.Split(' ', StringSplitOptions.RemoveEmptyEntries)
        .Select((word, i) =>
        {
            var lower = word.ToLowerInvariant();
            return i > 0 && SmallWords.Contains(lower) ? lower : char.ToUpperInvariant(lower[0]) + lower[1..];
        }));
}
