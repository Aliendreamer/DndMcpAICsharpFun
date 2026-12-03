# extraction-monster-2025 Specification

## Purpose
TBD - created by archiving change extractor-monster-2025-layout. Update Purpose after archive.

## Requirements

### Requirement: 2025 monster stat block

The extractor SHALL read monsters in D&D 5e 2024 books from the 2025 stat block print layout. That layout consists of:
- a name;
- a size, creature type (with tags) and alignment line;
- AC, Initiative, HP and Speed;
- a six-ability table giving score, modifier and saving throw;
- Skills, Resistances, Vulnerabilities, Immunities, Gear, Senses and Languages;
- a CR line with XP and proficiency bonus;
- Traits, Actions, Bonus Actions, Reactions and Legendary Actions sections.

It SHALL produce the same monster field names and value shapes as 2014 monsters, and the fields SHALL validate against
the canonical Monster field schema.

#### Scenario: A 2025 monster

- **WHEN** the Barbed Devil is parsed from the Monster Manual 2025
- **THEN** it is a Medium Fiend (Devil), Lawful Evil, with AC 15, 110 hit points, speed 30 feet and climb 30 feet,
  Strength 16 with a +6 save, challenge rating 5, and its Barbed Hide trait and its actions

#### Scenario: Saving throws from the ability table

- **WHEN** an ability's save differs from its modifier in the six-ability table
- **THEN** that ability's save is recorded in the same shape 2014 monsters use for saving throws

#### Scenario: Bonus Actions

- **WHEN** a 2025 stat block has a Bonus Actions section
- **THEN** its entries are recorded as the monster's bonus actions, separate from its actions

### Requirement: Required fields per game system

The extractor SHALL determine the fields an entry must have from its entity type and game system. When no requirement
is defined for a game system, it SHALL use the D&D 5e 2014 requirement for that type.

#### Scenario: A 2024 type with no own requirement

- **WHEN** a 2024 spell is assembled and no 2024 spell requirement is defined
- **THEN** it must have the fields a 2014 spell must have

### Requirement: Monster Manual 2025 and summon creatures

When the Monster Manual 2025 is extracted, at least 90% of the 5etools `XMM` monsters SHALL be found by name. When the
2024 Player's Handbook is extracted, at least 13 of its 15 5etools `XPHB` monster stat blocks SHALL be found. Every
entity the 2024 Player's Handbook produced before this change SHALL still be produced unchanged.

#### Scenario: Roster score

- **WHEN** the Monster Manual 2025 is extracted and compared with the 5etools `XMM` roster
- **THEN** at least 453 of 503 monsters are found

#### Scenario: Player's Handbook 2024 unchanged apart from summons

- **WHEN** the 2024 Player's Handbook is extracted again
- **THEN** every entity id fingerprinted before this change has the same fingerprint, and the only new entities are
  Monsters
