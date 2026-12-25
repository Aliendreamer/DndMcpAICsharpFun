# hero-conditions Specification

## Purpose
A hero's conditions: who sets them, what they do to rolls and speed in 2014 and 2024, and how they go into a fight and out of it.

## Requirements

### Requirement: The DMs set a hero's conditions

The Owner and Co-DMs SHALL be able to set and clear conditions of every active hero of a live campaign, in and outside a fight. Nobody else SHALL, also not the
hero's player, and the database SHALL enforce it. Everyone who can read the hero SHALL see them on the hero page, its card and the Game table.

#### Scenario: Poisoned outside a fight

- **WHEN** no fight runs and the DM marks Aria Poisoned on the Game table
- **THEN** Aria's open page and card show "Poisoned" without a reload

#### Scenario: The player tries

- **WHEN** Aria's player tries to clear her condition
- **THEN** it is refused and the page has no button for it

#### Scenario: While a fight runs

- **WHEN** Aria is in a running fight and the DM opens her page
- **THEN** it shows the fight's conditions, locked, with a link to the Game table

#### Scenario: Leaving the campaign

- **WHEN** a hero with a condition leaves its campaign or is copied
- **THEN** the hero outside, or the copy, has no conditions

### Requirement: Conditions count in rolls

A hero's roll with exactly one d20 SHALL include its conditions by the rules of the campaign's edition, and the result SHALL name them. Advantage and
disadvantage from any source SHALL cancel each other. Damage and free rolls SHALL NOT change.

#### Scenario: Poisoned

- **WHEN** a Poisoned hero rolls an attack, a skill and a saving throw
- **THEN** the attack and the skill have disadvantage, named "Poisoned", and the saving throw does not

#### Scenario: Both at once

- **WHEN** an Invisible and Poisoned hero rolls an attack
- **THEN** one d20 is rolled and the result names both

#### Scenario: Automatic failure

- **WHEN** a Paralyzed hero rolls a Dexterity save
- **THEN** no dice are rolled and the result says "fails: Paralyzed"

#### Scenario: Initiative by edition

- **WHEN** an Invisible hero rolls initiative
- **THEN** it has advantage in a 2024 campaign and not in a 2014 one

#### Scenario: The fight does not answer

- **WHEN** a hero in a fight rolls and the fight does not answer
- **THEN** the roll is made without conditions and says "conditions unknown"

### Requirement: Conditions change speed

The hero page SHALL show speed 0 while a condition of the campaign's edition sets it, and SHALL name the condition. The sheet's own speed SHALL NOT change.

#### Scenario: Restrained

- **WHEN** a hero with speed 30 is Restrained
- **THEN** the page shows speed 0 with "Restrained", and 30 again when it is cleared

### Requirement: What the app can't know is a reminder

For an effect that depends on something the app does not know, the hero page and the dice box SHALL show the rule as a short text and SHALL NOT change the roll.

#### Scenario: Frightened

- **WHEN** a Frightened hero rolls an attack without picking disadvantage
- **THEN** the roll is normal, and the box says that it has disadvantage while the source of the fear is in sight

#### Scenario: Attacks against the hero

- **WHEN** the DM looks at a Restrained hero in the fight
- **THEN** the line says that attacks against it have advantage

### Requirement: Conditions pass through a fight

A hero that joins a fight SHALL bring its conditions. At the end the review SHALL list the conditions left on each hero, each with a tick to keep it.

#### Scenario: Into the fight

- **WHEN** a Poisoned hero joins a fight
- **THEN** its fighter is Poisoned without a round count

#### Scenario: Out of the fight

- **WHEN** the fight ends with Aria Poisoned and Prone, and the DM keeps only Poisoned
- **THEN** Aria is Poisoned after the fight and not Prone
