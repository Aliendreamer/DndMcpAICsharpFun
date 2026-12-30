# Spec Delta

## ADDED Requirements

### Requirement: Heroes are not swapped during a fight

While a campaign's Cosmere fight runs, the database MUST refuse marking a hero dead or alive and changing a player's hero.

#### Scenario: A DM marks a hero dead

- **WHEN** a fight runs and a DM marks a hero dead
- **THEN** it is refused until the fight ends

### Requirement: Who joins the session joins the fight

Heroes who come into the session during a running Cosmere fight SHALL be added to it, and only those.

#### Scenario: A late player

- **WHEN** a player joins the session while the fight runs
- **THEN** their hero is a fighter

#### Scenario: A removed hero

- **WHEN** the DM took a hero out of the fight and another player joins
- **THEN** the removed hero stays out
