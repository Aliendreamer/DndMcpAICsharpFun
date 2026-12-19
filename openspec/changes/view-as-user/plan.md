# View as User Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or
> superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** An admin can view the whole app as another user, look-only, recorded, with the user told afterwards.

**Architecture:** A view is the app's own cookie principal for the target user, carrying `view_by`, `view_id` and
`view_until` claims and no roles. The database session for a viewing principal runs as the target, not admin,
read-only (`default_transaction_read_only`). Writes that bypass the caller's session (actors, chat saving) are refused
explicitly using `DbSessionContext.Current.ReadOnly`.

**Tech Stack:** .NET 11, ASP.NET Core cookies + OIDC, Blazor Server, EF Core/Npgsql, Postgres RLS, xunit v3,
AwesomeAssertions, Testcontainers.

**Spec:** `openspec/changes/view-as-user/` — `proposal.md`, `specs/admin-view-as-user/spec.md`, `design.md` (read all
three).

## Global Constraints

- Look-only text, exact: `Look only — you are viewing as another user.`
- Banner text, exact: `Viewing as {username} — look only` plus an `Exit` button.
- Notice text, exact: `An admin viewed your account (look only) on {date:d MMM yyyy}` plus a `Dismiss` button.
- View limit: 30 minutes from start (`ViewAs.Limit = TimeSpan.FromMinutes(30)`), clock = injected `TimeProvider`.
- Recent views list: last 20.
- End reasons enum `ViewEndReason { Exit, TimeLimit, AdminInactive, Ended }`, stored as text.
- No magic strings: claim names, setting names, reasons and the system-mode reason `view-as-end` are constants or enums.
- Warnings are errors; every test seen failing before the code; Serena for .cs/.razor edits; stage files by name; never
  stage `Config/` or `.claude/`; dotnet/docker commands need the sandbox disabled.
- Database tests run as `dnd_app` via `PostgresFixture` (`[Collection]` of `PostgresCollection`).
- Any endpoint added/changed → `DndMcpAICsharpFun.http` and `dnd-mcp-api.insomnia.json` in the same commit.
- A new entity must be added to `UserPurgeService.CoveredEntityTypes` (a test enforces classification).

## Review Focus

1. A system-mode block entered during a view (e.g. a repository that uses `EnterSystemMode`) must stay read-only — only
   `view-as-end` may write. Test in Task 1.
2. A pooled connection used by a viewing request, then reused by a normal request, must write normally. Test in Task 1.
3. A viewing cookie for a **Disabled** target must stay valid, while one whose **admin** became inactive must end.
   Tests in Task 3.
4. A page that catches exceptions and shows a generic message must show the look-only text. Covered by Task 5's audit
   and its test on `LookOnlyText.For(Exception)`.
5. An open record whose cookie simply expired (the browser dropped it) must read as ended by TimeLimit at start + 30
   min. Test in Task 2.

---

### Task 1: Read-only database session

**Files:**

- Modify: `Infrastructure/Persistence/DbSession/DbSessionContext.cs`, `DbSessionInterceptor.cs`, `DbSessionSettings.cs`
- Create: `Infrastructure/Persistence/DbSession/LookOnlyException.cs`, `LookOnlyInterceptor.cs`
- Modify: the `AddDbContextFactory` registration (find with `grep -rn DbSessionInterceptor Extensions`)
- Test: `DndMcpAICsharpFun.Tests/Persistence/DbSessionInterceptorTests.cs`, new `ReadOnlySessionTests.cs`

**Interfaces:**

- Produces: `DbSessionState(long? UserId, bool IsAdmin, DbSessionMode Mode, bool ReadOnly = false)`;
  `DbSessionContext.RunAsUser(long userId, bool isAdmin = false, bool readOnly = false)`;
  `EnterSystemMode(string reason, bool quiet = false, bool allowWrite = false)` — keeps the current `ReadOnly` unless
  `allowWrite`; `DbSessionContext.IsReadOnly => Current?.ReadOnly == true`;
  `DbSessionSettings.ViewEndReason = "view-as-end"` (the only allowed `allowWrite` caller, enforced by a test that
  greps the source for `allowWrite: true`);
  `public sealed class LookOnlyException() : InvalidOperationException(LookOnlyException.Text)` with
  `public const string Text = "Look only — you are viewing as another user.";`.

