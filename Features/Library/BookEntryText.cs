namespace DndMcpAICsharpFun.Features.Library;

/// <summary>How a page of a book is named to people.</summary>
public static class BookEntryText
{
    /// <summary>
    /// The number printed on the page, as the reader's page box shows it; the PDF's own, named as such, where none is
    /// printed or the book's <paramref name="offset"/> (PDF page minus printed page) is not known.
    /// </summary>
    public static string PageNumber(int pdfPage, int? offset) =>
        pdfPage - offset is > 0 and var printed ? $"{printed}" : $"{pdfPage} (PDF)";

    /// <summary>The page label for an entry, such as "p. 217".</summary>
    public static string PageLabel(int pdfPage, int? offset) => $"p. {PageNumber(pdfPage, offset)}";
}