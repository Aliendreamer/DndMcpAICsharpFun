# <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic"></a> Namespace DndMcpAICsharpFun.Features.Ingestion.Programmatic

### Classes

 [ApplyOverridesResult](DndMcpAICsharpFun.Features.Ingestion.Programmatic.ApplyOverridesResult.md)

 [Approval](DndMcpAICsharpFun.Features.Ingestion.Programmatic.Approval.md)

An admin's sign-off that an entity with failing checks is acceptable. <code class="paramref">WaivedChecks</code> names the
failed checks the admin saw and waived at approval time; a later run failing any other check sends the entity back
to review. A missing list (legacy approvals) waives nothing — such an approval must be re-done.

 [BookExtractorBusyException](DndMcpAICsharpFun.Features.Ingestion.Programmatic.BookExtractorBusyException.md)

The extractor answered 409: another job is already running.

 [BookExtractorClient](DndMcpAICsharpFun.Features.Ingestion.Programmatic.BookExtractorClient.md)

HTTP client for the Python book-extractor service (<code>Tools/BookExtractor</code>).

 [BookExtractorOptions](DndMcpAICsharpFun.Features.Ingestion.Programmatic.BookExtractorOptions.md)

Bound from configuration section <code>BookExtractor</code>.

 [CanonicalBookLocks](DndMcpAICsharpFun.Features.Ingestion.Programmatic.CanonicalBookLocks.md)

One writer per book's canonical data (canonical file, overrides, dnd_entities points). Shared by the programmatic
extraction run (around the file swap and ingest) and the review page's saves, so neither can lose the other's write.
Register as a singleton; bounded by the number of registered books.

 [Decline](DndMcpAICsharpFun.Features.Ingestion.Programmatic.Decline.md)

A recorded verdict that an entity is junk (e.g. an art credit parsed as lore). A declined entity stays in the canonical
file with disposition <code>Declined</code> and is never ingested.

 [EntityOverrides](DndMcpAICsharpFun.Features.Ingestion.Programmatic.EntityOverrides.md)

 [ExtractedEntity](DndMcpAICsharpFun.Features.Ingestion.Programmatic.ExtractedEntity.md)

 [ExtractorBlockItem](DndMcpAICsharpFun.Features.Ingestion.Programmatic.ExtractorBlockItem.md)

 [ExtractorBlocksResult](DndMcpAICsharpFun.Features.Ingestion.Programmatic.ExtractorBlocksResult.md)

 [ExtractorJobStatus](DndMcpAICsharpFun.Features.Ingestion.Programmatic.ExtractorJobStatus.md)

 [ExtractorResult](DndMcpAICsharpFun.Features.Ingestion.Programmatic.ExtractorResult.md)

 [FieldOverride](DndMcpAICsharpFun.Features.Ingestion.Programmatic.FieldOverride.md)

A hand-correction of one field. <code class="paramref">Extracted</code> is the extractor's value the admin saw.

 [LeadInLore](DndMcpAICsharpFun.Features.Ingestion.Programmatic.LeadInLore.md)

