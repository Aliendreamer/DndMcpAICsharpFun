# Keycloak Sign-in Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Replace the app's local username/password login with Keycloak (realm `Dnd`) for the web UI, and let `/mcp` accept Keycloak tokens next to the existing keys.

**Architecture:** ASP.NET's built-in OpenID Connect handler signs web users in and the existing cookie stays the session; a token-validated hook maps the Keycloak account to a local `Users` row (by `sub`). `McpAuthMiddleware` keeps the key check first and then authenticates a JWT bearer against the realm, challenging through the MCP SDK's protected-resource scheme.

**Tech Stack:** .NET 11, ASP.NET Core auth (`OpenIdConnect`, `JwtBearer` 11.0.0), ModelContextProtocol.AspNetCore 2.4.1 (`AddMcp`, `McpAuthenticationDefaults`), EF Core + Npgsql, xunit v3, Testcontainers (`Testcontainers.Keycloak` 4.17.0, Postgres), Keycloak 26.0.

**Spec:** `openspec/changes/keycloak-sign-in/` — `design.md` (approved), `proposal.md`, `specs/*/spec.md`.

## Global Constraints

- Realm `Dnd`; web client `dnd-web` (confidential, code flow, PKCE S256); realm role `dnd-admin`; realm-roles mapper → flat multivalued `roles` claim in ID token and access token.
- `Keycloak` options defaults: `Authority` = `http://keycloak.pcc.localhost/realms/Dnd`, `ClientId` = `dnd-web`, `McpAudience` = `http://localhost:5101/mcp`, `RequireHttpsMetadata` = `false`. `ClientSecret` only from env `Keycloak__ClientSecret`; empty → startup fails (like the admin key).
- Do NOT read or edit `Config/appsettings*.json` (git-crypt; sandbox-masked). Nothing new goes there.
- Local user principal: `NameIdentifier` = local user id (`long` as string) for the web; `mcp-user:{localId}` for MCP callers (same as personal keys).
- `/admin` and `/metrics` stay on `AdminApiKeyMiddleware`; only `/login` challenges OIDC; cookie stays the default authenticate + challenge scheme with `LoginPath = /login`.
- Eval user: username `eval`, `KeycloakSubject` null, seeded at startup if missing.
- Every HTTP route change updates `DndMcpAICsharpFun.http` AND `dnd-mcp-api.insomnia.json` in the same commit.
- All `.cs` reads/edits through Serena tools; do NOT edit `.cs` with sed/python/perl/Bash. Never `git stash`. `dotnet` runs with the sandbox disabled. Commit to `main`.
- Gates per task: `dotnet build` 0 warnings; the task's tests green; scoped `dotnet format DndMcpAICsharpFun.slnx --verify-no-changes --include <touched .cs>` rc 0. Re-run build/tests after any format fix.
- Test code passes `TestContext.Current.CancellationToken` to async calls; assertions use AwesomeAssertions.

## Review Focus

1. A Keycloak account whose `preferred_username` equals an existing local username (e.g. `eval`) → must not take over that row; matching is by `sub` only, `Username` is not unique-constrained against it (Task 2 test `Upsert_DifferentSubjectSameUsername_CreatesSeparateRow`).
2. A bearer token from the right realm but minted for `dnd-web` (no MCP audience) → 401 on `/mcp` (Task 3 test `WebClientToken_Rejected`).
3. Both a key header and a bearer token present → the key decides; a bad key is 401 even with a valid token (Task 3 test `BadKeyWithValidToken_Rejected`).
4. Signing in to the web with an account that has no roles → signed in, not admin, `/review` denied (Task 2 test `Principal_NoRolesClaim_NoRoleClaims`).
5. Old user data rows (campaigns/heroes/chats with a bare `UserId`) surviving the migration → the migration test asserts every user-owned table is empty (Task 2 test `FreshStartMigration_EmptiesUserOwnedTables`).

