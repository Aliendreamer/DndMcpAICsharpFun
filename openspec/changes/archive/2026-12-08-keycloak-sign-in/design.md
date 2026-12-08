# Design — Keycloak sign-in (web + MCP)

## Context

Today the app owns its accounts: `/register` and `/login` (Blazor pages) write and check a `Users` row with a PBKDF2 `PasswordHash` and an `IsAdmin` flag, then sign in a cookie carrying `Name` + `NameIdentifier` (the local user id, a `long`). A `test`/`test` user is seeded at startup. `/mcp` is guarded by `McpAuthMiddleware`: the shared `Mcp:ApiKey` (service caller, six lookup tools; used by the chat's own loopback MCP client) or a personal `dndmcp_` key from `/mcp-access` (acts as its user, all 20 tools). Campaigns, heroes, chat turns, notes, combats and MCP keys all hang off the local user id (cascade delete).

The owner already runs Keycloak 26.0 (`start-dev`, Postgres-backed) in the PersonalCommandCenter (PCC) stack at `http://keycloak.pcc.localhost`, with realms imported from `PCC/harness/keycloak/*-realm.json`. PCC's own apps already sign in only through Keycloak.

## Intent

The owner wants this app to work like their other projects: **Keycloak is the only way to sign in, and owns accounts and roles.** The web UI and MCP clients use the same Keycloak identity. The local login flow goes away.

## Goals

- Web UI: sign-in and sign-out go through Keycloak (OpenID Connect, authorization code + PKCE). No local passwords anywhere.
- MCP: `/mcp` accepts a Keycloak access token (`Authorization: Bearer`), and advertises Keycloak as its authorization server per the MCP authorization spec, so MCP clients that support it can open a browser login.
- Personal `dndmcp_` keys and the `X-Mcp-Api-Key` header keep working next to Keycloak tokens; `/mcp-access` stays (reachable once signed in through Keycloak).
- Admin comes from a Keycloak role, not a database flag.
- One local user row per Keycloak account, created on first sign-in (web or MCP), so all existing per-user data keeps its shape.

## Non-goals

- Migrating existing local users or their data (owner: **fresh start**; old users, their data and their keys are deleted).
- A server-side session store (PCC needs one because its separate frontend cannot hold the login; this app renders on the server and talks to Keycloak directly).
- Running Keycloak from this repo's compose (it stays in the PCC stack).
- Step-up scopes, Client ID Metadata Documents, token exchange.

## Anti-goals

- Any page, API or MCP tool reachable without a Keycloak sign-in or a valid key.
- A local password, password hash or registration form surviving anywhere.
- An MCP token issued for another app being accepted (tokens must be minted for this MCP server).

## Approaches considered

1. **ASP.NET built-in OpenID Connect + JWT bearer (chosen).** Cookie stays as the web session; `AddOpenIdConnect` against the `Dnd` realm; a token-validated hook maps the Keycloak account to the local user. `/mcp` validates Keycloak JWTs with `AddJwtBearer` plus the MCP SDK's `AddMcp` scheme (serves `/.well-known/oauth-protected-resource`, answers 401 with `WWW-Authenticate: Bearer resource_metadata=...`). Least code, standard, fits a single server-rendered host.
2. Copy PCC's hand-written flow (own PKCE/callback endpoints, server-side session table, Keycloak client). Several times the code; solves a frontend problem this app does not have.
3. `Keycloak.AuthServices` community package. Wraps option 1 for a little role-mapping convenience; an extra dependency for little gain.

## Decisions

### Keycloak setup (PCC repo, `harness/keycloak/Dnd-realm.json`)

**In scope (owner):** this change adds `Dnd-realm.json` to the PersonalCommandCenter repo and commits it there; the owner restarts Keycloak to import it. The Testcontainers realm used by this repo's tests is a copy of that file (test client secret, no real users).

- New realm **`Dnd`**, separate from `Pcc` (owner: separate accounts are fine). Registration off; the owner creates accounts.
- Client **`dnd-web`**: confidential, standard flow, PKCE S256, redirect `http://localhost:5101/signin-oidc` (+ the container URL if different), post-logout redirect `http://localhost:5101/`.
- Realm role **`dnd-admin`**; a realm-roles protocol mapper adds a flat, multivalued `roles` claim to the ID token and access token.
- MCP clients: an **audience mapper** so tokens for MCP carry `aud` = the MCP resource URL (`http://localhost:5101/mcp`). How MCP clients get a client id (Keycloak anonymous dynamic client registration restricted to loopback redirects, or a pre-registered public client `dnd-mcp` with loopback redirects) is settled by the spike task below.

### Local user

- `Users`: add `KeycloakSubject` (unique, the token's `sub`) and `Email` (nullable); `Username` from `preferred_username`; drop `PasswordHash` and `IsAdmin`.
- Created on first sign-in (web or MCP) by `sub`; username/email refreshed on each sign-in.
- Fresh start: the migration deletes all existing users **and every user-owned table** (`TRUNCATE ... CASCADE`). Only `McpApiKeys` has a foreign key to `Users`; campaigns, heroes, chats, notes and combats hold a bare `UserId`, so a plain user delete would orphan them.
- The `test` seed user is removed. The eval runner (`/admin/eval/turn`, `IEvalUserResolver`) instead uses a seeded **`eval` service user** with no Keycloak subject, so it can never sign in.

### Web sign-in

- Cookie scheme stays the default (same hardening); OIDC is the challenge scheme. `/login` and `/logout` become minimal endpoints (challenge; sign out of cookie + OIDC end-session). `Login.razor`, `Register.razor`, `PasswordHasher` and their tests are deleted; `RedirectToLogin` keeps pointing at `/login`.
- On token validation: upsert the local user, then put the local id in `NameIdentifier` (so every existing `NameIdentifier` reader — chat, rate limiter, repositories — is unchanged) and the ID token's `roles` claim in `ClaimTypes.Role`.
- `Admin` policy = authenticated + role `dnd-admin`. **Change:** today admin is re-read from the database on every check, so revoking is immediate; with roles in the cookie, removing the role takes effect on the next sign-in. Accepted; cookie lifetime keeps that window bounded.
- Tokens are not saved in the cookie (the app calls no API on the user's behalf).

### MCP sign-in

- Order in `McpAuthMiddleware`: `X-Mcp-Api-Key` present → existing service/personal-key logic, unchanged. Else a valid Keycloak bearer token (issuer = `Dnd` realm, audience = MCP resource, signature via the realm's keys, lifetime) → upsert/find the local user by `sub` → `McpCallerKind.User`, same principal shape as a personal key so session binding is unchanged. Else 401 with the MCP challenge pointing at the protected-resource metadata, which lists the `Dnd` realm as authorization server.
- The shared `Mcp:ApiKey` stays, as internal plumbing for the chat's loopback MCP client.

### Configuration

- New `Keycloak` options with code defaults (`Authority` = `http://keycloak.pcc.localhost/realms/Dnd`, `ClientId` = `dnd-web`, `McpAudience` = `http://localhost:5101/mcp`, `RequireHttpsMetadata` = false). `ClientSecret` comes only from the environment (`Keycloak__ClientSecret`, compose reads `${DND_KEYCLOAK_CLIENT_SECRET}` from the owner's `.env`); startup fails fast when it is empty, like the admin key. (The git-crypt `Config/appsettings*.json` files are not readable in the dev sandbox, so nothing new goes there.)
- The container must reach Keycloak at the **same** issuer URL the browser uses (`http://keycloak.pcc.localhost/realms/Dnd`), or issuer validation fails; compose gets whatever host mapping makes that resolve to Traefik.

### Endpoints and docs

- `/login`, `/logout`, `/signin-oidc`, `/signout-callback-oidc`, `/.well-known/oauth-protected-resource` and the new `/mcp` bearer option go into `DndMcpAICsharpFun.http` and `dnd-mcp-api.insomnia.json`. `CLAUDE.md` (MCP access + persistence sections) and `README.md` describe the Keycloak setup.

## Testing

- Real Keycloak in Testcontainers (`Testcontainers.Keycloak`, same 4.17.0 line) importing a test copy of the realm.
- Integration: an MCP request with a Keycloak token is accepted and acts as the right local user; wrong audience, wrong issuer, and expired tokens get 401; no credentials gets 401 with `resource_metadata`; personal keys and the service key still work; the metadata document names the `Dnd` realm.
- Web: the token-validated hook creates the user on first sign-in and reuses it after; roles map to `ClaimTypes.Role`; `Admin` policy follows `dnd-admin`. A full browser sign-in is checked live with Playwright against the PCC Keycloak.
- Removed: `PasswordHasherTests`, login/register tests, `UserIsAdminTests`; repository tests move to subject-based users.

## MCP client check (live, last task)

The app must serve the protected-resource metadata before any MCP client can try the login, so the check runs at the end: the realm enables both client-id routes (anonymous dynamic registration limited to loopback hosts, and a pre-registered public `dnd-mcp` client), then Claude Code (and Claude Desktop if available) sign in and call a tool against the real PCC Keycloak. The result is recorded here; the unused route may be removed from the realm afterwards. If no client manages it, web sign-in and bearer support still ship and MCP clients keep using personal keys.

### Result (2026-12-07)

- Web: sign-in through the `Dnd` realm, `/review` for `dnd-admin`, non-admin sent home (Review link hidden), `/logout` ends the Keycloak session (Keycloak asks "Do you want to log out?" because no `id_token_hint` is sent — `SaveTokens` stays off by design).
- Scripted MCP client (anonymous dynamic registration, auth code + PKCE, `resource` parameter): token with audience `http://localhost:5101/mcp`, `tools/list` 200 with 20 tools; tampered token 401 with `resource_metadata`. Personal key: 20 tools, `search_dnd` returns results.
- Bug found and fixed (`1e1e95ee`, PCC `e18df83`): a dynamically registered client asking for `offline_access` was refused ("Offline tokens not allowed") — `default-roles-dnd` lacked the `offline_access` composite (the `defaultRole` block alone is ignored on import) and the `offline_access` client scope had no scope mapping, which full-scope-disabled clients need.
- Claude Code 2.1.337 (`claude mcp login --no-browser dnd`): registered itself through anonymous dynamic registration (no `offline_access`, no consent screen), the browser sign-in and loopback callback worked, then it refused the token exchange: "Refusing to send credentials to non-https token endpoint … (localhost / 127.0.0.1 / ::1 are exempt)". `keycloak.pcc.localhost` is not exempt. Claude Desktop not tried.
- Outcome: web sign-in and bearer support ship; Claude Code keeps using personal keys. Both client-id routes stay in the realm until an MCP client can complete the flow. Follow-up (owner-agreed): serve the `Dnd` realm over https — an added Traefik `:443` entrypoint with an mkcert certificate and the realm's own Frontend URL, so other PCC realms and apps stay on http; first confirm Keycloak 26.0.8 honours a per-realm Frontend URL alongside the fixed `KC_HOSTNAME`.

## Risks

- [Issuer mismatch between browser and container] → one issuer URL everywhere; a startup check that fetches the realm's discovery document and logs clearly when it fails.
- [Keycloak down → nobody can sign in] → accepted (same as PCC); MCP personal keys still work.
- [Destructive migration] → it only deletes users and their data, which the owner chose; it runs once.
- [Role removal not immediate] → bounded by cookie lifetime; accepted.

## Settled after the builder check (designer's calls)

- **`/mcp` auth stays in `McpAuthMiddleware`.** Order: `X-Mcp-Api-Key` header → existing logic, untouched. Otherwise the middleware calls `AuthenticateAsync` on the JWT bearer scheme; on success it resolves the local user by `sub` and sets the same principal shape as a personal key (`NameIdentifier` = `mcp-user:{localId}`, `McpCallerKind.User`), so the SDK's session binding works as today. A key and a token of the same user share an identity, which is intended. On failure it calls `ChallengeAsync` on the MCP SDK scheme (401 + `resource_metadata`). `/mcp` does not move to `RequireAuthorization`.
- **Default schemes:** cookie stays the default authenticate *and* challenge scheme (`LoginPath = /login`); only the `/login` endpoint challenges OIDC. Other routes keep their current behaviour: `/admin` and `/metrics` stay on `AdminApiKeyMiddleware` (key only, no cookie or Keycloak), `/mcp` as above. No API route starts answering with a Keycloak redirect.
- **`eval` user:** inserted by the startup seed (where `test` is seeded today) if missing; `KeycloakSubject` null; `IEvalUserResolver` looks it up by username `eval`. `KeycloakSubject` has a unique index with nulls distinct (Postgres default). The migration only deletes the old users; the seed adds `eval` on the next start. `Tools/ModelEval` calls `/admin/eval/turn` with the admin key and never signs in, so it is unaffected. Tests that created `test`-style users create subject-based users through the repository.
- **Audience and resource URL:** one config value, `Keycloak:McpAudience` (default `http://localhost:5101/mcp`, the URL the app is published on in compose). The metadata document's `resource` comes from that same config value, never from the request host, so it always equals the audience Keycloak mints. Exact match.
- **Admin:** only `AdminAuthorizationHandler` and `UserRepository.IsAdminAsync` read `IsAdmin` (checked). The handler is replaced by a role check; `IsAdminAsync` and the column go. `/admin` API key auth is separate and unchanged, so the role change affects only the web UI's `Admin` policy.
- **MCP token support ships whatever the spike finds.** Bearer validation and the metadata endpoint are standard and covered by integration tests; the spike only decides the realm's MCP client setup (dynamic registration vs pre-registered `dnd-mcp`) and documents which clients work.
- **Keycloak down at startup:** the app still starts; the discovery check only logs a warning. OIDC and JWT metadata are fetched lazily, so web sign-in and MCP tokens fail until Keycloak is back, while personal keys keep working.
- **Cookies on `http://localhost`:** browsers treat `localhost` as a secure context, so the existing `Secure` cookie, and the OIDC correlation/nonce cookies (SameSite=None; Secure), work over plain HTTP there, as the current login cookie already does. No Development relaxation; the live Playwright sign-in confirms it.
- **Container → Keycloak:** compose maps `keycloak.pcc.localhost` to the host gateway (Traefik on :80) via `extra_hosts`, so the container uses the same issuer URL as the browser.

## Left to the builder

Cookie lifetime value, exact claim-mapping code, how the startup discovery check is wired, test fixture layout, the compose host mapping mechanism.