A Lore entity whose whole text is one sentence that only introduces what follows ("Here are sample adventure
hooks…", "The spells are presented in alphabetical order.") or a back-cover blurb. It carries no content of its own,
so its disposition is `Declined` (openspec lead-in-lore-declined).

 [LoreLinker](DndMcpAICsharpFun.Features.Ingestion.Programmatic.LoreLinker.md)

Derives `RelatedLore`: for each non-Lore entity, the ids of its own book's Lore entries
that describe it (openspec entity-related-lore, decisions D2 and D3). Evidence tiers, strongest first:

<ol><li>Exact name: the Lore name equals the entity name (a plural Lore name such as "Beholders" counts). Every type.</li><li>Creatures only (`Monster`): a Lore name of two or more words inside the entity name as
whole words ("Black Dragon" in "Adult Black Dragon"); and family, a one-word Lore name that is one of the entity's
type words ("Demons" for a fiend tagged demon), with the Lore page not after the entity's page and the entity before
the next family-level Lore.</li><li>Follow-on: Lore entries directly after an exact-name link in book order, on the same page as it, or on the next
page when a generic creature subsection ("Lair Actions", "Regional Effects", "Lair Traits") or sharing a significant
word with the entity name. A follow-on that crosses a page adds the failing check `ByPageCheck`. The walk
stops at the first entry that fails, at a non-Lore entity, and at Lore that another entity owns.</li></ol>

At most `MaxLinks` links per entity, in page order.
Links stay within one book (the list given, and the entities' <code>SourceBook</code>). Declined Lore is never linked.

 [MergeResult](DndMcpAICsharpFun.Features.Ingestion.Programmatic.MergeResult.md)

 [MigrationResult](DndMcpAICsharpFun.Features.Ingestion.Programmatic.MigrationResult.md)

Overrides after migration, the (old, new) id moves made, and the ids left orphaned.

 [NoProgrammaticFileException](DndMcpAICsharpFun.Features.Ingestion.Programmatic.NoProgrammaticFileException.md)

 [OverrideMerger](DndMcpAICsharpFun.Features.Ingestion.Programmatic.OverrideMerger.md)

Re-applies admin overrides over freshly extracted entities and derives each entity's disposition.

 [OverrideMigration](DndMcpAICsharpFun.Features.Ingestion.Programmatic.OverrideMigration.md)

Carries overrides/approvals whose entity vanished after a re-extraction to the entity it was renamed to
(e.g. <code>caasting-time</code> to <code>casting-time</code>). Never guesses: a move needs a clear, unique best match.

 [OverridesApplier](DndMcpAICsharpFun.Features.Ingestion.Programmatic.OverridesApplier.md)

Re-applies a book's overrides and approvals to its CURRENT canonical file (no extraction), writes the file and
re-ingests the book into dnd_entities (entities that are not Accepted are removed there).

 [OverridesStore](DndMcpAICsharpFun.Features.Ingestion.Programmatic.OverridesStore.md)

Reads/writes <code>books/canonical/&lt;slug&gt;.overrides.json</code>.

 [PartialSwapException](DndMcpAICsharpFun.Features.Ingestion.Programmatic.PartialSwapException.md)

Writing the canonical file or deleting stale sidecars failed after the report was already replaced.

 [PostSwapException](DndMcpAICsharpFun.Features.Ingestion.Programmatic.PostSwapException.md)

A failure after the point of no return: existing files or points were already (partly) replaced.

 [PostSwapIngestionException](DndMcpAICsharpFun.Features.Ingestion.Programmatic.PostSwapIngestionException.md)

Ingestion failed after the new canonical file was swapped in; the file is in place but dnd_entities is stale.

 [ProgrammaticExtractionQueue](DndMcpAICsharpFun.Features.Ingestion.Programmatic.ProgrammaticExtractionQueue.md)

Own channel and in-flight guard, deliberately separate from `IngestionQueueWorker` (runs take hours).

 [ProgrammaticExtractionRunner](DndMcpAICsharpFun.Features.Ingestion.Programmatic.ProgrammaticExtractionRunner.md)

Drives the Python extractor for one book and replaces the book's canonical data with its output.
Nothing on disk or in Qdrant changes until the extractor has produced a complete, merged result.

 [ProgrammaticRunResult](DndMcpAICsharpFun.Features.Ingestion.Programmatic.ProgrammaticRunResult.md)

 [RenderPagesStatus](DndMcpAICsharpFun.Features.Ingestion.Programmatic.RenderPagesStatus.md)

Progress of the extractor's page pre-render job (one at a time; it keeps the last run's numbers).

 [TextMatch](DndMcpAICsharpFun.Features.Ingestion.Programmatic.TextMatch.md)

C# twin of the Python extractor's match normaliser (<code>textnorm.py</code>) and token F1
(<code>boundary_score.py</code>). Keep the rules identical. Note: .NET <code>\s</code> / <code>\w</code> differ
slightly from Python's on exotic Unicode; irrelevant for the book text we handle.

 [TrimRescue](DndMcpAICsharpFun.Features.Ingestion.Programmatic.TrimRescue.md)

Keeps printed text that a <code>canonicalText</code> override removed from an entity and that no other entity holds,
as a flagged Lore "rescue" entity so the review can keep or decline it.

### Interfaces

 [IBookExtractorClient](DndMcpAICsharpFun.Features.Ingestion.Programmatic.IBookExtractorClient.md)

 [IOverridesApplier](DndMcpAICsharpFun.Features.Ingestion.Programmatic.IOverridesApplier.md)

 [IProgrammaticExtractionQueue](DndMcpAICsharpFun.Features.Ingestion.Programmatic.IProgrammaticExtractionQueue.md)

 [IProgrammaticExtractionRunner](DndMcpAICsharpFun.Features.Ingestion.Programmatic.IProgrammaticExtractionRunner.md)

