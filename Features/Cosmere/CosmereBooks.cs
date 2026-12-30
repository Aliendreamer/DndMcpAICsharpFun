using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Ingestion.Tracking;

namespace DndMcpAICsharpFun.Features.Cosmere;

public sealed record CosmereBook(
    int Id, string Slug, string Title, string PdfPath, CosmereWorld? World, bool IsAdventure);

/// <summary>
/// The Cosmere books among the registered ones. A slug from outside reaches a file only through here, and what is then
/// used is the slug made from the book's own title.
/// </summary>
public static class CosmereBooks
{
    public static async Task<IReadOnlyList<CosmereBook>> ListAsync(IIngestionTracker tracker, CancellationToken ct) =>
        [.. (await tracker.GetAllAsync(int.MaxValue, 0, ct))
            .Where(r => r.GameSystem == GameSystem.Cosmere && r.Status != IngestionStatus.Duplicate)
            .OrderByDescending(r => r.CreatedAt)
            .Select(r => new CosmereBook(r.Id, EntityIdSlug.BookSlug(r), r.DisplayName, r.FilePath, r.World, r.IsAdventure))
            .Where(b => b.Slug.Length > 0)
            .DistinctBy(b => b.Slug)];

    public static async Task<CosmereBook?> FindAsync(IIngestionTracker tracker, string slug, CancellationToken ct) =>
        (await ListAsync(tracker, ct)).FirstOrDefault(b => string.Equals(b.Slug, slug, StringComparison.OrdinalIgnoreCase));
}