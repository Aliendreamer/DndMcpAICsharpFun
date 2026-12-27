namespace DndMcpAICsharpFun.Features.Cosmere.Search;

/// <param name="World">"Stormlight" or "Mistborn", as the book was added; null for a book of both worlds.</param>
/// <param name="PrintedPage">The page as the book prints it; the record's own page is the PDF's.</param>
public sealed record CosmereEntry(
    string Slug, string Book, string? World, int? Era, CosmereRecord Record, string Text, string Hash, int PrintedPage);