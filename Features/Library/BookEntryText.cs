namespace DndMcpAICsharpFun.Features.Library;

/// <summary>Text shown for a book entry in the reader's search results.</summary>
public static class BookEntryText
{
    /// <summary>The page label for an entry, such as "p. 217".</summary>
    public static string PageLabel(int pdfPage) => $"p. {pdfPage}";
}
