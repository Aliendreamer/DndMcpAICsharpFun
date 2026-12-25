# chat-answer-cards Specification

## Purpose
The entry cards the app shows below a chat answer, with values from the stored entry.

## Requirements

### Requirement: Answers show entry cards chosen by the app

The chat SHALL show a card under an answer for each Monster, Spell, MagicItem, Item, Weapon or Armor that the turn's
lookups returned and the answer names as whole words, at most three, in the order the answer names them, without a
model call. A one-word name SHALL count only when the answer writes it with a capital letter. For one name found in
several books, only the copy of the chat's edition SHALL be used, else the first returned. When that copy is something without a card, such as a class or
background of the same name, the name SHALL get no card; lore and rules entries do not count as copies.

#### Scenario: Another thing of the same name

- **WHEN** a 2024 chat's lookups returned the 2024 background Acolyte and the 2014 monster Acolyte
- **THEN** no card is shown for Acolyte

#### Scenario: Named monster gets a card

- **WHEN** the lookups returned Goblin and Hobgoblin and the answer names only "Goblin"
- **THEN** the answer shows one card, for Goblin

#### Scenario: Nothing named, no card

- **WHEN** the answer names none of the entries the lookups returned, or the turn made no lookup
- **THEN** the answer shows no cards

#### Scenario: Ordinary word is not a name

- **WHEN** the lookups returned the spell Light and the answer says only "a bright light"
- **THEN** no card is shown for Light

#### Scenario: More than three

- **WHEN** the answer names five looked-up monsters
- **THEN** cards are shown for the first three it names

### Requirement: Card values come from the stored entry

A card SHALL take every value from the stored entry and never from the model's text. A value the entry does not hold
SHALL be left out. An entry that is missing or cannot be read SHALL get no card, and the answer SHALL still be shown.

#### Scenario: Model and book disagree

- **WHEN** the answer says a goblin has AC 12 and the stored entry says 15
- **THEN** the card shows AC 15

#### Scenario: Entry store unavailable

- **WHEN** the chat is opened while the entry store cannot be reached
- **THEN** the conversation is shown without cards

### Requirement: Cards start small and open in place

A card SHALL start small, showing its name, kind, up to three key facts and its book page. Activating it by mouse,
touch or keyboard SHALL show the full entry in place, and activating it again SHALL make it small. Its page link
SHALL open the page panel beside the chat. The browser window SHALL NOT scroll.

#### Scenario: Open a monster card

- **WHEN** a player clicks the small Goblin card
- **THEN** it shows the goblin's abilities, traits and actions

#### Scenario: Open the page

- **WHEN** a player clicks the card's page link
- **THEN** the page panel opens at that page and the card stays as it was

### Requirement: Cards survive a reload

The chat SHALL save which entries an answer showed cards for and show them again, small, when the conversation is
loaded. Answers saved before this change SHALL load with no cards.

#### Scenario: Reloaded conversation keeps cards

- **WHEN** a player reloads the chat after an answer that showed a Goblin card
- **THEN** that answer shows the Goblin card again

### Requirement: Encounter monsters can get cards

The card picker SHALL read the monsters of a built encounter (each group's monster) as Monster entries, so a monster
the answer names can get its card, within the usual card limit.

#### Scenario: Built encounter answer

- **WHEN** the chat builds an encounter of goblins and a hobgoblin and the answer names them
- **THEN** the answer shows the Goblin and Hobgoblin cards
