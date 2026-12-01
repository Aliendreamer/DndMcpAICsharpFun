using System.Text.RegularExpressions;

using DndMcpAICsharpFun.Features.Retrieval;

namespace DndMcpAICsharpFun.Features.Chat;

/// <summary>Recognises which catalog books a piece of text names: a book key as a whole word, a full display
/// name, or a common alias ("xanathars", "tome of foes"). Case-insensitive; apostrophes are ignored.</summary>
public static class BookMentions
{
    private static readonly (string Alias, string Key)[] Aliases =
    [
        ("players handbook", "PHB"), ("monster manual", "MM"), ("dungeon masters guide", "DMG"),
        ("xanathars", "XGE"), ("tashas", "TCE"), ("tome of foes", "MTF"),
        ("monsters of the multiverse", "MPMM"), ("fizbans", "FTD"), ("van richtens", "VRGR"),
        ("wildemount", "EGW"), ("eberron", "ERLW"), ("ravnica", "GGR"), ("strixhaven", "SCC"),
        ("sword coast", "SCAG"), ("bigby", "BGG"), ("elemental evil", "EEPC"),
    ];

    /// <summary>Catalog books the text names, in catalog order, distinct.</summary>
    public static IReadOnlyList<BookInfo> Find(string text)
    {
        var padded = " " + Normalise(text) + " ";
        var aliasKeys = Aliases.Where(a => padded.Contains(" " + a.Alias + " ", StringComparison.Ordinal))
            .Select(a => a.Key).ToHashSet(StringComparer.Ordinal);
        return BookCatalog.All.Where(b =>
                aliasKeys.Contains(b.Key)
                || padded.Contains(" " + Normalise(b.Key) + " ", StringComparison.Ordinal)
                || padded.Contains(" " + Normalise(b.DisplayName) + " ", StringComparison.Ordinal))
            .ToList();
    }

    /// <summary>The catalog entry whose key or display name equals the text, case-insensitive; null when none.</summary>
    public static BookInfo? Resolve(string sourceBook) =>
        BookCatalog.All.FirstOrDefault(b =>
            string.Equals(b.Key, sourceBook, StringComparison.OrdinalIgnoreCase)
            || string.Equals(b.DisplayName, sourceBook, StringComparison.OrdinalIgnoreCase));

    /// <summary>The book's human title.</summary>
    public static string Title(BookInfo book) => book.Key switch
    {
        "PHB" => "Player's Handbook",
        "MM" => "Monster Manual",
        "DMG" => "Dungeon Master's Guide",
        "XPHB" => "Player's Handbook (2024)",
        "XDMG" => "Dungeon Master's Guide (2024)",
        "XMM" => "Monster Manual (2025)",
        _ => book.DisplayName,
    };

    private static string Normalise(string text)
    {
        var lower = text.ToLowerInvariant().Replace("’", "").Replace("'", "");
        return Regex.Replace(lower, @"[^a-z0-9]+", " ").Trim();
    }
}