- [ ] **Step 1: Failing tests** in `ReadOnlySessionTests`:
  - `A_read_only_session_cannot_insert` (insert a Note as a user → `LookOnlyException`);
  - `A_read_only_session_cannot_call_a_definer_function` (`app_invite_member` → `LookOnlyException`);
  - `System_mode_inside_a_read_only_session_stays_read_only`;
  - `Allow_write_system_mode_can_write_inside_a_read_only_session`;
  - `A_pooled_connection_writes_again_after_a_read_only_use` (same connection string, read-only then normal insert
    succeeds);
  - `Only_the_view_end_uses_allowWrite` (scan `*.cs` under the repo root, excluding Tests, for `allowWrite: true`;
    exactly one hit, in the file that ends views).
- [ ] **Step 2:** Run them (`dotnet test --filter ReadOnlySessionTests`); expect compile failure or FAIL.
- [ ] **Step 3:** Implement:
  - the interceptor always sets `default_transaction_read_only` to `on`/`off` as a fourth `set_config`;
  - `LookOnlyInterceptor` (`SaveChangesInterceptor` + `DbCommandInterceptor`) rethrows `PostgresException` with
    `SqlState == "25006"` as `LookOnlyException`;
  - register both interceptors.
- [ ] **Step 4:** Run `ReadOnlySessionTests` and `DbSessionInterceptorTests`; PASS.
- [ ] **Step 5:** Commit `feat(view-as): read-only database session`.

### Task 2: View records table and notice functions

**Files:**

- Create: `Domain/ViewAsSession.cs`, `Features/Auth/ViewAs/ViewAsRepository.cs`, a migration
  `Migrations/<stamp>_ViewAsSessions.cs` (EF add-migration, then hand-add RLS SQL following
  `20261214220833_CampaignRowSecurity.cs`: `ENABLE` + `FORCE`, policies using `app_is_system()` / `app_is_admin()`,
  grants to `dnd_app`)
- Modify: `Infrastructure/Persistence/AppDbContext.cs`, `Features/Auth/Admin/UserPurgeService.cs`
- Test: `DndMcpAICsharpFun.Tests/Auth/ViewAsRepositoryTests.cs`, `UserPurgeServiceTests.cs`

**Interfaces:**

- Produces:
  - `record ViewAsSession { long Id; long AdminUserId; long TargetUserId; DateTimeOffset StartedAt; DateTimeOffset? EndedAt; ViewEndReason? EndReason; DateTimeOffset? NoticeDismissedAt }`;
  - `enum ViewEndReason`;
  - `ViewAsRepository`:
    - `Task<long> StartAsync(long adminId, long targetId, CancellationToken ct)`, run as the admin;
    - `Task EndAsync(long viewId, ViewEndReason reason, CancellationToken ct)`: enters
      `EnterSystemMode(DbSessionSettings.ViewEndReason, allowWrite: true)` and is a no-op if already ended;
    - `Task<IReadOnlyList<ViewAsListItem>> RecentAsync(int count, CancellationToken ct)`, admins only, with
      `ViewAsListItem(long Id, string Admin, string Target, DateTimeOffset StartedAt, DateTimeOffset? EndedAt, ViewEndReason? Reason)`.
      An open row past `StartedAt + ViewAs.Limit` comes back with `EndedAt = StartedAt + Limit` and `Reason = TimeLimit`;
    - `Task<DateTimeOffset?> PendingNoticeAsync(CancellationToken ct)` calls SQL `app_view_notice()`: the latest ended
      or past-limit, undismissed view of the current user, or null;
    - `Task DismissNoticesAsync(CancellationToken ct)` calls SQL `app_dismiss_view_notices()`.
  - `static class ViewAs { public static readonly TimeSpan Limit = TimeSpan.FromMinutes(30); }` goes in
    `Features/Auth/ViewAs/ViewAs.cs`.

