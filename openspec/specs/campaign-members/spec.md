# campaign-members Specification

## Purpose
Let a campaign Owner invite other users by exact email, give each a role (Co-DM, Player or Viewer), and decide through the database what each member may read and change, so players bring their own heroes and Bastions into a shared campaign.

## Requirements

### Requirement: Campaigns have members with roles

A campaign SHALL have exactly one Owner (its creator) and any number of members, each with one role: Co-DM, Player or
Viewer. Only the Owner SHALL invite, change roles, remove members, change settings, books or visibility, and delete the
campaign. A member MAY leave; the Owner SHALL NOT leave.

#### Scenario: Owner invites a player by email
- **WHEN** the Owner enters the exact email of an active account and the role Player
- **THEN** that user sees the invite on their Campaigns page and sees nothing else of the campaign until they accept

#### Scenario: No user list
- **WHEN** the Owner enters an email that matches no active account
- **THEN** no invite is made and no other account is revealed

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

### Requirement: Players bring their own heroes and Bastions

A Player, Co-DM or Owner SHALL be able to move their own Bastion into a campaign of the same edition that uses Bastions, and their own practice hero into a
campaign of the same edition when their place for a hero is free there (see `active-hero`). It SHALL stay owned by them. When they leave, are removed or become a
Viewer, their heroes and Bastions SHALL return to them, leave any running combat, and lose links from other members'
Bastions. When the Owner deletes the campaign, every other member's heroes and Bastions SHALL return to
them the same way.

#### Scenario: A removed player keeps their hero
- **WHEN** the Owner removes a Player whose hero is in the campaign
- **THEN** the hero becomes that player's practice hero again

#### Scenario: Deleting a campaign returns the members' heroes
- **WHEN** the Owner deletes a campaign in which a Player has a hero and a Bastion
- **THEN** the Player's hero becomes their practice hero again and their Bastion becomes unassigned, while the Owner's
  own heroes are deleted with the campaign

#### Scenario: A dead hero goes home
- **WHEN** a Player with one active and one dead hero leaves the campaign
- **THEN** both are practice heroes of that player again

### Requirement: An orphaned campaign freezes

When the Owner's account is hard-deleted, each campaign they own SHALL become archived: nothing in it, including the
members' heroes and Bastions, can be changed or taken out, and it shows an archived banner. Members MAY leave it. Only an
admin MAY delete an archived campaign, and only after it has been archived for more than a year. An archived campaign
with no members left SHALL be removed by the daily purge.

#### Scenario: A frozen hero
- **WHEN** a Player tries to move their hero out of an archived campaign
- **THEN** the move is refused

### Requirement: Admins can read every campaign

A user with the `dnd-admin` role SHALL be able to read every campaign, including private ones, and SHALL NOT be able to
change any campaign data through that role.

#### Scenario: Admin opens a private campaign
- **WHEN** an admin who is not a member opens a private campaign
- **THEN** it is shown read-only

### Requirement: A hero card names its player

The campaign page's Party tab SHALL show the username of a hero's player under the hero's name, to the members of the campaign and to admins. Someone who only watches a public
campaign SHALL NOT see it. The tab with the members and invitations SHALL be named "Players".

#### Scenario: Two players

- **WHEN** a player opens a campaign in which another player has a hero
- **THEN** that hero's card shows the other player's username under the hero's name

#### Scenario: A watcher

- **WHEN** a signed-in user who is no member opens a public campaign
- **THEN** the hero cards show no username
