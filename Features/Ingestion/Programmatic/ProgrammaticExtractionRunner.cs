using System.Diagnostics;
using System.Text.Json;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Admin;
using DndMcpAICsharpFun.Features.Cosmere.Search;
using DndMcpAICsharpFun.Features.Entities;
using DndMcpAICsharpFun.Features.Ingestion.Entities;
using DndMcpAICsharpFun.Features.Ingestion.EntityExtraction;
using DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion;
using DndMcpAICsharpFun.Features.Ingestion.Tracking;
using DndMcpAICsharpFun.Features.VectorStore.Entities;
using DndMcpAICsharpFun.Infrastructure.Ingestion;

using Microsoft.Extensions.Options;

namespace DndMcpAICsharpFun.Features.Ingestion.Programmatic;

public sealed record ProgrammaticRunResult(
    int Entities, int Accepted, int NeedsReview, IReadOnlyList<string> Orphans, JsonElement Report,
    int Retired, IReadOnlyList<string> Moved, IReadOnlyList<string>? Warnings = null, string? Summary = null);

/// <summary>A failure after the point of no return: existing files or points were already (partly) replaced.</summary>
public abstract class PostSwapException(string message, Exception inner) : Exception(message, inner);

/// <summary>Writing the canonical file or deleting stale sidecars failed after the report was already replaced.</summary>
public sealed class PartialSwapException(int bookId, Exception inner) : PostSwapException(
    $"Book {bookId}: replacing the canonical files failed partway (the report may be new while the canonical file " +
    $"and/or old sidecars may be unchanged); re-run POST /admin/books/{bookId}/extract-programmatic to complete it.", inner);

/// <summary>Ingestion failed after the new canonical file was swapped in; the file is in place but dnd_entities is stale.</summary>
public sealed class PostSwapIngestionException(int bookId, Exception inner) : PostSwapException(
    $"Book {bookId}: the new canonical file is in place but ingestion into dnd_entities failed; " +
    $"run POST /admin/books/{bookId}/ingest-entities to retry.", inner);

public interface IProgrammaticExtractionRunner
{
    Task<ProgrammaticRunResult> RunAsync(int bookId, CancellationToken ct, IProgress<BookJobProgress>? progress = null);
}