- [ ] **Step 1: Failing tests**:
  - `An_admin_starts_and_lists_a_view`;
  - `A_player_cannot_read_view_records` (count is 0 as a non-admin);
  - `A_player_cannot_insert_a_view_record`;
  - `An_open_view_past_the_limit_reads_as_time_limit`;
  - `End_is_idempotent_and_works_from_a_read_only_session`;
  - `The_target_gets_the_latest_date_until_dismissed` (two views, the latest date, then null after dismiss);
  - `The_notice_never_returns_the_admin` (function returns only a timestamp);
  - `An_open_view_inside_the_limit_gives_no_notice`;
  - in `UserPurgeServiceTests`, `Purge_removes_view_records_on_either_side`.
- [ ] **Step 2:** Run; FAIL.
- [ ] **Step 3:** Implement the entity, migration, policies, the two `SECURITY DEFINER` functions (`SET search_path =
  public, pg_temp`, use `app_user_id()`), repository and purge coverage.
- [ ] **Step 4:** Run the new tests plus `UserPurgeServiceTests`; PASS.
- [ ] **Step 5:** Commit `feat(view-as): view records and the user's notice`.

### Task 3: Viewing principal, cookie validation, session mapping

**Files:**

- Create: `Features/Auth/ViewAs/ViewingPrincipal.cs`
- Modify: `Features/Auth/KeycloakSignIn.cs` (`ValidateCookieAsync`),
  `CompanionUI/Auth/UserStatusRevalidatingStateProvider.cs`,
  `Infrastructure/Persistence/DbSession/DbSessionMiddleware.cs` (`DbSessionPrincipal`), `DbSessionCircuitHandler.cs`
- Test: `DndMcpAICsharpFun.Tests/Auth/ViewingPrincipalTests.cs`, `KeycloakSignInTests.cs`,
  `DbSessionMiddlewareTests.cs`, `DbSessionCircuitHandlerTests.cs`

**Interfaces:**

- Produces:
  - `static class ViewingPrincipal`:
    - claim-name constants `ViewBy = "view_by"`, `ViewId = "view_id"`, `ViewUntil = "view_until"`;
    - `ClaimsPrincipal Create(User target, long adminId, long viewId, DateTimeOffset until)`: NameIdentifier, Name,
      `kc_sub` from the target, no role claims;
    - `ViewInfo? Read(ClaimsPrincipal p)` with `record ViewInfo(long AdminId, long ViewId, DateTimeOffset Until)`;
    - `enum ViewCheck { Ok, TimeLimit, AdminInactive, TargetDeleted }`;
    - `Task<ViewCheck> CheckAsync(ViewInfo view, long targetId, UserRepository users, UserStatusCache status, DateTimeOffset now, CancellationToken ct)`.
  - `DbSessionPrincipal.From` returns `(long? UserId, bool IsAdmin, bool ReadOnly)`: viewing gives
    `(target, false, true)`.

- [ ] **Step 1: Failing tests**:
  - `Create_carries_the_target_and_no_roles` (even when the target is a realm admin);
  - `Read_round_trips`;
  - `Check_ok_for_a_disabled_target`;
  - `Check_time_limit_after_30_minutes` (FakeTimeProvider);
  - `Check_admin_inactive`;
  - `Check_target_deleted`;
  - `ValidateCookie_rejects_and_ends_the_record_on_time_limit`;
  - `ValidateCookie_keeps_a_view_of_a_disabled_target`;
  - `Revalidation_signs_out_an_expired_view`;
  - `Middleware_runs_a_view_read_only_as_the_target`;
  - `Circuit_handler_runs_a_view_read_only_as_the_target`.
- [ ] **Step 2:** Run; FAIL.
- [ ] **Step 3:** Implement. The viewing branch replaces the target-active check. A failed check calls
  `ViewAsRepository.EndAsync` with the mapped reason (`TargetDeleted` maps to `Ended`), then rejects and signs out the
  cookie scheme.
