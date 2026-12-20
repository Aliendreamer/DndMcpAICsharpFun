# Extraction history (finished work; lessons that still matter)

Entities are programmatic now (`Tools/BookExtractor` + 5etools); `books/canonical/<slug>.json` is the source of truth. The LLM extraction path (qwen3, `extract-entities`) and MinerU are removed. Use the `book-ingestion` skill for current steps.

- 5etools is the deterministic structured source for official books (races, spell-class join, tables via `Tools/ProjectTables`); prefer projecting from it over prose extraction. Prose extraction matters only for non-5etools books.
- Class/Subclass/Race have no 5etools backfill provider; OptionalFeature has no EntityType. Verify a canonical actually holds a subclass before assuming the origin book has it (ERLW has no Artificer subclasses).
- Recall gaps: first decide upstream (parser never produced a candidate) vs ours (candidate declined/dropped). A candidate with no trace anywhere is a silent drop. A single missing entity: hand-author it in canonical; re-apply after any forced re-extract (it overwrites).
- A count change is not a regression: diff which entities changed type (Monster 34 to 30 was Backgrounds moving out).
- Any in-place canonical rewrite must end with a unique-id check plus a loader round-trip (duplicate ids make `CanonicalJsonLoader` throw). One-time migrations are `Tools/` consoles, never endpoints.
- Verify text edits against page images; token-F1 and sonnet hand-reads missed a cleanup that deleted words mid-sentence. Never bulk-delete words by rule.
- Tables: MinerU stat-block ability lines became degenerate tables (44% in MPMM/MTF); `HtmlTableParser` filters them. 5etools-projected tables are clean. A collected "Table N" does not match resolver ids; a dedicated projector must own the id and shape.
- Monster recall: 5etools roster as the anchor, recovery plus gap backfill gave 450/450 for MM; extras are the precision tail.
- Object type (siege weapons) needed a deterministic type force, not the LLM; decline must never leak reasoning into canonicalText.
- Cold local model: the first call pays a load time, so HTTP clients need long timeouts (`Ollama:ChatTimeoutSeconds`).
- Web referee/SearXNG: upstream engines return 403 under bursts, so throttle; normalise plural names before matching.
- Bind-mounted `./books` must be writable by uid 1654 (non-root container) for any file-writing path.
- Cost lesson: sonnet/haiku subagents, capped corpus reruns, early checkpoint spot-checks before long runs.
