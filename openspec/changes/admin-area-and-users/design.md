# Design: Admin area and user administration

## Context

See proposal.md for why. Today:

- `/admin/*` HTTP routes are guarded by `X-Admin-Api-Key` (`AdminApiKeyMiddleware`), not by the `dnd-admin` role. The
  Blazor UI runs on the server and already calls services directly (`Review.razor` injects `EntityReviewService`), so
  the admin pages call the same services, guarded by `AuthPolicies.Admin`. The HTTP routes stay for scripts.
- Identity is Keycloak (`Features/Auth`): `KeycloakOptions` (`Authority` = `http://localhost:8180/realms/Dnd`,
  `BackchannelUrl`, `ClientId` = `dnd-web`, `ClientSecret`), `KeycloakBackchannelHandler` (rewrites the public origin
  to the backchannel), `KeycloakDiscoveryCheck` (the only Keycloak HttpClient; registration pattern with
  `AddDndResilience`). The cookie `.Dnd.Auth.Kc` has one `OnValidatePrincipal` hook
  (`KeycloakSignIn.RejectLegacyCookieAsync`). No `RevalidatingServerAuthenticationStateProvider` exists.
- `Domain/User.cs` is `record User(long Id, string Username) { KeycloakSubject; Email }`; `UserRepository` only
  upserts/creates. The `eval` service user has no subject.
- `/mcp` (`McpAuthMiddleware`) resolves a personal key (DB lookup every request) or a Keycloak bearer token (JWT,
  self-contained, then `UpsertByKeycloakSubjectAsync`). A disabled Keycloak user's unexpired token still validates.
- Per-user data has mostly no FK to `Users`: Campaign, Hero (+HeroSnapshot), Note, CampaignLogEntry, ChatTurn,
  ChatNotes, Combat (+Combatant cascade), Bastion (+BastionHero, BastionTurn cascade). McpApiKey and
  BookReadingPosition cascade from User. `CampaignRepository.DeleteAsync` hand-cascades a campaign.
- Book actions: ingest-blocks / ingest-entities go through `IIngestionQueue` (`IngestionQueueWorker`), extraction
  through `IProgrammaticExtractionQueue`; the rest are synchronous service calls; page rendering is a job in the
  Python extractor with a status endpoint. No common job/progress tracking exists.
- `TimeProvider` is injected everywhere (`ClockGuardTests` forbids `DateTime.UtcNow`); FusionCache is the owner's
  cache of choice; xUnit v3 + AwesomeAssertions + NSubstitute; Testcontainers Postgres (`PostgresFixture`, Respawn) and
  Keycloak (`KeycloakFixture`, realm files under `DndMcpAICsharpFun.Tests/Fixtures/keycloak/`); no bUnit — UI logic
  lives in plain classes or static helpers that are unit-tested.

## Goals / Non-Goals

**Goals:** everything in the specs; disabling or deleting a user locks them out of web, open Blazor circuits and MCP
within a minute (immediately for requests served by the same app instance after the admin action).

**Non-Goals:** "view as user" (roadmap 0q); campaign members (0n); the eval tab (change 3); new HTTP routes (the admin
UI needs none); multi-instance cache coherence (single host).

## Approaches

Owner picked **A**.

- **A. Own small Keycloak admin client (chosen).** A typed client over Keycloak's admin REST API for the ~9 calls
  needed, with a client-credentials token of the `dnd-web` service account. Same pattern as the app's other clients,
  no new dependency, testable against the Keycloak Testcontainer.
- B. A NuGet admin SDK — large generated surface, lags Keycloak versions, ~5% of it used. Rejected.
- C. The signed-in admin's own token — every admin would need realm-management roles, and the purge job has no
  signed-in user. Rejected.

## Decisions

### Keycloak admin client

- `IKeycloakAdminClient` / `KeycloakAdminClient` in `Features/Auth/Admin/`. Base URL: the `Authority`'s origin +
  `/admin/realms/{realm}` (realm = last segment of `Authority`); token from `{Authority}/protocol/openid-connect/token`
  (`grant_type=client_credentials`, `dnd-web` + `ClientSecret`). Named HttpClient with `KeycloakBackchannelHandler`
  and `AddDndResilience`, like `KeycloakDiscoveryCheck`. The token is cached until 30 s before expiry.
