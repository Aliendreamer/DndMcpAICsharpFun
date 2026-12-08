## ADDED Requirements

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
