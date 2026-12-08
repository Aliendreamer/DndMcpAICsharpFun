# Keycloak localhost issuer Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Move the `Dnd` realm's public address to `http://localhost:8180` so MCP clients can do Keycloak OAuth over plain http. The app reaches Keycloak internally through an optional backchannel URL.

**Architecture:** Keycloak's per-realm `frontendUrl` makes the issuer and every endpoint `http://localhost:8180/...`, and Traefik gets an added `:8180` entrypoint. In the app, a `DelegatingHandler` rewrites the app's own calls to the Authority's origin onto `Keycloak:BackchannelUrl`. It is used by OIDC, JwtBearer and the discovery check.

**Tech Stack:** ASP.NET Core 11 auth (OpenIdConnect, JwtBearer), Keycloak 26 Testcontainers, Traefik v3.2 file provider.

**Spec:** `openspec/changes/keycloak-localhost-issuer/design.md` + `specs/companion-user-auth/spec.md`

## Global Constraints

- Authority default: exactly `http://localhost:8180/realms/Dnd`. New option: `Keycloak:BackchannelUrl` (string?, default null; env `Keycloak__BackchannelUrl`). Compose value: `http://keycloak.pcc.localhost`.
- The rewrite applies only to requests whose scheme+host+port equals the Authority's origin. Path and query are kept. The Host header becomes the backchannel host. Anything else passes through untouched.
- Protected-resource metadata `authorization_servers` = `Keycloak:Authority`, never the backchannel.
- PersonalCommandCenter: additive only. Traefik port 80 routes, other realms and `KC_HOSTNAME` are unchanged.
- Serena for all `.cs` reads and edits. Never read `Config/appsettings*.json` or `.env`. Never `git stash`. Work on main. dotnet needs dangerouslyDisableSandbox.
- Commit trailer: `Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>`.

## Review Focus

1. Keycloak's discovery answer carries frontend (`localhost:8180`) URLs for JWKS and the token endpoint. The handler must rewrite those follow-up calls too, not only the first discovery fetch. Test: the JwtBearer validation path, end to end.
2. A request to a different host must not be rewritten (e.g. the Authority has a port and the backchannel has none, or a different realm path on the same origin still counts as the same origin).
3. Unset or blank `BackchannelUrl` means no handler effect. `dotnet run` on the host must keep working.
4. Browser-facing redirect URLs (authorize, end-session) keep the public origin. Only the server-to-server calls are rewritten.
5. Metadata must not leak the backchannel address.

---

### Task 1: Backchannel rewrite in the app

**Files:**

- Modify: `Features/Auth/KeycloakOptions.cs` (Authority default, `BackchannelUrl`)
- Create: `Features/Auth/KeycloakBackchannelHandler.cs`
- Modify: `Extensions/AuthExtensions.cs` (OIDC + JwtBearer `BackchannelHttpHandler` when set), `Features/Auth/KeycloakDiscoveryCheck.cs` (its HttpClient goes through the same rewrite)
- Modify: `docker-compose.yml` (`Keycloak__BackchannelUrl=http://keycloak.pcc.localhost`)
- Create: `DndMcpAICsharpFun.Tests/Fixtures/keycloak/DndFront-test-realm.json`: a copy of `Dnd-test-realm.json` with `"realm": "DndFront"` and `"attributes": { "frontendUrl": "http://localhost:59999" }` (a closed port). Import it in `KeycloakFixture`, and add `FrontRealmPublicAuthority => "http://localhost:59999/realms/DndFront"` and `FrontRealmAuthority => $"{BaseAddress}/realms/DndFront"`.
- Tests: `DndMcpAICsharpFun.Tests/Features/Auth/KeycloakBackchannelHandlerTests.cs` (unit) and new cases in `DndMcpAICsharpFun.Tests/Mcp/McpBearerAuthTests.cs`

**Interfaces:**

- Produces: `public sealed class KeycloakBackchannelHandler(Uri publicOrigin, Uri backchannelOrigin) : DelegatingHandler`, plus `static HttpMessageHandler? KeycloakBackchannelHandler.CreateOrNull(KeycloakOptions o)`. It returns null when `BackchannelUrl` is null or blank, else a handler wrapping `new HttpClientHandler()`.

- [ ] **Step 1: Unit tests (fail first).** All in `KeycloakBackchannelHandlerTests`:
  - `Rewrites_SameOrigin_KeepsPathAndQuery`: `http://localhost:8180/realms/Dnd/protocol/openid-connect/certs?x=1` → `http://keycloak.pcc.localhost/realms/Dnd/protocol/openid-connect/certs?x=1`, and the Host header is `keycloak.pcc.localhost`.
  - `PassesThrough_OtherOrigin`: `http://localhost:5101/x` and `http://localhost:8181/realms/Dnd` are unchanged.
  - `CreateOrNull_ReturnsNull_WhenBackchannelBlank`.
  - Use a capturing inner handler.
