# edition-aware-companion-tools Specification

## Purpose
Every companion tool that can answer from a core book answers in a chosen D&D edition (2014 or 2024), using that
edition's books.

## Requirements

### Requirement: Companion tools answer in the chosen edition

The tools `generate_npc`, `generate_npc_party`, `plan_level_up`, `recommend_build`, `critique_build`,
`resolve_character_feature`, `multiclass_prerequisites` and `calculate_crafting` SHALL answer from the chosen
edition's books. The edition SHALL be the edition of the hero's campaign for a tool given a hero snapshot, the
campaign's edition for a tool given a campaign, and otherwise the chat's edition. A 2014 answer SHALL be unchanged.

#### Scenario: Hero in a 2024 campaign

- **WHEN** `plan_level_up` runs for a hero whose campaign edition is 2024
- **THEN** the class data, multiclass rules and spell slots come from the 2024 books

#### Scenario: 2014 unchanged

- **WHEN** any of these tools runs in 2014
- **THEN** its answer equals today's answer

### Requirement: NPCs come from the edition's Monster Manual

NPC generation SHALL use only stat blocks of the chosen edition and per-edition archetype menus and party rosters
whose every name exists in that edition's Monster Manual.

#### Scenario: 2024 NPC

- **WHEN** `generate_npc` runs in 2024 with archetype "Veteran"
- **THEN** it returns the 2024 "Warrior Veteran" stat block cited to the 2024 Monster Manual

### Requirement: Character facts read the edition's tables

Character-fact resolution SHALL read tables of the chosen edition's book only, so a table defined by both the 2014
and 2024 books is never ambiguous.

#### Scenario: Class features in both editions

- **WHEN** "class features" is resolved for a Wizard in 2024 while both phb14 and phb24 wizard tables exist
- **THEN** the 2024 table is used and the answer is not flagged ambiguous

### Requirement: Crafting uses the edition's rules

`calculate_crafting` SHALL use the PHB 2024 / DMG 2024 crafting rules in 2024 and cite them, and the XGE/PHB 2014
rules in 2014.

#### Scenario: 2024 nonmagical crafting

- **WHEN** `calculate_crafting` runs in 2024 for a 50 GP item by one crafter
- **THEN** it returns 25 GP of raw materials and 5 days, cited to the Player's Handbook (2024)
