# bastion-facility-entities Specification

## Purpose
How the Bastion facilities of the 2024 Dungeon Master's Guide are read from the book and offered in the app.

## Requirements

### Requirement: Bastion facility entity type

The system SHALL have a `BastionFacility` entity type for the special facilities of a bastion. Its fields SHALL be:

- `level`: the character level the facility requires, as a number;
- `prerequisite`: the printed prerequisite text, `None` when the book prints None;
- `space`: the printed space (for example `Roomy`);
- `hirelings`: the printed hirelings text (for example `1`, or a count per space);
- `orders`: the list of orders the facility takes (for example `["Craft"]`);
- `entries`: the facility's description and its order sections, in printed order.

The canonical schema for these fields SHALL be a hand-authored schema file, like the Lore and MagicItem schemas.

#### Scenario: Schema validation

- **WHEN** a canonical file holds a `BastionFacility` entity
- **THEN** its fields validate against the canonical BastionFacility field schema

### Requirement: Reading the 2024 facility block

The extractor SHALL read a bastion facility from a 2024 book where a name heading is followed by a
`Level N Bastion Facility` line and the Prerequisite, Space, Hirelings and Order lines. The facility's text SHALL run
from its name to the next facility or section heading, keeping its order sections. Text from the other column or a
neighbouring facility SHALL NOT be part of it.

#### Scenario: Barrack

- **WHEN** the Barrack is read from the 2024 Dungeon Master's Guide
- **THEN** it is a BastionFacility with level 5, prerequisite None, space Roomy, hirelings 1, orders Recruit, and its
  text holds "Recruit: Bastion Defenders" but not the Armory's text printed in the other column

#### Scenario: Roster

- **WHEN** the 2024 Dungeon Master's Guide is extracted
- **THEN** all 29 special facilities that 5etools lists for `XDMG` are found as BastionFacility entities

### Requirement: Bastion facilities in the app

The app SHALL load, embed and search `BastionFacility` entities like the other types. Their canonical text SHALL name
the facility, its level, prerequisite and orders, followed by its description. The entity search tool SHALL accept
`BastionFacility` as a type filter and list it among its types.

#### Scenario: Search by type

- **WHEN** the entity search tool is called with type `BastionFacility` and the query "Workshop"
- **THEN** the Workshop facility entity is returned