- [ ] **Step 2: Integration tests (fail first).** In `McpBearerAuthTests`, the factory is configured with `Keycloak:Authority = kc.FrontRealmPublicAuthority`:
  - `Bearer_PublicIssuerViaBackchannel_Accepted`: `Keycloak:BackchannelUrl = kc.BaseAddress`; a token from `dnd-test`/admin user in realm `DndFront` (fetched through the container address; its `iss` is the localhost:59999 URL) → `/mcp` `tools/list` 200.
  - `Bearer_PublicIssuerWithoutBackchannel_Rejected`: no BackchannelUrl → 401.
  - `Metadata_AdvertisesPublicAuthority_NotBackchannel`: `authorization_servers` contains `kc.FrontRealmPublicAuthority` and not `kc.BaseAddress`.
  - Extend `KeycloakFixture.GetAccessTokenAsync` minimally (a realm parameter or a sibling method) to get the DndFront token.
- [ ] **Step 3: Implement.** The handler: compare `request.RequestUri` scheme/host/port with `publicOrigin`; on a match, build the new URI from the backchannel scheme/host/port with the same PathAndQuery, and set `request.Headers.Host = backchannel authority`. Wire `CreateOrNull` into OIDC `o.BackchannelHttpHandler`, JwtBearer `o.BackchannelHttpHandler` and the discovery check's client. Change the Authority default; the compose env line.
- [ ] **Step 4: Run** the new tests, then `KeycloakFixtureTests`, `McpBearerAuthTests`, the auth tests (`KeycloakSignInTests`, `KeycloakDiscoveryCheckTests`), then the full suite. `dotnet build` 0 warnings. `dotnet format --verify-no-changes --include <changed files>`.
- [ ] **Step 5: Commit** `feat(auth): Keycloak backchannel URL; Authority on localhost:8180`.

### Task 2: PersonalCommandCenter and live realm

**Files:** in `/home/aliendreamer/projects/PersonalCommandCenter`:

- `docker-compose.yml`: proxy `--entrypoints.dndkc.address=:8180`, ports `'8180:8180'`
- `harness/traefik/dynamic.yml`: a router `keycloak-dnd` with `entryPoints: ['dndkc']`, `rule: 'PathPrefix(`/`)'`, `service: keycloak`
- `harness/keycloak/Dnd-realm.json`: `attributes.frontendUrl = "http://localhost:8180"`

- [ ] **Step 1:** Edit the three files. Recreate the proxy: `docker compose up -d proxy`. Set the live realm attribute through the admin API: master `admin`/`admin` via admin-cli; GET realm `Dnd`, set `attributes.frontendUrl`, PUT.
- [ ] **Step 2: Verify.**
  - `curl http://localhost:8180/realms/Dnd/.well-known/openid-configuration` shows issuer `http://localhost:8180/realms/Dnd`.
  - `curl http://keycloak.pcc.localhost/realms/Pcc/.well-known/openid-configuration` (and `ControlCenter`) still shows the `keycloak.pcc.localhost` issuer.
  - `curl http://keycloak.pcc.localhost/admin/` still answers.
- [ ] **Step 3: Commit** in PersonalCommandCenter, staging by explicit path: `feat(keycloak): Dnd realm on localhost:8180 for MCP clients`.

### Task 3: Docs and live check

- [ ] **Step 1:** `CLAUDE.md`:
  - The Sign-in section gets the address `http://localhost:8180/realms/Dnd` and `Keycloak__BackchannelUrl` for the container.
  - The MCP section drops the "Claude Code can't use the Keycloak route yet" sentence.

  Also update `README.md` where it names the realm address, and the dev-flow skill line 64 (the Claude Code https note becomes "Dnd realm on localhost:8180; app uses `Keycloak__BackchannelUrl`"). `pnpm lint:md:fix` then `pnpm lint:md` must show 0 errors. Commit.
- [ ] **Step 2: Live check** (controller, with Playwright):
  - `docker compose -f docker-compose.yml up -d --build app`
  - web sign-in `test`/`test`, `/review`, logout
  - personal key `tools/list`
  - `claude mcp login --no-browser dnd` in tmux plus the Playwright sign-in, then confirm the token works: `claude mcp get dnd` shows connected, and a `tools/call search_dnd` through a Claude Code non-interactive run (`claude -p`) or an equivalent check
  - Claude Desktop: owner-assisted

  Record the results in `design.md`; tick `tasks.md`; commit.
