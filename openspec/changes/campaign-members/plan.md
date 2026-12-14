# Campaign members Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or
> superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Campaigns get members with roles (Owner, Co-DM, Player, Viewer), invites, public campaigns, note
visibility and archived campaigns, enforced by one `CampaignAccess` gate in the app and by Postgres row-level security
underneath, with the app connecting as the non-owner role `dnd_app`.

**Architecture:** An ambient `DbSessionContext` (AsyncLocal) carries the signed-in user, the admin flag and the mode;
an EF Core connection interceptor writes them into `app.user_id` / `app.is_admin` / `app.mode` on every connection open.
SQL policies on the campaign-scoped and user-private tables read those settings through a few `SECURITY DEFINER`
helper functions. A pure C# oracle (`CampaignPermissions`) states the permission matrix once; the policy suite checks
the SQL against it and the gate is built on it, so the two cannot drift. Operations that touch other users' rows
(delete campaign, leave/remove, accept an invite) are `SECURITY DEFINER` functions with their own caller checks;
background jobs use an explicit, logged system mode.

**Tech Stack:** .NET 11, EF Core + Npgsql, PostgreSQL 18 RLS, Blazor Server, xunit v3 + AwesomeAssertions +
NSubstitute + bUnit, Testcontainers `postgres:18-alpine` + Respawn.

