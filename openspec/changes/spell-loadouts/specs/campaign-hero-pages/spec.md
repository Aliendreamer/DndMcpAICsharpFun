## ADDED Requirements

### Requirement: Heroes have spell loadouts

The hero page SHALL let the hero's owner keep up to 10 named loadouts of the hero's own spells and make one active, and SHALL mark the active loadout's spells as prepared for everyone who can see the hero.

#### Scenario: Switching the active loadout

- **WHEN** the owner activates "Court day"
- **THEN** its spells are marked prepared, the previous loadout is no longer active, and no snapshot is created

#### Scenario: Only the owner changes loadouts

- **WHEN** the campaign's DM views a player's hero
- **THEN** the DM sees the loadouts and prepared marks but no controls, and a write by the DM is refused by the database

#### Scenario: Spells must be the hero's own

- **WHEN** a loadout is saved with a spell the hero does not know
- **THEN** the save is refused with a message naming the spell

#### Scenario: A spell that left the sheet

- **WHEN** a spell in the active loadout is no longer in the hero's spells
- **THEN** it is shown struck through and not marked prepared
