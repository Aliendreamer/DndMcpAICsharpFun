using DndMcpAICsharpFun.Infrastructure.Persistence.DbSession;

namespace DndMcpAICsharpFun.Features.Cosmere;

/// <summary>
/// Who sees an adventure, and where one stands inside another book. Without a known admin it is hidden, so a forgotten
/// case shows too little, never too much.
/// </summary>
public static class CosmereAdventures
{
    // The adventure in the second Chasmfiend magazine, by PDF page. The rest of the magazine is for everyone.
    private const string Magazine = "chasmfiend-magazine-2";

    private const string FirstMagazine = "chasmfiend-magazine-1";
    private const int FirstPage = 18;
    private const int LastPage = 21;

    /// <summary>A signed-in admin only: not background work, and not a look-only view.</summary>
    public static bool VisibleTo(DbSessionState? session) =>
        session is { Mode: DbSessionMode.User, IsAdmin: true, ReadOnly: false };

    /// <summary>Why a book can't be added under this short name, or null. Another name of a magazine would leave its
    /// adventure pages open, since they are found by the name.</summary>
    public static string? TitleRefusal(string slug, bool isAdventure) =>
        isAdventure || !slug.Contains("chasmfiend", StringComparison.OrdinalIgnoreCase) || slug is Magazine or FirstMagazine
            ? null
            : "Add a Chasmfiend magazine as \"Chasmfiend Magazine 1\" or \"Chasmfiend Magazine 2\": its adventure pages are found "
              + "by that title.";

    /// <summary>Whether this page of a book is an adventure's, though the book is none.</summary>
    public static bool HidesPage(string slug, int pdfPage) =>
        pdfPage is >= FirstPage and <= LastPage && string.Equals(slug, Magazine, StringComparison.OrdinalIgnoreCase);
}