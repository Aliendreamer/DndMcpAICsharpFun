# companion-user-auth Specification

## Purpose
TBD - created by archiving change companion-auth-ratelimit. Update Purpose after archive.

## Requirements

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

### Requirement: The realm is reached on a loopback address with an optional internal backchannel
The app SHALL use `Keycloak:Authority` (default `http://localhost:8180/realms/Dnd`) as the realm's public address for browser redirects, token issuer validation and the protected-resource metadata. When `Keycloak:BackchannelUrl` is set, every HTTP call the app itself makes to Keycloak (discovery, signing keys, code exchange, the startup check) SHALL go to that origin instead of the Authority's origin, keeping path and query. When it is unset, no rewrite happens.

#### Scenario: Token with the public issuer is accepted through the backchannel

- **WHEN** the realm's public address differs from the address the app can reach, and `Keycloak:BackchannelUrl` points at the reachable address
- **THEN** an MCP bearer token whose issuer is the public address is accepted

#### Scenario: No backchannel, unreachable public address

- **WHEN** `Keycloak:BackchannelUrl` is unset and the public address is unreachable from the app
- **THEN** the bearer token is rejected with 401, and the startup check logs its single warning

#### Scenario: Metadata advertises the public address

- **WHEN** a client fetches `/.well-known/oauth-protected-resource`
- **THEN** `authorization_servers` lists `Keycloak:Authority`, never the backchannel address

### Requirement: Disabled and deleted accounts lose access at once

A website session whose user is Disabled or Deleted SHALL be rejected on its next request: the auth cookie SHALL be
validated against the user's status (checked at most once a minute per session) and refused, and a new sign-in for such
a user SHALL be refused even if Keycloak issued a token.

#### Scenario: Disabled while signed in

- **WHEN** `alice` is signed in and an admin disables her
- **THEN** within a minute her next page load sends her to sign in, and signing in is refused
