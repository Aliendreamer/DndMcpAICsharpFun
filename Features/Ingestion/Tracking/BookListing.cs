using DndMcpAICsharpFun.Domain;

namespace DndMcpAICsharpFun.Features.Ingestion.Tracking;

/// <summary>
/// A filtered, ordered (by name) slice of the book registry. <paramref name="Search"/> is a case-insensitive
/// "contains" on the display name or the 5etools source key. The slice starts at <paramref name="Offset"/> when
/// given, else at the start of <paramref name="Page"/> (1-based).
/// </summary>
public sealed record BookListQuery(
    string? Search, DndVersion? Edition, int Page, int PageSize, int? Offset = null, GameSystem? Game = null)
{
    public int Skip => Math.Max(0, Offset ?? (Math.Max(1, Page) - 1) * PageSize);
}

/// <summary>Reads the <c>edition</c> filter: "2014", "2024" or an enum name such as "Edition2024"; empty means no filter.</summary>
public static class BookEditionFilter
{
    public static bool TryParse(string? text, out DndVersion? edition)
    {
        edition = null;
        if (string.IsNullOrWhiteSpace(text)) return true;
        var wanted = text.Trim();
        foreach (var version in Enum.GetValues<DndVersion>())
        {
            var name = version.ToString();
            if (name.Equals(wanted, StringComparison.OrdinalIgnoreCase)
                || name.EndsWith(wanted, StringComparison.OrdinalIgnoreCase) && wanted.All(char.IsDigit))
            {
                edition = version;
                return true;
            }
        }
        return false;
    }

    /// <summary>The short form used in the page URL and the edition selector ("2014"), or empty for no filter.</summary>
    public static string ToQueryValue(DndVersion? edition) =>
        edition is { } v ? new string(v.ToString().Where(char.IsDigit).ToArray()) : "";
}

/// <summary>Told by the tracker when book records are added or removed, so cached book lists are dropped.</summary>
public interface IBookListInvalidator
{
    void Invalidate();
}

public sealed record BookRecordPage(IReadOnlyList<IngestionRecord> Items, int Total);