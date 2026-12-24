# campaign-history Specification

## Purpose
The story of a campaign, written by its DMs session by session and read by everyone who can open the campaign.

## Requirements

### Requirement: A campaign keeps a DM-written history

Each campaign SHALL have a History made of entries. An entry SHALL have a title of 1 to 120 characters, a session date
and a plain-text body of up to 20,000 characters whose line breaks are kept when shown. The session date SHALL default
to today and MAY be changed. Entries SHALL be listed newest session date first (the newest written first on the same
date), 20 at a time, with a way to show older entries.

#### Scenario: The DM adds an entry

- **WHEN** the Owner adds an entry titled "Session 4: The sunken temple" with today's date and two paragraphs
- **THEN** it is stored and shown first in the History, its paragraphs on separate lines

#### Scenario: Older entries on request

- **WHEN** a campaign has 25 entries and the History is opened
- **THEN** the 20 newest are shown and "Show older" shows the other 5

#### Scenario: A title that is too long

- **WHEN** the DM saves an entry with an empty title or one over 120 characters
- **THEN** it is not saved and the DM is told why

### Requirement: Only the Owner and Co-DMs write the history

The Owner and Co-DMs SHALL add, edit and delete History entries; deleting SHALL ask to confirm. Players, Viewers and
readers of a public campaign SHALL NOT change them. No entry SHALL be added, changed or deleted in an archived
campaign. The database SHALL enforce the same rules with row-level security.

#### Scenario: A player cannot write history

- **WHEN** a Player tries to add, edit or delete an entry, through a page or a direct query on the app's database role
- **THEN** nothing changes

#### Scenario: Archived campaign

- **WHEN** a campaign is archived
- **THEN** its History is read-only for everyone

### Requirement: Everyone who can open the campaign reads the history

Every member (Owner, Co-DM, Player, Viewer) SHALL read the campaign's History. In a public campaign every signed-in user
SHALL read it as well. A user who cannot open the campaign SHALL NOT read its entries.

#### Scenario: A viewer reads the story so far

- **WHEN** a Viewer opens the campaign's History tab
- **THEN** they see every entry and no add, edit or delete buttons

#### Scenario: A stranger and a private campaign

- **WHEN** a query for a private campaign's History runs for a user who is not a member
- **THEN** Postgres returns no rows

### Requirement: Deleting a campaign deletes its history

The system SHALL delete a campaign's History entries when the campaign is deleted.

#### Scenario: Cascade on campaign delete

- **WHEN** a campaign with History entries is deleted
- **THEN** those entries are removed

### Requirement: A changed entry is not overwritten silently

When a History entry changed after the form was opened, saving SHALL write nothing and SHALL say so, with a choice to load the new version or to keep editing. What was
typed SHALL stay until the writer chooses. Saving after "keep editing" SHALL replace the entry.

#### Scenario: Two DMs edit one entry

- **WHEN** a Co-DM saves an entry that the Owner is editing, and the Owner presses Save
- **THEN** the Co-DM's text stays stored, the Owner's text stays in the form, and the notice is shown
