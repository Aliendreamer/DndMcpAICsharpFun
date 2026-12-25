# session-from-story Specification

## Purpose
The Owner and Co-DMs turn a tagged text into a session with its history, notes and rolls, after a preview, all or nothing.

## Requirements

### Requirement: Who may paste a story

The Owner and Co-DMs of a live campaign SHALL be able to make a session from a pasted text on the Sessions tab. Players,
viewers and everyone in an archived campaign SHALL NOT. The database SHALL decide this, not only the page.

#### Scenario: A Co-DM pastes

- **WHEN** a Co-DM saves a story
- **THEN** the session and its entries exist, and the notes are the Co-DM's own

#### Scenario: A player tries

- **WHEN** a player calls for a story to be saved
- **THEN** it is refused and nothing is made

### Requirement: Tags are read by plain code

The app SHALL read `#session` with a date and a title, `#with` with hero names, `#history` with a title and text, `#note`
with a title and text, and `#roll` with a hero, words and a total. A block runs to the next tag. No model SHALL be used.

#### Scenario: An evening

- **WHEN** a story has a session, two heroes, a history entry, a note and a roll
- **THEN** the preview lists each of them as it will be made

### Requirement: The preview never guesses or drops

Before saving, the page SHALL list every block as ready, asking, or not saved. An unknown hero, an unknown tag, a missing or
future date, a roll without a total or a text over its limit SHALL ask. While anything asks, nothing SHALL be saved. Tags of
later parts and text before the first tag SHALL show as not saved yet.

#### Scenario: A mistyped name

- **WHEN** `#with` names a hero the campaign does not have
- **THEN** the preview asks about that name and saving is not offered

#### Scenario: A fight in the story

- **WHEN** a story has a `#fight` block besides its history
- **THEN** the preview shows the fight as not saved yet, and saving makes the rest

#### Scenario: A mistyped tag

- **WHEN** a line starts with `#histroy`
- **THEN** the preview asks about it

### Requirement: Everything or nothing

One save SHALL make the session and every ready entry in one step. When any of it is refused, nothing SHALL remain. A
refusal SHALL keep the pasted text on the page.

#### Scenario: Refused at the end

- **WHEN** the last row of a story is refused
- **THEN** no session, entry, note, roll or attendance of it exists, and the text is still there

### Requirement: The session the story goes into

A story dated on the open session's day SHALL go into it, unless the DM chooses a new one. Else a new ended session with the
story's date SHALL be made, and the open session SHALL stay as it was. The entries SHALL be in that session's journal in the
order of the text.

#### Scenario: Last week

- **WHEN** a story of last week is saved while a session is open
- **THEN** its entries are in a new session of last week, and the open session gets none of them

#### Scenario: Tonight

- **WHEN** a story dated today is saved while today's session is open
- **THEN** its entries are in the open session

### Requirement: Who was there

For a new session the heroes of `#with` and their players SHALL be stored as there, by the Owner or a Co-DM only. Heroes of
any standing count. Into the open session `#with` SHALL show as not saved, and who joined SHALL stay unchanged.

#### Scenario: A hero who has died since

- **WHEN** an old story names a hero that is now dead
- **THEN** the hero is stored as there

#### Scenario: A running fight

- **WHEN** a story with `#with` goes into the open session during a fight
- **THEN** no fighter joins and nobody's answer changes

### Requirement: A typed-in roll

A `#roll` SHALL be a log entry of the campaign naming the hero, the words and the total, with no dice. It SHALL offer no
reroll.

#### Scenario: In the journal and the log

- **WHEN** a story with "Mira Perception 17" is saved
- **THEN** the journal and the campaign log show Mira's roll of 17

### Requirement: What came from a story is marked

A session made from a story and every roll typed into one SHALL carry the badge "From a story" for everyone who can open the
campaign. The mark SHALL be stored when made. A session played on the Game table SHALL NOT get it, not even when a story is
pasted into it.

#### Scenario: A viewer looks

- **WHEN** a viewer opens the Sessions tab and the journal of a session from a story
- **THEN** the session and its rolls show the badge

#### Scenario: A played session

- **WHEN** a story is pasted into the open session
- **THEN** the session has no badge, and the pasted roll has one

### Requirement: The same text twice

A text already saved in the campaign SHALL be refused, unless the DM ticks "again". Differences in line ends or outer blank
lines SHALL NOT make it a new text. The pasted text itself SHALL NOT be stored or logged.

#### Scenario: Pasted twice

- **WHEN** the DM saves the same story a second time
- **THEN** it is refused with the reason and nothing is made

#### Scenario: On purpose

- **WHEN** the DM ticks "again" and saves
- **THEN** it is saved a second time