- [ ] **Step 4:** Run the four test classes; PASS.
- [ ] **Step 5:** Commit `feat(view-as): viewing principal and cookie checks`.

### Task 4: Start and Exit endpoints

**Files:**

- Create: `Features/Auth/ViewAs/ViewAsEndpoints.cs`
- Modify: `Extensions/AppExtensions.cs` (map them), `DndMcpAICsharpFun.http`, `dnd-mcp-api.insomnia.json`
- Test: `DndMcpAICsharpFun.Tests/Auth/ViewAsEndpointsTests.cs`

**Interfaces:**

- Produces:
  - `POST /admin/view-as/{userId:long}`, which needs the admin policy and form antiforgery. Handler
    `ViewAsEndpoints.StartAsync(long userId, HttpContext ctx, UserRepository users, ViewAsRepository views, TimeProvider clock, ILogger<ViewAsEndpoints> log)`.
    - It refuses (303 to `/admin/users?viewError=1`) for self, Deleted, or a missing `KeycloakSubject`.
    - Otherwise it calls `StartAsync`, signs in `ViewingPrincipal.Create` with `ExpiresUtc = until` and
      `IsPersistent = false`, logs start, and returns 303 to `/campaigns`.
  - `POST /view-as/exit`, which needs an authenticated user and antiforgery. If the principal is viewing, it calls
    `EndAsync(Exit)`, logs, and signs out the cookie scheme only. It always returns 303 to `/login?returnUrl=/admin/users`.
  - `static bool ViewAsEndpoints.CanView(User target, long adminId)` for the UI.

- [ ] **Step 1: Failing tests** (call the handlers directly with a `DefaultHttpContext` whose `RequestServices` has a
  fake `IAuthenticationService` recording SignIn/SignOut, following the handler-level style of
  `Admin/EvalAdminEndpointsTests.cs`):
  - `Start_signs_in_a_viewing_principal_and_records_it`;
  - `Start_refuses_self`;
  - `Start_refuses_deleted`;
  - `Start_refuses_a_user_without_keycloak`;
  - `Start_allows_a_disabled_user`;
  - `Exit_ends_the_record_and_signs_out_the_cookie_only`;
  - `Exit_without_a_view_just_redirects`;
  - `Start_route_requires_the_admin_policy` (inspect endpoint metadata).
- [ ] **Step 2:** Run; FAIL.
- [ ] **Step 3:** Implement, map, and update the `.http` and insomnia files.
- [ ] **Step 4:** Run; PASS.
- [ ] **Step 5:** Commit `feat(view-as): start and exit endpoints`.

### Task 5: Refusals outside the database session, and page error text

**Files:**

- Modify: `Features/Combat/Live/FightService.cs`, `Features/Dice/RollService.cs`, `Features/Chat/DndChatService.cs`,
  `Features/Combat/Live/FightState.cs`, and the pages found by the audit
- Create: `CompanionUI/Live/LookOnlyText.cs`
- Test: `DndMcpAICsharpFun.Tests/Combat/Live/FightServiceTests.cs` (or the existing file for `FightService`),
  `Combat/Live/RollsActorTests.cs`, `Chat/DndChatServiceTests.cs` (existing chat test file), new `Live/LookOnlyTextTests.cs`

**Interfaces:**

- Consumes: `DbSessionContext.IsReadOnly`, `LookOnlyException.Text`.
- Produces:
  - `FightRefusal.LookOnly` and `RollRefusal.LookOnly`. Every command method returns them before any actor message
    when `IsReadOnly`; pages map them to `LookOnlyException.Text`.
  - `static string LookOnlyText.For(Exception ex, string fallback)` returns `ex.Message` for `LookOnlyException` and
    `fallback` otherwise.

- [ ] **Step 1: Failing tests**:
  - `A_viewing_caller_cannot_change_a_fight` (no event in the journal);
  - `A_viewing_caller_cannot_roll_or_allow_a_reroll` (no log entry, no announce);
  - `A_viewing_chat_turn_answers_and_saves_nothing` (no `ChatTurn` rows, notes unchanged);
  - `LookOnlyText_uses_the_look_only_message`.
