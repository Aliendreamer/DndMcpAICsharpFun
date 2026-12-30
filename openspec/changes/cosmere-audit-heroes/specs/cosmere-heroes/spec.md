# Spec Delta

## ADDED Requirements

### Requirement: A new hero keeps the limits of an edit

A new hero SHALL be refused for the same texts and goals an edit would refuse.

#### Scenario: A long goal

- **WHEN** a new hero has a goal line longer than an edit allows
- **THEN** it is not created, and the page says why

### Requirement: The kind of an expertise is picked

When a talent's expertise can be of more than one kind, the page SHALL ask which and SHALL save that one.

#### Scenario: A weapon expertise

- **WHEN** a player picks "weapon" for a talent that offers utility or weapon
- **THEN** the sheet lists a weapon expertise

### Requirement: Deleting an active hero warns

The delete question SHALL tell a player that the next hero needs the DM's yes when that will be so.

#### Scenario: A player deletes their active hero

- **WHEN** a player presses "Delete hero" on their active hero in a campaign
- **THEN** the question says the next hero needs the Owner's or a Co-DM's yes
