# Proposal

## Why

The app runs its own username/password login, unlike the owner's other projects, which sign in only through their Keycloak. The owner wants one model everywhere: Keycloak owns accounts and roles, and both the web UI and MCP clients use that identity.

## What Changes

- **BREAKING:** the local login goes away: `/register`, the `/login` form, password hashes (`PasswordHasher`), the `IsAdmin` column and the `test` seed user are removed.
- Web sign-in and sign-out go through a new Keycloak realm `Dnd` (OpenID Connect, code + PKCE); the cookie stays as the session.
- **BREAKING (fresh start):** a migration deletes all existing users and, by cascade, their campaigns, heroes, chats, notes, combats and MCP keys. Each Keycloak account gets a local user row on first sign-in, keyed by the token's `sub`.
- Admin comes from the Keycloak realm role `dnd-admin`.
- `/mcp` also accepts Keycloak access tokens (`Authorization: Bearer`) minted for this MCP server, and serves `/.well-known/oauth-protected-resource` so MCP clients can find the sign-in. Personal `dndmcp_` keys, `/mcp-access` and the shared service key keep working.
- A seeded `eval` service user (no Keycloak subject, cannot sign in) replaces `test` for `/admin/eval/turn`.
- PersonalCommandCenter repo: new `harness/keycloak/Dnd-realm.json` (realm, `dnd-web` client, `dnd-admin` role, MCP audience mapper, MCP client setup chosen by a spike).

## Capabilities

### New Capabilities

(none — the behaviour lands in the existing auth capabilities below)

### Modified Capabilities

- `companion-user-auth`: registration and local login replaced by Keycloak sign-in; users keyed by Keycloak subject.
- `mcp-server`: `/mcp` accepts a Keycloak bearer token next to the keys and advertises protected-resource metadata.
- `security-hardening`: the `test` seed account becomes the non-loggable `eval` service user; password-verification tests give way to token-validation tests.
- `entity-verification-review`: admin access comes from the `dnd-admin` role instead of the `IsAdmin` flag.
- `companion-program-structure`: `AddDndAuthentication` registers OIDC and JWT bearer next to the cookie.

## Impact

- Code: `Extensions/AuthExtensions.cs`, `Extensions/AppExtensions.cs` (seed), `Features/Auth/*`, `Features/Mcp/McpAuthMiddleware.cs`, `Features/Admin/EvalAdminEndpoints.cs`, `Domain/User.cs`, `AppDbContext` + a new migration, `CompanionUI/Pages/Login.razor` and `Register.razor` (deleted).
- Packages: `Microsoft.AspNetCore.Authentication.OpenIdConnect`, `Microsoft.AspNetCore.Authentication.JwtBearer`, `Testcontainers.Keycloak` (tests).
- Config: new `Keycloak` section (git-crypt `Config/appsettings*.json` / env); compose `extra_hosts` for `keycloak.pcc.localhost`.
- HTTP contract: `/login`, `/logout`, OIDC callbacks, `/.well-known/oauth-protected-resource`, bearer on `/mcp` → `DndMcpAICsharpFun.http` + `dnd-mcp-api.insomnia.json`.
- Docs: `CLAUDE.md`, `README.md`.
- Other repo: PersonalCommandCenter `harness/keycloak/Dnd-realm.json`; Keycloak restart to import.
- Data: all existing users and their data are deleted (owner-approved fresh start).
