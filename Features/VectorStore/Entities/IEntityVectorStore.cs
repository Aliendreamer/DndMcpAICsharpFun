using DndMcpAICsharpFun.Domain.Entities;

namespace DndMcpAICsharpFun.Features.VectorStore.Entities;

public sealed record EntityFilters(
    EntityType? Type = null,
    string? SourceBook = null,
    string? Edition = null,
    string? Keyword = null,
    double? CrNumericLte = null,
    double? CrNumericGte = null,
    int? SpellLevel = null,
    string? DamageType = null,
    bool? Srd = null,
    bool? Srd52 = null,
    bool? BasicRules2024 = null,
    string? Name = null);

public interface IEntityVectorStore
{
    Task UpsertAsync(IList<EntityPoint> points, CancellationToken ct = default);
    Task DeleteByFileHashAsync(string fileHash, CancellationToken ct = default);

    Task DeleteByFileHashExceptAsync(
        string fileHash, IReadOnlyCollection<string> keepEntityIds, CancellationToken ct = default);

    /// <summary>
    /// Deletes every point whose <c>source_book</c> is <paramref name="sourceBook"/> unless it carries BOTH
    /// <paramref name="keepFileHash"/> and <c>data_source = "programmatic"</c> (i.e. was written by the current
    /// programmatic run). Never touches other books' points.
    /// </summary>
    Task DeleteStaleForBookAsync(string sourceBook, string keepFileHash, CancellationToken ct = default);

    /// <summary>
    /// Sets only the <c>related_lore</c> payload of each entity's point (by point id); vectors are never touched
    /// and nothing is re-embedded. Ids with no point are skipped. Returns the number of points updated.
    /// </summary>
    Task<int> SetRelatedLoreAsync(
        IReadOnlyDictionary<string, IReadOnlyList<string>> byEntityId, CancellationToken ct = default);

    /// <summary>
    /// Sets only the tags a list filters by (<c>keywords</c> and <c>damage_type</c>) of each entity's point, an empty list
    /// when it has none; nothing is re-embedded. Ids with no point are skipped. Returns the number of points updated.
    /// </summary>
    Task<int> SetTagsAsync(IReadOnlyCollection<EntityEnvelope> entities, CancellationToken ct = default);

    Task<EntityEnvelope?> GetByIdAsync(string id, CancellationToken ct = default);
    Task<IList<EntitySearchHit>> SearchAsync(float[] queryVector, EntityFilters filters, int topK, CancellationToken ct = default);
    Task<IReadOnlyDictionary<string, string>> GetDataSourcesAsync(
        IReadOnlyList<string> entityIds, CancellationToken ct = default);
    Task<IReadOnlyDictionary<string, EntityEnvelope>> GetByIdsAsync(
        IReadOnlyList<string> entityIds, CancellationToken ct = default);

    Task<IReadOnlyList<EntitySearchHit>> ScrollAllAsync(CancellationToken ct = default);
    Task DeleteByIdsAsync(IReadOnlyCollection<string> entityIds, CancellationToken ct = default);

    /// <summary>
    /// Complete, deterministic filter-only retrieval (entity-set-query): the EXACT total count of
    /// entities matching <paramref name="filters"/> plus up to <paramref name="cap"/> of them, in
    /// scroll order (no vector, no similarity ranking). For "all/every/how many" set queries.
    /// </summary>
    Task<(int Total, IReadOnlyList<EntitySearchHit> Rows)> ListByFilterAsync(
        EntityFilters filters, int cap, CancellationToken ct = default);
}