---

### Task 1: `Dnd` realm (PCC repo) + Keycloak test fixture

**Files:**
- Create: `/home/aliendreamer/projects/PersonalCommandCenter/harness/keycloak/Dnd-realm.json` (commit in that repo, on its current branch)
- Create: `DndMcpAICsharpFun.Tests/Fixtures/keycloak/Dnd-test-realm.json`
- Create: `DndMcpAICsharpFun.Tests/Infrastructure/KeycloakFixture.cs`
- Modify: `Directory.Packages.props` (add `Testcontainers.Keycloak` 4.17.0, `Microsoft.AspNetCore.Authentication.OpenIdConnect` 11.0.0, `Microsoft.AspNetCore.Authentication.JwtBearer` 11.0.0), `DndMcpAICsharpFun.Tests/DndMcpAICsharpFun.Tests.csproj` (Keycloak package; copy the realm fixture to output)

**Interfaces:**
- Produces: `KeycloakFixture : IAsyncLifetime` registered as xunit collection `"keycloak"`, with `string Authority` (realm URL as seen from the test process, e.g. `{base}/realms/Dnd`), `string OtherRealmAuthority`, and `Task<string> GetAccessTokenAsync(string clientId, string username, CancellationToken ct)` (password grant), `Task<string> GetShortLivedTokenAsync(CancellationToken ct)` (token valid ≤ 2 s). Constants on the fixture: `McpAudience = "http://localhost:5101/mcp"`, users `alice`/`bob` (alice has `dnd-admin`).

- [ ] **Step 1:** Write `Dnd-realm.json` (prod): realm `Dnd`, enabled, `registrationAllowed` false; client `dnd-web` (confidential, `standardFlowEnabled`, `pkce.code.challenge.method` = `S256`, `directAccessGrantsEnabled` false, redirect URIs `http://localhost:5101/signin-oidc`, post-logout `http://localhost:5101/signout-callback-oidc` and `http://localhost:5101/`, web origin `http://localhost:5101`, secret placeholder `CHANGE_ME_dnd_web_secret`); realm role `dnd-admin`; a default client scope `dnd-mcp-audience` with an audience mapper (`included.custom.audience` = `http://localhost:5101/mcp`, access token only) and a realm-roles mapper (`claim.name` = `roles`, multivalued, ID + access token); public client `dnd-mcp` (PKCE S256, redirect URIs `http://localhost/*`, `http://127.0.0.1/*`), plus the client-registration "Trusted Hosts" policy allowing `localhost`/`127.0.0.1` without host matching so MCP clients can register themselves. No users. Model it on `Pcc-realm.json` in the same folder.
- [ ] **Step 2:** Write `Dnd-test-realm.json` = Step 1 + test-only parts: `dnd-web` secret `test-secret`, a public test client `dnd-test` with `directAccessGrantsEnabled` true and the `dnd-mcp-audience` scope, a second test client `dnd-test-short` (same, attribute `access.token.lifespan` = `1`), users `alice` (password `alice`, role `dnd-admin`, email `alice@example.test`) and `bob` (password `bob`, no roles); and a second realm `Other` (client `dnd-test`, user `alice`) in a second file or import, for the wrong-issuer test.
- [ ] **Step 3:** Write `KeycloakFixture` with `KeycloakBuilder` (image `quay.io/keycloak/keycloak:26.0`), realm files mounted to `/opt/keycloak/data/import/` and `--import-realm`; smoke test `KeycloakFixtureTests.Discovery_And_PasswordToken_Work`: discovery document of `Dnd` loads, `GetAccessTokenAsync("dnd-test","alice")` returns a JWT whose `aud` contains `http://localhost:5101/mcp`, `iss` equals `Authority`, and `roles` contains `dnd-admin`.
- [ ] **Step 4:** Run `dotnet test --project DndMcpAICsharpFun.Tests --filter "FullyQualifiedName~KeycloakFixtureTests"` → PASS.
- [ ] **Step 5:** Validate the prod realm JSON parses (`python3 -m json.tool`) and commit it in PCC (`git -C /home/aliendreamer/projects/PersonalCommandCenter add harness/keycloak/Dnd-realm.json && git -C ... commit -m "keycloak: add Dnd realm for DndMcpAICsharpFun"`). Commit this repo's files to main. Do NOT restart Keycloak (the owner does).

