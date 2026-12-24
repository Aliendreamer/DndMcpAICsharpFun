# combat-initiative-tracker Specification

## MODIFIED Requirements

### Requirement: Party and monsters join cleanly

Adding the party SHALL add the heroes in the open session, or all heroes of the campaign without one, and SHALL skip heroes already in the fight. A hero
who comes into the session while a fight runs SHALL be added to it without a press by the DM. Monsters sharing a name SHALL be numbered, continuing after
copies already in the fight, and SHALL carry their stat block's armor class when it has one.

#### Scenario: Party added twice

- **WHEN** the party is added to a fight twice
- **THEN** each hero is in the fight once

#### Scenario: Copies are numbered

- **WHEN** one Ogre and two Goblins join a fight, and later one more Goblin joins
- **THEN** they are named Ogre, Goblin 1, Goblin 2 and Goblin 3

#### Scenario: Late arrival

- **WHEN** a player joins the session during a fight
- **THEN** their hero is in the fight with its current hit points, and its initiative is still to be entered

#### Scenario: Joining twice

- **WHEN** a player whose hero is fighting says "Not today" and joins again
- **THEN** the hero is in the fight once
