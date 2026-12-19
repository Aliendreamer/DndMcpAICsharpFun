# Proposal

## Why

The D&D app is reachable only at `http://localhost:5101`, while every other dev service sits behind devinfra's Traefik at `*.pcc.localhost`. After a user sets their password from the admin's email, Keycloak's "account updated" page has no way back to the app, because the email carries no return address.

## What Changes

- A Traefik route `dnd.pcc.localhost` to the app container. `localhost:5101` keeps working, and MCP stays on it.
- The `dnd-web` client accepts the new address for sign-in, sign-out and as a return link.
- A new setting `Keycloak:AppBaseUrl` holds the app's public address. Compose sets it to `http://dnd.pcc.localhost/`, and the default is `http://localhost:5101/`.
- The admin's set-password email sends `client_id` and `redirect_uri=AppBaseUrl`, so Keycloak offers a way back to the app.

## Capabilities

### New Capabilities

(none)

### Modified Capabilities

- `shared-infra-stack`: the app is also served through Traefik.
- `sign-in-pages`: the set-password email returns to the app.

## Impact

- **This repo:**
  - `KeycloakOptions`, `KeycloakAdminClient` and their tests
  - `docker-compose.yml`
  - CLAUDE.md and README
- **scriptsRepo:**
  - `docker/traefik/dynamic.yml` (route)
  - `docker/compose.yaml` (proxy alias)
  - `docker/keycloak/Dnd-realm.json` and `apply-dnd-realm.sh` (client URIs)
