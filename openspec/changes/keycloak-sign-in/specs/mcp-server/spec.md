## MODIFIED Requirements

### Requirement: MCP endpoint requires X-Mcp-Api-Key authentication
The server SHALL reject requests to `/mcp` that carry neither a valid `X-Mcp-Api-Key` header nor a valid Keycloak bearer token. A valid key is either the shared key (`Mcp:ApiKey`) or an active personal MCP key; a present key header is checked first. A valid token is a `Dnd`-realm access token whose signature, issuer, lifetime and audience (`Keycloak:McpAudience`) all validate; it acts as the local user of its `sub`. A rejected request SHALL get HTTP 401 with `WWW-Authenticate: Bearer resource_metadata="<app>/.well-known/oauth-protected-resource"`.

#### Scenario: Request without key is rejected

- **WHEN** a client sends a request to `/mcp` with no key header and no bearer token
- **THEN** the server returns HTTP 401 with a `WWW-Authenticate` header naming the resource metadata URL

#### Scenario: Request with wrong key is rejected

- **WHEN** a client sends a request to `/mcp` with an `X-Mcp-Api-Key` value that is neither the shared key nor an active personal key
- **THEN** the server returns HTTP 401

#### Scenario: Request with correct key is accepted

- **WHEN** a client sends a request to `/mcp` with the shared key or an active personal key
- **THEN** the request is forwarded to the MCP handler

#### Scenario: Valid Keycloak token is accepted as its user

- **WHEN** a client sends a request to `/mcp` with a valid `Dnd`-realm token for the MCP audience
- **THEN** the request is handled as the local user of the token's `sub`, with the same tools a personal key of that user gets

#### Scenario: Token for another audience, issuer, or past expiry is rejected

- **WHEN** the bearer token's audience is not `Keycloak:McpAudience`, or its issuer is not the `Dnd` realm, or it has expired
- **THEN** the server returns HTTP 401

## ADDED Requirements

### Requirement: MCP advertises protected-resource metadata
The server SHALL serve `GET /.well-known/oauth-protected-resource` without authentication, naming `Keycloak:McpAudience` as `resource` and the `Dnd` realm as its authorization server. The `resource` value SHALL come from configuration, never from the request host.

#### Scenario: Metadata names the realm

- **WHEN** a client fetches `/.well-known/oauth-protected-resource`
- **THEN** the JSON lists the `Dnd` realm URL under `authorization_servers` and the configured audience as `resource`
