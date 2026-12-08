# Tasks

## 1. Realm and test fixture

- [x] 1.1 `Dnd-realm.json` committed in PersonalCommandCenter; test realm + `KeycloakFixture` here (verify: `KeycloakFixtureTests` pass — discovery loads, token carries MCP audience and `roles`)

## 2. Users and web sign-in

- [x] 2.1 Users keyed by Keycloak subject; fresh-start migration empties every user-owned table; `eval` seed; OIDC web sign-in with role mapping; local login, `PasswordHasher`, `IsAdmin` removed (verify: `KeycloakSignInTests`, `KeycloakUsersMigrationTests`, full suite green, build 0 warnings)

## 3. MCP bearer tokens

- [x] 3.1 `/mcp` key-then-token auth, 401 challenge with `resource_metadata`, metadata endpoint (verify: `McpBearerAuthTests` against real Keycloak — valid, no credentials, wrong issuer, wrong audience, expired, bad key + token, keys still work, metadata)

## 4. Config, compose, docs

- [x] 4.1 Startup discovery warning, fail-fast on empty client secret, compose `extra_hosts` + secret env, `.http` + insomnia, `CLAUDE.md`/`README.md`/dev-flow (verify: `KeycloakDiscoveryCheckTests`; `pnpm lint:md` 0 errors; full gates)

## 5. Live verification

- [x] 5.1 Owner restarts Keycloak and creates an account; Playwright sign-in, admin role, logout on the rebuilt container (verify: screenshots)
- [x] 5.2 Claude Code (and Claude Desktop if available) sign in to `/mcp` through Keycloak and call a tool; result recorded in `design.md` (verify: tool result) — blocked by Claude Code's https rule for token endpoints; protocol path verified by a scripted client; personal keys stay the Claude Code route; recorded in `design.md`

## Workflow follow-up

- Commit to main (realm file committed in PersonalCommandCenter).
- `openspec archive keycloak-sign-in -y`; run `skill-optimizer`; update roadmap memory.
