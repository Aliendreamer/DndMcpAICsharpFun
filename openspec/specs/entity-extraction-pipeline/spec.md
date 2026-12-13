# entity-extraction-pipeline

## Purpose

Defines the requirements for the out-of-band LLM-driven entity extraction pipeline. Extraction converts Docling-processed book text into canonical JSON files (`data/canonical/<book-slug>.json`) containing structured entity records. Extraction is decoupled from block ingestion and is triggered explicitly via an admin endpoint.

## Requirements

### Requirement: Extraction SHALL produce canonical JSON written to `data/canonical/<book-slug>.json`

The extraction worker SHALL produce a canonical JSON file at `data/canonical/<book-slug>.json` containing the schemaVersion field, a `book` metadata block (display name, source path, edition, hash), and an `entities[]` array of records each conforming to the structured-entities envelope.

#### Scenario: Successful extraction writes canonical JSON

- **WHEN** programmatic entity extraction completes for a book
- **THEN** a file is written at `data/canonical/<book-slug>.json` whose contents validate against the canonical-JSON schema and contain at least one entity

#### Scenario: Re-running extraction overwrites the file deterministically

- **WHEN** programmatic entity extraction is run twice on the same unchanged book
- **THEN** the resulting JSON file is byte-identical (or differs only in declared timestamps) and re-extraction does not duplicate entities

### Requirement: Extraction SHALL consume Docling-extracted blocks, not re-run layout analysis

The extraction worker SHALL reuse the same Docling output that block ingestion uses. It SHALL NOT issue a fresh Docling layout-analysis request for a book that has already been block-extracted in the same session.

#### Scenario: Docling output is reused when available

- **WHEN** entity extraction runs against a book whose Docling output is already cached or persisted from a recent block ingestion
- **THEN** the extractor reads from the cache rather than calling docling-serve

#### Scenario: Docling unavailability fails extraction with a clear error

- **WHEN** Docling output is needed but neither cached nor obtainable
- **THEN** the worker marks the extraction failed with a clear error identifying the missing layout output

### Requirement: Extraction SHALL emit progress and a final summary

The worker SHALL log structured progress events (entities-extracted, current type, current page) at a regular cadence and SHALL produce a final summary log entry stating total entities extracted, count per type, and count of validation failures.

#### Scenario: Progress is logged during extraction

- **WHEN** extraction is running
- **THEN** a structured log event is emitted at least every 60 seconds containing current counts and progress percentage

#### Scenario: Final summary is logged on completion

- **WHEN** extraction completes (success or failure)
- **THEN** a single summary log entry includes total entities, per-type counts, validation-failure count, and total elapsed time

### Requirement: Corpus-wide validation endpoint SHALL report cross-book integrity

The system SHALL expose `POST /admin/canonical/validate` which scans every canonical JSON file under `data/canonical/`, loads them through the canonical loader, and runs the cross-entity reference resolver across the union. The endpoint SHALL return HTTP 200 with a structured report when zero FAIL-class issues are found, and HTTP 422 with the same body shape when any FAIL-class issue is present. FAIL-class issues are: schema-version mismatches, duplicate entity IDs across files, and intra-book dangling references that somehow survived extraction. Inter-book dangling references SHALL be reported as warnings (do not contribute to FAIL).

#### Scenario: Clean corpus returns 200 with empty failures

- **WHEN** `POST /admin/canonical/validate` is called against a corpus where every canonical JSON loads cleanly and every cross-entity reference resolves
- **THEN** the response is HTTP 200 with a JSON body whose `failures` array is empty and whose `warnings` array contains any inter-book dangling references

#### Scenario: Schema-version mismatch returns 422

- **WHEN** any canonical JSON file in the corpus has `schemaVersion` other than the loader's `CurrentVersion`
- **THEN** the response is HTTP 422 with a `failures` entry naming the offending file and the schema-version mismatch

#### Scenario: Cross-file duplicate ID returns 422

- **WHEN** two different canonical JSON files contain entities with the same `id`
- **THEN** the response is HTTP 422 with a `failures` entry naming both files and the duplicated id

#### Scenario: Inter-book dangling reference is reported as warning, not failure

- **WHEN** an entity in book A references an ID whose book-slug prefix matches book B but book B's canonical JSON has not yet been ingested into the corpus
- **THEN** the response is HTTP 200 with a `warnings` entry naming the dangling ref, and `failures` is empty

### Requirement: Extraction failures SHALL leave the system in a consistent state

If extraction fails for any reason, the canonical JSON file SHALL not be partially written. The system SHALL write to a temp file and rename atomically only on successful completion of the full extraction pass.

#### Scenario: Mid-extraction crash leaves no partial JSON

- **WHEN** extraction crashes or is cancelled before completion
- **THEN** no `data/canonical/<book-slug>.json` file is written, and any temporary files are cleaned up

#### Scenario: Atomic rename on success

- **WHEN** extraction completes successfully
- **THEN** the canonical JSON appears at its final path via a single atomic rename from the temp file

### Requirement: Post-processing applies OCR-artifact heuristic to entity names
The OCR-artifact heuristic (`ExtractionNeedsReview.HasOcrArtifacts`) SHALL inspect an entity's `name` and set `needsReview = true` if any of the following are true:

1. The lowercased name matches the regex `\b[a-z] [a-z]\b` (letter-space-letter split word)
2. The name contains `\.{3,}` or other noise sequences of repeated punctuation
3. A single word in the name has more than 3 upper/lower case alternations (e.g., `WoRLd`)

An all-caps heading name does not by itself set `needsReview`. The same heuristic SHALL derive the `reason` shown by the needs-review list.

#### Scenario: All-caps name is normalized, not flagged

- **WHEN** an entity has an all-caps name such as `"BESTIAL SOUL"` with no other OCR artifact
- **THEN** the all-caps shape alone SHALL NOT set `needsReview`

#### Scenario: Split-word OCR artifact is flagged

- **WHEN** an entity has `"name": "Path of the Beast f eature"`
- **THEN** `needsReview` SHALL be set to `true`

#### Scenario: Clean title-case name passes heuristic

- **WHEN** an entity has `"name": "Circle of Spores"`
- **THEN** `needsReview` SHALL remain `false`