/// <summary>
/// Drives the Python extractor for one book and replaces the book's canonical data with its output.
/// Nothing on disk or in Qdrant changes until the extractor has produced a complete, merged result.
/// </summary>
public sealed partial class ProgrammaticExtractionRunner(
    IIngestionTracker tracker,
    IBookExtractorClient client,
    OverridesStore overridesStore,
    IEntityIngestionOrchestrator ingestion,
    BookSourceRegistry registry,
    IOptions<EntityIngestionOptions> entityOptions,
    IOptions<IngestionOptions> ingestionOptions,
    IOptions<BookExtractorOptions> extractorOptions,
    CanonicalJsonWriter writer,
    CanonicalJsonLoader loader,
    EntityFieldFillService fieldFill,
    IEntityVectorStore entityStore,
    CanonicalBookLocks locks,
    CosmereIndex cosmereIndex,
    ILogger<ProgrammaticExtractionRunner> logger,
    Action<string>? deleteFile = null) : IProgrammaticExtractionRunner
{

    public async Task<ProgrammaticRunResult> RunAsync(int bookId, CancellationToken ct, IProgress<BookJobProgress>? progress = null)
    {
        var record = await tracker.GetByIdAsync(bookId, ct)
                     ?? throw new InvalidOperationException($"No ingestion record {bookId}");
        var slug = EntityIdSlug.BookSlug(record);
        var dir = entityOptions.Value.CanonicalDirectory;
        var opts = extractorOptions.Value;

        var pdfPath = Path.GetRelativePath(ingestionOptions.Value.BooksPath, record.FilePath);
        switch (record.GameSystem)
        {
            case GameSystem.Cosmere:
                return await ReadAsync(bookId, pdfPath, slug, dir, progress, ct);
            case GameSystem.Dnd:
                break;
            default:
                throw new InvalidOperationException($"No reader for the game {record.GameSystem}.");
        }

        var jobId = await client.SubmitAsync(pdfPath, slug, ct);
        LogSubmitted(logger, bookId, jobId);

        await WaitForJobAsync(jobId, opts, progress, ct);
        var result = await client.GetResultAsync(jobId, ct);

        var (sourceBook, edition) = BookMetadataDeriver.Derive(record, registry);
        var extracted = result.Entities.Select(e => ToEnvelope(e, sourceBook, edition)).ToList();

        MergeResult merged;
        MigrationResult migration;
        int retired;
        IReadOnlyList<string> warnings;
        // Overrides are read, migrated, merged, reduced and saved inside the lock, so an admin save made on the
        // review page while the extractor ran is neither lost nor overwritten. The swap + ingest is one write on
        // the book: the review page's saves wait for it (and vice versa).
        using (await locks.AcquireAsync(slug, ct))
        {
            var (previousFile, unreadable) = await LoadPreviousFileAsync(Path.Combine(dir, slug + ".json"), ct);
            var previous = previousFile?.Entities ?? [];
            var loaded = await overridesStore.LoadAsync(slug, ct);
            migration = OverrideMigration.Migrate(loaded, previous, extracted);
            merged = OverrideMerger.Apply(extracted, migration.Overrides);
            var reduced = migration.Overrides with
            {
                Overrides = migration.Overrides.Overrides
                    .Where(o => !merged.Retired.Any(r => r.EntityId == o.EntityId && r.Field == o.Field))
                    .ToList(),
            };
            retired = migration.Overrides.Overrides.Count - reduced.Overrides.Count;
            // Written only after the canonical file is replaced, so a failed swap leaves the overrides file as it was.
            var reducedToSave = retired > 0 || migration.Moved.Count > 0 ? reduced : null;

            // The extractor knows nothing of featureUses, itemWeights or the other lists written by hand: carried over
            // from the file being replaced.
            var (featureUses, featureWarning) = KeepFeatureUses(previousFile?.FeatureUses ?? [], merged.Entities);
            var (itemWeights, weightWarning) = KeepOfEntities(
                "itemWeights", previousFile?.ItemWeights ?? [], w => w.EntityId, merged.Entities);
            var (startingEquipment, packageWarning) = KeepOfEntities(
                "startingEquipment", previousFile?.StartingEquipment ?? [], p => p.EntityId, merged.Entities);
            var (magicItemGuide, guideWarning) = KeepOfEntities(
                "magicItemGuide", previousFile?.MagicItemGuide ?? [], g => g.EntityId, merged.Entities);
            var (treasureTables, treasureWarning) = KeepTreasureTables(previousFile?.TreasureTables ?? [], merged.Entities);
            var (itemCharges, chargeWarning) = KeepOfEntities(
                "itemCharges", previousFile?.ItemCharges ?? [], c => c.EntityId, merged.Entities);
            var (bastionBonuses, bonusWarning) = KeepOfEntities(
                "bastionBonuses", previousFile?.BastionBonuses ?? [], b => b.EntityId, merged.Entities);
            if (unreadable)
                featureWarning = "the old canonical file could not be read, so featureUses, itemWeights, itemCharges, "
                    + "startingEquipment, magicItemGuide, treasureTables and bastionBonuses it may have held are not kept";
            string[] handWritten =
                [.. new[] { featureWarning, weightWarning, chargeWarning, packageWarning, guideWarning, treasureWarning, bonusWarning }.OfType<string>()];
            foreach (var warning in handWritten) LogWarning(logger, bookId, warning);

            var file = new CanonicalJsonFile(
                SchemaVersion: CanonicalJsonSchema.CurrentVersion,
                Book: new CanonicalBookMetadata(sourceBook, edition, record.FileHash, record.DisplayName),
                Entities: merged.Entities,
                FeatureUses: featureUses,
                ItemWeights: itemWeights,
                StartingEquipment: startingEquipment,
                MagicItemGuide: magicItemGuide,
                TreasureTables: treasureTables,
                ItemCharges: itemCharges,
                BastionBonuses: bastionBonuses);
            warnings = await SwapAndIngestAsync(record, bookId, slug, dir, file, result, sourceBook, reducedToSave, ct);
            warnings = [.. handWritten, .. warnings];
        }

        var moved = migration.Moved.Select(m => $"{m.From} -> {m.To}").ToList();
        var accepted = merged.Entities.Count(e => e.Disposition == EntityDisposition.Accepted);
        var needsReview = merged.Entities.Count(e => e.Disposition == EntityDisposition.NeedsReview);
        LogDone(logger, bookId, merged.Entities.Count, accepted, needsReview, migration.Orphaned.Count, retired, moved.Count);
        if (moved.Count > 0)
            LogMoved(logger, bookId, string.Join("; ", moved));
        if (migration.Orphaned.Count > 0)
            LogOrphaned(logger, bookId, string.Join(", ", migration.Orphaned));
        if (merged.Retired.Count > 0)
            LogRetired(logger, bookId, string.Join("; ", merged.Retired.Select(r => $"{r.EntityId}.{r.Field}")));
        return new ProgrammaticRunResult(
            merged.Entities.Count, accepted, needsReview, migration.Orphaned, result.Report, retired, moved, warnings);
    }

    // A Cosmere book is only read: its text goes to files of its own, never to the D&D entries or their search.
    private async Task<ProgrammaticRunResult> ReadAsync(
        int bookId, string pdfPath, string slug, string dir, IProgress<BookJobProgress>? progress, CancellationToken ct)
    {
        var jobId = await client.SubmitReadingAsync(pdfPath, slug, ct);
        LogSubmitted(logger, bookId, jobId);
        await WaitForJobAsync(jobId, extractorOptions.Value, progress, ct);
        var result = await client.GetReadingResultAsync(jobId, ct);

        string summary;
        JsonElement report;
        using (await locks.AcquireAsync(CosmereReading.LockKey(slug), ct))
            (summary, report) = await CosmereReading.WriteAsync(dir, slug, result, ct);
        LogRead(logger, bookId, summary);

        // Outside the lock: working out the vectors takes long, and the Review page's saves wait for the lock.
        try
        {
            await cosmereIndex.FillAsync(slug, progress, ct);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            LogSearchNotFilled(logger, bookId, ex.Message);
            summary += " The search was not updated: use Put into the search.";
        }
        return new ProgrammaticRunResult(0, 0, 0, [], report, 0, [], Summary: summary);
    }

    /// <summary>The canonical file about to be replaced; none when absent or unreadable (no rename candidates then).</summary>
    private async Task<(CanonicalJsonFile? File, bool Unreadable)> LoadPreviousFileAsync(string path, CancellationToken ct)
    {
        if (!File.Exists(path))
            return (null, false);
        try
        {
            return (await loader.LoadAsync(path, ct), false);
        }
        catch (Exception ex) when (ex is JsonException or CanonicalJsonSchemaException)
        {
            return (null, true);
        }
    }

    private static (IReadOnlyList<T> Kept, string? Warning) KeepOfEntities<T>(
        string list, IReadOnlyList<T> previous, Func<T, string> entityId, IReadOnlyList<EntityEnvelope> entities)
    {
        var ids = entities.Select(e => e.Id).ToHashSet(StringComparer.Ordinal);
        var kept = previous.Where(p => ids.Contains(entityId(p))).ToList();
        if (kept.Count == previous.Count) return (kept, null);
        var gone = previous.Select(entityId).Where(id => !ids.Contains(id)).Distinct();
        return (kept, $"{list} dropped, entity no longer exists: {string.Join(", ", gone)}");
    }

    // Like the feature uses: a table that draws from a gone table goes too.
    private static (IReadOnlyList<CanonicalTreasureTable> Kept, string? Warning) KeepTreasureTables(
        IReadOnlyList<CanonicalTreasureTable> previous, IReadOnlyList<EntityEnvelope> entities)
    {
        var (held, warning) = KeepOfEntities("treasureTables", previous, t => t.EntityId, entities);
        if (warning is null) return (held, null);

        var kept = held.ToList();
        var orphaned = new List<string>();
        while (true)
        {
            var keys = kept.Select(t => t.Key).ToHashSet(StringComparer.Ordinal);
            var broken = kept.Where(t => t.Rows.Any(r =>
                (r.Items ?? []).Append(r.Valuables).OfType<TreasureDraw>().Any(d => !keys.Contains(d.Table)))).ToList();
            if (broken.Count == 0) break;
            orphaned.AddRange(broken.Select(t => t.Key));
            kept.RemoveAll(broken.Contains);
        }
        if (orphaned.Count > 0)
            warning += $"; dropped with them: {string.Join(", ", orphaned)}";
        return (kept, warning);
    }

    // An entry goes with its entity, and an entry that changes or gives back to a gone entry goes too (the loader
    // would refuse the file).
    private static (IReadOnlyList<CanonicalFeatureUse> Kept, string? Warning) KeepFeatureUses(
        IReadOnlyList<CanonicalFeatureUse> previous, IReadOnlyList<EntityEnvelope> entities)
    {
        var ids = entities.Select(e => e.Id).ToHashSet(StringComparer.Ordinal);
        var kept = previous.Where(u => ids.Contains(u.EntityId)).ToList();
        while (true)
        {
            var keys = kept.Select(u => u.Key).ToHashSet(StringComparer.Ordinal);
            var removed = kept.RemoveAll(u =>
                (u.Kind == FeatureUseKind.Change && !keys.Contains(u.Changes!))
                || (u.RecoversHalfLevelOf is { } back && !keys.Contains(back)));
            if (removed == 0) break;
        }
        if (kept.Count == previous.Count)
            return (kept, null);

        var dropped = previous.Except(kept).ToList();
        var gone = dropped.Where(u => !ids.Contains(u.EntityId)).Select(u => u.EntityId).Distinct();
        var orphaned = dropped.Where(u => ids.Contains(u.EntityId)).Select(u => u.Key).ToList();
        var warning = $"featureUses dropped, entity no longer exists: {string.Join(", ", gone)}";
        if (orphaned.Count > 0)
            warning += $"; dropped with them: {string.Join(", ", orphaned)}";
        return (kept, warning);
    }

    private async Task<IReadOnlyList<string>> SwapAndIngestAsync(
        DndMcpAICsharpFun.Domain.IngestionRecord record, int bookId, string slug, string dir, CanonicalJsonFile file,
        ExtractorResult result, string sourceBook, EntityOverrides? reducedOverrides, CancellationToken ct)
    {
        // Point of no return: everything above can fail without touching existing files or points.
        // Report first (tmp + move), then the canonical file (atomic overwrite), then stale sidecars,
        // so a failed write can never leave a new canonical file beside old sidecars.
        var reportPath = Path.Combine(dir, slug + ".report.json");
        var reportTmp = reportPath + ".tmp";
        try
        {
            // Still before any replacement: a failure here leaves existing files untouched.
            await File.WriteAllTextAsync(reportTmp, result.Report.GetRawText(), ct);
            File.Move(reportTmp, reportPath, overwrite: true);
        }
        catch
        {
            try { File.Delete(reportTmp); } catch { /* best effort */ }
            throw;
        }

        try
        {
            await writer.WriteAsync(Path.Combine(dir, slug + ".json"), file, ct);
            if (reducedOverrides is not null)
                await overridesStore.SaveAsync(slug, reducedOverrides, ct);
            foreach (var sidecar in CanonicalSidecarFiles.ReplaceableSidecarPaths(dir, slug))
                (deleteFile ?? File.Delete)(sidecar);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            LogPartialSwap(logger, ex, bookId);
            throw new PartialSwapException(bookId, ex);
        }

        // The new canonical replaced the filled one: fill the spell progressions (and any other allowlisted 5etools
        // fields) back in before ingesting. Deterministic and fill-missing-only; a failure must not fail the extraction.
        var warnings = new List<string>();
        try
        {
            var fill = await fieldFill.FillAsync(record, ct);
            if (!fill.HasSourceKey)
                warnings.Add("5etools field-fill skipped: the book has no 5etools source key, so spell progressions are not filled");
            else if (fill.CanonicalPath is not null && !File.Exists(fill.CanonicalPath))
                warnings.Add($"5etools field-fill skipped: no canonical file at {fill.CanonicalPath}");
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            LogFillFailed(logger, ex, bookId);
            warnings.Add($"5etools field-fill failed ({ex.Message}); the canonical lacks spell progressions. Run POST /admin/books/{bookId}/fill-fields");
        }
        foreach (var w in warnings) LogWarning(logger, bookId, w);

        // No rollback: the old data is known-wrong. If ingestion fails the new canonical file stays in place
        // and the admin re-runs ingest-entities to bring dnd_entities in line.
        try
        {
            await ingestion.IngestEntitiesAsync(bookId, ct);
            // Prior 5etools imports wrote points for this book under "5etools:<KEY>"; flagged programmatic entities
            // are deliberately not indexed, so those stale points would otherwise keep answering for them.
            if (!string.IsNullOrWhiteSpace(record.FivetoolsSourceKey))
                await FivetoolsImportedPoints.PurgeAsync(entityStore, record.FivetoolsSourceKey, ct);
            // Ingestion only deletes by this record's file hash, so points an earlier LLM extraction wrote for the
            // book (empty or different hash) would survive. Points carry source_book = FivetoolsSourceKey ?? the
            // derived source book, so purge everything for that key that this run did not write.
            await entityStore.DeleteStaleForBookAsync(
                string.IsNullOrWhiteSpace(record.FivetoolsSourceKey) ? sourceBook : record.FivetoolsSourceKey,
                record.FileHash, ct);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            LogIngestAfterSwapFailed(logger, ex, bookId);
            throw new PostSwapIngestionException(bookId, ex);
        }

        return warnings;
    }

    private async Task WaitForJobAsync(string jobId, BookExtractorOptions opts, IProgress<BookJobProgress>? progress, CancellationToken ct)
    {
        var sw = Stopwatch.StartNew();
        while (true)
        {
            var status = await client.GetStatusAsync(jobId, ct);
            progress?.Report(new BookJobProgress(status.PagesDone, status.PagesTotal, null));
            switch (status.Status)
            {
                case "done":
                    return;
                case "failed":
                    throw new InvalidOperationException(
                        $"Extractor job {jobId} failed: {status.Error ?? "unknown error"}");
            }

            if (sw.Elapsed >= opts.Timeout)
                throw new TimeoutException(
                    $"Extractor job {jobId} did not finish within {opts.Timeout} ({status.PagesDone}/{status.PagesTotal} pages).");
            await Task.Delay(opts.PollInterval, ct);
        }
    }

    private static EntityEnvelope ToEnvelope(ExtractedEntity e, string sourceBook, string edition) => new(
        Id: e.Id,
        Type: e.Type,
        Name: e.Name,
        SourceBook: sourceBook,
        Edition: edition,
        Page: e.Page,
        FirstAppearedIn: new FirstAppearance(sourceBook, edition, e.Page),
        RevisedIn: [],
        SettingTags: [],
        CanonicalText: e.CanonicalText,
        Fields: e.Fields,
        DataSource: DataSources.Programmatic,
        Authority: "book",
        // Fail closed: an entity the extractor did not verify at all must never be auto-accepted.
        Checks: e.Checks is { Count: > 0 } ? e.Checks : [new EntityCheck(ChecksMissing, false, "extractor returned no checks")],
        Provenance: e.Provenance,
        Notes: e.Notes is { Count: > 0 } ? e.Notes : null);

    /// <summary>Failed check added when the extractor returned an entity with no checks.</summary>
    public const string ChecksMissing = "checks-missing";

    [LoggerMessage(Level = LogLevel.Warning, Message = "Book {BookId} was read, but {Why}")]
    private static partial void LogSearchNotFilled(ILogger logger, int bookId, string why);

    [LoggerMessage(Level = LogLevel.Information, Message = "Book {BookId}: {Summary}")]
    private static partial void LogRead(ILogger logger, int bookId, string summary);

    [LoggerMessage(Level = LogLevel.Information, Message = "Book {BookId}: extractor job {JobId} submitted")]
    private static partial void LogSubmitted(ILogger logger, int bookId, string jobId);

    [LoggerMessage(Level = LogLevel.Error,
        Message = "Book {BookId}: replacing the canonical files failed partway; existing files are partly replaced. Re-run POST /admin/books/{BookId}/extract-programmatic")]
    private static partial void LogPartialSwap(ILogger logger, Exception ex, int bookId);

    [LoggerMessage(Level = LogLevel.Error,
        Message = "Book {BookId}: the new canonical file is in place, but ingestion failed; dnd_entities is stale. Run POST /admin/books/{BookId}/ingest-entities to retry")]
    private static partial void LogIngestAfterSwapFailed(ILogger logger, Exception ex, int bookId);

    [LoggerMessage(Level = LogLevel.Warning, Message = "Book {BookId}: {Warning}")]
    private static partial void LogWarning(ILogger logger, int bookId, string warning);

    [LoggerMessage(Level = LogLevel.Error,
        Message = "Book {BookId}: 5etools field-fill failed after the canonical swap; the canonical is unfilled. Run POST /admin/books/{BookId}/fill-fields")]
    private static partial void LogFillFailed(ILogger logger, Exception ex, int bookId);

    [LoggerMessage(Level = LogLevel.Information,
        Message = "Book {BookId}: programmatic extraction done — {Entities} entities ({Accepted} accepted, {NeedsReview} needs review, {Orphans} orphaned overrides, {Retired} retired, {Moved} moved)")]
    private static partial void LogDone(
        ILogger logger, int bookId, int entities, int accepted, int needsReview, int orphans, int retired, int moved);

    [LoggerMessage(Level = LogLevel.Information, Message = "Book {BookId}: overrides moved to renamed entities (from -> to): {Moved}")]
    private static partial void LogMoved(ILogger logger, int bookId, string moved);

    [LoggerMessage(Level = LogLevel.Information, Message = "Book {BookId}: orphaned override entity ids: {Orphans}")]
    private static partial void LogOrphaned(ILogger logger, int bookId, string orphans);

    [LoggerMessage(Level = LogLevel.Information, Message = "Book {BookId}: retired overrides (entity.field): {Retired}")]
    private static partial void LogRetired(ILogger logger, int bookId, string retired);
}