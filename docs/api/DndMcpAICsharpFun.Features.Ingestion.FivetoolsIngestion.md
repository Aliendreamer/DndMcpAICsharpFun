# <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion"></a> Namespace DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion

### Namespaces

 [DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.Mappers](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.Mappers.md)

 [DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.Providers](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.Providers.md)

### Classes

 [BookCoverage](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.BookCoverage.md)

Coverage-against-5etools report for one official book: the per-type gap breakdown
(`PerType`), a small bucket of 5etools content types the book has entries for but no
`EntityType` models yet (`Unmodeled` — e.g. optionalfeatures), and the
aggregate totals/percentage. A book with no `FivetoolsSourceKey` (not
an official 5etools source) yields `Empty`.

 [BookSourceRegistry](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.BookSourceRegistry.md)

 [CaptionedTableProjector](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.CaptionedTableProjector.md)

Projects captioned 5etools {type:table} blocks embedded in an entity into CanonicalTables.

 [ClassProgressionTableProjector](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.ClassProgressionTableProjector.md)

Synthesizes one wide progression CanonicalTable per class (levels 1-20).

 [DraconicAncestryResolutionProjector](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.DraconicAncestryResolutionProjector.md)

Emits the RESOLUTION-shaped Draconic Ancestry artifacts that drive CharacterResolutionService
breath-weapon resolution for PHB: a normalized table (ancestry/damageType/breathArea/saveAbility),
a companion choiceset, and the breath-damage-by-tier table. Distinct from the generic captioned
projection, which cedes the phb14.table.draconic-ancestry id to this.

 [EntityBackfillResult](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.EntityBackfillResult.md)

Result of an entity backfill diff for one book.  `ToAppend` holds the newly-built
entities (gaps not present in the canonical); the caller appends them and writes the file.
The remaining fields form the recall report: how many roster elements are already present,
which are missing/extra, and how many existing entities are grounded vs previously backfilled.

 [EntityBackfillService](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.EntityBackfillService.md)

Diffs a book's canonical entities of a given `Type` against the
5etools roster for that type and the book's source key. Its `ComputeAsync` is the recall
check (report only); applying `ToAppend` is the gap-only, idempotent
backfill. The `IFivetoolsBackfillProvider` seam lets one engine serve every backfillable
entity type.

 [EntityFieldFillService](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.EntityFieldFillService.md)

Per-book 5etools field-fill: for a book with a `FivetoolsSourceKey`, merges
allowlisted (`FieldFillAllowlist`) structured 5etools fields onto each canonical entity via
`Merge` — fill-missing-only, never overwriting an extraction/human field
and never touching a <code>DataSource == "manual"</code> entity. The 5etools roster is indexed by
`Normalize`d name, scoped to elements whose <code>source</code> matches the book's
key, using `FivetoolsSourceRegistry` (file + array key per type) and
`FivetoolsMapperRegistry` (raw 5etools record as <code>Fields</code>). Writes the canonical only if
something actually changed.

 [FieldFillAllowlist](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.FieldFillAllowlist.md)

Per-type STRUCTURED-field allowlist for the 5etools field-fill. Structured mechanics only —
never <code>entries</code>/prose (extraction owns content). Covering a type = adding an entry here.

 [FieldFillResult](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.FieldFillResult.md)

Result of a per-book 5etools field-fill pass. `FilledByType` counts entities whose
<code>Fields</code> actually changed (fill-missing-only merge), keyed by `EntityType`;
`EntitiesTouched` is the total across all types. A book with no
`FivetoolsSourceKey` yields `NoSourceKey` (no write); a
source key whose canonical file doesn't exist yet yields `NoCanonical` (no write).

 [FivetoolsBookInfo](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.FivetoolsBookInfo.md)

 [FivetoolsCoverageHealthCheck](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.FivetoolsCoverageHealthCheck.md)

