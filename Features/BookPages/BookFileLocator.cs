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
            .Where(r => r.Status is not (IngestionStatus.Failed or IngestionStatus.Duplicate))
            .Where(r => string.Equals(r.FivetoolsSourceKey, key, StringComparison.OrdinalIgnoreCase)
                        || BookCatalog.ResolveKey(r.DisplayName) == key)
            .OrderByDescending(r => r.CreatedAt)
            .Select(r => r.FilePath)
            .FirstOrDefault(p => !string.IsNullOrEmpty(p) && File.Exists(p));
    }
}
