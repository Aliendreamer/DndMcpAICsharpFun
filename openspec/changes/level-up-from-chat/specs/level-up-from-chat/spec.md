# level-up-from-chat

## ADDED Requirements

### Requirement: From the level-up page to the chat and back

The level-up page SHALL link to the chat with the hero, its level, the wanted level and what each level asks. The chat SHALL then offer the way back to that hero's
level-up page with the picks. The level-up page SHALL offer the same without coming from the chat.

#### Scenario: Three levels

- **WHEN** a player with a level 4 hero sets the target 7, talks it over in the chat and presses "Back to level-up with these picks"
- **THEN** the level-up page lists levels 5, 6 and 7 with the class, the picks from the conversation and what is open

#### Scenario: Nothing was said about the hero

- **WHEN** the conversation does not name the hero
- **THEN** the page says so and the model is not asked

### Requirement: Only real picks the conversation names

A pick SHALL be filled in only when the level asks for it, it is one of the level's options, the hero may take it and the conversation names it. Every other choice
SHALL stay open and be named. No pick SHALL be guessed.

#### Scenario: A made-up feat

- **WHEN** the model answers with a feat that is not among the options, or that nobody named in the conversation
- **THEN** the choice stays open

### Requirement: Only this hero's talk

The part of the conversation read SHALL end where the app's opening for another hero begins, two heroes of one name SHALL be told apart by the opening, and when the
length limit leaves nothing about the hero the model SHALL NOT be asked.

#### Scenario: Another hero was talked over later

- **WHEN** the player talked Mira's levels over and then pressed "Talk it over in the chat" for Borin
- **THEN** only the part before Borin's opening is read for Mira

### Requirement: The press saves what the list shows

"Take these levels" SHALL save only listed levels, with the listed picks, while the hero is as the row expects it. A class picked by hand SHALL win over the list,
and answers the player chose SHALL NOT be thrown away.

#### Scenario: A level was changed meanwhile

- **WHEN** the player takes the next level in another class than its row
- **THEN** the rest of the list is dropped, the page says so, and nothing more of it is saved

### Requirement: Nothing is saved by itself

Reading the picks SHALL save nothing. "Take these levels" SHALL save the levels in order by the same rules as the level-up page, and SHALL stop at the first level that
has an open choice, needs a question answered or is refused, keeping the picks for the rest.

#### Scenario: Level 6 has an open spell

- **WHEN** the player takes levels 5 to 7 and level 6 has an open spell
- **THEN** level 5 is saved, level 6 is shown with its other picks filled in, and after it is taken level 7 still has its picks

#### Scenario: Hit points

- **WHEN** the player chose "Rolled"
- **THEN** the server rolls each level's hit die once

### Requirement: Only the hero's owner

Only the hero's owner SHALL be able to have the conversation read for a hero, and only their own conversation SHALL be read. A look-only view SHALL NOT ask the model.

#### Scenario: Another player's hero

- **WHEN** a user asks for the picks of a hero that is not theirs
- **THEN** nothing is read and the model is not asked