### Task 2: Users by Keycloak subject + web sign-in, local login removed

**Files:**
- Modify: `Domain/User.cs`, `Features/Auth/UserRepository.cs`, `Infrastructure/Persistence/AppDbContext.cs`, `Features/Auth/AdminAuthorization.cs`, `Extensions/AuthExtensions.cs`, `Extensions/AppExtensions.cs`, `Program.cs` (only if wiring needs it), `Features/Admin/EvalAdminEndpoints.cs` (`RepositoryEvalUserResolver`)
- Create: `Features/Auth/KeycloakOptions.cs`, `Features/Auth/KeycloakSignIn.cs`, `Migrations/<timestamp>_KeycloakUsers.cs` (via `dotnet ef migrations add KeycloakUsers`)
- Delete: `CompanionUI/Pages/Login.razor`, `CompanionUI/Pages/Register.razor`, `Features/Auth/PasswordHasher.cs`, `DndMcpAICsharpFun.Tests/Auth/PasswordHasherTests.cs`, `DndMcpAICsharpFun.Tests/Persistence/UserIsAdminTests.cs`
- Modify tests: every test creating users (`UserRepository.CreateAsync(name, "hash")` callers and `new User(0, name, "hash")` callers — ~20 files; the new signatures make each one a compile error to fix), `DndMcpAICsharpFun.Tests/Auth/AdminAuthorizationTests.cs`, `UserRepositoryTests.cs`
- Test: `DndMcpAICsharpFun.Tests/Auth/KeycloakSignInTests.cs`, `DndMcpAICsharpFun.Tests/Persistence/KeycloakUsersMigrationTests.cs`

**Interfaces:**
- Produces:
  - `public sealed record User(long Id, string Username) { public string? KeycloakSubject { get; init; } public string? Email { get; init; } }` — `KeycloakSubject` unique index (nulls distinct).
  - `UserRepository.UpsertByKeycloakSubjectAsync(string subject, string username, string? email, CancellationToken ct) -> Task<long>` (create on first sight; refresh username/email after; match by subject only).
  - `UserRepository.CreateAsync(string username, CancellationToken ct = default) -> Task<long>` (no subject; used by the eval seed and tests). `ExistsAsync`/`FindByUsernameAsync` stay. `IsAdminAsync` removed.
  - `KeycloakOptions { Authority, ClientId, ClientSecret, McpAudience, RequireHttpsMetadata }` bound from section `Keycloak`, defaults per Global Constraints, `ValidateOnStart` requiring non-empty `ClientSecret`.
  - `public static class KeycloakSignIn { public const string RolesClaim = "roles"; public static async Task<ClaimsPrincipal> ToLocalPrincipalAsync(ClaimsPrincipal keycloak, UserRepository users, CancellationToken ct) }` — reads `sub`, `preferred_username`, `email`, `roles`; returns a cookie-scheme principal with `NameIdentifier` = local id, `Name` = username, one `ClaimTypes.Role` per role.
  - `AuthPolicies.Admin` = authenticated + role `dnd-admin`.
- Consumes: Task 1 constants only for naming.

