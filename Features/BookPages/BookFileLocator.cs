using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Ingestion.Tracking;
using DndMcpAICsharpFun.Features.Retrieval;

namespace DndMcpAICsharpFun.Features.BookPages;

/// <summary>Finds the on-disk PDF of a known book by its catalog key.</summary>
public interface IBookFileLocator
{
    /// <summary>Absolute path of an existing PDF for <paramref name="key"/>, or null.</summary>
    Task<string?> FindPdfAsync(string key, CancellationToken ct);
}

public sealed class BookFileLocator(IIngestionTracker tracker) : IBookFileLocator
{
    public async Task<string?> FindPdfAsync(string key, CancellationToken ct)
    {
        var records = await tracker.GetAllAsync(int.MaxValue, 0, ct);
        return records
            .Where(r => IsRecordOf(r, key))
            .OrderByDescending(r => r.CreatedAt)
            .Select(r => r.FilePath)
            .FirstOrDefault(p => !string.IsNullOrEmpty(p) && File.Exists(p));
    }

    /// <summary>Whether a readable ingestion record (<see cref="IngestionRecord.IsReadable"/>) is the book with catalog key <paramref name="key"/>; a book of another game never is.</summary>
    public static bool IsRecordOf(IngestionRecord r, string key) =>
        r.IsReadable
        && r.GameSystem == GameSystem.Dnd
        && (string.Equals(r.FivetoolsSourceKey, key, StringComparison.OrdinalIgnoreCase)
            || BookCatalog.ResolveKey(r.DisplayName) == key);
}