namespace DndMcpAICsharpFun.Features.Cosmere.Search;

/// <param name="World">"Stormlight" or "Mistborn", from the book's slug; null for another book.</param>
public sealed record CosmereEntry(
    string Slug, string Book, string? World, int? Era, CosmereRecord Record, string Text, string Hash);