Startup guard (Task 6, surface c): warns (non-fatal) for every registered official book (has a
<code>FivetoolsSourceKey</code>) whose `FivetoolsCoverageService` coverage against 5etools is
below 100% — mirrors `ScopeHealthCheck`'s shape. Never blocks startup; a
failure to run the check itself (e.g. a book's 5etools/canonical files unreadable) is logged at
Warning and startup proceeds. Silent for a book already at (or vacuously above, i.e. nothing to
cover) 100%.

`IIngestionTracker` and `FivetoolsCoverageService` are resolved from a
per-`StartAsync` DI scope (mirrors `ScopeHealthCheck` /
`IngestionQueueWorker`) since the tracker is Scoped.

 [FivetoolsCoverageService](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.FivetoolsCoverageService.md)

Aggregates `ComputeAsync` across every registered provider for
one book, WITHOUT applying any backfill — a read-only gap report (report + warn surfaces consume
this; nothing here ever writes canonical JSON). Also flags 5etools content the book has for a
handful of catalog files that map to no `EntityType` at all (see
`UnmodeledCatalog`), so a gap like the PHB optionalfeatures the backfill engine cannot
yet touch (no <code>OptionalFeature</code> EntityType exists) stays visible instead of silently
vanishing from the coverage picture.

 [FivetoolsEntryText](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.FivetoolsEntryText.md)

Recursively flattens a 5etools <code>entries</code> JSON array — plain strings, nested
<code>entries</code>/<code>section</code> blocks, <code>list</code>, <code>table</code>, and <code>item</code>/<code>itemSpell</code>
shapes — into a single description string, stripping 5etools inline tags (e.g. <code>{@dice 1d4}</code>,
<code>{@item Rope|PHB}</code>) down to their display text. Unrecognised shapes are skipped rather than
throwing, so malformed or future 5etools entry types degrade gracefully.

 [FivetoolsFieldMerger](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.FivetoolsFieldMerger.md)

Fill-missing-only merge of allowlisted 5etools fields onto one entity's Fields. Never
overwrites an extraction/human field; re-derives previously-5etools-filled fields (deterministic);
records provenance in a reserved <code>_fivetoolsFilledFields</code> array. Idempotent.

 [FivetoolsFileEntry](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.FivetoolsFileEntry.md)

 [FivetoolsImportResult](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.FivetoolsImportResult.md)

Outcome of a 5etools import: what was written and what was deliberately skipped.

 [FivetoolsImportedPoints](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.FivetoolsImportedPoints.md)

Points written by <code>POST /admin/5etools/import</code> carry the file hash <code>5etools:&lt;SOURCEKEY&gt;</code>.
Once a book is extracted programmatically those points are stale 5etools data and must go.

 [FivetoolsIngestionService](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.FivetoolsIngestionService.md)

 [FivetoolsJson](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.FivetoolsJson.md)

Small helpers for reading 5etools JSON: strip {@tag ...} markup, read string arrays.

 [FivetoolsMapperBase](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.FivetoolsMapperBase.md)

 [FivetoolsRecordIndex](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.FivetoolsRecordIndex.md)

Builds a read-only in-memory index of id → `EntityEnvelope` from the local
5etools source files.  This is used at entity-ingest time to enrich canonical LLM-extracted
entities with clean 5etools structured data (SRD flags, scalars, keywords, clean names) via
<code>EntityMerger</code> — it does NOT touch Qdrant.

If the 5etools directory is absent the index is empty and callers should proceed unenriched.

 [FivetoolsSourceRegistry](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.FivetoolsSourceRegistry.md)

 [FivetoolsTableProjection](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.FivetoolsTableProjection.md)

Builds a book's full CanonicalTable set from the local 5etools data for a given source key.

 [MagicVariantExpander](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.MagicVariantExpander.md)

Expands 5etools <code>magicvariant</code> templates (<code>magicvariants.json</code>) — e.g. "+1 Weapon" — into
concrete synthetic magic-item `JsonElement`s, one per matching base item from
<code>items-base.json</code>'s <code>baseitem</code> pool. 5etools stores templated <code>+N</code> items this way
rather than as concrete <code>items.json</code> records, so without this expansion recall would never
match extracted names like "+1 Longsword" and backfill would never fill the gap.

 [ProjectResult](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.ProjectResult.md)

Result of projecting one book's canonical tables from local 5etools data.

 [ProjectTablesRunner](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.ProjectTablesRunner.md)

Loads a book's canonical JSON, replaces its <code>tables[]</code> wholesale from the local 5etools
data (official books only — identified by a non-empty `SourceBook`),
composing the generic 5etools table projection with the normalized resolution artifacts from
`DraconicAncestryResolutionProjector` (which cedes its owned table ids from the generic
projection and authors the corresponding <code>choiceSets[]</code>), writes it back, then reloads it as a
round-trip proof (the loader throws on duplicate table ids or unresolved choiceset table references).
Homebrew books (no source key) are left untouched.

 [ResolutionArtifacts](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.ResolutionArtifacts.md)

 [SubclassSpellsProjector](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.SubclassSpellsProjector.md)

Projects each spellcasting subclass's 5etools additionalSpells into a
&lt;slug&gt;.table.&lt;subclass-slug&gt;-spells CanonicalTable (cols level|spells) for a projected book.

 [TypeCoverage](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.TypeCoverage.md)

Per-type gap report for one modeled catalog type within a book: how many 5etools roster
elements (of the book's source key) exist, how many are matched by name in the canonical
(`Present`), and the NAMED gaps (`MissingNames`). `Present`
counts only roster-matched canonical entities — it deliberately excludes the "Extra" canonical
entries that `EntityBackfillService` tracks separately (OCR garbage / cross-book
contamination not matched by any current roster element), so `RosterCount` and
`Present` stay in the same universe and a type can never read as more than 100% covered.

### Interfaces

 [IFivetoolsBackfillProvider](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.IFivetoolsBackfillProvider.md)

Per-entity-type seam for the generic `EntityBackfillService`: supplies the roster of
qualifying 5etools elements for a type and builds a backfill `EntityEnvelope` for a
roster gap. The engine reads <code>name</code>/<code>source</code> off each `JsonElement` itself;
implementations only need to enumerate and build.

 [IFivetoolsEntityMapper](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.IFivetoolsEntityMapper.md)