- [ ] **Step 1: Write failing tests** in `KeycloakSignInTests` (Postgres collection):
  - `Principal_FirstSignIn_CreatesUserAndSetsLocalId` — principal with `sub=s1, preferred_username=alice, email=a@x, roles=[dnd-admin]` → returned `NameIdentifier` parses to a `Users` row with `KeycloakSubject == "s1"`; `IsInRole("dnd-admin")` true.
  - `Principal_SecondSignIn_ReusesRowAndUpdatesEmail` — same `sub`, email `b@x` → same id, row email `b@x`, row count 1.
  - `Upsert_DifferentSubjectSameUsername_CreatesSeparateRow` — seed `eval` via `CreateAsync("eval")`, sign in `sub=s2, preferred_username=eval` → new row id ≠ eval's id; eval row's `KeycloakSubject` still null.
  - `Principal_NoRolesClaim_NoRoleClaims` → no `ClaimTypes.Role` claims; `Admin` policy evaluation fails.
  - `Principal_MissingSub_Throws` → `InvalidOperationException` (sign-in rejected).
  - In `AdminAuthorizationTests`: policy succeeds with role `dnd-admin`, fails without.
- [ ] **Step 2: Write failing migration test** `KeycloakUsersMigrationTests.FreshStartMigration_EmptiesUserOwnedTables`: migrate the DB to the migration *before* `KeycloakUsers`, insert one user and one row in each user-owned table (`Campaigns`, `Heroes`, `HeroSnapshots`, `ChatTurns`, `ChatNotes`, `Notes`, `CampaignLogEntries`, `Combats`, `Combatants`, `McpApiKeys` — confirm the list against `Migrations/AppDbContextModelSnapshot.cs`: every table with a `UserId` column plus their children), migrate to latest → every one of those tables and `Users` is empty; non-user tables (`IngestionRecords`, `Bm25*`, `StructuredTables*`, `ChoiceSetRows`) keep their rows; columns `PasswordHash`/`IsAdmin` are gone.
- [ ] **Step 3: Run** the two test classes → FAIL (compile or assertion).
- [ ] **Step 4: Implement** the `User`/repository/`AppDbContext` changes and generate migration `KeycloakUsers`; in its `Up`, before the column changes: `migrationBuilder.Sql("TRUNCATE TABLE <the user-owned tables>, \"Users\" RESTART IDENTITY CASCADE;")`. `Down` re-adds the columns (data is not restored).
- [ ] **Step 5: Implement web sign-in** in `AddDndAuthentication(services, config)`: cookie (unchanged hardening; default scheme; `LoginPath=/login`, `LogoutPath=/logout`) + `AddOpenIdConnect` (`Authority`, `ClientId`, `ClientSecret`, `ResponseType = code`, `UsePkce = true`, `SaveTokens = false`, `GetClaimsFromUserInfoEndpoint = true`, `MapInboundClaims = false`, scopes `openid profile email`, `SignInScheme` = cookie, `RequireHttpsMetadata` from options); `Events.OnTokenValidated` replaces `context.Principal` with `KeycloakSignIn.ToLocalPrincipalAsync(...)`. `AdminAuthorizationHandler` becomes a role check (or replace the requirement by `RequireRole("dnd-admin")`). In `MapDndEndpoints`: `GET /login` → `Results.Challenge(new() { RedirectUri = returnUrl ?? "/" }, ["OpenIdConnect"])` (only local `returnUrl` accepted); `GET /logout` → sign out cookie + OIDC (`Results.SignOut(..., [cookie, "OpenIdConnect"])`, post-logout redirect `/`). Both keep `RequireRateLimiting("global")`.
- [ ] **Step 6: Seed + eval:** `InitializeDatabaseAsync` drops the `Seed:TestUser` logic and creates `eval` via `CreateAsync("eval")` if `ExistsAsync("eval")` is false. `RepositoryEvalUserResolver` resolves `eval`. Update the eval resolver test to `eval`.
- [ ] **Step 7: Delete** `Login.razor`, `Register.razor`, `PasswordHasher` and their tests; fix every test that created users (use `CreateAsync(name)` / `new User(0, name)`; give subject-based tests distinct subjects). `RedirectToLogin.razor` keeps navigating to `/login` with `forceLoad: true`.
- [ ] **Step 8: Verify:** `dotnet build` 0 warnings; `dotnet test --project DndMcpAICsharpFun.Tests` full suite green (Docker up); scoped format rc 0.
- [ ] **Step 9:** Update `DndMcpAICsharpFun.http` + `dnd-mcp-api.insomnia.json` (`GET /login`, `GET /logout` now Keycloak redirects; note `/signin-oidc` and `/signout-callback-oidc` are handler callbacks). Commit to main.

