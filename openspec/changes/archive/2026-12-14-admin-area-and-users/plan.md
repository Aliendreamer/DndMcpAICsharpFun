# Admin Area and Users Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or
> superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** An admin-only area in the companion UI to manage Keycloak accounts (create, disable, reset, admin role, soft
delete + 6-month purge) and to run book and maintenance operations without the admin API key.

**Architecture:** A small typed Keycloak admin client (service account on `dnd-web`) plus local user status in
Postgres, enforced at sign-in, cookie validation, Blazor circuit revalidation and `/mcp`. Admin Blazor pages call
scoped services directly. A singleton book job tracker gives live per-book state, with the last outcome stored on the
book row.

**Tech Stack:** .NET 11, ASP.NET Core + Blazor Server, EF Core/Npgsql, FusionCache, Keycloak 26 admin REST API,
xUnit v3 + AwesomeAssertions + NSubstitute, Testcontainers (Postgres, Keycloak), Playwright for live checks.

**Spec:** `openspec/changes/admin-area-and-users/` (proposal.md, design.md, specs/, tasks.md). design.md holds the
binding decisions (names, enforcement points, purge order, tracker shape).

## Global Constraints

- Work on `main`; commit each reviewed task. Messages end with a `Co-Authored-By:` trailer naming the model that wrote
  the commit. Stage files by name; never stage `Config/appsettings*.json`.
- **CRITICAL — Serena:** call `initial_instructions` first. All `.cs` / `.razor` reads and edits go through Serena
  (`find_symbol`, `replace_symbol_body`, `insert_after_symbol`, `create_text_file`, `replace_content` in LITERAL mode).
  Never edit or create `.cs`/`.razor` with sed, python, heredocs or Bash. `git rm` of whole files is fine. Check
  `git diff` of every touched file before committing.
- Never read `Config/appsettings*.json` or `.env*`.
- `dotnet build` / `dotnet test` / `dotnet ef` need `dangerouslyDisableSandbox: true`. xunit v3 on MTP: `dotnet test
  --project DndMcpAICsharpFun.Tests/DndMcpAICsharpFun.Tests.csproj` (filters: `-- --filter-class ...` or the repo's
  usual form — check the dev-flow skill). Docker is running (Postgres + Keycloak Testcontainers).
- Warnings are errors. `.editorconfig`: new `.cs` files end WITHOUT a trailing newline. Run
  `dotnet format --verify-no-changes --include <touched files>` before committing.
- No `DateTime.UtcNow`/`Now` in app code — inject `TimeProvider` (tests: `FakeTimeProvider`).
- No magic strings in logic: `UserStatus` and `BookAction` are enums, stored as strings (`HasConversion<string>()`).
- Caching uses FusionCache (`IFusionCache`), already referenced.
- Every new `Add*` DI extension is called in `Program.cs` AND in
  `DndMcpAICsharpFun.Tests/Di/FullContainerScopeValidationTests.BuildServiceCollection`.
- The final verify of each task runs the FULL test suite, not a filter.
- UI: no page scroll (tab bodies are flex children with `min-height:0` and their own `overflow:auto`); reuse existing
  CSS (`.btn`, `.btn--primary|--ghost|--danger`, `.card`, `.page-tabs`/`.page-tab`, `.builds-table` pattern,
  `.spell-backdrop`/`.spell-dialog`, `.clear-confirm`, `.toast`/`.toast--error`, `.spinner`, `.muted`, `.badge`).
- No new HTTP endpoints. If one is added anyway, `DndMcpAICsharpFun.http` and `dnd-mcp-api.insomnia.json` change in the
  same commit.

## Review Focus

