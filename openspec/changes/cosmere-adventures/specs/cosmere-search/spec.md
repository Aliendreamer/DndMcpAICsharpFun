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

### Requirement: Adventures push no other entry out of an answer

For an admin the search SHALL find the other books' entries as it does for a player, and SHALL add at most two entries of adventures behind
them. Only when the question names an adventure, or something that is in an adventure alone, SHALL adventures and other books share the
places.

#### Scenario: A question about the rules

- **WHEN** an admin asks a rules question and entries of adventures fit it better than the Handbook's
- **THEN** the answer holds the same entries of the main books as a player's, and at most two of adventures behind them

#### Scenario: A question that names an adventure

- **WHEN** an admin's question names an adventure
- **THEN** its entries take as many places as fit best

### Requirement: A name brings its values and its parts

A search that names an opponent SHALL give its stat block, one that names a section SHALL give up to two of the parts right under it, and
one that names a table SHALL give the section it stands in. None of these SHALL take a place of another entry.

#### Scenario: Only a name is searched

- **WHEN** the model searches for nothing but an opponent's name
- **THEN** the stat block is among the entries, also when texts about that opponent fit the words better

### Requirement: The player's question is always searched

The search SHALL use the start of what the player asked together with the model's search words. An entry whose one-word name stands in both
SHALL always be given, and first. The words of an adventure's title SHALL NOT count as the name of a section of another book, unless nothing
else was searched for.

#### Scenario: The model shortens the question to a name

- **WHEN** a player asks what a thing does and the model searches for its name only
- **THEN** of the entries with that name, the one that says what it does comes first

#### Scenario: A name that is also a common word

- **WHEN** the player and the model both name a talent whose name is a common word, and other talents fit the question better
- **THEN** the named talent is still given

#### Scenario: A chapter called like an adventure

- **WHEN** the search names an adventure and something in it, and another book has a chapter with the adventure's title
- **THEN** that chapter does not take the first place

### Requirement: An adventure repeats no values of the main books

Where an adventure and a main book of its world both have an entry of the same kind and name, the search and the lists SHALL give the main
book's only. This SHALL NOT hold for rules texts and tables, which share headings but say other things.

#### Scenario: A weapon in both

- **WHEN** an admin asks for the values of a weapon that an adventure prints too
- **THEN** the answer comes from the Handbook, and the weapon is listed once

#### Scenario: The same heading

- **WHEN** an adventure has a part with a heading that the Handbook has too
- **THEN** both parts can be found
