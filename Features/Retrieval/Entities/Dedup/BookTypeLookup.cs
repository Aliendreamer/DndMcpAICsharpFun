using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Ingestion.Tracking;

namespace DndMcpAICsharpFun.Features.Retrieval.Entities.Dedup;

public interface IBookTypeLookup
{
    Task<IReadOnlyDictionary<string, BookType>> BuildAsync(CancellationToken ct = default);
}

public sealed class BookTypeLookup(IIngestionTracker tracker) : IBookTypeLookup
{
    public async Task<IReadOnlyDictionary<string, BookType>> BuildAsync(CancellationToken ct = default)
    {
        var all = await tracker.GetAllAsync(limit: int.MaxValue, offset: 0, ct);
        return Build(all);
    }

    public static IReadOnlyDictionary<string, BookType> Build(IEnumerable<IngestionRecord> records)
    {
        var map = new Dictionary<string, BookType>(StringComparer.Ordinal);
        // The map ranks D&D entries; a book of another game must not take a D&D book's name in it.
        foreach (var r in records.Where(r => r.GameSystem == GameSystem.Dnd))
        {
            if (!string.IsNullOrEmpty(r.FivetoolsSourceKey))
                map[r.FivetoolsSourceKey] = r.BookType;

            if (!string.IsNullOrEmpty(r.DisplayName))
                map[r.DisplayName] = r.BookType;
        }
        return map;
    }
}