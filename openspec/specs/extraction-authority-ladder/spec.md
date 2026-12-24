# extraction-authority-ladder Specification

## Purpose
TBD - created by archiving change extraction-authority-ladder. Update Purpose after archive.

## Requirements

### Requirement: Every emitted entity SHALL carry an authority label

Every entity emitted to `dnd_entities` SHALL carry an authority label: `canon` (a 5etools match), `canon-unindexed` (an official book with no 5etools match), `verified-thirdparty` (a keyless entity confirmed by the web referee), or `homebrew` (a keyless entity with no authoritative corroboration). The label SHALL be present in the entity's persisted payload so retrieval can filter or down-weight on it. A match miss SHALL never by itself remove an entity from the canonical `entities`.

#### Scenario: A 5etools-matched entity is labeled canon
- **WHEN** a candidate matches the 5etools index and is extracted
- **THEN** the emitted entity's authority label is `canon`

#### Scenario: An official unindexed entity is labeled canon-unindexed
- **WHEN** an official-book candidate with an entity signature but no 5etools match is extracted and grounded
- **THEN** the emitted entity's authority label is `canon-unindexed`
