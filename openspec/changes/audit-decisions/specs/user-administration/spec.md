## ADDED Requirements

### Requirement: A lost admin role ends the sign-in

Removing the `dnd-admin` role SHALL end that person's open pages and signed-in browsers within about a minute, and any look-only view they run. When Keycloak cannot be
asked, sign-ins SHALL stay as they are.

#### Scenario: Role removed while a page is open

- **WHEN** an admin removes the role of Bea, who has Admin ▸ Users open
- **THEN** within about a minute Bea is signed out, and after signing in again has no admin pages

#### Scenario: Keycloak is down

- **WHEN** Keycloak cannot be reached for ten minutes
- **THEN** no admin is signed out because of it

### Requirement: Changing an admin role asks first

Giving or taking the admin role SHALL ask to confirm, naming the user.

#### Scenario: Cancel

- **WHEN** an admin presses "Make admin" and then Cancel
- **THEN** the role does not change
