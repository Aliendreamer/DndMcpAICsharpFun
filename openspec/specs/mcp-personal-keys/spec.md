# mcp-personal-keys Specification

## Purpose
Personal, revocable MCP keys that identify a user to the `/mcp` server, so outside MCP clients act as that user.

## Requirements

### Requirement: Users manage personal MCP keys

A signed-in user SHALL be able to create a named personal MCP key, list their own keys (name, prefix, created, last
used, revoked), and revoke any of their own keys. The full key SHALL be shown only once, at creation; only its SHA-256
hash SHALL be stored. A user SHALL NOT see or revoke another user's keys.

#### Scenario: Key shown once

- **WHEN** a user creates a key named "Claude Desktop"
- **THEN** the full key is displayed once, and the key list afterwards shows only its name and prefix

#### Scenario: Revoke own key

- **WHEN** a user revokes one of their keys
- **THEN** the key is listed as revoked and no longer authenticates at `/mcp`

#### Scenario: Other users' keys are invisible

- **WHEN** user A lists their keys
- **THEN** none of user B's keys appear, and user A cannot revoke user B's key

### Requirement: Personal keys authenticate as their user

A request to `/mcp` whose `X-Mcp-Api-Key` matches an active (not revoked) personal key SHALL be handled as that key's
user. The key's `LastUsedAt` SHALL be updated (throttled).

#### Scenario: Active personal key accepted

- **WHEN** a client calls `/mcp` with an active personal key
- **THEN** the request is handled as the key's user

#### Scenario: Revoked key rejected

- **WHEN** a client calls `/mcp` with a revoked personal key
- **THEN** the server returns HTTP 401

### Requirement: Inactive accounts cannot use MCP

A request to `/mcp` SHALL be refused with HTTP 401 when the key's or bearer token's user is Disabled or Deleted, on the
very next request after the status change.

#### Scenario: Key of a disabled user

- **WHEN** an admin disables `alice` and her MCP client then calls `/mcp` with her personal key
- **THEN** the server returns HTTP 401

#### Scenario: Bearer token of a deleted user

- **WHEN** an admin deletes `bob` and his MCP client calls `/mcp` with a still-valid Keycloak access token
- **THEN** the server returns HTTP 401
