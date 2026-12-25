# admin-area Specification

## Purpose
The admin section of the companion UI: one place, reachable only by admins, holding the Users, Books, Review and
Maintenance tabs.

## Requirements

### Requirement: Admin section is admin-only

The app SHALL serve the admin section at `/admin/users`, `/admin/library`, `/admin/review`, `/admin/maintenance` and
`/admin/eval`, each behind the admin policy (realm role `dnd-admin`). `/admin` SHALL open the Users tab. A signed-in
user without the role SHALL be denied; an anonymous user SHALL be sent to sign in.

#### Scenario: Admin opens the section

- **WHEN** a signed-in admin opens `/admin`
- **THEN** the Users tab is shown with tab links to Books, Review, Maintenance and Eval, the active tab highlighted

#### Scenario: Non-admin is denied

- **WHEN** a signed-in user without `dnd-admin` opens any `/admin/...` page
- **THEN** access is denied and no admin data is rendered

### Requirement: Each tab has its own address

Each admin tab SHALL be its own route so a tab can be linked, reloaded and reached with the browser's back button.

#### Scenario: Reload keeps the tab

- **WHEN** an admin reloads `/admin/library`
- **THEN** the Books tab is shown

### Requirement: Admin pages fit one screen

On a desktop, admin pages SHALL follow the app's no-page-scroll rule: the window does not scroll; only a long list inside a tab scrolls. On a
phone layout (see `phone-layout`) the admin page SHALL scroll as one below the top bar, and the Users and Books lists SHALL show one card per
row with every value labelled.

#### Scenario: Long user list

- **WHEN** the Users tab lists more users than fit on a desktop screen
- **THEN** only the list scrolls, not the page

#### Scenario: Users on a phone

- **WHEN** an admin opens the Users tab at 390 pixels wide
- **THEN** each user is a card with whole words, and every action is inside the screen
