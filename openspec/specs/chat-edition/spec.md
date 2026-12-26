# chat-edition Specification

## Purpose
How the chat picks the 2014 or 2024 rules and keeps to them in searches and answers.

## Requirements

### Requirement: The chat picks its rules edition from the conversation

Each turn the chat SHALL use one rules edition, 2014 or 2024: the edition of the most recent player message that names
one, else 2014. A player message names 2024 when it contains "2024", "2025", "5.5e", or the key or name of a 2024 core
book (XPHB, XDMG, XMM, "Player's Handbook 2024", "Dungeon Master's Guide 2024", "Monster Manual 2025"). It names 2014
when it contains "2014", or the key or short name of a 2014 core book (PHB, MM, DMG, "Player's Handbook", "Monster
Manual", "Dungeon Master's Guide") and no 2024 marker. Supplement and setting books (Xanathar's, Tasha's, Eberron…)
SHALL NOT set the edition. Matching ignores case and apostrophe style.

#### Scenario: Nothing named

- **WHEN** no player message in the conversation names an edition
- **THEN** the chat's edition is 2014

#### Scenario: The question names 2024

- **WHEN** the player asks "How does Flurry of Blows work in the 2024 rules?"
- **THEN** the chat's edition for that turn is 2024

#### Scenario: 2024 named earlier

- **WHEN** an earlier player message said "we play with the 2024 Player's Handbook" and the player now asks "How does
  Flurry of Blows work?"
- **THEN** the chat's edition is 2024

#### Scenario: A later message switches back

- **WHEN** an earlier message named 2024 and the latest message asks "what about in the 2014 PHB?"
- **THEN** the chat's edition is 2014

#### Scenario: A supplement does not set the edition

- **WHEN** the only book the conversation names is Xanathar's Guide to Everything
- **THEN** the chat's edition is 2014 by default, not because of Xanathar's

### Requirement: The model is told which edition to answer from

Every model request of a chat turn SHALL carry a system note stating that both the 2014 and 2024 rules are loaded,
which edition this chat uses, that every search result is tagged with its edition, that the answer uses the chat's
edition, that one short line may say how the other edition's version of the asked rule differs when a result of that
edition shows it does, and that lore (places, gods, history) holds for both editions.

#### Scenario: A 2014 chat

- **WHEN** the chat's edition is 2014
- **THEN** the model's request carries the note naming 2014 as the edition to answer from

#### Scenario: A 2024 chat

- **WHEN** the chat's edition is 2024
- **THEN** the note names 2024 as the edition to answer from

### Requirement: Every search result shows its edition

Each result the chat's search and lookup tools return to the model (structured entries, prose passages, full entries,
listing rows) SHALL carry its edition as `[2014]` or `[2024]` at the start of its text or name, derived from the
result's source book. A result whose book has no known edition carries no tag.

#### Scenario: A prose passage from the 2024 Player's Handbook

- **WHEN** a rules search returns a passage from the Player's Handbook 2024
- **THEN** its text the model reads starts with `[2024]`

#### Scenario: A 2014 spell entry

- **WHEN** an entity search returns the Player's Handbook Fireball entry
- **THEN** its text starts with `[2014]`

### Requirement: The chat's edition ranks first for rules content

When the chat calls a search tool, results of the chat's edition SHALL rank ahead of results of the other edition for
every entry type, and for prose passages, while keeping relevance order within each edition. Lore entries SHALL keep
the positions Lore held and be ordered by edition among themselves. Results of the other edition SHALL stay in the
results, below. The chat's edition SHALL be supplied by the app, whatever edition value the model passes.

#### Scenario: Flurry of Blows in a 2014 chat

- **WHEN** the chat's edition is 2014 and a search for "Flurry of Blows" finds the 2024 Monk first and the 2014 Monk
  second
- **THEN** the 2014 Monk is the first result and the 2024 Monk follows it

#### Scenario: The same question in a 2024 chat

- **WHEN** the chat's edition is 2024 and the same search runs
- **THEN** the 2024 Monk is first

#### Scenario: Lore is not reordered

- **WHEN** an entity search returns Lore entries among other results
- **THEN** Lore entries stay in the positions Lore held; only their order among themselves follows the edition

#### Scenario: Lore of the chat's edition comes first

- **WHEN** the chat's edition is 2014 and an entity search for "basilisk" finds the 2024 Basilisk lore first, then the
  2014 Basilisk lore and the 2014 Basilisk stat block
