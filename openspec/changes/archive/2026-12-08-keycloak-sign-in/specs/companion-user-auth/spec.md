## MODIFIED Requirements

### Requirement: Users can log in and out
The companion SHALL sign users in only through the Keycloak realm `Dnd` using OpenID Connect (authorization code with PKCE S256). `/login` SHALL start the Keycloak sign-in; on success the app SHALL issue its authentication cookie. `/logout` SHALL clear the cookie and end the Keycloak session, then return to the app. The app SHALL NOT accept a username/password form or store any password.

#### Scenario: Successful login

- **WHEN** an unauthenticated user opens `/login`
- **THEN** they are redirected to the `Dnd` realm's sign-in page, and after signing in there they return to the app with an auth cookie

#### Scenario: Wrong credentials

- **WHEN** a user enters wrong credentials on the Keycloak sign-in page
- **THEN** Keycloak shows its error, no app session is created, and the app itself has no endpoint that accepts a username and password

#### Scenario: Logout

- **WHEN** a signed-in user opens `/logout`
- **THEN** the auth cookie is cleared and the browser is sent to Keycloak's end-session endpoint for the `Dnd` realm

## ADDED Requirements

### Requirement: Local users are keyed by Keycloak subject
The app SHALL keep one `Users` row per Keycloak account, identified by the token's `sub` (`KeycloakSubject`, unique). The row SHALL be created on the account's first sign-in (web or MCP) and its `Username` (from `preferred_username`) and `Email` refreshed on later sign-ins. The signed-in principal's `NameIdentifier` SHALL be the local user id.

#### Scenario: First sign-in creates the user

- **WHEN** a Keycloak account signs in for the first time
- **THEN** a `Users` row with that `sub` is created and the session acts as that row's id

#### Scenario: Later sign-in reuses the user

- **WHEN** the same Keycloak account signs in again with a changed email
- **THEN** no new row is created and the existing row's email is updated

### Requirement: Existing local accounts are removed
A migration SHALL delete every pre-existing user and all user-owned data (every table keyed by a user id, and their children), and SHALL drop the `PasswordHash` and `IsAdmin` columns.

#### Scenario: Fresh start after migration

- **WHEN** the migration has run
- **THEN** no user without a Keycloak subject exists other than the seeded `eval` service user, and no password column remains

## REMOVED Requirements

### Requirement: Users can register with username and password
**Reason**: Keycloak owns account creation; the owner creates accounts in the `Dnd` realm.
**Migration**: Create accounts in Keycloak; they get a local row on first sign-in.

### Requirement: User accounts are persisted in companion SQLite
**Reason**: Stale (persistence moved to Postgres) and replaced by "Local users are keyed by Keycloak subject".
**Migration**: None.
