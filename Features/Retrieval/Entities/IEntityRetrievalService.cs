namespace DndMcpAICsharpFun.Features.Retrieval.Entities;

public interface IEntityRetrievalService
{
    Task<EntityFullResult?> GetByIdAsync(string id, CancellationToken ct);

    /// <summary>
    /// Several entities in one round trip, keyed by id (an id the index does not hold is absent). The default
    /// falls back to one lookup per id; the real service overrides it with a single batched fetch.
    /// </summary>
    async Task<IReadOnlyDictionary<string, EntityFullResult>> GetByIdsAsync(IReadOnlyList<string> ids, CancellationToken ct)
    {
        var found = new Dictionary<string, EntityFullResult>(StringComparer.Ordinal);
        foreach (var id in ids.Distinct(StringComparer.Ordinal))
            if (await GetByIdAsync(id, ct) is { } r) found[id] = r;
        return found;
    }

    /// <summary>
    /// Every entity matching the structured filters (type, edition, source...), full envelopes, never a top-K sample.
    /// The real service scrolls the store up to a large scan bound; the default falls back to one capped set listing.
    /// </summary>
    async Task<IReadOnlyList<DndMcpAICsharpFun.Domain.Entities.EntityEnvelope>> ListFullAsync(
        EntitySearchQuery query, CancellationToken ct)
    {
        var set = await ListAsync(query, 200, ct);
        var found = await GetByIdsAsync([.. set.Rows.Select(r => r.Id)], ct);
        return [.. set.Rows.Where(r => found.ContainsKey(r.Id)).Select(r => found[r.Id].Envelope)];
    }

    Task<IList<EntitySearchResult>> SearchAsync(EntitySearchQuery query, CancellationToken ct);

    /// <summary>Complete filter-set retrieval (entity-set-query): compact rows + honest total.</summary>
    Task<EntitySetResult> ListAsync(EntitySearchQuery query, int cap, CancellationToken ct);
    Task<IList<EntityDiagnosticResult>> SearchDiagnosticAsync(EntitySearchQuery query, CancellationToken ct);
}