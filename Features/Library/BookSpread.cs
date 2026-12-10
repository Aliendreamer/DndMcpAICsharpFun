namespace DndMcpAICsharpFun.Features.Library;

/// <summary>Page arithmetic for the reader: which PDF pages share a screen and where a turn lands.
/// Page 1 (the cover) is alone; otherwise the left page is the one whose printed number
/// (<c>pdfPage - offset</c>) is even, as in a printed book.</summary>
public static class BookSpread
{
    /// <summary>The 1 or 2 PDF pages shown together, left first. A partner that is the cover or past the end is left out.</summary>
    public static IReadOnlyList<int> Pages(int pdfPage, int pageCount, int offset)
    {
        var page = Clamp(pdfPage, pageCount);
        if (page == 1) return [1];

        var left = (page - offset) % 2 == 0 ? page : page - 1;
        var right = left + 1;
        if (left <= 1) return right <= pageCount ? [right] : [page];
        return right <= pageCount ? [left, right] : [left];
    }

    /// <summary>The first page of the spread (or the page, when <paramref name="single"/>) reached by turning
    /// forward (<paramref name="direction"/> above 0) or back; the page itself when there is nowhere to go.</summary>
    public static int Turn(int pdfPage, int pageCount, int offset, int direction, bool single)
    {
        var page = Clamp(pdfPage, pageCount);
        var step = direction > 0 ? 1 : -1;
        if (single) return Clamp(page + step, pageCount);

        var pages = Pages(page, pageCount, offset);
        var target = step > 0 ? pages[^1] + 1 : pages[0] - 1;
        if (target < 1 || target > pageCount) return page;
        return Pages(target, pageCount, offset)[0];
    }

    /// <summary>The page forced into 1..<paramref name="pageCount"/>.</summary>
    public static int Clamp(int pdfPage, int pageCount) => Math.Clamp(pdfPage, 1, Math.Max(1, pageCount));
}