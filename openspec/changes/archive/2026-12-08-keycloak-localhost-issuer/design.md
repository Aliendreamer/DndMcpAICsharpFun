# Design: Keycloak `Dnd` realm on a localhost address

Owner-approved 2026-12-08 (brainstorming, option A).

## Intent

Claude Code and Claude Desktop should sign in to `/mcp` with the owner's Keycloak login, the same login as the website. Today they can't: Claude Code (2.1.337) refuses to send credentials to a token endpoint that isn't https, and only `localhost`, `127.0.0.1` and `::1` are exempt. The `Dnd` realm's issuer is `http://keycloak.pcc.localhost/realms/Dnd`, which is not exempt. Claude Code therefore stays on personal keys.

This is a dev environment. https and real hostnames wait until deployment (owner: "no need for https").

## Goals

- MCP clients on this machine (Claude Code in WSL, Claude Desktop on Windows) complete the Keycloak OAuth flow and call tools.
- Web sign-in keeps working.
- Personal `dndmcp_` keys keep working, unchanged.

## Non-goals

- https, certificates, mkcert, real hostnames (deployment work, later).
- Sign-in from other devices (a phone or another PC can't use `localhost`).

## Anti-goals

- Changing anything other PersonalCommandCenter projects use: Traefik port 80 and its routes, other realms, Keycloak server settings (`KC_HOSTNAME` stays).

## Approaches considered

- **A. `Dnd` realm on `http://localhost:8180` (chosen).** An added Traefik entrypoint, plus the realm's own Frontend URL. No certificates; works for every client on this machine. The app container can't reach `localhost:8180`, so the app sends its own calls to Keycloak to an internal address.
- **B. https with mkcert.** The real-world shape, and it works from other devices. But the CA must be trusted on Windows, in WSL, in Claude Code and in the app container. It is also a decision for the whole shared stack. The owner wants to think about the base containers separately; deferred to deployment.

A probe on a throwaway realm (2026-12-08) confirmed that Keycloak 26.0.8 honours a per-realm `frontendUrl` alongside the fixed `KC_HOSTNAME`. The issuer and the authorization, token, JWKS and registration endpoints all followed the realm's URL, even when discovery was fetched over the old host. Other realms were unchanged.

## Decisions

### PersonalCommandCenter

- Traefik gets an added entrypoint `dndkc` on `:8180`, published `8180:8180`, with a router on that entrypoint sending every request to the Keycloak service. Port 80 and its routes stay as they are.
- `harness/keycloak/Dnd-realm.json` gets `attributes.frontendUrl = "http://localhost:8180"`. The running realm gets the same attribute through the admin API, because import skips a realm that already exists.
- The admin console and the other realms stay on `keycloak.pcc.localhost`.

### This app

- The `KeycloakOptions.Authority` default becomes `http://localhost:8180/realms/Dnd`. It is used for:
  - the browser's sign-in and logout redirects
  - token issuer validation (OIDC ID tokens, MCP bearer tokens)
  - the protected-resource metadata's `authorization_servers`
- A new optional setting, `Keycloak:BackchannelUrl` (env `Keycloak__BackchannelUrl`), for example `http://keycloak.pcc.localhost`.
  - When set, the app's own HTTP calls to Keycloak go to that origin instead of the Authority's origin. This covers discovery, JWKS, the code exchange and the startup discovery check, including the follow-up URLs Keycloak returns, which carry the frontend origin.
  - Path and query are kept. The request's Host becomes the backchannel host, so Traefik routes it.
  - Unset means no rewrite (`dotnet run` on the host reaches `localhost:8180` directly).
- docker-compose sets `Keycloak__BackchannelUrl=http://keycloak.pcc.localhost`. The `extra_hosts` mapping for `keycloak.pcc.localhost` stays.

### Tests

- The test realm (Testcontainers) gets a `frontendUrl` that differs from the container's mapped address. Tests prove that:
  - tokens carrying the frontend issuer are accepted with `BackchannelUrl` pointing at the container
  - without `BackchannelUrl`, the unreachable frontend origin fails as expected
- Existing auth tests keep passing.

### Docs

- `CLAUDE.md` and `README.md`: the Keycloak address is `http://localhost:8180/realms/Dnd`, and the app reaches it internally through `Keycloak__BackchannelUrl`. Drop the note that Claude Code can't use Keycloak.
- `.http`, insomnia: only if a request example names the Keycloak address.

## Consequences

- Everyone signs in again once, because the issuer changes. Personal keys are unaffected.
- The app and Keycloak are both on `localhost` (different ports), so the browser treats sign-in as same-site. Cookie names don't collide (`.Dnd.Auth.Kc` vs Keycloak's own).

## Done when

1. `claude mcp login dnd` completes, and a tool call (`search_dnd`) works through Claude Code with the Keycloak token.
2. Claude Desktop on Windows signs in the same way (owner-assisted).
3. Web sign-in, admin `/review`, and logout still work.
4. A personal key still works.

## Added during the live check: long-lived MCP sign-in

Claude Code doesn't ask for `offline_access`, so its refresh token was tied to the browser's Keycloak session. It lost its sign-in on website logout, after 30 minutes idle, and after 10 hours in all. The owner chose to make MCP sign-ins long-lived:

- In the `Dnd` realm, `offline_access` moved from the optional to the default client scopes, in `Dnd-realm.json` (PCC `d6bb09c`) and on the live realm. Clients registered from then on get an offline refresh token without asking. The access screen lists "Offline Access".
- Existing clients keep their scopes. The stale test registrations were deleted.
- An offline session ends after 30 days unused. It can be revoked in the Keycloak admin under the user's sessions or consents.

## Live verification (2026-12-08)

1. Claude Code: done. `claude mcp login --no-browser dnd` (sign-in through `localhost:8180`, driven by Playwright) succeeded. `claude -p` called `search_dnd` successfully, and the app log showed `tools/call` completing with `IsError = False`.
   - After the `offline_access` change: a fresh login, then the browser SSO session was ended. 5.5 minutes later the access token had expired; `claude mcp get dnd` showed Connected and `search_dnd` returned results, so the refresh worked through the offline session.
2. Claude Desktop on Windows: done; the owner confirmed it works.
3. Web: done. Sign-in through `localhost:8180` lands on `/review`, and logout through the `localhost:8180` end-session works. The Pcc and ControlCenter issuers are unchanged.
4. Personal key: done. A key created on `/mcp-access` listed all 20 tools. After revoking it, the same key got 401.

## Left to the builder

- The Traefik router and service naming.
- How the backchannel rewrite is wired: one `DelegatingHandler` shared by OIDC, JwtBearer and the discovery check is expected.
- The exact test shapes, within the Tests section above.