**Spec:** `openspec/changes/campaign-members/design.md` (binding — "Decisions (owner)", "Decisions after the builder
check", "Controller's calls after the builder check" and its permission matrix), `proposal.md`,
`specs/campaign-members/spec.md` and the MODIFIED deltas under `specs/*/spec.md`.

## Global Constraints

- Code reads and edits go through Serena (call `initial_instructions` first); never edit `.cs`/`.razor` with
  sed/python/Bash; `replace_content` in literal mode, then check `git diff` of each touched file.
- Never read `Config/appsettings*.json` or `.env*`. New settings come from environment variables only.
- `dotnet` commands need `dangerouslyDisableSandbox: true` (git-crypt). Persistence tests need Docker running.
- Warnings are errors; package versions only in `Directory.Packages.props`; new `.cs` files end without a trailing
  newline (`.editorconfig`).
- No magic strings: `CampaignRole`, `MembershipStatus`, `NoteVisibility`, `DbSessionMode` are enums stored as strings
  (`HasConversion<string>()`) and parsed once at the data boundary. SQL literals (`'Owner'`, `'CoDm'`, `'system'`, …)
  exist only in migrations and in one C# constants class (`DbSessionSettings`).
- Inject `TimeProvider` (never `DateTime.Now`/`UtcNow`); `DateTime` values are `time.GetUtcNow().UtcDateTime`.
- Any cache uses FusionCache — but this change adds **no role cache** (the gate reads the role on each use).
- Every interactive page keeps `<SignedOutGuard />`; pages fit one screen, only inner lists scroll.
- Test code passes `TestContext.Current.CancellationToken` to every async call.
- Commit each reviewed task straight to `main`; stage files by name (never `git add -A`, never `.claude/loop.md`,
  `.claude/output-styles`, or anything under `Config/`); message ends with
  `Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>`.
- Gates per task: `dotnet build` (0 warnings); `dotnet test --project DndMcpAICsharpFun.Tests` (full, Docker) or
  `--filter-class "*Name*"` for one area while iterating; `dotnet format DndMcpAICsharpFun.slnx --verify-no-changes
  --include <touched files>`.
- No HTTP route is added or changed by this plan. If a task does add one, it updates `DndMcpAICsharpFun.http` and
  `dnd-mcp-api.insomnia.json` in the same commit.
- Rules that hold everywhere: archived ⇒ every write false (except a member leaving); admin (`dnd-admin`) ⇒ read every
  campaign, write nothing through that role; a hidden row reads as "not found"; the shared `Mcp:ApiKey` has no campaign
  access; the `eval` user is an ordinary user.

## Rulings made by this plan (where the spec left a choice)

| # | Ruling |
| --- | --- |
| R1 | Runtime role name is fixed `dnd_app` (the migration grants to it by name); `Postgres:AppUser` defaults to `dnd_app`, `Postgres:AppPassword` has no default and startup fails when it is empty. |
| R2 | Startup refuses to run when the runtime login equals the owner login, or `pg_roles` shows it `rolsuper` or `rolbypassrls`. |
| R3 | Test fixture: owner login = the container's `postgres` user (migrations, Respawn, `NewContext()` for arrange/assert); code under test (`TestDb`) connects as `dnd_app` through the interceptor. |
| R4 | "Party heroes" = heroes whose `UserId` is the campaign Owner's. Co-DM writes own heroes and party heroes, never another Player's hero. |
| R5 | Owner and Co-DM may update any Bastion row in the campaign (turns); only the Bastion's owner edits its plan, links or campaign — the gate enforces the plan/turn split (RLS cannot limit columns, same as the part-2 note). |
| R6 | Hidden log entries are readable only by Owner, Co-DM and admin; a Player adds only non-hidden `Roll` entries of their own; reveal/delete is Owner/Co-DM. |
| R7 | Accept/decline, leave/remove/role-change-to-Viewer and campaign delete run in `SECURITY DEFINER` SQL functions that check the caller themselves; there is no `UPDATE` policy on a member's own `CampaignMembers` row (prevents self-promotion). |
| R8 | Deleting a campaign returns other members' heroes (practice) and Bastions (unassigned); the Owner's heroes are deleted as today (added as a scenario in the change's spec). |
| R9 | The Invites list reads campaign name, owner username, role and public flag through `app_pending_invites()` — an invitee cannot select the `Campaigns` row before accepting. |
| R10 | Email match for invites: trimmed, case-insensitive, whole-string equality against `Users.Email` where `Status = Active` and `KeycloakSubject IS NOT NULL`; any miss (none, disabled, deleted, service account, self) returns the same `NoSuchAccount` result. |
| R11 | Public notice: while a campaign is public, members see a fixed line under its header; the Owner confirms a dialog when switching to public; the invite card warns when the campaign is public. |
| R12 | Play page `/campaigns/{id}/table`: Owner/Co-DM full; Player dice roller + log; Viewer log only. |
| R13 | Eval turns (`/admin/eval/turn`, `/admin/eval/tool`, `EvalRunWorker`) run as the resolved user via `RunAsUser`, not system mode. |
| R14 | System mode is used only by: `UserPurgeService`, the archived-campaign cleanup, admin delete of an archived campaign, and the MCP key lookup/touch (`McpApiKeyRepository.FindActiveByPlaintextAsync`, `TouchAsync`). |
| R15 | A member reads their own `CampaignMembers` row (needed to leave); Owner/Co-DM/admin read all rows; public watchers read none. |

## Review Focus

- **Ambient user not reaching the code** (MCP tool calls on a stateful session, Blazor event handlers, prerender):
  every campaign silently looks empty. Pinned by `McpCampaignAccessTests.Personal_key_sees_its_campaign_through_a_tool`
  (Task 9) and `DbSessionCircuitHandlerTests` (Task 1).
- **A pooled connection keeps the previous user's settings**: pinned by
  `DbSessionInterceptorTests.Reopened_pooled_connection_without_scope_has_no_user` (Task 1).
- **A background job without system mode silently changes zero rows** (purge reports success, heroes stay): pinned by
  `UserPurgeServiceTests.Purge_without_ambient_scope_still_removes_heroes_and_memberships` (Task 14).
- **Public watcher sees more than party/heroes/Bastions/Everyone notes** (member list, DMs notes, hidden log, combats):
  pinned by the `public watcher` rows of `RlsPolicyMatrixTests` (Task 5).
- **Leaving or removal leaves dangling rows or loses the player's hero** (combatant rows, other Bastions' links):
  pinned by `CampaignMemberServiceTests.Remove_returns_hero_and_cleans_combatants_and_links` (Task 10).

---

## Task 0: Modified Capabilities pass (done in the plan commit)

**Files:** `openspec/changes/campaign-members/specs/{session-prep,encounter-design,chat-edition,mcp-server,
character-build-critique,character-level-up-advice,security-hardening,practice-heroes,bastions,campaign-notes,
campaign-log-history,combat-initiative-tracker,user-administration,postgres-persistence,postgres-test-isolation,
campaign-hero-pages}/spec.md`; one scenario + sentence added to `specs/campaign-members/spec.md` (R8).

- [x] MODIFIED deltas with verbatim headers and every existing scenario of each modified requirement.
- [x] `openspec validate campaign-members --strict` → `Change 'campaign-members' is valid`.

---

## Task 1: Two logins, session context, interceptor, system mode

**Files:**

- Modify: `Infrastructure/Postgres/PostgresOptions.cs`, `Extensions/ServiceCollectionExtensions.cs` (factory),
  `Extensions/WebApplicationExtensions.cs` (`MigrateDatabaseAsync` + startup check), `Program.cs` (middleware order),
  `Extensions/BlazorExtensions.cs` (circuit handler), `Features/Mcp/McpApiKeyRepository.cs` (system mode for lookup),
  `Features/Admin/EvalAdminEndpoints.cs` + `Features/Eval/EvalRunWorker.cs` (R13), `docker-compose.yml`,
  `docker-compose.prod.yml`
- Create: `Infrastructure/Persistence/DbSession/DbSessionContext.cs`, `DbSessionInterceptor.cs`,
  `DbSessionMiddleware.cs`, `DbSessionCircuitHandler.cs`, `DbSessionSettings.cs`, `DbRoleGuard.cs`
- Create migration: `Migrations/<ts>_AppRoleGrants.cs` (+ Designer)
- Modify tests: `DndMcpAICsharpFun.Tests/Persistence/PostgresFixture.cs`, `TestDb.cs`
- Test: `DndMcpAICsharpFun.Tests/Persistence/DbSessionInterceptorTests.cs`, `DbRoleGuardTests.cs`,
  `DndMcpAICsharpFun.Tests/Auth/DbSessionCircuitHandlerTests.cs`, `DndMcpAICsharpFun.Tests/Auth/DbSessionMiddlewareTests.cs`

**Interfaces (produced):**

```csharp
public enum DbSessionMode { User, System }
public sealed record DbSessionState(long? UserId, bool IsAdmin, DbSessionMode Mode);
public sealed class DbSessionContext(ILogger<DbSessionContext> log)          // singleton
{
    public DbSessionState? Current { get; }
    public IDisposable RunAsUser(long userId, bool isAdmin = false);
    public IDisposable EnterSystemMode(string reason);                     // logs Information "Database system mode entered for {Reason}"
}
public static class DbSessionSettings                                     // the only C# home of the SQL names
{
    public const string UserId = "app.user_id", IsAdmin = "app.is_admin", Mode = "app.mode";
    public static string ModeValue(DbSessionMode m);                       // User -> "user", System -> "system"
}
public sealed class DbSessionInterceptor(DbSessionContext session) : DbConnectionInterceptor;
public static class DbSessionPrincipal { public static (long? UserId, bool IsAdmin) From(ClaimsPrincipal user); }
// PostgresOptions: string AppUser = "dnd_app"; string AppPassword = ""; string AppConnectionString();
// PostgresFixture: DbSessionContext Session; string AppConnectionString; AppDbContext NewContext() stays OWNER.
```

- [ ] **Step 1: Write the failing tests** (`[Collection("postgres")]`, all through `new TestDb(pg)`):
  - `Interceptor_sets_user_admin_and_mode_on_open`: inside `pg.Session.RunAsUser(42, isAdmin: true)`, raw
    `SELECT current_setting('app.user_id'), current_setting('app.is_admin'), current_setting('app.mode')` returns
    `"42"`, `"true"`, `"user"`.
  - `System_mode_sets_mode_system_and_logs_the_reason`: `EnterSystemMode("test-purge")` → mode `"system"`, user `""`;
    `FakeLogger` has one Information entry containing `test-purge`.
  - `Reopened_pooled_connection_without_scope_has_no_user`: open/close as user 7, then with no scope →
    `app.user_id` = `""`, mode `"user"`, admin `"false"`.
  - `Scope_is_restored_after_dispose`: nested `RunAsUser(1)` then `RunAsUser(2)`; after inner dispose `Current.UserId == 1`.
  - `Code_under_test_connects_as_dnd_app`: `SELECT current_user` via `TestDb` = `"dnd_app"`; via `pg.NewContext()` =
    `"postgres"`.
  - `DbRoleGuardTests`: `Refuses_owner_login` (owner conn string as app → throws `InvalidOperationException` naming
    `Postgres__AppUser`), `Refuses_bypassrls_role` (fixture creates `bad_app` with `BYPASSRLS` → throws),
    `Accepts_dnd_app`.
  - `DbSessionCircuitHandlerTests`: inbound activity under an authenticated principal (NameIdentifier `5`, role
    `dnd-admin`) sees `Current == new DbSessionState(5, true, DbSessionMode.User)`; anonymous principal sees `null`.
  - `DbSessionMiddlewareTests`: MCP personal caller (`McpCallerInfo(User, 9)`) → `Current.UserId == 9`; shared key
    (`McpCallerInfo(Service, null)`) → `null`; cookie principal NameIdentifier `3` → `3`.
- [ ] **Step 2: Run, verify they fail** — `dotnet test --project DndMcpAICsharpFun.Tests --filter-class "*DbSession*"`
  and `"*DbRoleGuard*"`; expected: compile errors / FAIL.
- [ ] **Step 3: Implement.**
  - `PostgresFixture.InitializeAsync`: before `MigrateAsync`, as owner run
    `CREATE ROLE dnd_app LOGIN PASSWORD 'dnd_app' NOSUPERUSER NOBYPASSRLS NOCREATEDB NOCREATEROLE` (test-only password)
    and `GRANT CONNECT ON DATABASE` to it. `TestDb` builds options with `AppConnectionString` +
    `.AddInterceptors(new DbSessionInterceptor(pg.Session))` + `EnableRetryOnFailure()`.
  - Interceptor: override `ConnectionOpened` and `ConnectionOpenedAsync`; one command
    `SELECT set_config(@k1,@v1,false), set_config(@k2,@v2,false), set_config(@k3,@v3,false)` with parameters, always
    all three (no scope ⇒ `""`, `"false"`, `"user"`).
  - Migration `AppRoleGrants`: `GRANT SELECT, INSERT, UPDATE, DELETE ON ALL TABLES IN SCHEMA public TO dnd_app`;
    `GRANT USAGE, SELECT ON ALL SEQUENCES IN SCHEMA public TO dnd_app`; `ALTER DEFAULT PRIVILEGES IN SCHEMA public
    GRANT … TO dnd_app` (tables and sequences); `Down` revokes all of it.
  - Runtime factory uses `AppConnectionString()` + interceptor (resolve the singleton `DbSessionContext`).
    `MigrateDatabaseAsync` builds its own owner-login `AppDbContext` for `MigrateAsync`; the two seeders keep using the
    runtime factory. `DbRoleGuard.EnsureSafeAsync(PostgresOptions, CancellationToken)` runs right after migrations.
  - `DbSessionMiddleware`: registered in `Program.cs` after the `/mcp` `McpAuthMiddleware` branch; user from
    `IMcpCaller.Current` when `Kind == User`, else from `DbSessionPrincipal.From(ctx.User)` (NameIdentifier parsed as
    `long`, admin = `IsInRole(KeycloakSignIn.AdminRole)`); a shared-key caller gets no scope.
  - `DbSessionCircuitHandler : CircuitHandler`, scoped, overrides `CreateInboundActivityHandler` and wraps `next` in
    `RunAsUser` from `AuthenticationStateProvider`.
  - `McpApiKeyRepository.FindActiveByPlaintextAsync` and `TouchAsync` wrap their query in
    `EnterSystemMode("mcp-key-lookup")`. `DndChatEvalTurnRunner` and `EvalRunWorker` wrap each turn in
    `RunAsUser(userId)` (R13).
  - Compose: add `Postgres__AppUser=dnd_app` and `Postgres__AppPassword=${DND_APP_PASSWORD:?set DND_APP_PASSWORD}`
    to the app service in both compose files.
- [ ] **Step 4: Run the full suite** — `dotnet test --project DndMcpAICsharpFun.Tests`; expected: all PASS (no policies
  exist yet, so existing tests are unaffected).
- [ ] **Step 5: Commit** — `feat(db): dnd_app runtime login, session context and interceptor`.

---

## Task 2: PCC Postgres role script (repo `/home/aliendreamer/projects/PersonalCommandCenter`)

PCC has no initdb scripts; databases are made by idempotent one-shot services in its `docker-compose.yml`
(`postgres-ext-init`, `keycloak-db-init`). Follow that pattern. Read PCC's `CLAUDE.md`/`AGENTS.md` first and follow
its commit rules (it is a different repo).

**Files:**

- Create: `harness/postgres/dnd-app-role.sql`
- Modify: `docker-compose.yml` (new service `dnd-app-role-init`), PCC `.env.example` (add `DND_APP_PASSWORD=` with an
  empty value only — never a real password), PCC README/DOCKER_SETUP section on the `dnd` database.

- [ ] **Step 1: Write the script** (psql variables; `DO` blocks can't see them, so use `\gexec`):

```sql
-- run as pcc with: psql -v ON_ERROR_STOP=1 -v app_password="$DND_APP_PASSWORD" -d dnd -f dnd-app-role.sql
SELECT format('CREATE ROLE dnd_app LOGIN PASSWORD %L NOSUPERUSER NOBYPASSRLS NOCREATEDB NOCREATEROLE', :'app_password')
WHERE NOT EXISTS (SELECT 1 FROM pg_roles WHERE rolname = 'dnd_app') \gexec
SELECT format('ALTER ROLE dnd_app LOGIN PASSWORD %L NOSUPERUSER NOBYPASSRLS', :'app_password') \gexec
GRANT CONNECT ON DATABASE dnd TO dnd_app;
GRANT USAGE ON SCHEMA public TO dnd_app;
```

- [ ] **Step 2: Add the service**: image `postgres:18-alpine`, `PGPASSWORD: ${POSTGRES_PASSWORD:-pcc-dev}`,
  `DND_APP_PASSWORD: ${DND_APP_PASSWORD:?set DND_APP_PASSWORD}`, mounts the script read-only, `depends_on: postgres:
  service_healthy`, `restart: 'no'`; command first checks the `dnd` database exists (skip with a message otherwise),
  then runs the script with `-U pcc -d dnd -v app_password="$DND_APP_PASSWORD"`.
- [ ] **Step 3: Verify idempotence**: `docker compose run --rm dnd-app-role-init` twice (sandbox disabled), both exit
  0; `psql -U pcc -d dnd -c "SELECT rolsuper, rolbypassrls FROM pg_roles WHERE rolname='dnd_app'"` → `f | f`.
- [ ] **Step 4: Commit in the PCC repo** — `feat(postgres): dnd_app runtime role for the D&D companion`.

---

## Task 3: Membership data model and owner backfill

**Files:**

- Create: `Domain/CampaignMember.cs` (entity + `CampaignRole { Owner, CoDm, Player, Viewer }`,
  `MembershipStatus { Invited, Accepted }`), `Domain/NoteVisibility.cs` (`Private, Dms, Everyone`)
- Modify: `Domain/Campaign.cs` (`bool IsPublic`, `DateTime? ArchivedAt`), `Domain/Note.cs`
  (`NoteVisibility Visibility`), `Infrastructure/Persistence/AppDbContext.cs`,
  `Features/Campaigns/CampaignRepository.cs` (`CreateAsync` inserts the Owner row in the same transaction),
  `Features/Auth/Admin/UserPurgeService.cs` (`CoveredEntityTypes` += `CampaignMember`; real purge logic is Task 12)
- Create migration: `<ts>_CampaignMembers`
- Test: `DndMcpAICsharpFun.Tests/Persistence/CampaignMembersMigrationTests.cs`,
  `DndMcpAICsharpFun.Tests/Campaign/CampaignRepositoryTests.cs` (add)

**Interfaces (produced):**

```csharp
public sealed class CampaignMember
{
    public long CampaignId { get; set; }  public long UserId { get; set; }
    public CampaignRole Role { get; set; } public MembershipStatus Status { get; set; }
    public DateTime InvitedAt { get; set; } public DateTime? RespondedAt { get; set; }
}
// AppDbContext.CampaignMembers; key (CampaignId, UserId); index UserId; FK CampaignId -> Campaigns cascade;
// Role/Status HasConversion<string>().HasMaxLength(16); Note.Visibility HasConversion<string>() default Dms;
// Campaign.IsPublic default false.
```

- [ ] **Step 1: Failing tests**
  - `Migration_backfills_one_accepted_owner_row_per_campaign` (pattern of `CampaignEditionMigrationTests`: migrate to
    the previous migration, insert two campaigns of two users, migrate up) → exactly one row per campaign,
    `Role == Owner`, `Status == Accepted`, `UserId == Campaign.UserId`.
  - `Migration_marks_existing_notes_Dms`: a pre-migration note reads back with `Visibility == NoteVisibility.Dms`.
  - `Migration_down_drops_members_and_columns` (migrate back to previous; table absent).
  - `CreateAsync_adds_the_owner_membership`: after `CreateAsync(userId: 5, …)` the campaign has one member row
    `(5, Owner, Accepted)`; `IsPublic == false`, `ArchivedAt == null`.
  - Existing `UserPurgeServiceTests` coverage test fails until `CampaignMember` is listed.
- [ ] **Step 2: Run, verify fail** (`--filter-class "*CampaignMembersMigration*"`, `"*CampaignRepositoryTests*"`).
- [ ] **Step 3: Implement**; migration backfill SQL:
  `INSERT INTO "CampaignMembers" ("CampaignId","UserId","Role","Status","InvitedAt","RespondedAt")
  SELECT "Id","UserId",'Owner','Accepted',"CreatedAt","CreatedAt" FROM "Campaigns"`; existing notes `'Dms'`.
  New tables are covered by Task 1's default privileges — assert it with
  `dnd_app_can_insert_campaign_members` (insert through `TestDb` inside `RunAsUser`).
- [ ] **Step 4: Full suite green.**
- [ ] **Step 5: Commit** — `feat(campaigns): CampaignMembers, IsPublic, ArchivedAt and note visibility`.

---

## Task 4: Row-level security policies + existing tests run as a user

**Files:**

- Create migration: `<ts>_CampaignRowSecurity` (helper functions + `ENABLE ROW LEVEL SECURITY` + policies; `Down` drops
  all of it and disables RLS)
- Modify: every persistence test that calls code touching a policied table (≈59 files under
  `DndMcpAICsharpFun.Tests/`, find with `grep -rl PostgresFixture` then filter for Campaign/Hero/Note/Bastion/Combat/
  Chat/McpApiKey/ReadingPosition) — wrap each **act** in `using var _ = pg.Session.RunAsUser(<the userId the call
  acts for>);`; arrange/assert keep using `pg.NewContext()` (owner). `UserPurgeService.PurgeAsync` enters
  `EnterSystemMode("user-purge")` around its transaction now (R14).
- Test: `DndMcpAICsharpFun.Tests/Persistence/RlsSmokeTests.cs`

**SQL helpers** (all `STABLE SECURITY DEFINER SET search_path = public`, `REVOKE ALL … FROM PUBLIC`,
`GRANT EXECUTE … TO dnd_app`):

| Function | Returns |
| --- | --- |
| `app_user_id()` | `NULLIF(current_setting('app.user_id', true), '')::bigint` |
| `app_is_system()` | `current_setting('app.mode', true) = 'system'` |
| `app_is_admin()` | `current_setting('app.is_admin', true) = 'true'` |
| `app_campaign_role(cid bigint)` | the caller's `Accepted` role; else `'Viewer'` when `IsPublic`; else `NULL` (an `Invited` row counts as no role) |
| `app_campaign_archived(cid bigint)` | `ArchivedAt IS NOT NULL` |
| `app_campaign_owner(cid bigint)` | `Campaigns.UserId` |

**Policies** (every policy is `app_is_system() OR (…)`; `role` = `app_campaign_role(CampaignId)`; `live` = `NOT
app_campaign_archived(CampaignId)`; `me` = `app_user_id()`; SELECT policies add `OR app_is_admin()` except on
user-private tables and practice rows):

| Table | SELECT | INSERT / UPDATE / DELETE |
| --- | --- | --- |
| Campaigns | `UserId = me OR role IS NOT NULL` (the owner must see the row its own `INSERT … RETURNING` creates, before the Owner member row exists) | INSERT `UserId = me`; UPDATE/DELETE `UserId = me AND ArchivedAt IS NULL` |
| CampaignMembers | `UserId = me OR role IN ('Owner','CoDm')` | INSERT/UPDATE `role = 'Owner' AND live` (plus INSERT of own Owner row when `app_campaign_owner = me`); DELETE `(role = 'Owner' AND live AND Role <> 'Owner') OR (UserId = me AND Role <> 'Owner')` |
| Heroes | `UserId = me OR (CampaignId IS NOT NULL AND (role IS NOT NULL OR app_is_admin()))` (admin never reads practice heroes) | practice (`CampaignId IS NULL`): `UserId = me`; in campaign, `live` and: `UserId = me AND role IN ('Owner','CoDm','Player')` or `role = 'CoDm' AND UserId = app_campaign_owner(CampaignId)` (R4) or INSERT by `role IN ('Owner','CoDm')` with `UserId = app_campaign_owner(CampaignId)` |
| HeroSnapshots | hero readable (`EXISTS` on Heroes — RLS applies inside) | hero writable: via `app_can_write_hero(HeroId)` (SECURITY DEFINER, same rule as Heroes UPDATE) |
| Bastions | `UserId = me OR (CampaignId IS NOT NULL AND (role IS NOT NULL OR app_is_admin()))` | INSERT/DELETE `UserId = me` (+ `live` when in a campaign, assigning needs `role IN ('Owner','CoDm','Player')`); UPDATE `UserId = me` or (`role IN ('Owner','CoDm') AND live`) (R5) |
| BastionHeroes, BastionTurns | Bastion readable | Bastion updatable (same rule as Bastions UPDATE) via `app_can_write_bastion(BastionId)` |
| Notes | `UserId = me AND role IS NOT NULL` or `Visibility = 'Dms' AND role IN ('Owner','CoDm')` or `Visibility = 'Everyone' AND role IS NOT NULL` | `UserId = me AND role IN ('Owner','CoDm','Player') AND live` |
| CampaignLogEntries | `role IN ('Owner','CoDm')` or (`role IS NOT NULL AND NOT Hidden`) | INSERT `live AND (role IN ('Owner','CoDm') OR (role = 'Player' AND UserId = me AND Kind = 'Roll' AND NOT Hidden))`; UPDATE/DELETE `live AND role IN ('Owner','CoDm')` |
| Combats | `role IN ('Owner','CoDm')` | `role IN ('Owner','CoDm') AND live` |
| Combatants | Combat readable | Combat writable, via `app_can_write_combat(CombatId)` |
| ChatTurns, ChatNotes, McpApiKeys, BookReadingPositions | `UserId = me` | `UserId = me` |

- [ ] **Step 1: Failing smoke tests** (`RlsSmokeTests`, seed with `pg.NewContext()`):
  - `Non_member_sees_no_private_campaign`: as user B, `CampaignRepository.GetByIdAsync(id, B)` → `null`; raw
    `SELECT count(*) FROM "Campaigns"` via `TestDb` → 0.
  - `No_scope_sees_nothing`: no `RunAsUser`, `db.Heroes.CountAsync()` → 0 while 3 heroes exist.
  - `System_mode_sees_everything`: `EnterSystemMode("test")` → count 3.
  - `Admin_reads_but_cannot_update`: `RunAsUser(admin, isAdmin: true)` reads the campaign; `ExecuteUpdateAsync` on its
    name changes 0 rows.
  - `Practice_hero_is_owner_only`: user B can't read A's practice hero; admin can't either.
- [ ] **Step 2: Run, verify fail.**
- [ ] **Step 3: Write the migration; then sweep the existing tests** (scope per act, no other test changes). A test
  that must see another user's rows to assert uses `pg.NewContext()`.
- [ ] **Step 4: Full suite green** (`dotnet test --project DndMcpAICsharpFun.Tests`). Any production failure found
  here means a code path lacks a scope: fix it in the code (scope at the entry point), never by widening a policy.
- [ ] **Step 5: Commit** — `feat(db): row-level security for campaign and user-private tables`.

---

## Task 5: Permission oracle + policy matrix suite

**Files:**

- Create: `Features/Campaigns/Access/CampaignPermissions.cs`
- Test: `DndMcpAICsharpFun.Tests/Persistence/RlsPolicyMatrixTests.cs`,
  `DndMcpAICsharpFun.Tests/Campaign/CampaignPermissionsTests.cs`

**Interfaces (produced):**

```csharp
public enum CampaignTable { Campaign, Members, Heroes, Bastions, BastionTurns, Combats }
public enum CampaignAction { Read, Create, Change, Remove }
public enum RowOwner { Self, CampaignOwner, OtherMember }
public sealed record CampaignViewer(CampaignRole? Role, bool IsAdmin);   // Role Viewer also = public watcher
public static class CampaignPermissions
{
    public static bool Allows(CampaignViewer v, CampaignTable t, CampaignAction a, RowOwner row, bool archived);
    public static bool CanReadNote(CampaignViewer v, NoteVisibility vis, RowOwner author);
    public static bool CanWriteNote(CampaignViewer v, RowOwner author, bool archived);
    public static bool CanReadLogEntry(CampaignViewer v, bool hidden);
    public static bool CanAddLogEntry(CampaignViewer v, CampaignLogKind kind, bool hidden, RowOwner author, bool archived);
    public static bool CanChangeLogEntry(CampaignViewer v, bool archived);
}
```

The oracle is the matrix in design.md plus rulings R4–R6, R15, written as code (no lookups). A `CampaignRole` of
`null` with `IsAdmin` true reads everything campaign-scoped and writes nothing.

- [ ] **Step 1: Unit tests for the oracle** (`CampaignPermissionsTests`) pinning the matrix lines that are easy to get
  wrong: `CoDm_changes_owner_party_hero_but_not_other_player_hero`, `Player_cannot_read_combats`,
  `Viewer_reads_only_everyone_notes`, `Owner_cannot_read_codm_private_note`, `Archived_blocks_every_write_but_leave`,
  `Admin_reads_all_writes_nothing`, `Player_adds_only_own_unhidden_roll`.
- [ ] **Step 2: The matrix suite** (`RlsPolicyMatrixTests`): one seeded world per test class (`IAsyncLifetime`, owner
  context): campaign P (private) and Q (public) each with Owner, Co-DM, Player, Viewer member, plus a stranger and an
  admin; per campaign one hero per member plus a party hero, a Bastion per member, one note per visibility per author,
  a hidden and an unhidden log entry, a combat with a combatant. A `[Theory]` with `MemberData` enumerates
  viewer ∈ {Owner, CoDm, Player, ViewerMember, PublicWatcher (stranger on Q), Stranger (on P), Admin} ×
  table/row × action × archived ∈ {false, true}; each case runs the SQL action through `TestDb` inside
  `RunAsUser` (`SELECT` → row visible; `INSERT/UPDATE/DELETE` → affected rows or `PostgresException` 42501 counted as
  denied) and asserts equality with the oracle. The case name prints all four coordinates.
- [ ] **Step 3: Run** — `--filter-class "*RlsPolicyMatrix*"` and `"*CampaignPermissions*"`; fix policy SQL (new
  migration `CampaignRowSecurityFixes` if Task 4's is already committed) or the oracle until both agree with
  design.md.
- [ ] **Step 4: Full suite green.**
- [ ] **Step 5: Commit** — `test(db): permission oracle and role x table x action policy suite`.

---

## Task 6: `CampaignAccess` gate

**Files:**

- Create: `Features/Campaigns/Access/CampaignAccess.cs`, register singleton in `Extensions/DatabaseExtensions.cs`
- Test: `DndMcpAICsharpFun.Tests/Campaign/CampaignAccessTests.cs`

**Interfaces (produced):**

```csharp
public sealed record CampaignAccessInfo(long CampaignId, long OwnerUserId, CampaignRole? Role, bool IsAdmin,
    bool IsPublic, bool IsArchived, DndVersion Edition, bool UsesBastions)
{
    public CampaignViewer Viewer { get; }
    public bool CanSee { get; }                         // Role != null || IsAdmin
    public bool IsFrozen => IsArchived;
    public bool CanEdit(CampaignTable t, RowOwner row); // CampaignPermissions.Allows(Viewer, t, Change, row, IsArchived)
    public bool CanUseInChat { get; }                   // Role is Owner or CoDm or Player
    public bool CanRunSessionPrep { get; }              // Role is Owner or CoDm
}
public sealed class CampaignAccess(IDbContextFactory<AppDbContext> dbf, DbSessionContext session)
{
    public Task<CampaignAccessInfo?> ForAsync(long campaignId, long userId, CancellationToken ct = default); // null = not found
    public Task<bool> CanUseHeroSnapshotAsync(long snapshotId, long userId, CancellationToken ct = default);   // own hero, or Owner/CoDm of its campaign
}
```

`ForAsync` reads the campaign and the caller's `Accepted` row in one query under the caller's scope (RLS already
hides private campaigns); `IsAdmin` comes from `session.Current`; a public non-member gets `Role = Viewer`; an `Invited`
row gives no role. No caching.

- [ ] **Step 1: Failing tests** mirroring the policy suite world: for each viewer of P and Q,
  `ForAsync(...).CanSee`/`CanEdit(...)` equal `CampaignPermissions` (theory over the same coordinates, reused
  `MemberData` source moved to a shared `CampaignAccessWorld` test helper); `Invited_user_gets_not_found_on_private`;
  `Removed_member_loses_access_immediately` (delete row, next `ForAsync` → null); `Snapshot_rule`: own snapshot true,
  other player's snapshot true for Owner/CoDm, false for Player/Viewer/stranger.
- [ ] **Step 2–4:** run (`--filter-class "*CampaignAccess*"`), implement, full suite green.
- [ ] **Step 5: Commit** — `feat(campaigns): CampaignAccess gate`.

---

## Task 7: Campaign, hero and note repositories behind the gate

**Files:**

- Modify: `Features/Campaigns/CampaignRepository.cs`, `HeroRepository.cs`, `NoteRepository.cs`; their callers in
  `CompanionUI/Pages/Campaigns/*.razor`, `CompanionUI/Pages/Heroes.razor`, `HeroCreate.razor` only as far as
  signatures change
- Create migration: `<ts>_CampaignDeleteFunction` (`app_delete_campaign(cid bigint)`)
- Test: `DndMcpAICsharpFun.Tests/Campaign/CampaignRepositoryTests.cs`, `HeroRepositoryTests.cs`,
  `NoteRepositoryTests.cs`, `Persistence/PracticeHeroRepositoryTests.cs` (extend)

**Interfaces (produced):**

```csharp
// CampaignRepository
Task<List<CampaignSummary>> GetMineAsync(long userId);                       // Accepted memberships, any role (replaces GetAllAsync)
Task<List<CampaignSummary>> GetMovableTargetsAsync(long userId, DndVersion edition); // Owner/CoDm/Player, not archived (replaces GetByEditionAsync)
Task<List<CampaignSummary>> GetPublicAsync(long userId, int skip, int take);  // IsPublic, not a member, newest first
Task<Campaign?> GetByIdAsync(long id, long userId);                          // any role or admin; else null
// Set* methods and DeleteAsync: Owner only, not archived; return bool (false = not found / not allowed)
Task<bool> DeleteAsync(long id, long userId);                                 // calls app_delete_campaign
// HeroRepository: GetByCampaignAsync(long campaignId, long userId); GetSnapshotForUserAsync and
//   GetSnapshotWithEditionForUserAsync use CampaignAccess.CanUseHeroSnapshotAsync; MoveToCampaignAsync target via
//   CampaignAccess (Owner/CoDm/Player, same edition, not archived); MoveOutAsync(heroId, userId) refused when archived;
//   SaveSnapshotAsync allowed for CanEdit(Heroes, rowOwner).
// NoteRepository: GetByCampaignAsync(long campaignId, long userId); CreateAsync(userId, campaignId, title, content,
//   NoteVisibility visibility); UpdateAsync(id, campaignId, userId, title, content, visibility); DeleteAsync(id, campaignId, userId)
// NoteVisibility default for a new note: Dms for Owner/CoDm, Private for Player (NoteRepository.DefaultVisibilityFor(CampaignRole)).
```

`app_delete_campaign(cid)`: `SECURITY DEFINER`; allowed when `app_is_system()` or the caller is the Owner and the
campaign is not archived; for every non-owner member, returns their heroes to practice (`CampaignId = NULL,
PracticeEdition = campaign edition`), unassigns their Bastions, deletes their combatant rows and other Bastions'
links to their heroes; then deletes the rest exactly as today's `DeleteAsync` (owner heroes + snapshots, notes, log,
chat turns of the campaign, combats, members, campaign). Returns `boolean`.

- [ ] **Step 1: Failing tests**:
  - `Player_lists_campaigns_they_joined` and `Invited_campaign_is_not_listed`.
  - `GetPublicAsync_lists_public_campaigns_the_user_is_not_in`.
  - `CoDm_cannot_change_settings`, `Archived_campaign_settings_unchanged`.
  - `Delete_returns_member_hero_and_bastion` (R8): Player's hero has `CampaignId == null` and `PracticeEdition` =
    campaign edition; Bastion `CampaignId == null`; Owner's hero gone.
  - `Player_cannot_save_snapshot_of_other_player_hero` → hero treated as not found (`UnauthorizedAccessException`,
    nothing saved); `CoDm_saves_snapshot_of_owner_party_hero`.
  - `Move_into_campaign_as_player_keeps_ownership`; `Move_out_of_archived_campaign_is_refused` →
    `MoveResult.Frozen` (new enum value).
  - Notes: `Player_private_note_hidden_from_owner_and_codm`, `Viewer_sees_only_everyone_notes`,
    `Owner_does_not_see_codm_private_note`, `Only_author_edits_note`, `New_note_defaults_by_role`.
- [ ] **Step 2–4:** run (`--filter-class "*CampaignRepository*"`, `"*HeroRepository*"`, `"*NoteRepository*"`,
  `"*PracticeHero*"`), implement (gate first for a clear result, RLS underneath), full suite green.
- [ ] **Step 5: Commit** — `feat(campaigns): campaign, hero and note repositories follow campaign roles`.

---

## Task 8: Log, combat and Bastion repositories behind the gate

**Files:**

- Modify: `Features/Campaigns/CampaignLogRepository.cs`, `Features/Combat/CombatRepository.cs`,
  `Features/Combat/CombatService.cs`, `Features/Bastions/BastionRepository.cs`, `Features/Bastions/BastionService.cs`
- Test: `DndMcpAICsharpFun.Tests/Campaign/CampaignLogRepositoryTests.cs`, `Combat/CombatRepository*Tests.cs`,
  `Bastions/BastionRepositoryTests.cs`, `Bastions/BastionTurnServiceTests.cs` (extend)

Rules: log per R6; combats Owner/Co-DM only (Players/Viewers get empty lists, commands no-op); Bastion plan edits,
links, store/gold changes and `SetCampaignAsync` only by the Bastion's owner; `AddTurnAsync`/`SaveTurnAsync` by the
owner or the campaign's Owner/Co-DM (R5); `ListForCampaignAsync(campaignId, userId)` returns every member's Bastion to
any role; `SetCampaignAsync` target needs Owner/CoDm/Player in a 2024 campaign with Bastions on, not archived.

- [ ] **Step 1: Failing tests**: `Player_reads_unhidden_log_only`, `Player_adds_own_roll_not_hidden`,
  `Viewer_cannot_add_log_entry`, `CoDm_reveals_and_deletes`, `Player_sees_no_combats`,
  `CoDm_runs_combat_in_owner_campaign`, `Archived_combat_commands_change_nothing`,
  `CoDm_takes_turn_for_player_bastion`, `CoDm_cannot_edit_player_bastion_plan`,
  `Viewer_reads_member_bastion_read_only`.
- [ ] **Step 2–4:** run, implement, full suite green.
- [ ] **Step 5: Commit** — `feat(campaigns): log, combat and Bastion access follow campaign roles`.

---

## Task 9: MCP tools and chat through the gate

**Files:**

- Modify: `Features/Mcp/McpEditionRules.cs`, `Features/Chat/CompanionToolset.cs` (`ToolEditionAsync`, tool
  descriptions mentioning "own campaign"), `Features/Encounters/EncounterDesignService.cs`,
  `Features/SessionPrep/SessionPrepService.cs`, `Features/Resolution/CharacterResolutionService.cs`,
  `Features/CharacterAdvice/BuildCritiqueService.cs`, `Features/CharacterAdvice/LevelUpAdviceService.cs`
- Test: `DndMcpAICsharpFun.Tests/Mcp/McpCampaignAccessTests.cs`, extend `Encounters/*`, `SessionPrep/*`,
  `Resolution/*`, `CharacterAdvice/*` ownership tests, `Mcp/McpParityTests.cs` stays green

Rules: `campaignId` usable in chat/MCP when `CanUseInChat` (Owner/CoDm/Player); `prep_session` needs
`CanRunSessionPrep`; a Viewer or non-member campaign returns the same "not found or not yours" tool error as today;
`heroSnapshotId` via `CampaignAccess.CanUseHeroSnapshotAsync`; shared key unchanged (no campaign tools). Description
text: replace "the user's OWN campaign"/"one of their campaigns' ids" with "a campaign the user runs or plays in"
(session prep: "a campaign the user runs as DM or co-DM").

- [ ] **Step 1: Failing tests**: `Personal_key_sees_its_campaign_through_a_tool` (in-process MCP host test pattern of
  `McpAuthMiddlewareTests`: player's personal key, `build_encounter` with `campaignId`, no edition → uses the
  campaign's edition — proves the ambient scope reaches tool execution); `Player_build_encounter_uses_party_levels`;
  `Viewer_campaign_is_rejected`; `Player_prep_session_rejected`, `CoDm_prep_session_allowed`;
  `CoDm_critiques_player_hero`, `Player_cannot_critique_other_player_hero`; `Edition_from_member_campaign`.
- [ ] **Step 2–4:** run (`--filter-class "*Mcp*"`, `"*Encounter*"`, `"*SessionPrep*"`, `"*Critique*"`,
  `"*LevelUpAdvice*"`, `"*Resolution*"`), implement, full suite green.
- [ ] **Step 5:** Tool descriptions changed → tell the owner a chat-eval run (`model-eval` skill) is advisable; do
  **not** start a GPU run.
- [ ] **Step 6: Commit** — `feat(mcp): campaign and hero ids resolve through CampaignAccess`.

---

## Task 10: Invites, accept/decline, leave, remove, role change

**Files:**

- Create: `Features/Campaigns/Members/CampaignMemberService.cs`, migration `<ts>_MemberFunctions`
- Modify: `Extensions/DatabaseExtensions.cs` (registration)
- Test: `DndMcpAICsharpFun.Tests/Campaign/CampaignMemberServiceTests.cs`

**SQL functions** (`SECURITY DEFINER`, caller checks inside, `EXECUTE` to `dnd_app`):

- `app_respond_invite(cid bigint, accept boolean) returns boolean` — caller's `Invited` row → `Accepted` +
  `RespondedAt = now()`, or deleted.
- `app_release_member(cid bigint, uid bigint) returns void` — caller is `uid` (leave) or the campaign Owner (remove /
  role change to Viewer); in a live campaign: `uid`'s heroes → practice, `uid`'s Bastions unassigned, combatants of
  those heroes deleted, other Bastions' links to those heroes deleted; in an archived campaign nothing is released
  (frozen).
- `app_pending_invites() returns table(campaign_id, campaign_name, owner_username, role, is_public, invited_at)` (R9).

**Interfaces (produced):**

```csharp
public enum InviteResult { Invited, RoleUpdated, NoSuchAccount, NotAllowed }
public sealed record PendingInvite(long CampaignId, string CampaignName, string OwnerUsername, CampaignRole Role, bool IsPublic, DateTime InvitedAt);
public sealed record MemberView(long UserId, string Username, CampaignRole Role, MembershipStatus Status);
public sealed class CampaignMemberService(IDbContextFactory<AppDbContext> dbf, CampaignAccess access, TimeProvider time)
{
    Task<InviteResult> InviteAsync(long campaignId, long ownerId, string email, CampaignRole role, CancellationToken ct); // role != Owner
    Task<IReadOnlyList<PendingInvite>> PendingAsync(long userId, CancellationToken ct);
    Task<bool> RespondAsync(long campaignId, long userId, bool accept, CancellationToken ct);
    Task<bool> LeaveAsync(long campaignId, long userId, CancellationToken ct);              // Owner cannot leave
    Task<bool> RemoveAsync(long campaignId, long ownerId, long memberId, CancellationToken ct);
    Task<bool> ChangeRoleAsync(long campaignId, long ownerId, long memberId, CampaignRole role, CancellationToken ct); // to Viewer releases first
    Task<IReadOnlyList<MemberView>> ListAsync(long campaignId, long userId, CancellationToken ct); // Owner/CoDm/admin; hides soft-deleted users
}
```

Rules: email match R10; re-invite of a pending invitee updates the role (`RoleUpdated`); inviting an accepted member
is a role change (`RoleUpdated`, release when the new role is Viewer); a declined invitee has no row and can be
invited again; no invite into an archived campaign (`NotAllowed`); member lists show the current username.

- [ ] **Step 1: Failing tests**: `Invite_by_exact_email_case_insensitive`; `Invite_unknown_disabled_deleted_or_service_account_is_NoSuchAccount`
  (four cases, same result); `Invite_pending_again_updates_role`; `Accept_then_campaign_visible`;
  `Decline_removes_row_and_can_reinvite`; `Invitee_cannot_read_campaign_before_accepting`;
  `Member_cannot_promote_self` (raw `UPDATE "CampaignMembers" SET "Role"='CoDm'` as the player → 0 rows);
  `Owner_cannot_leave`; `Remove_returns_hero_and_cleans_combatants_and_links`;
  `Role_change_to_viewer_returns_hero`; `Leave_archived_keeps_hero_inside`;
  `List_hides_soft_deleted_members_and_restore_shows_them`; `Player_lists_only_own_row`.
- [ ] **Step 2–4:** run (`--filter-class "*CampaignMemberService*"`), implement, full suite green.
- [ ] **Step 5: Commit** — `feat(campaigns): invites, leave, remove and role changes`.

---

## Task 11: Public/private switch and note visibility in the service layer

**Files:**

- Modify: `Features/Campaigns/CampaignRepository.cs` (`SetPublicAsync(long id, long ownerId, bool isPublic) → bool`,
  Owner only, not archived), `NoteRepository.cs` (visibility already from Task 7)
- Test: `CampaignRepositoryTests.cs` (extend), `Persistence/RlsPolicyMatrixTests.cs` (already covers Q)

- [ ] **Step 1: Failing tests**: `Owner_makes_campaign_public_then_stranger_reads_party`,
  `Stranger_reads_no_members_no_dms_notes`, `Making_private_hides_it_again`, `CoDm_cannot_change_visibility`.
- [ ] **Step 2–4:** run, implement, full suite green.
- [ ] **Step 5: Commit** — `feat(campaigns): public and private campaigns`.

---

## Task 12: Campaigns page (My campaigns, Invites, Public campaigns)

**Files:**

- Modify: `CompanionUI/Pages/Campaigns/Campaigns.razor`, `wwwroot/app.css` (only if new classes are needed)
- Test: `DndMcpAICsharpFun.Tests/Campaign/CampaignsPageTests.cs` (bUnit, services substituted)

Layout: three tabs with `PageTabs` — "My campaigns" (cards, role chip), "Invites" (count badge; card shows campaign,
owner, role, Accept / Decline; public warning per R11), "Public campaigns" (paged list, opens read-only). Fits one
screen; lists scroll inside. Keeps `<SignedOutGuard />`.

- [ ] **Step 1: Failing bUnit tests**: `Invites_tab_shows_accept_and_decline`; `Public_invite_shows_warning`;
  `Accept_calls_RespondAsync_true_and_moves_card`; `My_campaigns_shows_role_chip`;
  `Public_tab_lists_public_campaigns`.
- [ ] **Step 2–4:** run (`--filter-class "*CampaignsPage*"`), implement, full suite green.
- [ ] **Step 5: Commit** — `feat(ui): campaigns page with invites and public campaigns`.

---

## Task 13: Campaign page — Members tab, role-aware tabs, archived banner, move-in lists, note visibility

**Files:**

- Modify: `CompanionUI/Pages/Campaigns/CampaignDetail.razor`, `CampaignTable.razor` (R12),
  `HeroDetail.razor` (move-in list from `GetMovableTargetsAsync`; read-only when not editable),
  `CompanionUI/Pages/Heroes.razor`, `CompanionUI/Pages/Bastions/BastionDetail.razor` (campaign list; read-only for
  non-owner, turn actions for Owner/Co-DM), `CompanionUI/Components/CampaignLog.razor` (reveal/delete only for
  Owner/Co-DM)
- Test: `DndMcpAICsharpFun.Tests/Campaign/CampaignDetailPageTests.cs` (bUnit), extend
  `Bastions/BastionCampaignTabTests.cs`

Rules: Members tab — Owner invites (email + role), changes roles, removes; Co-DM sees the list; Players/Viewers/public
watchers don't get the tab. Settings & books + visibility switch (R11 confirm dialog) Owner only. Notes: visibility
selector (Private / DMs / Everyone) on create and edit, author only. Archived banner exact text: "Archived — its DM's
account was removed." and every write control hidden. Public line (R11) for members while public. A page for a
campaign the user cannot see shows the existing not-found state.

- [ ] **Step 1: Failing bUnit tests**: `Owner_sees_members_tab_with_invite_form`; `CoDm_sees_members_read_only`;
  `Player_has_no_members_or_settings_tab`; `Viewer_sees_no_write_buttons`; `Archived_shows_banner_and_no_writes`;
  `Note_editor_has_three_visibilities_defaulting_by_role`; `Table_page_player_sees_dice_and_log_only`;
  `Move_list_offers_member_campaigns_of_same_edition`.
- [ ] **Step 2–4:** run, implement, full suite green. Check each page at 1280×720 with Playwright against the running
  app (Task 15) for scroll — the window never scrolls.
- [ ] **Step 5: Commit** — `feat(ui): members tab, role-aware campaign page and archived banner`.

---

**Owner addition (2026-12-14):** the Party tab's "+ Add hero" no longer creates a name-only empty hero. For every
member who may bring heroes (Owner, Co-DM, Player) it lists the caller's own heroes of the campaign's edition that are
not in another campaign (and their own Bastions on the Bastions tab), and picking one moves it in. A "Create a new hero"
link opens `/heroes/new` with the campaign pre-selected, so a new hero lands in the campaign with a full sheet. The
old name-only create path (`ShowAddHero` / name-only `HeroRepository.CreateAsync` in a campaign) is removed.

## Task 14: Lifecycle — purge, archived cleanup, admin delete, owner-edit guards

**Files:**

- Modify: `Features/Auth/Admin/UserPurgeService.cs`, `Features/Auth/Admin/UserPurgeWorker.cs`,
  `Features/Campaigns/CampaignRepository.cs` (`SetBooksAsync` edition guard, `SetUsesBastionsAsync` guard,
  `AdminDeleteArchivedAsync(long campaignId, long adminUserId)`), `CompanionUI/Pages/Campaigns/CampaignDetail.razor`
  (admin "Delete archived campaign" button, shown only when archived > 1 year)
- Test: `DndMcpAICsharpFun.Tests/Auth/UserPurgeServiceTests.cs` (extend), `Campaign/CampaignRepositoryTests.cs`

Rules (all in system mode, R14):

- Purge of user U: each campaign U owns → `ArchivedAt = now`, delete U's notes there with visibility `Dms` or
  `Private`, delete U's membership rows except the Owner row of archived campaigns (kept so `Campaign.UserId` and the
  Owner row stay in step); in campaigns U doesn't own → delete U's memberships, heroes (+ snapshots, combatants,
  Bastion links) and Bastions; then the rest as today. Shared notes and log lines of U stay ("former member" label is
  rendered where the username lookup misses).
- Daily cleanup (same worker pass): delete (via `app_delete_campaign` in system mode) every archived campaign with no
  `Accepted` member other than the Owner row.
- `AdminDeleteArchivedAsync`: caller must hold `dnd-admin` (checked from `DbSessionContext.Current.IsAdmin`) and
  `ArchivedAt <= now − 1 year`; returns `false` otherwise.
- Guards: edition can't change while another member's hero is in the campaign; Bastions can't be switched off while
  another member's Bastion is in it (both return a typed result the Settings tab shows as a message).

- [ ] **Step 1: Failing tests**: `Purge_without_ambient_scope_still_removes_heroes_and_memberships`;
  `Purge_archives_owned_campaign_keeps_members_heroes`; `Purge_deletes_owner_dm_and_private_notes_keeps_everyone`;
  `Purge_member_heroes_leave_other_campaigns`; `Cleanup_deletes_archived_campaign_without_members`;
  `Cleanup_keeps_archived_campaign_with_a_member`; `Admin_delete_before_a_year_refused` (FakeTimeProvider);
  `Admin_delete_after_a_year_succeeds`; `Edition_change_blocked_by_member_hero`;
  `Bastions_off_blocked_by_member_bastion`.
- [ ] **Step 2–4:** run (`--filter-class "*UserPurge*"`, `"*CampaignRepository*"`), implement, full suite green.
- [ ] **Step 5: Commit** — `feat(campaigns): archive on owner purge, cleanup and owner-edit guards`.

---

## Task 15: Docs, live check

**Files:** `README.md`, `CLAUDE.md` (Persistence: two logins, `dnd_app`, RLS, system mode, tests as `dnd_app`; a
"Campaign members" paragraph), `openspec/changes/campaign-members/tasks.md` (tick items).

- [ ] **Step 1:** Write the docs; `pnpm lint:md:fix` then `pnpm lint:md` → `0 error(s)`.
- [ ] **Step 2:** Confirm no route changed: `git diff <first task commit>^ -- '*.cs' | grep -E "Map(Get|Post|Put|Delete)"`
  → no output (else update `.http` + insomnia).
- [ ] **Step 3:** Full gates: `dotnet build`, full `dotnet test`, `openspec validate campaign-members --strict`.
- [ ] **Step 4:** Owner sets `DND_APP_PASSWORD` in both `.env` files (ask; never read them), runs PCC
  `dnd-app-role-init`, rebuilds the app container; app starts (role guard passes).
- [ ] **Step 5: Live check with three accounts** (Playwright; `test` = owner/admin, `player`, a fresh stranger made
  in Admin ▸ Users): owner invites player as Player → player accepts → player moves a practice hero in and edits it;
  owner can't edit it; stranger gets not-found on the private campaign URL; owner makes it public → stranger sees
  party but no Members tab or DMs notes; player's MCP key `build_encounter` with the `campaignId` works, stranger's
  doesn't. Revoke test MCP keys afterwards.
- [ ] **Step 6: Commit** — `docs: campaign members, dnd_app login and row-level security`.
