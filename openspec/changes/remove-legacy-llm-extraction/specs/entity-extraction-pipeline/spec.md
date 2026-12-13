## REMOVED Requirements

### Requirement: Entity extraction SHALL be triggered out-of-band via an admin endpoint
**Reason**: POST /admin/books/{id}/extract-entities is removed.
**Migration**: Use POST /admin/books/{id}/extract-programmatic.

### Requirement: LLM extraction SHALL be schema-constrained per entity type
**Reason**: LLM per-candidate extraction, retries and errors.json are removed.
**Migration**: None; the programmatic path does not call a model.

### Requirement: Cross-entity reference resolution SHALL distinguish intra-book from inter-book
**Reason**: The extraction-time resolver, its LLM retry and the .errors/.warnings sidecar writers are removed; canonical validate still reports dangling references.
**Migration**: Use POST /admin/canonical/validate.

### Requirement: Re-extraction SHALL be idempotent and explicit
**Reason**: It governed extract-entities with force=true, which is removed.
**Migration**: extract-programmatic replaces the book's canonical on every successful run.

### Requirement: Extraction SHALL produce canonical JSON entities with a `keywords` field for Monster type
**Reason**: It described LLM output.
**Migration**: None.

### Requirement: LLM extraction produces correct entity type
**Reason**: It described LLM branch selection.
**Migration**: None.

### Requirement: Extraction prompt produces title-case entity names
**Reason**: The extraction prompt is removed.
**Migration**: None.

### Requirement: Extraction schema includes a per-entity confidence field
**Reason**: The LLM confidence field is removed.
**Migration**: None.

### Requirement: Force re-extraction overrides any prior ingestion status
**Reason**: extract-entities and the EntitiesExtracting status are removed.
**Migration**: None.

### Requirement: Extraction SHALL deterministically normalize entity names
**Reason**: The name normalization step ran inside the removed LLM runner.
**Migration**: None.

### Requirement: Same-titled sections far apart yield separate candidates
**Reason**: The LLM candidate scanner is removed.
**Migration**: None.

### Requirement: Silent candidate loss is logged
**Reason**: The LLM candidate scanner is removed.
**Migration**: None.

## MODIFIED Requirements

### Requirement: Extraction SHALL produce canonical JSON written to `data/canonical/<book-slug>.json`

The extraction worker SHALL produce a canonical JSON file at `data/canonical/<book-slug>.json` containing the schemaVersion field, a `book` metadata block (display name, source path, edition, hash), and an `entities[]` array of records each conforming to the structured-entities envelope.

#### Scenario: Successful extraction writes canonical JSON

- **WHEN** programmatic entity extraction completes for a book
- **THEN** a file is written at `data/canonical/<book-slug>.json` whose contents validate against the canonical-JSON schema and contain at least one entity

#### Scenario: Re-running extraction overwrites the file deterministically

- **WHEN** programmatic entity extraction is run twice on the same unchanged book
- **THEN** the resulting JSON file is byte-identical (or differs only in declared timestamps) and re-extraction does not duplicate entities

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
