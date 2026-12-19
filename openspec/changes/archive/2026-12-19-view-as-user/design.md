# Design

## Context

See proposal.md for why. Today the Keycloak OIDC sign-in ends in `KeycloakSignIn.ToLocalPrincipalAsync`, which builds the
app's own cookie principal: `NameIdentifier` (local user id), `Name`, the `kc_sub` marker and the realm roles. Everything
reads that principal:

- pages read `NameIdentifier` from `AuthenticationState`;
- `DbSessionMiddleware` (HTTP) and `DbSessionCircuitHandler` (Blazor) turn it into `DbSessionContext.RunAsUser`, which
  `DbSessionInterceptor` copies onto every connection, so row-level security sees the same user;
- `DndChatService` reads `HttpContext.User` directly; its companion tools run in-process with that user id; the
  loopback MCP tools are lookups only;
- `FightService` and `RollService` check the caller's role, then send messages to actors that write in system mode on
  their own threads (the caller's `AsyncLocal` session does not reach them).

`KeycloakSignIn.ValidateCookieAsync` rejects a cookie whose user is not Active, and
`UserStatusRevalidatingStateProvider` re-checks open circuits every minute. The cookie lasts 12 hours. The Keycloak SSO
session outlives the app cookie, so dropping only the app cookie and challenging again signs the same browser back in
without a password.

## Goals / Non-Goals

**Goals:**

- One swap point: a view is just a different cookie principal, so no page needs its own view logic.
- Look-only enforced twice: explicit refusals where writes do not go through the caller's database session (actors,
  chat saving), and the database refusing every write of a viewing session.

**Non-Goals:**

- Acting as the user (owner ruled it out).
- Viewing through MCP: a view is a browser session only; MCP keys and bearer tokens are unchanged.
- Viewing two users at once, or keeping an admin tab open as the admin while another tab views (the cookie is per
  browser: all of the admin's tabs in that browser become the view; a second browser or private window stays the
  admin).

## Decisions

### 1. The view is an app cookie for the target, marked with the admin (owner: approach A)

`POST /admin/view-as/{userId}` (admin policy, antiforgery, form post from Admin ▸ Users) checks the target (not self,
not Deleted, has a Keycloak subject), inserts a view record as the admin, then signs in the cookie scheme with a
**viewing principal**:

- `NameIdentifier` = target id, `Name` = target username, `kc_sub` = target's Keycloak subject;
- **no role claims** — so the admin policy refuses admin pages even when the target is an admin;
- `view_by` = admin's local id, `view_id` = the record id, `view_until` = start + 30 minutes (ISO, UTC);
- cookie `ExpiresUtc` = `view_until`, not persistent.

Then it redirects to `/campaigns`.

*Alternatives:* Keycloak impersonation (needs impersonation rights for the service account and a claim mapper,
replaces the admin's Keycloak session, exit means a full log-in) and a swap inside one Blazor circuit (the chat reads
`HttpContext.User` and would answer as the admin) — both rejected with the owner.

### 2. Exit and the end of a view

`POST /view-as/exit` (any viewing principal, antiforgery) ends the record with reason Exit (system mode, reason
`view-as-end`), signs out **only the cookie scheme**, and redirects to `/login?returnUrl=/admin/users`; Keycloak SSO
signs the admin straight back in.

`ValidateCookieAsync` gains a viewing branch, used instead of the target-active check:

- past `view_until` → end the record (TimeLimit) and reject;
- the admin (`view_by`) not Active → end the record (AdminInactive) and reject;
- the target Deleted → end the record (Ended) and reject;
- otherwise accept, **even if the target is Disabled**.

`UserStatusRevalidatingStateProvider` applies the same checks to open circuits each minute, so an open page ends within
a minute of the limit.

If the browser simply drops the expired cookie, no request ever sees the record. So an open record whose
`StartedAt + 30 min` has passed is **treated** as ended at that time with reason TimeLimit wherever records are read
(the list, the notice). No background worker.

The admin's realm role is not re-checked during a view (it lives in Keycloak); the 30-minute cap bounds that.

### 3. Look-only in the database session

