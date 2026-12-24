## MODIFIED Requirements

### Requirement: Roles decide what a member sees and changes

The app and the database SHALL apply the permission matrix in design.md: Co-DM sees everything except other members'
notes and changes party, the History, Bastion turns, the table and their own notes but not settings or members; a Player
sees the party and the History and changes only their own hero, Bastion, notes and dice rolls; a Viewer only reads the
party, heroes, Bastions and the History and has no notes. Notes are private to their writer for every role. The
database SHALL enforce the same rules with row-level security, so a query bug cannot return another user's rows.

#### Scenario: A player cannot change another player's hero
- **WHEN** a Player tries to save a change to another member's hero, through a page, chat, MCP or a direct query
- **THEN** nothing changes and the hero is treated as not found

#### Scenario: The database refuses what the app would refuse
- **WHEN** a repository query for a campaign the user is not a member of runs on the app's database role
- **THEN** Postgres returns no rows for that campaign

### Requirement: Public campaigns can be watched by anyone signed in

A campaign SHALL be private by default. When the Owner makes it public, every signed-in user SHALL be able to find it in
their Campaigns list, after their own campaigns, and read its party, heroes, Bastions and History, but not its members or any notes.
Players SHALL be warned before accepting an invite to a public campaign and SHALL see a notice when a campaign they are
in becomes public.

#### Scenario: The list says which campaigns are public
- **WHEN** a user opens the Campaigns page
- **THEN** each campaign carries a "Public" or "Private" chip, there is no separate tab for public campaigns, and another
  person's private campaign is not listed

#### Scenario: A stranger opens a public campaign
- **WHEN** a signed-in user who is not a member opens a public campaign
- **THEN** they see it read-only with its History, and see no member list and no notes

#### Scenario: A private campaign stays hidden
- **WHEN** a non-member opens a private campaign's address
- **THEN** it is shown as not found

## REMOVED Requirements

### Requirement: Notes have a visibility

**Reason**: Notes are now private sticky-note reminders of their writer (owner, 2026-12-21); the story the whole table
reads moves to the History.

**Migration**: Existing DMs and Everyone notes become private to their writers; nothing is deleted. A DM who wants an old
shared note in the History copies it there by hand.
