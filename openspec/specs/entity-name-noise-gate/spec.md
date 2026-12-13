# entity-name-noise-gate Specification

## Purpose
TBD - created by archiving change extraction-noise-name-gate. Update Purpose after archive.

## Requirements

### Requirement: A name with a TRAILING magic-item stat line SHALL be repaired, not rejected

When a candidate name is a real entity name with a magic-item stat line appended — the shape MinerU produces when an item heading and its stat line collapse into one heading — the trailing stat line SHALL be stripped and the remaining name used. The candidate SHALL NOT be dropped, because a real entity is present.

Stripping SHALL return the input unchanged when it would leave nothing, so that the "entirely a stat line" case falls through to the rejection requirement above rather than producing an empty name.

#### Scenario: A concatenated item heading is repaired

- **WHEN** a candidate name is `"AMULET OF THE DRUNKARD Wondrous item, uncommon"`
- **THEN** the name is repaired to `"AMULET OF THE DRUNKARD"` and the candidate is admitted to extraction with that clean name

#### Scenario: Stripping that would empty the name leaves it unchanged

- **WHEN** the whole input is a stat line, e.g. `"Wondrous item, uncommon"`
- **THEN** the strip returns the input unchanged (and the name gate rejects it)

#### Scenario: A name with no stat line is untouched

- **WHEN** a candidate name is `"Moorbounder"` or `"Path of the Battlerager"`
- **THEN** the strip returns it unchanged and the gate admits it
