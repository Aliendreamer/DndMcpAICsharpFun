# Tasks

## 1. Database

- [x] 1.1 `ViewAsSessions` table, RLS policies (admins read/insert; system mode end/purge), the two `SECURITY DEFINER`
  notice functions, EF migration — verify: persistence tests as `dnd_app` (admin can list, player cannot read, notice
  function returns only a date, dismiss works).
- [x] 1.2 `DbSessionState.ReadOnly`; `DbSessionInterceptor` always sets `default_transaction_read_only`; the named `view-as-end` write override (only user, tested);
  `EnterSystemMode` keeps `ReadOnly` — verify: tests that a read-only session's insert, update and `SECURITY DEFINER`
  call fail with 25006, and a pooled connection afterwards writes normally.
- [x] 1.3 25006 → `LookOnlyException` in one EF SaveChanges + command interceptor — verify: tests for a SaveChanges write and a SECURITY DEFINER call.

## 2. Viewing principal and cookie

- [x] 2.1 Build the viewing principal (target ids, no roles, `view_by`, `view_id`, `view_until`) and
  `DbSessionPrincipal.From` reporting it — verify: unit tests.
- [x] 2.2 `POST /admin/view-as/{userId}` (admin policy, antiforgery, target rules, record insert, sign-in, redirect) and
  `POST /view-as/exit` — verify: endpoint tests (admin ok, non-admin 403, self/deleted/eval refused, disabled ok);
  update `DndMcpAICsharpFun.http` and `dnd-mcp-api.insomnia.json`.
- [x] 2.3 Cookie validation and circuit revalidation viewing branch (time limit, admin inactive, target deleted end the
  record; disabled target accepted) — verify: tests with the app clock.
- [x] 2.4 Middleware and circuit handler run a viewing principal as `readOnly: true`, `isAdmin: false` — verify: test.

## 3. Refusals

- [x] 3.1 `FightService` and `RollService` refuse commands while viewing — verify: tests (nothing reaches the actor).
- [x] 3.2 `DndChatService` skips saving turns and notes while viewing, still answers — verify: test (no `ChatTurn` rows
  after a viewing turn).
- [x] 3.3 Every page write path shows the look-only text (hero, campaign, notes, log, members, invites, Bastions, MCP
  access, chat) — verify: list the paths checked in the task report; bUnit test for at least one page.

## 4. UI

- [x] 4.1 Admin ▸ Users: "View as" button with the target rules and a "Recent views" list (open past-limit rows read as
  TimeLimit) — verify: bUnit tests.
- [x] 4.2 Layout banner with Exit for a viewing principal; admin nav hidden — verify: bUnit test.
- [x] 4.3 Viewed user's notice with Dismiss; never in a view — verify: bUnit tests.
- [x] 4.4 User purge removes the purged user's view records — verify: purge test.

## 5. Check

- [x] 5.1 Full test suite green, build without warnings, `openspec validate view-as-user`.
- [x] 5.2 Live browser check: admin views as a throwaway player (campaign, hero, fight, dice, chat question), every
  change refused, Exit back to admin, record listed, the player sees the notice and dismisses it; 390 px fits; clean up.

## Workflow follow-up

- Update CLAUDE.md (sign-in / persistence sections) with the viewing principal and the read-only session.
- Archive with `openspec archive view-as-user -y`, then run the skill-optimizer on dev-flow.
