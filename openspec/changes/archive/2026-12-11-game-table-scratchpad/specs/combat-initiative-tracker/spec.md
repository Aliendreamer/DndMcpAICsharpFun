## ADDED Requirements

### Requirement: Party and monsters join cleanly

Adding the party SHALL skip heroes already in the fight. Monsters sharing a name SHALL be numbered, continuing after
copies already in the fight, and SHALL carry their stat block's armor class when it has one.

#### Scenario: Party added twice

- **WHEN** the party is added to a fight twice
- **THEN** each hero is in the fight once

#### Scenario: Copies are numbered

- **WHEN** one Ogre and two Goblins join a fight, and later one more Goblin joins
- **THEN** they are named Ogre, Goblin 1, Goblin 2 and Goblin 3
