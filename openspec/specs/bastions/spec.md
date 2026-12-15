# bastions Specification

## Purpose
TBD - created by archiving change bastions. Update Purpose after archive.

## Requirements

### Requirement: Bastion records

The system SHALL let a signed-in user create, list, open and delete their own Bastions. A Bastion SHALL link to zero
or more of the user's 2024 heroes and at most one 2024 campaign that uses Bastions in which the user is the Owner, a
Co-DM or a Player; it SHALL stay owned by the user. In a campaign, only that campaign's heroes SHALL be linkable. In a
campaign, the Owner and Co-DMs SHALL see every member's Bastion in full and MAY run its turns, Players and Viewers SHALL
see other members' Bastions read-only, and only a Bastion's owner SHALL change its plan. A Bastion of another user that
is not in a campaign the caller can see SHALL behave as not found. In an archived campaign every Bastion is read-only.

#### Scenario: Fun Bastion

- **WHEN** a user creates a Bastion with no hero and sets level 9
- **THEN** it has 4 special facility slots and no Turns tab

#### Scenario: Party Bastion

- **WHEN** two heroes of levels 9 and 5 are linked
- **THEN** the first contributes 4 slots and the second 2, and each special facility records its contributor

### Requirement: Facility options

The system MUST offer only special facilities whose level is at most the contributor's level and whose prerequisite
is met, worked out from the hero's latest sheet (or the fun-mode ticks); others SHALL be shown with the reason. A
special facility SHALL be chosen at most once per Bastion unless its description allows more. Facilities that stop
qualifying SHALL be kept and flagged, not deleted.

#### Scenario: Prerequisite not met

- **WHEN** a Fighter with no arcane focus views the Arcane Study
- **THEN** it is greyed with "Needs an arcane focus or tool used as a spellcasting focus"

### Requirement: Basic facilities and price

The system SHALL let the user pick two free basic facilities (one Cramped, one Roomy), add more (any number, repeats
allowed) and enlarge them at the book's prices, and SHALL show total gold and building days with a breakdown, all read
from the book data.

#### Scenario: Adding a Roomy Storage

- **WHEN** a Roomy Storage is added beyond the free two
- **THEN** the totals rise by 1,000 GP and 45 days

### Requirement: Bastion turns

When the Bastion's campaign has "This campaign uses Bastions" ticked, the system SHALL let the Bastion's owner, or the
campaign's Owner or a Co-DM, take a Bastion turn: an order and option per special facility of each contributor, or
Maintain for the whole Bastion, which rolls (or accepts a typed roll for) the d100 Bastion Events table. Each turn SHALL
be saved in a log with day, orders, rolls, results and gold in/out. Work longer than one turn SHALL keep the facility
busy until it finishes. No turn SHALL be taken in an archived campaign.

#### Scenario: Maintain

- **WHEN** the user issues Maintain and types roll 47
- **THEN** the event for 47 from the table is shown and saved on the turn

### Requirement: Stores

Produced items and gold SHALL go to the Bastion's Stores; "Give to hero" SHALL move one item into a linked hero's
Equipment.

#### Scenario: Give to hero

- **WHEN** the user gives "Plate Armor +1" from Stores to Level Tester
- **THEN** it leaves Stores and appears in Level Tester's Equipment