`DbSessionState` gains `ReadOnly`. `DbSessionPrincipal.From` reports a viewing principal; the middleware and the
circuit handler call `RunAsUser(targetId, isAdmin: false, readOnly: true)`. `DbSessionInterceptor` sets a fourth
setting on **every** connection: `default_transaction_read_only` on or off (always set, so a pooled connection never
keeps it). Postgres then refuses every write in that session, including inside `SECURITY DEFINER` functions.
`EnterSystemMode` keeps the current `ReadOnly` flag, so a nested system-mode block in a viewing flow cannot write. The
one exception is ending a view record: Exit and the cookie-validation end paths run under the viewing principal, so
they enter system mode with an explicit, named write override (`EnterSystemMode("view-as-end", allowWrite: true)`).
Nothing else uses that override; a test asserts it. (A `SECURITY DEFINER` function would not help: Postgres refuses
writes in a read-only transaction whoever owns the function.)

Reads that write as a side effect (if any are found on a page's path during a view, e.g. a usage touch) are **skipped**
while viewing, not swallowed; the builder lists the ones found. Sign-in's user upsert and the MCP key touch never run in
a view (no OIDC sign-in, no MCP).

Postgres error `25006` (read-only transaction) is turned into a `LookOnlyException` ("Look only — you are viewing as
another user.") in **one place**: an EF `SaveChangesInterceptor` (`SaveChangesFailed`) plus a `DbCommandInterceptor`
(`CommandFailed`) for raw SQL and function calls, so no repository needs its own mapping. Pages that show a generic
"save failed" are changed to show the exception's text for `LookOnlyException`.

### 4. Explicit refusals where the database session does not reach

`DbSessionContext.Current.ReadOnly` is the single "am I viewing" signal on the server, the same in HTTP and circuits:

- `FightService` and `RollService` refuse every command before messaging an actor (actors write in system mode on
  their own threads); reads go on as normal.
- `DndChatService` uses the same `DbSessionContext` signal (the circuit handler sets it for the chat's flow): when
  viewing, `PersistAsync` and the notes rewrite are skipped. Questions still run as the target
  (history, notes and tools from the target). Write-capable companion tools fail through the read-only database.
- The MCP access page: create and revoke are refused (and the database refuses them too).

### 5. The record table and the notice

New table `ViewAsSessions`:

- columns: `Id`, `AdminUserId`, `TargetUserId`, `StartedAt`, `EndedAt?`, `EndReason?` (enum stored as text: Exit,
  TimeLimit, AdminInactive, Ended), `NoticeDismissedAt?`;
- FORCE RLS: admins (`is_admin` session) read and insert; ending and the purge run in system mode;
- the target never reads the table directly. Two `SECURITY DEFINER` functions:
  - one returns only the latest ended, undismissed view date for the current user;
  - one dismisses that user's notices.

  The admin's identity never reaches the target.

The layout shows the notice on every page until dismissed, with the latest view's date when there were several; it ("An admin viewed your account (look only) on 19 Dec") for a non-viewing session that has
one, with a Dismiss button. A viewing session never shows it, and could not dismiss it anyway (read-only).

User purge deletes the records of a purged user (either side).

### 6. UI

- Admin ▸ Users: a "View as" form button per row, hidden for self, Deleted and users without a Keycloak subject.
- A "Recent views" list on the same page: last 20 records, with admin, user, start, end and reason.
- `MainLayout` banner for a viewing principal: "Viewing as <user> — look only · Exit". Exit is a plain HTML form post
  with `<AntiforgeryToken />`, so it works from static and interactive pages alike.
- The nav hides admin links, which follows from the missing role.

### 7. Logging

`LoggerMessage` entries are written:

- on start: admin id, target id, view id;
- on end: view id and reason.

They never include page content.

## Risks / Trade-offs

- [A page swallows the error or shows a generic "save failed"] → Builder checks every write path's error display and
  makes sure it shows the `LookOnlyException` text; spec scenarios cover a hero save, a roll and "End my turn".
- [A write path that does not use the caller's database session] → The ones found are actors (refused in
  `FightService`/`RollService`) and system-mode blocks (keep `ReadOnly`). The builder greps for other
  `EnterSystemMode` / `Task.Run` / actor `Tell` paths reachable from a page.
- [The admin's other tabs become the view] → Documented; the banner is on every page.
- [The admin loses the dnd-admin role mid-view] → Not re-checked; the view ends within 30 minutes.
- [The chat uses GPU time during a view] → Accepted by the owner; the normal chat rate limiter applies.

## Migration Plan

One EF migration adds the table, its RLS policies and the two functions. Rollback = revert the commit and drop the
table; no other data changes.
