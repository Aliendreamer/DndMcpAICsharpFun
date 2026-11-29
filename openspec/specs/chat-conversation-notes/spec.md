# chat-conversation-notes Specification

## Purpose
TBD - created by archiving change chat-conversation-notes. Update Purpose after archive.
## Requirements
### Requirement: The chat folds older turns into conversation notes every 5 prompts

`DndChatService` SHALL, after every 5th user prompt of a conversation has been answered, write conversation
notes covering every exchange except the last 2. A new note set SHALL fold in the previous notes and the
exchanges after them, so each set covers the whole conversation up to that point. The notes SHALL keep the facts
the player gave about themselves and their game (each character's name, class, level, race and ability scores;
the campaign, the setting and where the party is; house rules; decisions made; anything the player asked to
keep), keep only the newest value of a fact that changed, leave out rules answers, and be at most about 150
words. The notes call SHALL use the chat model with reasoning off and no tools.

#### Scenario: Notes are written after the 5th prompt

- **WHEN** the player's 5th prompt in a conversation has been answered
- **THEN** notes covering exchanges 1 to 3 are written and exchanges 4 and 5 stay uncovered

#### Scenario: A later note set folds in the earlier one

- **WHEN** the 10th prompt has been answered and notes already cover exchanges 1 to 3
- **THEN** the new notes are written from the earlier notes plus exchanges 4 to 8, and replace them

#### Scenario: A changed fact keeps its newest value

- **WHEN** the player said their character is level 6 and later said the character reached level 7
- **THEN** the notes state level 7 and do not state level 6

#### Scenario: Assistant suggestions are not recorded as facts

- **WHEN** the assistant suggested gear or details the player never took
- **THEN** the notes do not contain them

### Requirement: Notes are written in the background without delaying the reply

The notes SHALL be written after the reply has been added to the conversation and persisted, without delaying
the reply. A prompt sent while notes are still being written SHALL wait for them, for at most a fixed bound;
past the bound, or when writing the notes fails, the turn SHALL proceed with the notes it already has. A failure
to write notes SHALL NOT surface to the player and SHALL NOT fail the turn.

#### Scenario: The reply is shown before the notes are written

- **WHEN** the 5th prompt is answered
- **THEN** `SendAsync` returns with the reply before the notes call completes

#### Scenario: A quick next prompt waits for the notes

- **WHEN** the player sends the 6th prompt while the notes are still being written
- **THEN** the 6th turn waits for the notes and the model sees the new notes

#### Scenario: A failed notes call is not an error

- **WHEN** the notes call throws or exceeds the bound
- **THEN** the turn proceeds with the previous notes (or none) and the player sees no error

### Requirement: Notes are persisted per conversation scope and load with the history

Notes SHALL be stored with the conversation scope they belong to (user, campaign, hero), one current set per
scope, together with how many of the conversation's messages they cover. Loading a conversation's history SHALL also load its notes,
so a reloaded page continues with the same notes. Notes SHALL never be shown in the chat thread.

#### Scenario: Notes survive a reload

- **WHEN** notes exist for a conversation and the page is reloaded
- **THEN** the next turn sends the stored notes to the model without rewriting them

#### Scenario: Scopes do not share notes

- **WHEN** a user has notes in two conversation scopes
- **THEN** each conversation loads only its own notes

### Requirement: The model sees the notes before the turns they do not cover

When a conversation has notes, the messages sent to the chat model SHALL be the system persona message, then one
system message holding the notes (introduced as notes on the conversation so far), then the conversation
messages after the covered exchanges, the current prompt included. When it has none, the messages SHALL be as
before.

#### Scenario: Covered turns are replaced by the notes

- **WHEN** notes cover exchanges 1 to 8 and the player sends prompt 11
- **THEN** the model receives the persona, the notes, exchanges 9 and 10 and prompt 11, and not exchanges 1 to 8

