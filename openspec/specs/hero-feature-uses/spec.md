# hero-feature-uses Specification

## Purpose
How often a hero can use each limited feature, what a rest gives back, and the own counters players add.

## Requirements

### Requirement: Limited features have a counter

For each feature of a hero whose book entry gives a number of uses, the hero page SHALL show how many are left of how many, with the maximum for the
hero's level, and SHALL let whoever may change the hero's state spend one and give one back.

#### Scenario: Rage by level

- **WHEN** a 2014 Barbarian goes from level 2 to level 3
- **THEN** the maximum of Rage goes from 2 to 3 and the used ones stay used

#### Scenario: By ability modifier

- **WHEN** a 2024 Gloom Stalker has Wisdom -1
- **THEN** Dread Ambusher has one use

#### Scenario: None left

- **WHEN** the last use of Second Wind is spent and someone spends another
- **THEN** it is refused and nothing changes

#### Scenario: A feat taken twice

- **WHEN** a 2024 hero has Magic Initiate (Cleric) and Magic Initiate (Wizard)
- **THEN** each has its own counter, spent and given back on its own

### Requirement: Each counter comes back by its own rule

A rest SHALL give back to each counter what its rule says for that rest, and the page SHALL list it before the rest is finished.

#### Scenario: One use on a short rest

- **WHEN** a 2024 Fighter with no Second Wind left finishes a short rest
- **THEN** one use is back, and a long rest gives back all

#### Scenario: Only on a long rest

- **WHEN** a 2014 Barbarian finishes a short rest
- **THEN** no Rage comes back

#### Scenario: A feature that changes another

- **WHEN** a 2014 Bard of level 5 finishes a short rest
- **THEN** all Bardic Inspiration is back, and at level 4 none is

#### Scenario: Choosing slots

- **WHEN** a level 6 Wizard finishes a short rest with Arcane Recovery left
- **THEN** the player can pick used slots of at most three levels together, none of level 6 or higher, and Arcane Recovery is used

### Requirement: No number is guessed

A number of uses SHALL come only from a book entry that names the sentence it rests on, and that sentence SHALL be in our book. A feature that has a limit
the app can't count SHALL be shown without a number.

#### Scenario: Unknown count

- **WHEN** a hero has a feature that comes back on a rest and the entry gives no number
- **THEN** the page says "count not in the books" and offers an own counter

#### Scenario: Limit per creature

- **WHEN** a 2014 Enchantment wizard of level 6 opens the hero page
- **THEN** Instinctive Charm has no counter

#### Scenario: A variant that replaces the trait

- **WHEN** a 2014 hero is a Chromatic Dragonborn
- **THEN** the Breath Weapon counter of the Player's Handbook is not shown

### Requirement: Players can add their own counters

Whoever may change the hero's state SHALL be able to add, change and remove own counters with a name, a maximum and what each rest gives back, at most 20
per hero.

#### Scenario: Homebrew feature

- **WHEN** the player adds "Moon Blessing", 2 uses, all back on a long rest
- **THEN** it is shown as an own counter and a long rest fills it
