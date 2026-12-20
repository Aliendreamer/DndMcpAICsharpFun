using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Entities;
using DndMcpAICsharpFun.Features.Ingestion.EntityExtraction;

namespace DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion;

/// <summary>Result of projecting one book's canonical tables from local 5etools data.</summary>
public sealed record ProjectResult(bool Skipped, string? SkipReason, int TableCount);

/// <summary>
/// Loads a book's canonical JSON, replaces its <c>tables[]</c> wholesale from the local 5etools
/// data (official books only — identified by a non-empty <see cref="CanonicalBookMetadata.SourceBook"/>),
/// composing the generic 5etools table projection with the normalized resolution artifacts from
/// <see cref="DraconicAncestryResolutionProjector"/> (which cedes its owned table ids from the generic
/// projection and authors the corresponding <c>choiceSets[]</c>), writes it back, then reloads it as a
/// round-trip proof (the loader throws on duplicate table ids or unresolved choiceset table references).
/// Homebrew books (no source key) are left untouched.
/// </summary>
public static class ProjectTablesRunner
{
    public static async Task<ProjectResult> RunOneAsync(
        string canonicalPath, string fivetoolsDir,
        CanonicalJsonLoader loader, CanonicalJsonWriter writer, CancellationToken ct)
    {
        var file = await loader.LoadAsync(canonicalPath, ct);
        // NOTE: a programmatic re-extraction rewrites the book with tables: [] again, so project-tables must be
        // re-run afterwards to restore the 5etools-projected tables.
        // A programmatic book's entities are extractor-owned and are never touched here. Its tables are projected
        // only when it has none yet (and no choiceSets): the write below changes tables/choiceSets only.
        var hasProgrammatic = file.Entities.Any(e => e.DataSource == DataSources.Programmatic);
        if (hasProgrammatic && (file.Tables.Count > 0 || file.ChoiceSets.Count > 0))
            return new ProjectResult(Skipped: true, SkipReason: "programmatic book (tables are extractor-owned)", TableCount: 0);

        var key = file.Book.SourceBook;
        if (string.IsNullOrWhiteSpace(key))
            return new ProjectResult(Skipped: true, SkipReason: "no fivetoolsSourceKey (homebrew)", TableCount: 0);

        var generic = new FivetoolsTableProjection().BuildForBook(fivetoolsDir, key);
        var resolution = DraconicAncestryResolutionProjector.Project(fivetoolsDir, key);

        // Resolution owns its table ids (e.g. phb14.table.draconic-ancestry in normalized shape) — drop the
        // generic same-id tables so the resolver's expected shape wins.
        var ownedIds = resolution.Tables.Select(t => t.Id).ToHashSet(StringComparer.Ordinal);
        var cleanReplacement = generic.Where(t => !ownedIds.Contains(t.Id)).Concat(resolution.Tables).ToList();
        var subclassSpells = SubclassSpellsProjector.Project(fivetoolsDir, key);

        // Never wipe a book's tables to empty: if we have nothing to offer at all (e.g. a monster/reference
        // book with no scannable 5etools captioned tables, no classes, and no subclass spells), leave the
        // canonical untouched. This mirrors the pre-refactor guard (cleanReplacement + subclassSpells is
        // exactly the old combined "tables" list) and must be checked BEFORE the existing-tables fallback
        // below, otherwise a book that already has tables would never be reported as skipped.
        if (cleanReplacement.Count == 0 && subclassSpells.Count == 0)
            return new ProjectResult(Skipped: true, SkipReason: "no projectable tables", TableCount: 0);

        // Wholesale-replace the parsed tables only when we have a clean 5etools reference set to replace it with.
        // Otherwise keep the book's existing tables (dropping any prior-run subclass-spells so re-runs stay
        // idempotent + fresh) and just augment with subclass-spells — never drop healthy data as a side effect.
        var baseTables = cleanReplacement.Count > 0
            ? cleanReplacement
            : file.Tables.Where(t => !t.Id.EndsWith("-spells", StringComparison.Ordinal)).ToList();
        var tables = baseTables.Concat(subclassSpells).ToList();

        // Author resolution choiceSets when present; otherwise keep any existing choiceSets untouched.
        var choiceSets = resolution.ChoiceSets.Count > 0 ? resolution.ChoiceSets : file.ChoiceSets;

        await writer.WriteAsync(canonicalPath, file with { Tables = tables, ChoiceSets = choiceSets }, ct);

        // Round-trip proof: reload validates schema + unique ids + choiceset->table references; throws on any violation.
        await loader.LoadAsync(canonicalPath, ct);
        return new ProjectResult(Skipped: false, SkipReason: null, TableCount: tables.Count);
    }
}