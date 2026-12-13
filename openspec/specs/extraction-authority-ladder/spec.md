# extraction-authority-ladder Specification

## Purpose
TBD - created by archiving change extraction-authority-ladder. Update Purpose after archive.

## Requirements

### Requirement: The 5etools subclass roster SHALL be indexed for name matching

`EntityNameIndex` SHALL load the `subclass[]` array present in every `5etools/class/class-*.json`, indexing each subclass's `name` and `shortName` as `EntityType.Subclass`, in addition to the base-class `class[]` array it already loads. A candidate whose name matches an indexed subclass SHALL resolve to `EntityType.Subclass` (via the existing deterministic force-on-match path) and ground to the matched subclass's canonical name.

#### Scenario: A subclass header matches and is forced to Subclass
- **WHEN** an official book yields a candidate "Path of the Battlerager" (a `subclass[]` entry in `class-barbarian.json`)
- **THEN** it matches the subclass roster and is forced to `EntityType.Subclass` with the canonical name "Path of the Battlerager", not declined

#### Scenario: A short subclass header matches on shortName
- **WHEN** a candidate header is the bare short form (e.g. "Mastermind", a subclass `shortName`)
- **THEN** it matches the indexed subclass `shortName` and resolves to `EntityType.Subclass`

#### Scenario: A base-class name still resolves to Class
- **WHEN** a candidate "Barbarian" matches the base-class `class[]` entry
- **THEN** it resolves to `EntityType.Class` (base classes are indexed before subclasses so the base name wins)

### Requirement: Every emitted entity SHALL carry an authority label

Every entity emitted to `dnd_entities` SHALL carry an authority label: `canon` (a 5etools match), `canon-unindexed` (an official book with no 5etools match), `verified-thirdparty` (a keyless entity confirmed by the web referee), or `homebrew` (a keyless entity with no authoritative corroboration). The label SHALL be present in the entity's persisted payload so retrieval can filter or down-weight on it. A match miss SHALL never by itself remove an entity from the canonical `entities`.

#### Scenario: A 5etools-matched entity is labeled canon
- **WHEN** a candidate matches the 5etools index and is extracted
- **THEN** the emitted entity's authority label is `canon`

#### Scenario: An official unindexed entity is labeled canon-unindexed
- **WHEN** an official-book candidate with an entity signature but no 5etools match is extracted and grounded
- **THEN** the emitted entity's authority label is `canon-unindexed`
