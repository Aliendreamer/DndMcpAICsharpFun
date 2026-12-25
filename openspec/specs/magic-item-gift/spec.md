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

### Requirement: A secret gift

When giving a magic item, in roleplay or from a reward, the Owner or a Co-DM SHALL be able to mark it "Only for the DM and this hero". Only the Owner, the Co-DMs, an
admin and the hero's owner SHALL then see the item: in the log, in the session journal, in the hero's equipment and attuned items, and in the names of the
hero's saved versions. Everyone else SHALL NOT be told that something is hidden. A gift SHALL be open unless it is marked.

#### Scenario: Another player looks

- **WHEN** the DM gives Aria a secret Ring of Mind Shielding and another player opens Aria's page, the log and the session journal
- **THEN** the ring is in none of them, and nothing says that an item is missing

#### Scenario: The hero's owner looks

- **WHEN** Aria's owner opens the same pages
- **THEN** the ring is there, marked as secret

#### Scenario: A viewer looks

- **WHEN** a viewer or a watcher of a public campaign opens Aria's page
- **THEN** the ring is not shown

#### Scenario: A secret weapon is used

- **WHEN** Aria's owner rolls an attack with a secret weapon at the Game table
- **THEN** the others see the roll as "Weapon attack", without the weapon's name

#### Scenario: Secret item in a reward

- **WHEN** the DM gives a reward with one open and one secret item
- **THEN** the party's log names the open one only

### Requirement: A secret can be revealed

The Owner, a Co-DM and the hero's owner SHALL be able to reveal a secret item. It SHALL then be shown like any other item, and its log entry SHALL be readable
by everyone who reads the log.

#### Scenario: Revealed in the story

- **WHEN** the DM reveals Aria's ring two sessions later
- **THEN** every player sees it on Aria's page, and the gift appears in the log at the time it was given

#### Scenario: Not theirs to reveal

- **WHEN** another player tries to reveal it
- **THEN** it is refused and nothing changes