- A disabled user with a still-valid MCP bearer token → 401 (Task 4).
- The MCP bearer path silently re-creating a purged user's row → upsert refuses non-Active; after purge a new sign-in
  creates a fresh Active row only if the Keycloak account still exists (it doesn't after purge) (Tasks 2, 4).
- Admin disables/deletes/un-admins themself → refused (Task 5).
- A per-user table added later and missed by the purge → EF-model coverage test (Task 6).
- Two book actions started at once on the same book (two admins, double click) → second refused (Task 8).

---

### Task 1: PersonalCommandCenter — Mailpit, service account, SMTP (controller)

Repo `/home/aliendreamer/projects/PersonalCommandCenter` (separate git repo, commit on its main).

- [ ] Add service `mailpit` (`axllent/mailpit:latest`, `restart: unless-stopped`, no published ports) to
  `docker-compose.yml`; add router + service `mailpit` (`Host(\`mailpit.pcc.localhost\`)`, entryPoint `web`,
  `http://mailpit:8025`) to `harness/traefik/dynamic.yml`.
- [ ] `harness/keycloak/Dnd-realm.json`: `dnd-web.serviceAccountsEnabled: true`; `users` gets
  `{"username":"service-account-dnd-web","enabled":true,"serviceAccountClientId":"dnd-web","clientRoles":{"realm-management":["manage-users","view-users","query-users"]}}`;
  `smtpServer: {"host":"mailpit","port":"1025","from":"dnd@pcc.localhost","fromDisplayName":"D&D Companion"}`;
  `resetPasswordAllowed: true`.
- [ ] `harness/keycloak/apply-dnd-admin.sh`: idempotent `kcadm.sh` run inside the keycloak container (bootstrap admin
  from the container env) that sets the same on the live `Dnd` realm.
- [ ] `docker compose up -d mailpit proxy`; run the script; verify the token + `/admin/realms/Dnd/users` call with the
  dnd-web secret from inside the app container's env (`Keycloak__ClientSecret`, never printed), and send a test mail
  (`POST /admin/realms/Dnd/testSMTPConnection` or kcadm) that shows in Mailpit.

### Task 2: User status model and repository

**Files:** `Domain/User.cs`, new `Domain/UserStatus.cs`, `Infrastructure/Persistence/AppDbContext.cs` (Users mapping),
`Migrations/<ts>_UserAccountStatus.cs`, `Features/Auth/UserRepository.cs`, tests in
`DndMcpAICsharpFun.Tests/Persistence/UserRepositoryAccountTests.cs` and a migration replay test (pattern
`RemoveEntitiesExtractingMigrationTests`, previous migration = latest in `Migrations/`).

**Interfaces — Produces:**

- `enum UserStatus { Active, Disabled, Deleted }`
- `User` gains `UserStatus Status = Active`, `DateTimeOffset CreatedAt`, `DateTimeOffset? LastSignInAt`,
  `DateTimeOffset? DeletedAt`, `DateTimeOffset? PurgeAfter` (init props).
- `UserRepository(IDbContextFactory<AppDbContext>, TimeProvider)`:
  `Task<IReadOnlyList<User>> ListAccountsAsync(CancellationToken)` (subject not null, ordered by username);
  `Task<User?> GetAsync(long id, CancellationToken)`;
  `Task<User?> FindBySubjectAsync(string subject, CancellationToken)`;
  `Task<long> CreateLinkedAsync(string subject, string username, string? email, CancellationToken)`;
  `Task SetStatusAsync(long id, UserStatus status, DateTimeOffset? deletedAt, DateTimeOffset? purgeAfter, CancellationToken)`;
  `Task<UserStatus?> GetStatusAsync(long id, CancellationToken)`;
  `Task<IReadOnlyList<User>> ListPurgeDueAsync(DateTimeOffset now, CancellationToken)` (Deleted and PurgeAfter <= now);
  `Task<UpsertResult> UpsertByKeycloakSubjectAsync(string subject, string username, string? email, CancellationToken)`
  where `record UpsertResult(long UserId, UserStatus Status)`; it sets `LastSignInAt = now` and never changes Status.
  Update its callers (`KeycloakSignIn`, `McpAuthMiddleware`) to use `.UserId` for now (enforcement comes in Task 4).

- [ ] Write failing tests: `CreateLinked_then_list_shows_active_account`, `List_excludes_eval_service_user`,
  `SetStatus_deleted_sets_dates_and_ListPurgeDue_returns_only_due`, `Upsert_sets_last_sign_in_and_keeps_status`,
  `Upsert_of_disabled_user_returns_disabled_status`; migration test `existing_users_become_active`.
- [ ] Run → FAIL. Implement + `dotnet ef migrations add UserAccountStatus` (Status string, default `'Active'`,
  CreatedAt default `now()` for existing rows). Run → PASS. Full suite. Commit
  `feat(auth): user account status (active/disabled/deleted) with purge date`.

### Task 3: Keycloak admin client

**Files:** new `Features/Auth/Admin/IKeycloakAdminClient.cs`, `KeycloakAdminClient.cs`, `KeycloakAdminException.cs`,
registration in `Extensions/AuthExtensions.cs` (named client `KeycloakAdminClient.ClientName`, primary handler
`KeycloakBackchannelHandler.CreateOrNull(opts) ?? new HttpClientHandler()`, `.AddDndResilience(TimeSpan.FromSeconds(15))`),
test realm `DndMcpAICsharpFun.Tests/Fixtures/keycloak/Dnd-test-realm.json` (dnd-web gets
`serviceAccountsEnabled: true` + service-account user with realm-management `manage-users`, `view-users`,
`query-users`; the test dnd-web secret must be known to the fixture — expose it as a `KeycloakFixture` constant),
tests `DndMcpAICsharpFun.Tests/Auth/KeycloakAdminClientTests.cs` (`[Collection("keycloak")]`).

**Interfaces — Produces:**

```csharp
public interface IKeycloakAdminClient
{
    Task<string> CreateUserAsync(string username, string email, CancellationToken ct);      // returns Keycloak id
    Task<string?> FindUserIdByUsernameAsync(string username, CancellationToken ct);
    Task SetEnabledAsync(string userId, bool enabled, CancellationToken ct);
    Task LogoutAsync(string userId, CancellationToken ct);
    Task SendUpdatePasswordEmailAsync(string userId, CancellationToken ct);
    Task SetTemporaryPasswordAsync(string userId, string password, CancellationToken ct);
    Task AddRealmRoleAsync(string userId, string role, CancellationToken ct);
    Task RemoveRealmRoleAsync(string userId, string role, CancellationToken ct);
    Task<IReadOnlySet<string>> GetRealmRoleMemberIdsAsync(string role, CancellationToken ct);
    Task DeleteUserAsync(string userId, CancellationToken ct);                               // 404 = success
}
```

`KeycloakConflictException : KeycloakAdminException` for 409 on create. Token: client credentials, cached until 30 s
before `expires_in`. Admin base = Authority origin + `/admin/realms/` + realm (last Authority segment).

- [ ] Failing integration tests: `Create_find_and_delete_user`, `Create_duplicate_throws_conflict`,
  `Disable_then_enable_user`, `Add_and_remove_realm_role_changes_membership`, `Set_temporary_password_succeeds`,
  `Delete_missing_user_is_not_an_error`, `Send_update_password_email_without_smtp_throws_KeycloakAdminException`.
- [ ] Implement; PASS; full suite; commit `feat(auth): Keycloak admin client over the dnd-web service account`.

### Task 4: Access enforcement

**Files:** new `Features/Auth/UserStatusCache.cs` (`Task<bool> IsActiveAsync(long userId, CancellationToken)`,
`void Evict(long userId)`; FusionCache, 1 min), `Features/Auth/KeycloakSignIn.cs` (refuse non-Active at
`ToLocalPrincipalAsync` — fail the OIDC ticket), `Extensions/AuthExtensions.cs` (`OnValidatePrincipal` composes the
legacy check with the status check: reject + sign out), new
`CompanionUI/Auth/UserStatusRevalidatingStateProvider.cs` (`RevalidatingServerAuthenticationStateProvider`, interval
1 min, registered in `BlazorExtensions`), `Features/Mcp/McpAuthMiddleware.cs` (401 when the key's or bearer's user is
not Active).

- [ ] Failing tests: cookie validation rejects a Disabled user and keeps an Active one; revalidation provider returns
  false for Deleted; MCP personal key of a Disabled user → 401, active → passes; MCP bearer of a Disabled user → 401
  (extend `McpBearerAuthTests` harness); sign-in of a Disabled user is refused; `Evict` makes a status change visible
  at once.
- [ ] Implement; PASS; full suite; commit `feat(auth): refuse disabled and deleted users on web, circuits and MCP`.

### Task 5: UserAdminService

**Files:** new `Features/Auth/Admin/UserAdminService.cs`, `UserAccountView.cs`, `UserAdminResult.cs`,
`AddUserAdministration()` extension (Program + FullContainerScopeValidationTests), tests
`DndMcpAICsharpFun.Tests/Auth/UserAdminServiceTests.cs` (`[Collection("postgres")]`, NSubstitute
`IKeycloakAdminClient`, `FakeTimeProvider`).

**Interfaces — Produces:** `record UserAccountView(long Id, string Username, string? Email, bool IsAdmin, UserStatus
Status, DateTimeOffset? LastSignInAt, DateTimeOffset? PurgeAfter)`; `UserAdminService`:
`ListAsync`, `CreateAsync(username, email) → UserAdminResult` (Created / CreatedEmailFailed / Conflict),
`DisableAsync(id, actingUserId)`, `EnableAsync(id)`, `SendPasswordResetAsync(id)`,
`SetTemporaryPasswordAsync(id, password)`, `SetAdminAsync(id, bool isAdmin, actingUserId)`,
`DeleteAsync(id, actingUserId)`, `RestoreAsync(id)`. Guards return `UserAdminResult.Refused(message)` (self-disable,
self-delete, self-unadmin, restore of a non-Deleted, any action on a row without subject). Every status change calls
`UserStatusCache.Evict`. Keycloak first, then DB; Keycloak failure leaves the DB unchanged. Purge date =
`now.AddMonths(6)`. Create: if Keycloak returns Conflict but a local linked row does not exist and
`FindUserIdByUsernameAsync` finds it, return Conflict (do not auto-link).

- [ ] Failing tests for each action incl. `Delete_sets_purge_date_six_months_later` (2026-12-14 → 2027-06-14),
  `Admin_cannot_disable_self`, `Keycloak_failure_leaves_status_unchanged`, `Create_email_failure_still_creates`.
- [ ] Implement; PASS; full suite; commit `feat(auth): user administration service`.

### Task 6: Purge

**Files:** new `Features/Auth/Admin/UserPurgeService.cs`, `UserPurgeWorker.cs` (BackgroundService,
`PeriodicTimer(TimeSpan.FromHours(24), TimeProvider)`, ctor `TimeSpan? startDelay` for tests, default 5 min; per user
try/catch + log), registered in `AddUserAdministration`; tests
`DndMcpAICsharpFun.Tests/Auth/UserPurgeServiceTests.cs`.

- [ ] Failing tests: `Purge_removes_all_owned_rows_and_keycloak_account` (seed campaign with hero, snapshot, note, log
  entry, chat turn, combat + combatant, Bastion with turn, chat notes, campaign-less practice hero, MCP key, reading
  position for user A and the same for user B; purge A; B untouched); `Purge_covers_every_entity_with_UserId`
  (reflect over `AppDbContext.Model.GetEntityTypes()` for a `UserId` property; each must be in the service's covered
  list, exposed as `UserPurgeService.CoveredEntityTypes`); `Worker_purges_only_due_users` (FakeTimeProvider);
  `One_failure_does_not_stop_the_others`.
- [ ] Implement (execution strategy + transaction, delete order per design.md); PASS; full suite; commit
  `feat(auth): purge soft-deleted users after six months`.

### Task 7: Admin shell + Users tab

**Files:** new `CompanionUI/Pages/Admin/AdminTabs.razor`, `AdminHome.razor` (`/admin` → navigate to `/admin/users`),
`AdminUsers.razor` (`/admin/users`), `UsersTabModel.cs` (static/plain helpers: which actions a row offers, status
text incl. purge date `yyyy-MM-dd`, guard flags for the signed-in admin's own row);
`CompanionUI/Pages/Review/Review.razor` → `@page "/admin/review"` wrapped with `AdminTabs`; new
`CompanionUI/Pages/Review/ReviewRedirect.razor` (`/review` → `/admin/review`); `CompanionUI/Layout/MainLayout.razor`
(Review link → Admin link `/admin`, `Match="NavLinkMatch.Prefix"`); CSS additions in `wwwroot/app.css` only where
needed (`.admin-page`, `.admin-table`); tests `DndMcpAICsharpFun.Tests/Admin/UsersTabModelTests.cs` and update
`ReviewPageNavigationTests` if routes are asserted.

Users tab: table per the spec sketch; "New user" opens a dialog (username, email) → `CreateAsync`; row menu: Disable/
Enable, Send reset email, Set temporary password (dialog with a generated suggestion the admin can change; shown only
in the dialog), Make/Remove admin, Delete (inline confirm), Restore (Deleted rows). Results and errors as toasts. All
calls pass the signed-in admin's local id (`ClaimTypes.NameIdentifier`).

- [ ] Failing helper tests; implement; PASS; full suite; rebuild the app container and screenshot `/admin/users` and
  `/admin/review` (Playwright, signed in as `test`); commit `feat(admin): admin area with Users tab; Review moves in`.

### Task 8: Book job tracker

**Files:** new `Features/Admin/Books/BookAction.cs` (enum per design.md), `BookJobTracker.cs` (singleton; `bool
TryStart(int bookId, BookAction action)`, `Report(int bookId, int done, int total, string? note)`,
`Task CompleteAsync(int bookId, string summary, CancellationToken)`, `Task FailAsync(int bookId, string error,
CancellationToken)`, `IReadOnlyDictionary<int, BookJobState> Snapshot()`, `event Action? Changed`);
`Domain/IngestionRecord.cs` + mapping (`LastAction` string enum, `LastActionAt`, `LastActionOk`,
`LastActionMessage`), migration `BookLastAction`; `IIngestionTracker.RecordLastActionAsync(int id, BookAction,
bool ok, string message, CancellationToken)`; `IngestionQueueWorker` and `ProgrammaticExtractionQueue` call
`CompleteAsync`/`FailAsync` when an item ends (only if the tracker holds a job for that book; a job started by an HTTP
route still persists its outcome). Tests `DndMcpAICsharpFun.Tests/Admin/BookJobTrackerTests.cs`.

- [ ] Failing tests: `Second_start_for_same_book_is_refused`, `Complete_persists_last_action_and_clears_running`,
  `Fail_persists_error`, `Worker_failure_reports_fail`, `Changed_fires_on_start_report_and_end`.
- [ ] Implement; PASS; full suite; commit `feat(admin): book job tracker with persisted last outcome`.

### Task 9: Books tab

**Files:** new `Features/Admin/Books/BookAdminService.cs` (scoped; `ListAsync` → rows with name, key, pages, entities,
live/last state; `RunAsync(int bookId, BookAction action)`; `RegisterAsync(Stream pdf, string fileName, string
displayName, string? sourceKey)`; `DeleteAsync(int bookId)`; `RenderAllAsync()`; `CoverageAsync(int bookId)`),
`AddBookAdministration()` (Program + FullContainerScopeValidationTests), `CompanionUI/Pages/Admin/AdminBooks.razor`
(`/admin/library` — not `/admin/books`, which is an API route), `BooksTabModel.cs` (helpers: allowed actions per row — ExtractEntities only for programmatic slugs —,
delete-confirm match, state text); tests `DndMcpAICsharpFun.Tests/Admin/BookAdminServiceTests.cs`,
`BooksTabModelTests.cs`.

Mapping of actions to existing services (reuse what `BooksAdminEndpoints` calls; extract shared bits into the service
rather than duplicating handler logic): IngestText → `IIngestionQueue` IngestBlocks; ReembedEntities → IngestEntities;
ExtractEntities → `IProgrammaticExtractionQueue` (with force — the admin confirms re-extraction); ApplyOverrides →
`IOverridesApplier.ApplyAsync(reingest: true)`; FillFields → `EntityFieldFillService`; SyncRelatedLore → same as the
route; RebuildRuleTables → `StructuredFactProjector` via the route's logic; RenderPages → `IBookExtractorClient` start +
poll status every 2 s into `Report`; Delete → `IBookDeletionService`. Register → `BookRegistrationService` (then the same
quiet render start). Use `InputFile` for the PDF (raise the size limit to the existing registration limit).

- [ ] Failing service/model tests; implement; PASS; full suite; rebuild + screenshot `/admin/library`, run Render pages on
  one small book and watch progress; commit `feat(admin): Books tab`.

### Task 10: Maintenance tab

**Files:** new `Features/Admin/Maintenance/MaintenanceService.cs` (one method per action from the spec, calling
`IBm25CorpusStats.RebuildAsync`, `EntityDuplicateService.FindDuplicatesAsync`/`CompactAsync(apply)`,
`RetrievalBackfillService.BackfillAsync`, `CanonicalValidationService.ValidateAsync`,
`FivetoolsIngestionService.ImportAllAsync`, `RegistryReconcileService.ReconcileAsync`; a singleton `SemaphoreSlim(1)`
gate → `MaintenanceResult.Busy` when taken), `CompanionUI/Pages/Admin/AdminMaintenance.razor`
(`/admin/maintenance`); tests `DndMcpAICsharpFun.Tests/Admin/MaintenanceServiceTests.cs`.

- [ ] Failing tests: `Second_action_while_running_returns_busy`, `Result_text_for_each_action`,
  `Exception_becomes_error_result`. Implement; PASS; full suite; screenshot; commit `feat(admin): Maintenance tab`.

### Task 11: Docs and skills

- [ ] CLAUDE.md "Sign-in": accounts are created and managed in the app's Admin ▸ Users (Keycloak admin API via the
  dnd-web service account); mail goes to Mailpit `http://mailpit.pcc.localhost`; the live realm needs
  `apply-dnd-admin.sh` once. README admin section. `.claude/skills/book-ingestion` and `dev-flow`: the Admin ▸ Books tab
  is the normal way to run book actions; HTTP routes remain for scripts. `pnpm lint:md` 0 errors. Commit
  `docs: admin area and user administration`.

### Task 12: Live check (controller)

- [ ] Rebuild; Playwright flow from tasks.md 7.1; record results in tasks.md.
