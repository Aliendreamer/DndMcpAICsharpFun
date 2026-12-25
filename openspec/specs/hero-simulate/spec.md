# hero-simulate Specification

## Purpose
The hero page's Simulate tab: trying conditions, exhaustion and rolls without saving anything.

## Requirements

### Requirement: The Simulate tab shows what a roll would be

The hero page SHALL have a tab "Simulate" for the hero's owner, with the conditions, the exhaustion level, advantage and disadvantage, and the hero's rolls to
choose from. It SHALL start with the hero as it is now, and SHALL show before the roll what it would be and why.

#### Scenario: Poisoned

- **WHEN** a player with a healthy hero ticks Poisoned and picks an attack
- **THEN** the tab says that the attack is rolled with disadvantage because of Poisoned, with the hero's bonus

#### Scenario: Speed

- **WHEN** the player ticks Restrained
- **THEN** the tab shows speed 0

#### Scenario: Back to now

- **WHEN** the player presses "As the hero is now"
- **THEN** the choices are the hero's own conditions and exhaustion again

#### Scenario: Someone else's hero

- **WHEN** a member opens the page of a hero that is not theirs
- **THEN** there is no Simulate tab, and a roll sent for that hero is refused

### Requirement: Simulating changes nothing

Rolls on the Simulate tab SHALL use the server's dice and the same rules as the table. They SHALL NOT be saved or shown to anyone else, and the hero SHALL stay
as it is.

#### Scenario: A roll

- **WHEN** a player rolls with Poisoned ticked during a session
- **THEN** the result shows only on this page, the Game table has no new roll, and the hero is not Poisoned

#### Scenario: The table does not listen

- **WHEN** a request to the Game table's dice carries conditions
- **THEN** they are ignored and the hero's own count