- Methods: `CreateUserAsync(username, email) → keycloakId` (409 → `KeycloakConflictException`),
  `SetEnabledAsync(id, enabled)`, `LogoutAsync(id)`, `SendActionsEmailAsync(id, actions)` (`UPDATE_PASSWORD`),
  `ResetPasswordAsync(id, password, temporary: true)`, `AddRealmRoleAsync` / `RemoveRealmRoleAsync(id, role)`,
  `GetRealmRoleMemberIdsAsync(role)`, `DeleteUserAsync(id)` (404 = already gone = success).
- Errors become `KeycloakAdminException` with a readable message; the UI shows it in a toast.

### User status and access

- `User` gains `Status` (`UserStatus` enum Active/Disabled/Deleted, stored as string, default Active), `CreatedAt`,
  `LastSignInAt?`, `DeletedAt?`, `PurgeAfter?` (all `DateTimeOffset`). One migration; existing rows become Active.
- `UserRepository` gains: `ListAccountsAsync` (excludes rows without a subject), `GetAsync(id)`,
  `CreateLinkedAsync(subject, username, email)`, `SetStatusAsync(id, status, deletedAt, purgeAfter)`,
  `ListPurgeDueAsync(now)`, `GetStatusAsync(id)`; `UpsertByKeycloakSubjectAsync` sets `LastSignInAt` and returns a
  result that says when the existing row is not Active (callers refuse it; it never re-creates a purged row's data).
- `UserStatusCache` (FusionCache, 1-minute duration, key per user id) answers "is user N active?". Every status change
  made by `UserAdminService` removes the entry, so the same instance sees the change at once.
- Enforcement points: (1) OIDC `OnTokenValidated` — refuse sign-in of a non-Active user; (2) cookie
  `OnValidatePrincipal` — compose with the legacy check, reject + sign out a non-Active user; (3) a
  `RevalidatingServerAuthenticationStateProvider` (1-minute interval) for open Blazor circuits; (4) `McpAuthMiddleware`
  — 401 after the key lookup or the bearer upsert when the user is not Active.
- The current admin's own id comes from `ClaimTypes.NameIdentifier`; self-protection lives in `UserAdminService`.

### User administration service

- `UserAdminService` (scoped) orchestrates Keycloak + DB + cache: `ListAsync` (local accounts + admin flag from the
  `dnd-admin` role members), `CreateAsync`, `DisableAsync`, `EnableAsync`, `SendPasswordResetAsync`,
  `SetTemporaryPasswordAsync`, `SetAdminAsync`, `DeleteAsync`, `RestoreAsync`. Order: revoking actions (disable,
  delete) write the local status and evict the cache first, then call Keycloak; a Keycloak failure leaves the account
  blocked in the app and returns "Keycloak not updated, try again" (re-running is idempotent). Granting actions
  (enable, restore) call Keycloak first; if Keycloak fails the local row is unchanged. Every mutating call re-checks
  that the acting admin is still Active. `CreateAsync`: Keycloak create → local linked row → actions email;
  an email failure returns a "created, email not sent" result instead of throwing.
- Purge date = `DeletedAt + 6 months` (calendar months, `AddMonths(6)`).

### Purge

- `UserPurgeService.PurgeAsync(userId)`: inside the execution strategy + one transaction, lock the user row
  (`SELECT ... FOR UPDATE`) and re-check Deleted with `PurgeAfter <= now`; delete the Keycloak account first (404 =
  already gone); then delete by user id: chat turns, chat notes, notes, campaign log entries, combatants via combats,
  combats, Bastions (turns/heroes cascade), hero snapshots, heroes, campaigns, then the user row (keys and reading
  positions cascade). Any failure rolls the local deletes back; the next daily pass retries. A test enumerates every entity type with a `UserId` property in the EF model
  and fails if the purge does not cover it, so a future per-user table cannot be forgotten.
- `UserPurgeWorker` (`BackgroundService`, `PeriodicTimer(24 h, TimeProvider)`, first run after a startup delay) purges
  every `ListPurgeDueAsync(now)` user; one failure is logged and the loop continues.

### Admin pages

- Routes `/admin` (→ `/admin/users`), `/admin/users`, `/admin/library`, `/admin/review`, `/admin/maintenance`, each
  `[Authorize(Policy = AuthPolicies.Admin)]`, interactive server render mode. A shared `AdminTabs` component renders
  `NavLink`s styled `.page-tabs` / `.page-tab` (each tab is a route, unlike `PageTabs` which uses callbacks).
- `Review.razor` moves to `@page "/admin/review"` inside the admin tabs; a tiny `/review` page redirects.
- `MainLayout`: the Review link becomes an "Admin" link to `/admin` (`Match` prefix so it stays active on sub-routes).
- Tables copy `.builds-table`; dialogs use the existing `.spell-backdrop` / `.spell-dialog`; confirmations use the
  inline `.clear-confirm` pattern; errors use `.toast--error`. Each tab body is a flex child with `min-height:0` and its
  own scroll (no page scroll).
- Decision logic that can be unit-tested (which buttons a row offers, guard messages, purge-date text) lives in plain
  classes / static helpers, not in markup.

### Book job tracker

- `BookJobTracker` (singleton): `Start(bookId, BookAction) → job` (throws/returns false if a job already runs for the
  book), `Report(bookId, done, total, note)`, `Complete(bookId, summary)`, `Fail(bookId, error)`; `Snapshot()` and a
  `Changed` event the Books tab subscribes to (re-render via `InvokeAsync(StateHasChanged)`).
- Last outcome persists on `IngestionRecord`: `LastAction?` (string enum `BookAction`), `LastActionAt?`,
  `LastActionOk?`, `LastActionMessage?` — written on Complete/Fail through `IIngestionTracker`. One migration.
- `BookAdminService` (scoped) runs each per-book action: synchronous ones inside Start/Complete/Fail; queued ones
  (ingest text, re-embed, extract) Start the job, enqueue, and the queue workers call Complete/Fail when the item ends;
  render pages polls the extractor status every 2 s into `Report` until done. Register and delete call the existing
  services.
- `BookAction` enum: IngestText, ExtractEntities, ApplyOverrides, FillFields, ReembedEntities, SyncRelatedLore,
  RebuildRuleTables, RenderPages, Delete. Parsed once; no string switches in logic.

### Maintenance

- `MaintenanceService` (scoped) with one method per action, calling the existing services; a singleton gate allows one
  maintenance action at a time across all admins.

### PersonalCommandCenter

- `docker-compose.yml`: service `mailpit` (`axllent/mailpit`, SMTP 1025, UI 8025); `harness/traefik/dynamic.yml`:
  router `mailpit.pcc.localhost` → `http://mailpit:8025`.
- `harness/keycloak/Dnd-realm.json`: `dnd-web.serviceAccountsEnabled = true`; a `service-account-dnd-web` user with
  `clientRoles.realm-management = [manage-users, view-users, query-users]`; `smtpServer` (`host: mailpit`, `port: 1025`,
  `from: dnd@pcc.localhost`, `fromDisplayName: D&D Companion`); `resetPasswordAllowed: true`.
- The live realm already exists (import skips it), so a script `harness/keycloak/apply-dnd-admin.sh` applies the same
  three settings with `kcadm.sh` inside the Keycloak container. It is idempotent.
- Moving to Resend later = changing `smtpServer` only.

## Risks / Trade-offs

- [A Keycloak call and the DB write disagree] → revoking actions go local-first so a Keycloak outage can never leave
  a blocked user with access; re-running converges (enable / disable / role calls are idempotent). Create refuses a
  username that already exists in Keycloak with a conflict message; it never auto-links.
- [An open page of a disabled user] → a guard on every interactive page signs the user out when the one-minute
  revalidation flips the auth state, and the admin services re-check the acting user before any change.
- [Unexpired MCP access tokens of disabled users] → the per-request status check, not Keycloak, is the gate.
- [Purge misses a future per-user table] → the EF-model enumeration test.
- [The cache makes a disabled user's access last up to a minute on another instance] → single host; same-instance
  changes evict the entry immediately.
- [Long maintenance actions block a Blazor event handler] → they run as tasks; the button shows a spinner and the
  circuit stays responsive.

## Migration Plan

Deploy = PCC changes (`docker compose up -d mailpit proxy`, run the apply script once), then rebuild the app; EF
migrations run at startup. Rollback = git revert + rebuild; the new columns are additive.
