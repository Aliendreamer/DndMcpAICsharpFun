## ADDED Requirements

### Requirement: Auth-critical paths are covered by tests

The suite SHALL cover the fail-closed behaviour of admin-key auth, Keycloak token validation on `/mcp` (wrong audience, wrong issuer, expired), and concurrent access to the chat rate limiter. (COR-02, COR-05, COR-06)

#### Scenario: Admin middleware fails closed on empty key
- **WHEN** `AdminOptions.ApiKey` is null or empty
- **THEN** requests (with or without a header) are rejected 401

#### Scenario: Bad tokens are rejected
- **WHEN** `/mcp` receives a token with the wrong audience, the wrong issuer, or past expiry
- **THEN** it is rejected 401, tested against a real Keycloak

#### Scenario: Rate limiter is correct under concurrency
- **WHEN** N parallel acquisitions target one client with a limit below N
- **THEN** exactly the limit succeed

### Requirement: Eval service user

Startup SHALL seed a local `eval` user (no Keycloak subject) if missing; it SHALL be impossible to sign in as it, and `/admin/eval/turn` SHALL run its turns as that user.

#### Scenario: Eval turn runs without a Keycloak account
- **WHEN** `/admin/eval/turn` is called with the admin key on a fresh database
- **THEN** the turn runs as the seeded `eval` user

## REMOVED Requirements

### Requirement: Auth-critical paths are tested
**Reason**: Its password-verification scenario no longer applies; replaced by "Auth-critical paths are covered by tests".
**Migration**: None.

### Requirement: The seed test account is configurable
**Reason**: Local passwords are gone; the `test` account cannot exist. Replaced by "Eval service user".
**Migration**: Sign in with a Keycloak account; the eval runner uses `eval`.