- **THEN** the 2014 Basilisk lore comes before the 2024 Basilisk lore, and the Lore entries keep the positions Lore held

#### Scenario: Direct API callers are unaffected

- **WHEN** an MCP client other than the chat calls a search tool without an edition
- **THEN** results come back in relevance order, tagged with their editions

### Requirement: The named-entry backstop adds the chat's edition

When the named-entity backstop finds equally strong name matches in both editions, it SHALL add the entry of the
chat's edition.

#### Scenario: A spell printed in both Player's Handbooks

- **WHEN** the chat's edition is 2014, the player names a spell printed in both Player's Handbooks and the model's
  results hold neither copy
- **THEN** the backstop adds the Player's Handbook (2014) entry

### Requirement: The rules tool reads the chat's edition's rulebooks

The chat's rules-ruling tool SHALL search the core rulebooks of the chat's edition: the Player's Handbook and Dungeon
Master's Guide for 2014, the Player's Handbook 2024 and Dungeon Master's Guide 2024 for 2024. Its passages carry the
edition tag like every other result.

#### Scenario: A 2024 chat asks for a ruling

- **WHEN** the chat's edition is 2024 and the model asks the rules tool about grappling
- **THEN** the passages come from the Player's Handbook 2024 or Dungeon Master's Guide 2024 and start with `[2024]`

#### Scenario: A 2014 chat asks for a ruling

- **WHEN** the chat's edition is 2014
- **THEN** the passages come from the Player's Handbook or Dungeon Master's Guide, as today, and start with `[2014]`

### Requirement: Campaign tools follow the campaign's edition

The chat's encounter-rating, encounter-building and session-prep tools SHALL use the stored edition of a campaign they
are given in which the caller may use the campaign in chat (Owner, Co-DM or Player; session prep Owner or Co-DM only),
and the chat's edition when no such campaign is given. A campaign in which the caller is only a Viewer SHALL NOT supply
an edition.

#### Scenario: A 2024 campaign's encounter

- **WHEN** the model builds an encounter for a campaign of the caller (Owner, Co-DM or Player) whose edition is 2024 in a chat whose edition is 2014
- **THEN** the encounter uses the 2024 encounter budget (Low, Moderate, High)

#### Scenario: No campaign

- **WHEN** the model rates an encounter from explicit party levels with no campaign in a chat whose edition is 2014
- **THEN** the 2014 encounter math is used

### Requirement: The backstop adds the rule the question names

When the model looked up only things (`search_entities`, `get_entity`, `list_entities`) and the question names a rule or
condition of the Player's Handbook of the chat's edition, in any form of its word, the backstop SHALL add the most
specific one, unless the results already hold it. A title that is ordinary wording in the book ("attack", "target") or a
part of the name of a thing ("Inspiration" in "Bardic Inspiration") SHALL NOT count as named.

#### Scenario: A rule beside a spell

- **WHEN** the player asks about concentrating on Haste while taking 34 damage and the model reads only the spell
- **THEN** the Concentration rule of the chat's edition is added to the results

#### Scenario: The model asked for rules

- **WHEN** the model called `ask_rules` for the question
- **THEN** the backstop adds no rule

### Requirement: The backstop does not cross editions past a skipped entry

The named-entity backstop SHALL NOT add an entry of the other edition when the chat's edition has an entry (of any
type, including Rule and Lore) whose name the question names.

#### Scenario: Two-weapon fighting in a 2014 chat

- **WHEN** the chat's edition is 2014 and the player asks about two-weapon fighting, which the 2014 Player's Handbook
  holds as a rule section and the 2024 one as a feat
- **THEN** the backstop adds nothing

#### Scenario: Only the other edition has it

- **WHEN** the chat's edition is 2014 and the question names Weapon Mastery, which only 2024 books hold
- **THEN** the backstop may add the 2024 entry as before

### Requirement: The named entry comes before its same-named lore

When an entity search's query is exactly an entry's name, the non-Lore entry with that name SHALL come before every
Lore result with the same name, and it SHALL carry its full entry text up to the named-result budget.

#### Scenario: Basilisk in a 2014 chat

- **WHEN** a 2014 chat searches entities for "basilisk" and the search ranks the 2014 Basilisk lore ahead of the 2014
  Basilisk stat block
- **THEN** the stat block comes first, its text includes the Petrifying Gaze save DC, and the lore follows

#### Scenario: Not an exact name

- **WHEN** the query is "basilisk eyes"
- **THEN** the order is unchanged
