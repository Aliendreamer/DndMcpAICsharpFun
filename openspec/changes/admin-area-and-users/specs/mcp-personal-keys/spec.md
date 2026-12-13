## ADDED Requirements

### Requirement: Inactive accounts cannot use MCP

A request to `/mcp` SHALL be refused with HTTP 401 when the key's or bearer token's user is Disabled or Deleted, on the
very next request after the status change.

#### Scenario: Key of a disabled user

- **WHEN** an admin disables `alice` and her MCP client then calls `/mcp` with her personal key
- **THEN** the server returns HTTP 401

#### Scenario: Bearer token of a deleted user

- **WHEN** an admin deletes `bob` and his MCP client calls `/mcp` with a still-valid Keycloak access token
- **THEN** the server returns HTTP 401
