namespace DndMcpAICsharpFun.Domain;

/// <summary>The PDF page a user last read in a book. One row per user and book.</summary>
public sealed class BookReadingPosition
{
    public long Id { get; set; }
    public long UserId { get; set; }
    public string BookKey { get; set; } = "";
    public int PdfPage { get; set; }
    public DateTime UpdatedAt { get; set; }
}