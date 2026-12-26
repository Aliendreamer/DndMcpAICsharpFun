using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Entities;
using DndMcpAICsharpFun.Features.Ingestion.Programmatic;
using DndMcpAICsharpFun.Features.Resolution;
using DndMcpAICsharpFun.Features.VectorStore.Entities;

namespace DndMcpAICsharpFun.Features.Admin.Books;

/// <summary>The canonical file of a book and the outcome of an operation on it; <c>Value</c> is null when the file is missing.</summary>
public sealed record CanonicalOutcome<T>(string Path, T? Value) where T : struct;

/// <summary>Counts from projecting a book's canonical file into the structured rule tables.</summary>
public readonly record struct ProjectionCounts(int Tables, int Rows, int ChoiceSets, int FeatureUses, int ItemWeights, int StartingEquipment, int ItemCharges, int BastionBonuses);

/// <summary>
/// The per-book canonical-file operations behind both the <c>/admin/books</c> routes and the Books tab, so the slug and
/// path build, the lock ordering and the work itself live in one place.
/// </summary>
public static class BookMaintenanceOperations
{
    /// <summary>Pushes each non-Lore entity's relatedLore, trait tags and damage types from the canonical file to its vector payload (no re-embedding).</summary>
    public static async Task<CanonicalOutcome<int>> SyncRelatedLoreAsync(
        IngestionRecord record,
        string canonicalDirectory,
        CanonicalJsonLoader loader,
        IEntityVectorStore store,
        CanonicalBookLocks locks,
        CancellationToken ct)
    {
        var slug = EntityIdSlug.BookSlug(record);
        var path = Path.Combine(canonicalDirectory, slug + ".json");
        if (!File.Exists(path))
            return new CanonicalOutcome<int>(path, null);

        // The same per-book lock apply-overrides holds: a sync of an old file must not land after its newer links.
        using var held = await locks.AcquireAsync(slug, ct);
        var file = await loader.LoadAsync(path, ct);
        var byId = new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal);
        foreach (var e in file.Entities.Where(e => e.Type != EntityType.Lore))
            byId[e.Id] = e.RelatedLore ?? [];

        await store.SetTagsAsync([.. file.Entities.Where(e => byId.ContainsKey(e.Id))], ct);
        return new CanonicalOutcome<int>(path, await store.SetRelatedLoreAsync(byId, ct));
    }

    /// <summary>Rebuilds the structured rule tables from the book's canonical file.</summary>
    public static async Task<CanonicalOutcome<ProjectionCounts>> ProjectStructuredAsync(
        IngestionRecord record,
        string canonicalDirectory,
        CanonicalJsonLoader loader,
        StructuredFactProjector projector,
        CancellationToken ct)
    {
        var path = Path.Combine(canonicalDirectory, EntityIdSlug.BookSlug(record) + ".json");
        if (!File.Exists(path))
            return new CanonicalOutcome<ProjectionCounts>(path, null);

        var file = await loader.LoadAsync(path, ct);
        var (tables, rows, choiceSets, featureUses, itemWeights, startingEquipment, itemCharges, bastionBonuses) = await projector.ProjectAsync(file, ct);
        return new CanonicalOutcome<ProjectionCounts>(
            path, new ProjectionCounts(tables, rows, choiceSets, featureUses, itemWeights, startingEquipment, itemCharges, bastionBonuses));
    }
}