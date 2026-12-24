# admin-view-as-user Specification

## Purpose
An admin can look at the app exactly as another user sees it, without being able to change anything, and every such
view is recorded and made known to the viewed user.

## Requirements

### Requirement: An admin can start a look-only view as another user

An admin SHALL be able to start a view as another user from Admin ▸ Users. The view MUST be refused for the admin's own
account, for deleted accounts and for accounts without a Keycloak sign-in. Disabled accounts MAY be viewed. Starting a
view MUST be a deliberate request from an admin (not a link anyone can follow), and a non-admin MUST be refused.

#### Scenario: Admin starts a view

- **WHEN** an admin presses "View as" for the user mira
- **THEN** the admin's browser is now in a view as mira and shows mira's Campaigns page

#### Scenario: Not allowed targets

- **WHEN** an admin tries to view as themselves, as a deleted account or as the eval service user
- **THEN** the view is refused and the admin stays signed in as themselves

#### Scenario: Disabled account

- **WHEN** an admin views as a disabled account
- **THEN** the view starts and shows what that account can see

#### Scenario: Non-admin

- **WHEN** a signed-in user who is not an admin sends the start request
- **THEN** it is refused and nothing changes

### Requirement: The whole app sees the viewed user

While viewing, every page, the database's row filtering, the live fight view, the dice box and the chat MUST act as the
viewed user and show exactly what that user would see. Admin pages MUST be closed while viewing, even when the viewed
user is an admin. Every page MUST show a banner naming the viewed user, saying the view is look only, with an Exit
control.

#### Scenario: Privacy rules apply

- **WHEN** the admin views as a player of a private campaign
- **THEN** they see that campaign as the player does, with no DM notes, and do not see campaigns the player cannot see

#### Scenario: Banner

- **WHEN** any page is open during a view
- **THEN** it shows "Viewing as <user> — look only" and an Exit control

#### Scenario: Admin pages closed

- **WHEN** the admin opens an admin page during a view, even as an admin account
- **THEN** access is refused as for a non-admin

### Requirement: Nothing can be changed during a view

During a view every change MUST be refused with a "look only" message, including saves, invites, joining or leaving,
rolls and rerolls, fight actions, MCP key actions and dismissing the viewed user's own notices. The database MUST refuse
every write made for a viewing session, so a change that the pages did not block is still refused. Buttons MAY stay
visible.

#### Scenario: A save is refused

- **WHEN** the admin edits a hero's notes during a view and presses Save
- **THEN** the page says "look only" and the notes in the database are unchanged

#### Scenario: Fight and dice refused

- **WHEN** the admin presses "End my turn" or rolls in the dice box during a view
- **THEN** it is refused with "look only", and nothing is logged or announced

#### Scenario: Database safety net

- **WHEN** any write reaches the database for a viewing session
- **THEN** the database refuses it

### Requirement: The chat answers as the viewed user and saves nothing

During a view the chat MUST show the viewed user's saved conversation and MAY take new questions. It MUST answer as the
viewed user (their heroes, campaigns and conversation notes). The new questions and answers MUST NOT be saved, the
conversation notes MUST NOT be rewritten, and a tool that would change something MUST fail.

#### Scenario: Asking during a view

- **WHEN** the admin asks "what's my AC?" during a view as mira
- **THEN** the chat answers from mira's hero, and after the view mira's saved conversation has no new turns

### Requirement: A view ends on Exit or after 30 minutes

A view MUST end when the admin presses Exit, or 30 minutes after it started, whichever comes first. After it ends, the
browser MUST be signed in as the admin again; while the admin's Keycloak session is alive, no password is asked. A view
MUST also end if the viewing admin's account is no longer active.

#### Scenario: Exit

- **WHEN** the admin presses Exit
- **THEN** they are back on Admin ▸ Users as themselves

#### Scenario: Time limit

- **WHEN** 30 minutes pass since the view started
- **THEN** the next request or the open page ends the view and returns the admin to their own session

### Requirement: Views are recorded

Every view MUST be recorded with the admin, the viewed user, when it started, when it ended and why it ended (Exit,
time limit, or ended otherwise), and written to the app log. Admin ▸ Users MUST list recent views. Only admins MAY read
the full records.

#### Scenario: Record after Exit

- **WHEN** an admin views as mira and presses Exit
- **THEN** Admin ▸ Users lists that view with its start, end and "Exit"

### Requirement: The viewed user is told

After a view, the viewed user MUST see a notice on their next visit, "An admin viewed your account (look only) on
<date>", until they dismiss it. The notice MUST NOT name the admin. One notice MAY cover several views. The notice MUST
NOT show during the view itself.

#### Scenario: Notice on next visit

- **WHEN** mira signs in after an admin viewed her account
- **THEN** she sees the notice with the date, and after dismissing it she does not see it again

#### Scenario: Not during the view

- **WHEN** the admin is viewing as mira
- **THEN** the notice is not shown in the view

### Requirement: A view shows the private notes

During a view the admin SHALL see the viewed user's own campaign notes, as that user does. Outside a view an admin SHALL NOT read anybody else's notes.

#### Scenario: Notes in a view

- **WHEN** an admin views as a player who has notes in a campaign
- **THEN** the Notes tab shows that player's notes and cannot change them
