# cosmere-search

## ADDED Requirements

### Requirement: Only an admin's chat finds an adventure

The Cosmere chat SHALL use entries of an adventure only for an admin. For everyone else no search, list, single entry, count or source
link SHALL hold or hint at one, and the other books' entries SHALL be found as if the adventure were not in the app.

#### Scenario: A player asks about an adventure

- **WHEN** a player asks by name about a person who is only in an adventure
- **THEN** the lookups give nothing of that adventure, also not by the entry's id

#### Scenario: Enough results for a player

- **WHEN** entries of an adventure fit a player's question better than those of the other books
- **THEN** the player still gets as many entries of the other books as without the adventure

#### Scenario: An admin asks

- **WHEN** an admin asks the same question
- **THEN** the answer uses the adventure and links its page

### Requirement: An adventure repeats no values of the main books

Where an adventure and a main book of its world both have an entry of the same kind and name, the search and the lists SHALL give the main
book's only. This SHALL NOT hold for rules texts and tables, which share headings but say other things.

#### Scenario: A weapon in both

- **WHEN** an admin asks for the values of a weapon that an adventure prints too
- **THEN** the answer comes from the Handbook, and the weapon is listed once

#### Scenario: The same heading

- **WHEN** an adventure has a part with a heading that the Handbook has too
- **THEN** both parts can be found
