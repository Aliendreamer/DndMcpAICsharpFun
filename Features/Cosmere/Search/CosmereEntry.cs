namespace DndMcpAICsharpFun.Features.Cosmere.Search;

/// <param name="World">A world's name such as "Stormlight", as the book was added; null for a book of more than one.</param>
/// <param name="PrintedPage">The page as the book prints it; the record's own page is the PDF's.</param>
/// <param name="IsAdventure">Whether it is of an adventure, a book or pages of a magazine, which only admins see.</param>
public sealed record CosmereEntry(
    string Slug, string Book, string? World, int? Era, CosmereRecord Record, string Text, string Hash, int PrintedPage,
    bool IsAdventure);