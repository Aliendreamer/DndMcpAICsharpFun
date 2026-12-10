using System.Globalization;

namespace DndMcpAICsharpFun.Features.Library;

/// <summary>Picks the PDF page the reader opens on.</summary>
public static class ReaderStart
{
    /// <summary>A valid requested printed page wins, then the saved PDF page (clamped to the count when known), then 1.</summary>
    /// <param name="requested">The <c>?page=</c> value, a printed page.</param>
    /// <param name="saved">The user's saved PDF page.</param>
    /// <param name="pageCount">The PDF's page count; null when unknown.</param>
    /// <param name="toPdfPage">Maps a printed page to a PDF page; null when the book's offset is unknown.</param>
    public static int Page(string? requested, int? saved, int? pageCount, Func<int, int?> toPdfPage)
    {
        if (int.TryParse(requested, NumberStyles.None, CultureInfo.InvariantCulture, out var printed)
            && printed >= 1
            && toPdfPage(printed) is { } pdf
            && pdf >= 1
            && (pageCount is null || pdf <= pageCount))
            return pdf;

        if (saved is >= 1)
            return pageCount is { } count ? BookSpread.Clamp(saved.Value, count) : saved.Value;

        return 1;
    }
}