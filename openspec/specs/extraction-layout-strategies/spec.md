# extraction-layout-strategies Specification

## Purpose
TBD - created by archiving change extractor-layout-strategies. Update Purpose after archive.

## Requirements

### Requirement: Game system per book

The extractor SHALL determine a book's game system from its 5etools source key through a single mapping, where
`XPHB`, `XDMG` and `XMM` map to D&D 5e 2024 and every other known key maps to D&D 5e 2014, and SHALL make that
game system available to every parser of the book.

#### Scenario: A 2024 book

- **WHEN** the Player's Handbook 2024 (slug `phb24`, source `XPHB`) is extracted
- **THEN** every parser parses it as a D&D 5e 2024 book

#### Scenario: A 2014 book

- **WHEN** the Player's Handbook 2014 (slug `phb14`, source `PHB`) is extracted
- **THEN** every parser parses it as a D&D 5e 2014 book

### Requirement: Layout per entity type and game system

The extractor SHALL read each entity type with the print layout registered for that type and the book's game
system. When no layout is registered for the book's game system, it SHALL use the D&D 5e 2014 layout for that type.
Adding a new game system SHALL NOT require changing any existing layout.

#### Scenario: A type with a 2024 layout

- **WHEN** spells are parsed from a D&D 5e 2024 book
- **THEN** the 2024 spell layout is used

#### Scenario: A type with no 2024 layout yet

- **WHEN** monsters are parsed from a D&D 5e 2024 book and no 2024 monster layout is registered
- **THEN** the 2014 monster layout is used

### Requirement: Same entry shape for every layout

Every parsed entry of a given entity type SHALL have the same field names and value shapes whichever layout
produced it, and an entry missing a field its type requires SHALL be rejected when it is assembled rather than
written to the output.

#### Scenario: A 2014 and a 2024 spell

- **WHEN** Fireball is parsed from the 2014 and from the 2024 Player's Handbook
- **THEN** both entries carry level, school, casting time, range, components and duration in the same shape

#### Scenario: Missing required field

- **WHEN** a layout assembles a spell without a level
- **THEN** assembly fails naming the entry and the missing field

### Requirement: Existing books' output unchanged

The extractor's output for every book whose output is fingerprinted SHALL stay identical, entity for entity
(id, type, name, fields, text and checks), unless a change deliberately updates the fingerprints. A difference
SHALL be reported by the ids of the entities that were added, removed or changed.

#### Scenario: Refactor with no behavior change

- **WHEN** the parsers are restructured and the 2014 books are extracted again
- **THEN** every entity's fingerprint matches the recorded one

#### Scenario: An accidental change

- **WHEN** a change alters one 2014 spell's range
- **THEN** the fingerprint test fails and names that spell's id

### Requirement: Player's Handbook 2024 parsing

The extractor SHALL parse the Player's Handbook 2024 print layout for spells (a `Level N <School> (<Classes>)` or
`<School> Cantrip (<Classes>)` line, casting times without a count such as `Action`, and the
`Using a Higher-Level Spell Slot.` paragraph), feats (a category line such as `Origin Feat` or `General Feat`),
species (a `<NAME> TRAITS` box with creature type, size and speed), classes (the core traits table) and
subclasses (features headed `LEVEL N: <Feature>`). For each of these types, at least 90% of the 5etools `XPHB`
entries of that type SHALL be found by name, and all 16 backgrounds SHALL still be found.

#### Scenario: A 2024 spell

- **WHEN** Fireball is parsed from the Player's Handbook 2024
- **THEN** it is a level 3 evocation spell for Sorcerer and Wizard, cast as an action, range 150 feet, with
  verbal, somatic and material components and instantaneous duration

#### Scenario: Roster score

- **WHEN** the Player's Handbook 2024 is extracted and compared with the 5etools `XPHB` roster
- **THEN** spells, feats, species, classes and subclasses each reach at least 90% found, and backgrounds 16 of 16
