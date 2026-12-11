## ADDED Requirements

### Requirement: A built encounter joins the fight on request

Building an encounter on the Game table SHALL NOT change the fight. Its monsters SHALL join only when the user adds
them, once per build, starting a fight if none is running. The campaign's edition SHALL be used.

#### Scenario: Building twice

- **WHEN** an encounter is built twice during a fight and not added
- **THEN** the fight is unchanged

#### Scenario: No fight running

- **WHEN** a built encounter is added while no fight is running
- **THEN** a fight starts with those monsters, in the campaign's edition
