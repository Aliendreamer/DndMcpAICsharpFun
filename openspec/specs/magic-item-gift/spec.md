# magic-item-gift Specification

## Purpose
The Owner and Co-DMs give a magic item to an active hero, with the books' numbers for the level as a guide.

## Requirements

### Requirement: The DM gives a magic item

The Owner and Co-DMs of a live campaign SHALL be able to give a magic item of the campaign's edition to an active hero of that campaign. The item SHALL be added to
the hero's equipment as a new version of the sheet, nothing else of the sheet SHALL change, and the campaign log SHALL name the item and the hero
and keep who gave it.

#### Scenario: A gift

- **WHEN** a Co-DM gives Aria a Cloak of Protection
- **THEN** it is in Aria's equipment, not attuned, and the campaign log names the item and the hero

#### Scenario: Not the DM

- **WHEN** a player or a viewer tries to give an item to a hero, their own included
- **THEN** it is refused and nothing is saved

#### Scenario: A hero in a fight

- **WHEN** the hero is in a running fight
- **THEN** nothing is given and the page says why

#### Scenario: A sheet that can't be read

- **WHEN** the hero's newest sheet can't be read
- **THEN** nothing is given and the page says that the hero must be repaired first

### Requirement: The books' guide for the level

Before giving, the page SHALL show how many magic items of which rarity the books of the campaign's edition suggest for a hero who starts at the hero's level. It SHALL
be a guide only: more, fewer or rarer items SHALL NOT be refused.

#### Scenario: Level 10 in 2024

- **WHEN** a DM opens it for a level 10 hero of a 2024 campaign
- **THEN** it shows 1 common and 1 uncommon item

#### Scenario: Level 10 in 2014

- **WHEN** a DM opens it for a level 10 hero of a 2014 campaign
- **THEN** it shows none for a low magic and a standard campaign, and 1 uncommon item for a high magic campaign

#### Scenario: Level 1

- **WHEN** a DM opens it for a level 1 hero
- **THEN** it says that the books suggest none, and an item can still be given
