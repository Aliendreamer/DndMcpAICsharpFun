# encounter-rewards Specification

## Purpose
An encounter carries a reward rolled from the books' treasure tables, which the DM can change and gives to the party once after the fight, with a log entry of who got what.

## Requirements

### Requirement: An encounter carries a reward

An encounter SHALL carry a reward of coins, gemstones, art objects and magic items. The reward SHALL be stored on the saved encounter and copied with the
encounter when it is added to a campaign, like the monster lines. An empty reward ("No reward") SHALL be a valid reward and SHALL be kept as such.

#### Scenario: Reward travels with the copy

- **WHEN** an owner adds a saved encounter that has a reward to a campaign
- **THEN** the campaign's copy carries the same reward, and editing or deleting the saved encounter later does not change the copy's reward

#### Scenario: No reward

- **WHEN** the DM clears every line of an encounter's reward and saves
- **THEN** the encounter keeps an empty reward and nothing is offered after the fight

### Requirement: A reward is individual treasure or a hoard

The DM SHALL pick the kind of reward, and a new encounter SHALL start with individual treasure. Individual treasure SHALL be coins rolled for each monster line by
that monster's challenge rating, times its count. A hoard SHALL be rolled on the table of the highest challenge rating in the encounter. The server SHALL
roll, on the tables of the encounter's edition.

#### Scenario: Individual treasure

- **WHEN** an encounter of 4 goblins and 1 ogre is built
- **THEN** its reward is coins only: one roll for the goblins times 4 and one for the ogre

#### Scenario: A hoard

- **WHEN** the DM picks "Hoard" for an encounter led by a challenge 8 monster in 2014
- **THEN** the 5-10 hoard table is rolled, with its coins and whatever valuables and magic items the roll gives

#### Scenario: A 2024 hoard

- **WHEN** a 2024 hoard is rolled with the theme "Any"
- **THEN** each magic item's rarity is rolled for the band and the item comes from one of the four themes of the 2024 book

### Requirement: A rolled item is given by its book name

A rolled magic item SHALL be offered under the name "Give magic item" uses, or else under the name the book's table prints, and SHALL be ready to give. An open
item ("+1 Weapon", "+2 Armor") SHALL NOT be given until the DM picks the exact one. A name that neither our items nor the tables have SHALL be refused.

#### Scenario: A printed form of an item

- **WHEN** a hoard gives a "Belt of Fire Giant Strength" and our items only have "Belt of Giant Strength"
- **THEN** the DM can give it at once, under the name "Belt of Fire Giant Strength"

#### Scenario: An open item

- **WHEN** a hoard gives a "+1 Weapon"
- **THEN** the DM picks the weapon first, and the hero gets for example a "Longsword +1"

### Requirement: Missing tables are named

Missing treasure tables SHALL be named, and no number SHALL be invented.

#### Scenario: No tables

- **WHEN** the rule tables of an edition are not loaded
- **THEN** the page says that there are no treasure tables, and the encounter can still be saved

### Requirement: The DM edits and rerolls the reward

The Owner and Co-DMs SHALL be able to edit every line of a reward (change an amount, add or remove a line, swap a magic item) and to reroll the whole reward
with the server's dice, while it has not been given. Editing or rerolling a reward that has been given SHALL be refused.

#### Scenario: Reroll

- **WHEN** the DM rerolls an encounter's reward before any fight of it has ended
- **THEN** the stored reward is replaced by a freshly rolled one

#### Scenario: Edit a line

- **WHEN** the DM raises the gold of a reward and removes a gem line
- **THEN** the saved reward has the new gold and no gem line

#### Scenario: Already given

- **WHEN** the DM tries to edit or reroll a reward that was already given
- **THEN** it is refused and the reward is unchanged

### Requirement: The reward is given after the fight

When a fight has ended with its encounter defeated and the reward was not given, the Fight area SHALL offer the Owner and Co-DMs "Give to party". The campaign's
Encounters tab SHALL offer it after any ended fight of the encounter, also one not marked as defeated.

#### Scenario: The page was closed

- **WHEN** the DM closes the page after the fight without giving
- **THEN** the reward can still be given from the Encounters tab

#### Scenario: Not fought yet

- **WHEN** no fight of the encounter has ended
- **THEN** its reward can be changed but not given

### Requirement: The DM decides who gets what

Coins SHALL be split evenly across the heroes of that fight who are active, and the DM SHALL be able to change the split. Magic items SHALL go to the heroes
the DM picks. Gemstones and art objects SHALL be listed and not moved.

#### Scenario: Give to party

- **WHEN** the DM gives 300 gp and a Cloak of Protection for Aria after a fight with three heroes
- **THEN** each hero has 100 gp more and Aria has the cloak

#### Scenario: Uneven split

- **WHEN** 101 gp is split between two heroes
- **THEN** the page proposes 51 gp and 50 gp

#### Scenario: Too much

- **WHEN** the DM types more coins than the reward holds
- **THEN** the give is refused and says so

### Requirement: A reward is given once, all of it or nothing

Giving SHALL save the coins, the items and the log together. When any part is refused, nothing SHALL be saved and the page SHALL name the hero and the reason. A
given reward SHALL NOT be given again, also when the encounter is fought again.

#### Scenario: One hero can't take it

- **WHEN** the sheet of the hero who gets an item can't be read
- **THEN** nobody gets anything, the reward is still not given, and the page names the hero

#### Scenario: Two DMs at once

- **WHEN** the Owner and a Co-DM press "Give to party" at the same time
- **THEN** the party gets the reward once

### Requirement: The give is recorded in the campaign's story

Giving a reward SHALL be recorded in the campaign's story so who got what from where is never lost. Each hero's reward coins SHALL become a log entry naming
the encounter and the amount, and each reward magic item SHALL be a gift entry naming the encounter it came from. A magic item given in roleplay SHALL stay
logged as a gift too. These entries SHALL file into the open session and appear in the session journal.

#### Scenario: Coins are logged with their source

- **WHEN** reward coins are given from "Goblin Ambush"
- **THEN** the campaign log and the open session's journal show each hero's coins from "Goblin Ambush"

#### Scenario: A gift names where it came from

- **WHEN** a reward magic item is given
- **THEN** its gift entry names the encounter it came from

#### Scenario: A roleplay gift

- **WHEN** the DM gives a magic item with "Give magic item" outside any reward
- **THEN** it is logged as a gift with no encounter, and still shows in the session journal

### Requirement: Players do not see a reward before it is given

A reward SHALL be DM-only data on the encounter. Players and viewers SHALL NOT see an encounter's reward before it is given, and a hidden encounter SHALL
hide its reward as it hides its monsters.

#### Scenario: A player during the fight

- **WHEN** a player opens the Game table during a fight
- **THEN** the player sees no reward for the encounter

#### Scenario: After the give

- **WHEN** the reward has been given
- **THEN** a player finds in the log what each hero received, and still can't open the encounter or another hero's purse

### Requirement: The treasure tables come from the book data

The treasure tables SHALL reach Postgres from the two Dungeon Master's Guide book files through "Rebuild rule tables", like the item weights and starting equipment. No treasure amount, gem value or magic-item count SHALL be written in code.

#### Scenario: Rebuild

- **WHEN** "Rebuild rule tables" runs
- **THEN** the treasure tables of that book are loaded from its book file and are available to the reward roller

#### Scenario: No numbers in code

- **WHEN** a reviewer searches the code for a coin amount or a gem value
- **THEN** none is found; every number is read from the loaded tables
