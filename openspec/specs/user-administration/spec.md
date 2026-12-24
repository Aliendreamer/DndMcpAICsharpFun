# user-administration Specification

## Purpose
Admins create and control companion accounts from the app. Keycloak stays the account store; the app keeps each
account's status (active, disabled, deleted) and purges deleted accounts after six months.

## Requirements

### Requirement: Users tab lists accounts

The Users tab SHALL list every account except the `eval` service user, showing username, email, whether it holds
`dnd-admin`, its status (Active, Disabled, Deleted with its purge date) and last sign-in. Accounts created from the tab
SHALL appear immediately, before their first sign-in.

#### Scenario: Eval user hidden

- **WHEN** an admin opens the Users tab
- **THEN** the `eval` user is not listed

#### Scenario: New account listed before sign-in

- **WHEN** an admin creates `alice`
- **THEN** `alice` is listed as Active with no last sign-in

### Requirement: Users list is searched, filtered and paged

The Users tab SHALL never load every account at once. It SHALL page the list in the database, 15 accounts per page,
ordered by username, with a search on username or email (case-insensitive), a status filter (Active and Disabled by
default; All, Active, Disabled, Deleted) and an "admins only" filter. The filter and page SHALL live in the page address.
The `dnd-admin` member list SHALL be cached for one minute and refreshed when an admin is granted or removed.

#### Scenario: Search and page

- **WHEN** there are 40 accounts and the admin searches "ali"
- **THEN** only accounts whose username or email contains "ali" are shown, at most 15 per page, with the total count

#### Scenario: Deleted accounts are hidden by default

- **WHEN** the admin opens the Users tab without filters
- **THEN** deleted accounts are not listed until the Deleted or All filter is chosen

### Requirement: Admin creates a user

Creating a user SHALL take a username and an email, create the Keycloak account (enabled, email set) and the local
user row linked by the account's Keycloak id, and ask Keycloak to email a set-password link. A username or email that
Keycloak already holds SHALL be refused with a message. If the email cannot be sent, the account SHALL still exist and
the admin SHALL be told to use "Set temporary password".

#### Scenario: Create with email

- **WHEN** an admin creates `alice` with `alice@example.test`
- **THEN** Keycloak holds an enabled `alice`, the app lists her, and a set-password email is sent

#### Scenario: Duplicate username

- **WHEN** an admin creates a user whose username already exists in Keycloak
- **THEN** the tab shows "username already taken" and nothing is created

### Requirement: Disable and enable

Disabling an account SHALL disable it in Keycloak, end its Keycloak sessions, and set its local status to Disabled.
Enabling SHALL reverse all three. A disabled account keeps all its data and has no purge date.

#### Scenario: Disable then enable

- **WHEN** an admin disables `alice` and later enables her
- **THEN** while disabled she cannot sign in or use MCP; after enabling she can again, with all her data

### Requirement: Password help

The admin SHALL be able to send a password-reset email (Keycloak "update password" action email) and, as a fallback,
set a temporary password that Keycloak requires the user to change at the next sign-in. The app SHALL NOT store or
display passwords after the dialog closes.

#### Scenario: Temporary password

- **WHEN** an admin sets a temporary password for `alice`
- **THEN** her next sign-in with it asks her to choose a new password

### Requirement: Grant and remove admin

The admin SHALL be able to grant or remove the realm role `dnd-admin` for an account. The change SHALL take effect at
that user's next sign-in.

#### Scenario: Make admin

- **WHEN** an admin grants `dnd-admin` to `alice`
- **THEN** after `alice` signs in again she sees the Admin section

### Requirement: Soft delete and restore

Deleting an account SHALL disable it in Keycloak, end its sessions, and set its local status to Deleted with a purge
date six months after the deletion. Deleted accounts keep all data until purged. Restoring a Deleted account before its
purge date SHALL return it to Active (Keycloak enabled again) and clear the purge date.

#### Scenario: Delete and restore

- **WHEN** an admin deletes `bob` on 2026-12-14 and restores him on 2027-01-10
- **THEN** between those dates `bob` shows Deleted with purge date 2027-06-14 and cannot sign in; after restore he is
  Active with no purge date

### Requirement: Admins cannot lock themselves out

The Users tab SHALL refuse to disable, delete or remove `dnd-admin` from the signed-in admin's own account.

#### Scenario: Self-disable refused

- **WHEN** an admin tries to disable their own account
- **THEN** the action is refused with a message and nothing changes

### Requirement: Purge after six months

A background job SHALL run daily and, for every Deleted account whose purge date has passed, delete every row the user
owns (heroes, Bastions, chat turns, notes, campaign memberships, MCP keys and any other per-user data) and the user row,
and delete the Keycloak account. Each campaign the user owns SHALL instead be archived: it SHALL stay, read-only, with
its party, shared notes, log, Bastions and the other members' heroes and Bastions frozen inside it, and only the
owner's DMs and Private notes SHALL be deleted. The same daily job SHALL delete an archived campaign once it has no
members left. A failure for one account SHALL be logged and SHALL NOT stop the others; the failed account is retried
the next day.

#### Scenario: Purge due account

- **WHEN** the job runs after `bob`'s purge date
- **THEN** `bob`'s data and local row are gone, each campaign `bob` owned is archived, and Keycloak no longer has `bob`

#### Scenario: Not yet due

- **WHEN** the job runs before an account's purge date
- **THEN** that account and its data are untouched

### Requirement: Keycloak admin access through a service account

The app SHALL call Keycloak's admin REST API for the `Dnd` realm with a client-credentials token of the `dnd-web`
client's service account (realm-management roles `manage-users`, `view-users`, `query-users`), over the configured
backchannel address when set. A Keycloak error SHALL surface in the tab as a readable message, never as a crash.

#### Scenario: Keycloak unreachable

- **WHEN** Keycloak is down and an admin clicks Disable
- **THEN** the account is blocked in the app at once (local status Disabled) and the tab shows that Keycloak was not
  updated and the action should be retried

#### Scenario: Keycloak unreachable on enable

- **WHEN** Keycloak is down and an admin clicks Enable or Restore
- **THEN** the tab shows that Keycloak could not be reached and the local status is unchanged

### Requirement: A lost admin role ends the sign-in

Removing the `dnd-admin` role SHALL end that person's open pages and signed-in browsers within about a minute, and any look-only view they run. When Keycloak cannot be
asked, its last answer SHALL count, together with the role changes made in the app since; before any answer, sign-ins SHALL stay as they are.

#### Scenario: Role removed while a page is open

- **WHEN** an admin removes the role of Bea, who has Admin ▸ Users open
- **THEN** within about a minute Bea is signed out, and after signing in again has no admin pages

#### Scenario: Keycloak is down

- **WHEN** Keycloak cannot be reached for ten minutes
- **THEN** no admin is signed out because of it

#### Scenario: Role lost before Keycloak went down

- **WHEN** Bea's role was removed and Keycloak then cannot be reached
- **THEN** Bea's old sign-in is still refused

### Requirement: Changing an admin role asks first

Giving or taking the admin role SHALL ask to confirm, naming the user.

#### Scenario: Cancel

- **WHEN** an admin presses "Make admin" and then Cancel
- **THEN** the role does not change
