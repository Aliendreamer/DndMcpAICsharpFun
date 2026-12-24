# campaign-sessions Specification

## Purpose
A campaign's sessions as its journal: what was written, rolled and fought while a session was open, with links, each reader seeing only what they may.

## Requirements

### Requirement: A campaign lists its sessions

The campaign page SHALL have a Sessions tab for everyone who can open the campaign. It SHALL list the sessions newest first with number, date and title,
and SHALL mark the open one.

#### Scenario: Viewer

- **WHEN** a viewer opens the Sessions tab
- **THEN** they see the sessions and no buttons to change them

### Requirement: Running a session

The Sessions tab SHALL offer the Owner and Co-DMs "Start session" beside "+ Add a past session"; while a session is open it SHALL read "Continue session". It SHALL
start a new session, or continue the open one, and open the Game table. Everyone else SHALL have a link to the Game table at the top of the campaign page. A campaign SHALL have at most one open session. The Owner
and Co-DMs SHALL be able to end it on the Game table. In an archived campaign no session SHALL be started or changed.

#### Scenario: Two DMs at once

- **WHEN** the Owner and a Co-DM press "Start session" at the same moment
- **THEN** both are in the same new session

#### Scenario: A player opens the table

- **WHEN** a player presses "Open the Game table" and no session is open
- **THEN** the Game table opens and no session is started

#### Scenario: Forgotten session

- **WHEN** a session was not ended and nothing changed on its Game table for 12 hours, and the DM presses "Start session"
- **THEN** the old session ends at its last entry and a new one starts

### Requirement: A session is a journal of what happened when

Opening a session SHALL list its history entries, notes, encounters, fights and rolls in the order they happened, each with a link to the original. The
journal SHALL show each reader only what they may see at its original place.

#### Scenario: Evening with a fight

- **WHEN** the DM adds an encounter to the fight, players roll, the fight ends and the DM writes a history entry during one session
- **THEN** the session's journal lists all of them in this order

#### Scenario: Private note

- **WHEN** a player wrote a note during the session
- **THEN** that player finds it in the journal and nobody else does

#### Scenario: Encounters are for DMs

- **WHEN** a player opens the journal of a session with an encounter
- **THEN** the encounter's entry and link are not there

### Requirement: Entries can be linked by hand

The Owner and Co-DMs SHALL be able to add a past session with its date, to rename and delete sessions, and to link history entries and encounters to a
session. The writer of a note SHALL be able to link it. Deleting a session SHALL delete nothing but the session and its links.

#### Scenario: An earlier evening

- **WHEN** the DM adds a session for last week and links a history entry to it
- **THEN** the entry is in that session's journal and still in the History tab

#### Scenario: Deleting a session

- **WHEN** the DM deletes a session with a history entry and two notes
- **THEN** the entry and the notes are still in their tabs

### Requirement: Rests are in the journal

A finished rest of a campaign's hero SHALL be an entry in the campaign log and, while a session is open, in that session's journal. A party rest SHALL be
one entry with the heroes' names.

#### Scenario: Party rest in a session

- **WHEN** the DM calls a long rest for four heroes during a session
- **THEN** the journal has one line "Long rest" with the four names

#### Scenario: Practice hero

- **WHEN** a hero without a campaign rests
- **THEN** no entry is made
