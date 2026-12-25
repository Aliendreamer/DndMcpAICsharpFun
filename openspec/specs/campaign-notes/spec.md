# campaign-notes Specification

## Purpose
Private notes in a campaign, read only by the person who wrote them.

## Requirements

### Requirement: Notes are scoped to a campaign
The system SHALL persist free-form notes (title + content) associated with a campaign and the user who wrote them, in a `Notes` table within `AppDbContext`. A note SHALL be private to its writer: it SHALL be listed only to the user who wrote it, never to the Owner, a Co-DM, another Player, a Viewer or a reader of a public campaign. The Owner, Co-DMs and Players SHALL write notes; Viewers and readers of a public campaign SHALL NOT write notes and SHALL NOT see the Notes tab. The database SHALL enforce the same rules with row-level security.

#### Scenario: Create and list
- **WHEN** a user adds a note to a campaign
- **THEN** the note is stored with its title, content, campaign id, writer and timestamps, and appears in that campaign's note list for that user only

#### Scenario: Listed newest first
- **WHEN** a campaign's notes are listed
- **THEN** they are ordered by most-recently-updated first

#### Scenario: Scoped to the campaign
- **WHEN** notes are listed for a campaign
- **THEN** only that campaign's notes are returned, not notes from other campaigns

#### Scenario: The DM does not see a player's note
- **WHEN** a Player writes a note and the Owner opens the Notes tab, or a query for it runs on the app's database role as the Owner
- **THEN** the Owner does not see it

#### Scenario: A viewer has no notes
- **WHEN** a Viewer opens the campaign page
- **THEN** there is no Notes tab, and a note insert as that Viewer on the app's database role is refused

#### Scenario: A note says when it was written
- **WHEN** the writer opens the Notes tab after editing an older note
- **THEN** each note shows the date and time it was written, in the reader's time zone, and the edited one also when it was last edited; the form for a new note is above the list

#### Scenario: Old shared notes become private
- **WHEN** the change is deployed over notes that were shared with DMs or Everyone
- **THEN** every such note still exists and is listed only to its writer

### Requirement: Notes can be deleted
The system SHALL allow the author of a note to delete it from its campaign; no other user SHALL delete it, and no note SHALL be deleted in an archived campaign. The page SHALL ask before it deletes.

#### Scenario: Delete removes the note
- **WHEN** a user deletes a note they wrote and confirms it
- **THEN** it no longer appears in the campaign's note list

#### Scenario: Cancelling keeps the note
- **WHEN** a user presses Delete on a note and then Cancel
- **THEN** the note is unchanged

### Requirement: Deleting a campaign deletes its notes
The system SHALL delete a campaign's notes when the campaign is deleted, leaving no orphaned notes.

#### Scenario: Cascade on campaign delete
- **WHEN** a campaign with notes is deleted
- **THEN** those notes are removed

### Requirement: User can edit an existing campaign note
The system SHALL allow the signed-in writer of a note to edit its title and content from the campaign detail page and persist the change. The edited note SHALL reflect the new title, content, and an updated timestamp after saving. No other user SHALL edit it, and no note SHALL be edited in an archived campaign.

#### Scenario: User edits and saves a note
- **WHEN** the user activates "Edit" on a note, changes its title and/or content, and saves
- **THEN** the note is persisted with the new values, its `UpdatedAt` advances, and the updated note is shown in the list

#### Scenario: User cancels an edit
- **WHEN** the user activates "Edit" on a note and then cancels
- **THEN** the note retains its original title and content and no update is persisted

#### Scenario: Edit is scoped to the campaign
- **WHEN** a note is edited
- **THEN** the update only affects the note belonging to the current campaign

### Requirement: A note is announced only to its writer

Saving or deleting a note SHALL be announced only to its writer's own open pages.

#### Scenario: Another member has the campaign open

- **WHEN** a player saves a note while the Owner has the campaign open
- **THEN** the player's other pages show it and the Owner's page gets no message
