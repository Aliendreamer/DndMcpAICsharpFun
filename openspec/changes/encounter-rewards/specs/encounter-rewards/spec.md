## ADDED Requirements

### Requirement: An encounter carries a reward

An encounter SHALL carry a reward of coins, gemstones, art objects and magic items. The reward SHALL be stored on the saved encounter and copied with the
encounter when it is added to a campaign, like the monster lines. An empty reward ("No reward") SHALL be a valid reward and SHALL be kept as such.

#### Scenario: Reward travels with the copy

- **WHEN** an owner adds a saved encounter that has a reward to a campaign
- **THEN** the campaign's copy carries the same reward, and editing or deleting the saved encounter later does not change the copy's reward

#### Scenario: No reward

- **WHEN** the DM clears every line of an encounter's reward and saves
- **THEN** the encounter keeps an empty reward and the end review shows nothing to give

### Requirement: The reward is rolled from the treasure tables

Building or saving an encounter SHALL roll a reward from the edition's treasure tables for the encounter's challenge band, with the server's dice: coins,
gemstones, art objects, and magic items rolled from the band's table and matched to `MagicItem` entities of the edition. An unmatched item SHALL be kept by
its printed name as unresolved; a band or table missing from the source SHALL be named, never guessed.

#### Scenario: A hoard for a mid-tier fight

- **WHEN** an encounter rated in the 5-10 band is built in a 2014 campaign
- **THEN** its reward has coins, may have gemstones or art objects, and the magic items rolled from the band's table, each either an entity link or a shown name

#### Scenario: An item we do not hold

- **WHEN** a rolled magic-item entry has no matching entity
- **THEN** the reward keeps the entry by its printed name, marked unresolved, and the DM can replace it

#### Scenario: Edition decides the tables

- **WHEN** the same encounter is built in a 2024 campaign
- **THEN** the magic items are rolled from the 2024 tables, not the 2014 Tables A-I

#### Scenario: A table is missing from the source

- **WHEN** the treasure tables hold no row for a band
- **THEN** the page says the band's table is missing and rolls nothing for it, and no number is invented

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

### Requirement: The reward is given at the fight's end

A fight's end review SHALL show the ended encounter's reward with a one-click "Give to party". Giving SHALL add the coins to the party and each magic item to
the hero the DM assigned it to, log each gift, mark the reward given, and offer no second give afterwards. Gemstones and art objects SHALL be listed for the
DM to divide, not moved by the app.

#### Scenario: Give to party

- **WHEN** the DM presses "Give to party" with 300 gp and a Cloak of Protection assigned to Aria, with three heroes in the fight
- **THEN** each hero gains 100 gp, Aria's sheet gains the Cloak as a gift logged in the campaign, and the reward is marked given

#### Scenario: Gems are listed, not moved

- **WHEN** a reward has two 50 gp gemstones
- **THEN** the end review lists them with their 100 gp total and the app adds nothing to any hero for them

#### Scenario: Already given

- **WHEN** a second fight of the same encounter ends
- **THEN** its end review shows the reward as already given and offers no give

#### Scenario: Uneven split

- **WHEN** 101 gp is given to two heroes
- **THEN** one hero gains 51 gp and the other 50 gp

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
- **THEN** a player sees the result on their own hero (coins and any item they received), never the whole encounter reward

### Requirement: The treasure tables come from the book data

The treasure tables SHALL reach Postgres from `5etools/loot.json` through "Rebuild rule tables", like the item weights and starting equipment; each row
SHALL note its origin. No treasure amount, gem value or magic-item count SHALL be written in code.

#### Scenario: Rebuild

- **WHEN** "Rebuild rule tables" runs
- **THEN** the treasure tables for both editions are loaded from `loot.json` and are available to the reward roller

#### Scenario: No numbers in code

- **WHEN** a reviewer searches the code for a coin amount or a gem value
- **THEN** none is found; every number is read from the loaded tables