- [ ] **Step 2:** Run; FAIL.
- [ ] **Step 3:** Implement. Then audit every page `catch` around a write (`grep -rn "catch" CompanionUI --include=*.razor`)
  and the dice/fight refusal-to-text maps, switching them to `LookOnlyText.For`. Grep page paths for side-effect
  writes during reads and skip those while `IsReadOnly`. List every path checked in the task report.
- [ ] **Step 4:** Run the touched test classes; PASS.
- [ ] **Step 5:** Commit `feat(view-as): refuse fight, dice and chat saving while viewing`.

### Task 6: UI — Admin ▸ Users, banner, notice

**Files:**

- Modify: `CompanionUI/Pages/Admin/AdminUsers.razor`, `CompanionUI/Pages/Admin/UsersTabModel.cs`,
  `CompanionUI/Layout/MainLayout.razor`, `wwwroot/app.css`
- Create: `CompanionUI/Components/ViewAsBanner.razor`, `CompanionUI/Components/ViewNotice.razor`
- Test: `DndMcpAICsharpFun.Tests/Admin/UsersTabModelTests.cs`, new `Auth/ViewAsUiModelTests.cs`

**Interfaces:**

- Consumes: `ViewAsEndpoints.CanView`, `ViewAsRepository.RecentAsync` / `PendingNoticeAsync` /
  `DismissNoticesAsync`, `ViewingPrincipal.Read`.
- Produces:
  - `UserRowAction.ViewAs`, offered by `UsersTabModel.ActionsFor` when `CanView` is true;
  - `static string ViewAsUi.BannerText(string username)`;
  - `static string ViewAsUi.NoticeText(DateTimeOffset at)`;
  - `static string ViewAsUi.ReasonText(ViewEndReason? r)`: Exit "Exit", TimeLimit "time limit", AdminInactive
    "admin signed out", Ended "ended", null "open".

- [ ] **Step 1: Failing tests**:
  - `View_as_is_offered_for_other_active_and_disabled_users`;
  - `View_as_is_not_offered_for_self_deleted_or_no_keycloak`;
  - `Banner_text`;
  - `Notice_text_formats_the_date` (`19 Dec 2026`);
  - `Reason_texts`.
- [ ] **Step 2:** Run; FAIL.
- [ ] **Step 3:** Implement:
  - the "View as" button is a plain `<form method="post" action="/admin/view-as/{id}">` with `<AntiforgeryToken />`;
  - add a "Recent views" table (20 rows);
  - `ViewAsBanner` with an Exit form post goes in `MainLayout` for viewing principals;
  - `ViewNotice` goes in `MainLayout` for non-viewing signed-in users, with Dismiss calling `DismissNoticesAsync`;
  - both use `flex-shrink: 0`, and nothing makes the page scroll.
- [ ] **Step 4:** Run; PASS. Build with no warnings.
- [ ] **Step 5:** Commit `feat(view-as): admin button, recent views, banner and notice`.

### Task 7: Docs and full check

- [ ] **Step 1:** Update CLAUDE.md:
  - in Persistence, add the read-only viewing session and the single `allowWrite` exception;
  - in Sign-in, add "View as" in one paragraph.

  Then run `pnpm lint:md` and expect `0 error(s)`.
- [ ] **Step 2:** Run the full suite (`dotnet test`), build warning-free, and run `openspec validate view-as-user`.
  Everything should pass.
- [ ] **Step 3:** Tick `tasks.md` 1.1–5.1 and commit `docs(view-as): CLAUDE.md and tasks`.
- [ ] **Step 4:** Do the live browser check (tasks.md 5.2) with the dev-flow recipe:
  - throwaway users;
  - an admin views a player and checks the campaign, hero, fight, dice and a chat question;
  - every change is refused;
  - Exit returns to the admin;
  - the record is listed;
  - the player sees and dismisses the notice;
  - check at 390 px and wide;
  - clean up.