### Task 3: `/mcp` accepts Keycloak bearer tokens

**Files:**
- Modify: `Extensions/AuthExtensions.cs` (add `AddJwtBearer` + `.AddMcp(...)`), `Features/Mcp/McpAuthMiddleware.cs`, `Program.cs` (map nothing new unless the SDK needs `MapMcp` metadata wiring)
- Test: `DndMcpAICsharpFun.Tests/Mcp/McpBearerAuthTests.cs` (collections `"postgres"` + `"keycloak"`), keep `McpAuthMiddlewareTests` green

**Interfaces:**
- Consumes: `KeycloakOptions`, `UserRepository.UpsertByKeycloakSubjectAsync`, `KeycloakFixture` (Task 1), `McpCallerInfo`/`McpCallerKind` (existing).
- Produces: scheme names `JwtBearerDefaults.AuthenticationScheme` ("Bearer") with `Authority` = `KeycloakOptions.Authority`, `Audience` = `KeycloakOptions.McpAudience`, `MapInboundClaims = false`, `ValidateIssuer/Audience/Lifetime = true`; `McpAuthenticationDefaults.AuthenticationScheme` with `ResourceMetadata = { Resource = new Uri(McpAudience), AuthorizationServers = [new Uri(Authority)] }`.

- [ ] **Step 1: Write failing tests** in `McpBearerAuthTests` (TestServer host built like `McpAuthMiddlewareTests`, but with real `AddDndAuthentication`-equivalent bearer + MCP schemes pointed at `KeycloakFixture.Authority`, `ClockSkew = TimeSpan.Zero`):
  - `ValidToken_ActsAsLocalUser` — alice token (`dnd-test`) → 200 from a probe endpoint that echoes `McpCallerInfo`; `Kind == User`, `UserId` == the row with alice's `sub`; principal `NameIdentifier == $"mcp-user:{id}"`.
  - `NoCredentials_401WithResourceMetadata` → 401, `WWW-Authenticate` contains `resource_metadata="` and `/.well-known/oauth-protected-resource`.
  - `WrongIssuer_Rejected` — token from realm `Other` → 401.
  - `WebClientToken_Rejected` — a token without the MCP audience (e.g. from a realm client without `dnd-mcp-audience`; add one to the test realm if Task 1 did not) → 401.
  - `ExpiredToken_Rejected` — `GetShortLivedTokenAsync`, wait 3 s → 401.
  - `BadKeyWithValidToken_Rejected` — header `X-Mcp-Api-Key: nope` + valid bearer → 401.
  - `PersonalKey_And_ServiceKey_StillWork` → as today.
  - `Metadata_NamesRealmAndResource` — `GET /.well-known/oauth-protected-resource` (no auth) → `resource == "http://localhost:5101/mcp"`, `authorization_servers` contains the realm URL.
