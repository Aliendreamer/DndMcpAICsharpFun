# Proposal

## Why

Claude Code refuses to send credentials to a non-https OAuth token endpoint, and exempts only `localhost`, `127.0.0.1` and `::1`. The `Dnd` realm lives at `http://keycloak.pcc.localhost`, so Claude Code (and very likely Claude Desktop) can't finish the Keycloak sign-in to `/mcp`, and they stay on personal keys. This is a dev environment, so https waits until deployment. A localhost address for the `Dnd` realm gives MCP clients the Keycloak login now, without certificates.

## What Changes

- PersonalCommandCenter:
  - Traefik gets an added `:8180` entrypoint routing to Keycloak.
  - The `Dnd` realm's Frontend URL becomes `http://localhost:8180`.
  - Port 80, other realms and the Keycloak server settings are unchanged.
- The app's Keycloak Authority default becomes `http://localhost:8180/realms/Dnd`. It drives the browser redirects, issuer validation and the protected-resource metadata.
- New optional setting `Keycloak:BackchannelUrl`. When set, the app's own calls to Keycloak (discovery, JWKS, code exchange, startup check) go to that origin. docker-compose sets it to `http://keycloak.pcc.localhost`, because the container can't reach the host's `localhost:8180`.
- Tests:
  - a test realm with a Frontend URL that differs from the container address
  - rewrite on and off
- Docs updated. The "Claude Code can't use Keycloak" note is removed.

## Capabilities

### New Capabilities

### Modified Capabilities

- `companion-user-auth`: adds how the app reaches the realm — a public Authority on a loopback address plus an optional internal backchannel address.

## Impact

- Code:
  - `Features/Auth/KeycloakOptions.cs`, `Extensions/AuthExtensions.cs` (OIDC + JwtBearer backchannel handler), `Features/Auth/KeycloakDiscoveryCheck.cs`
  - a new backchannel rewrite handler
  - tests and the test realm fixture
- Config: `docker-compose.yml` (`Keycloak__BackchannelUrl`).
- PersonalCommandCenter: `docker-compose.yml` (proxy entrypoint and port), `harness/traefik/dynamic.yml`, `harness/keycloak/Dnd-realm.json`. The live realm is patched through the admin API.
- Users sign in again once (issuer change). Personal keys are unaffected.
