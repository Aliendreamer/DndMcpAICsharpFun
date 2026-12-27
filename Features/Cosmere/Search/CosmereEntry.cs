namespace DndMcpAICsharpFun.Features.Cosmere.Search;

/// <param name="World">"Stormlight" or "Mistborn", from the book's slug; null for another book.</param>
/// <param name="PrintedPage">The page as the book prints it; the record's own page is the PDF's.</param>
public sealed record CosmereEntry(
    string Slug, string Book, string? World, int? Era, CosmereRecord Record, string Text, string Hash, int PrintedPage);