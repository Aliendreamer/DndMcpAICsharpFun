## ADDED Requirements

### Requirement: Open campaign pages show other people's saves without a reload

When a user saves a change to a campaign, every other open page of that campaign SHALL show it within two seconds
without a reload. This covers members and roles, settings, the party, notes, the log, the fight tracker, Bastions and
Bastion turns, on the campaign page, the Game table, the hero page and the Bastion page. Saves made through MCP tools
SHALL count the same as saves made on a page.

#### Scenario: A dice roll at the table

- **WHEN** a player and the DM have the Game table open and the player saves a roll
- **THEN** the roll appears in the DM's log without a reload

#### Scenario: End of a fight

- **WHEN** the DM ends a fight with 3 HP for a player's hero while the player has the hero page open and is not editing
- **THEN** the hero page shows 3 current hit points without a reload

### Requirement: A live update never shows more than a reload would

Each live reload SHALL run with the receiving user's own identity and rights, whoever made the change. An announcement
SHALL carry only ids and the kind of change, never names, text or numbers from the saved data.

#### Scenario: A hidden roll

- **WHEN** the DM saves a hidden roll while a player has the Game table open
- **THEN** the player's page shows no new entry until the DM reveals it, and shows it after the reveal

#### Scenario: A note for DMs

- **WHEN** the DM adds a note visible to DMs while a Co-DM and a player have the campaign open
- **THEN** the Co-DM sees the note and the player does not

### Requirement: Invites and access changes arrive at once

A new invite SHALL appear on the invitee's open Campaigns page, and the menu SHALL show the number of pending invites on
every page and nothing when there are none. A role change SHALL update the tabs and buttons of the member's open
pages. A user who can no longer see a campaign SHALL be taken from its open pages to the Campaigns page with a message
saying why.

#### Scenario: Invited while reading the library

- **WHEN** a user with the Library open is invited to a campaign
- **THEN** the menu shows 1 next to "Campaigns" without a reload

#### Scenario: Removed from a private campaign

- **WHEN** the Owner removes a player who has the Game table open
- **THEN** the player's page goes to the Campaigns page and says they are no longer in that campaign

#### Scenario: Player becomes Viewer

- **WHEN** the Owner changes a player with the Game table open to Viewer
- **THEN** the dice roller disappears from that page and the log stays

### Requirement: Live updates never replace unsaved work

A live update SHALL NOT change text being typed or unsaved edits. When the hero or Bastion being edited was changed by
someone else, the page SHALL say so and offer to load the new version or keep editing, and SHALL load it only when the
user asks.

#### Scenario: Typing a note

- **WHEN** a player is typing a new note and another member adds one
- **THEN** the other note appears in the list and the typed text is unchanged

#### Scenario: Editing a hero while the DM ends the fight

- **WHEN** a player has unsaved hero edits and the DM saves end-of-fight HP on that hero
- **THEN** the edits stay, and the page says the hero changed and offers "Load the new version"

### Requirement: A live update problem never breaks a save

A save SHALL succeed whether or not any page receives its announcement. A failed live reload SHALL be logged and SHALL
leave the page usable with its earlier content.

#### Scenario: A page fails to reload

- **WHEN** one open page throws while reloading after a save
- **THEN** the save is kept, the other open pages update, and the failure is logged