- [ ] **Step 2: Run** → FAIL.
- [ ] **Step 3: Implement** in `McpAuthMiddleware.InvokeAsync`: if the key header is present → existing logic, unchanged. Else `await ctx.AuthenticateAsync(JwtBearerDefaults.AuthenticationScheme)`; on success read `sub` (+ `preferred_username`, `email`), `UpsertByKeycloakSubjectAsync`, set `McpCallerInfo(McpCallerKind.User, id)` and `ctx.User = Principal($"mcp-user:{id}")`, call next. On failure/no token → `await ctx.ChallengeAsync(McpAuthenticationDefaults.AuthenticationScheme)` and return. Ensure the metadata route is reachable without auth (the `UseWhen("/mcp")` branch must not swallow `/.well-known/...`).
- [ ] **Step 4: Run** `McpBearerAuthTests` + `McpAuthMiddlewareTests` + `McpParityTests` → PASS; full build 0 warnings; scoped format.
- [ ] **Step 5:** `.http` + insomnia: `/mcp` with `Authorization: Bearer {{keycloakToken}}` example, a token request example against the realm (`dnd-mcp`/PKCE note), `GET /.well-known/oauth-protected-resource`. Commit to main.

### Task 4: Config, compose, startup check, docs

**Files:**
- Modify: `docker-compose.yml` (`extra_hosts: ["keycloak.pcc.localhost:host-gateway"]`, env `Keycloak__ClientSecret=${DND_KEYCLOAK_CLIENT_SECRET}`), `Extensions/AuthExtensions.cs` or a small hosted check `Features/Auth/KeycloakDiscoveryCheck.cs`, `CLAUDE.md`, `README.md`, `.claude/skills/dev-flow/SKILL.md` (one line: sign-in is Keycloak realm `Dnd`; tests need Docker for Keycloak too)
- Test: `DndMcpAICsharpFun.Tests/Auth/KeycloakDiscoveryCheckTests.cs`

**Interfaces:**
- Produces: `KeycloakDiscoveryCheck : IHostedService` — on start, GET `{Authority}/.well-known/openid-configuration` (3 s timeout, existing resilient `HttpClient` setup); on failure logs one Warning `"Keycloak realm {Authority} unreachable; web sign-in and MCP tokens will fail until it is up"` and never throws.

- [ ] **Step 1: Failing tests:** `Unreachable_LogsWarning_DoesNotThrow` (fake handler throwing/500; `FakeLogger` shows one Warning containing the authority); `Reachable_LogsNothing`. Startup-fails-fast test: building the host with empty `Keycloak:ClientSecret` throws `OptionsValidationException`.
- [ ] **Step 2:** Implement; register in `AddDndAuthentication`. Add the new `Add*` to `FullContainerScopeValidationTests.BuildServiceCollection` if it is a new extension (it should not be — reuse `AddDndAuthentication`).
- [ ] **Step 3:** compose changes; `CLAUDE.md` (Persistence: `eval` user instead of `test`; MCP access: Keycloak bearer next to keys; new "Sign-in" lines: realm `Dnd` in PCC, `DND_KEYCLOAK_CLIENT_SECRET` in `.env`), `README.md` setup section. Run `pnpm lint:md` → `0 error(s)`.
- [ ] **Step 4:** Full gates (build, full suite, scoped format). Commit to main.

### Task 5: Live verification (controller, owner-assisted)

- [ ] **Step 1:** Ask the owner to set `DND_KEYCLOAK_CLIENT_SECRET` in `.env` and the same value as `dnd-web`'s secret in Keycloak (or in `Dnd-realm.json` before import), restart PCC Keycloak, create their account (+ `dnd-admin`), then rebuild the app container.
- [ ] **Step 2:** Playwright: open `http://localhost:5101/` → lands on Keycloak `Dnd` login → sign in → back on the app as the user; `/review` loads for `dnd-admin` and is denied without it; `/logout` ends the session (opening `/` asks for login again).
- [ ] **Step 3:** MCP: with the owner, add the server in Claude Code (`claude mcp add --transport http dnd http://localhost:5101/mcp`), authenticate through the browser, call `search_dnd`; repeat in Claude Desktop if available. Record per client: registration route used (dynamic vs `dnd-mcp`), works yes/no. Put the result in `design.md` → "Spike result".
- [ ] **Step 4:** Personal key created on `/mcp-access` works on `/mcp`.
