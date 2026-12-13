# Proposal: Admin area and user administration

## Why

Before players can join a DM's campaign (roadmap 0n), admins must be able to create, switch off and remove accounts
from the app — today every account is made in Keycloak's admin console. Admins also run the book pipeline through
`/admin` HTTP calls with a pasted admin key; those operations belong in the app, behind the admin's own sign-in.

## What Changes

- An **Admin** section in the sidebar, visible only to `dnd-admin` users, with four tabs at `/admin/users`,
  `/admin/library`, `/admin/review` and `/admin/maintenance`.
- **Users tab:** list (username, email, admin, status, last sign-in), create a user (Keycloak emails a set-password
  link), disable / enable, send a password-reset email, set a temporary password (fallback when mail is down), grant /
  remove admin, soft delete, restore. The `eval` service user is hidden; admins cannot disable, delete or un-admin
  themselves.
- **Account states:** active, disabled (reversible switch, no clock), deleted (soft: purge date = deletion + 6 months,
  restorable until then). Disabled and deleted users cannot sign in, their website sessions end, and their MCP keys and
  MCP bearer tokens stop working on the next request.
- **Purge:** a daily background job hard-deletes every user whose purge date has passed: all rows they own and their
  Keycloak account.
- **Books tab:** every registered book with its key, pages, entity count and live state; per-book actions (ingest
  text, extract entities, apply overrides, fill fields from 5etools, re-embed entities, sync related lore, rebuild rule
  tables, render pages, coverage report, delete with typed-name confirmation); register a new book (PDF upload, 5etools
  key suggestions); render all pages with progress. One action at a time per book.
- **Book job tracker:** every book action reports start, progress, finish and error to one tracker the Books tab reads
  live; the last result or error is kept on the book row.
- **Review tab:** the existing Review page, moved into the admin area (`/review` redirects).
- **Maintenance tab:** rebuild BM25 stats, compact duplicate entities, backfill source keys, validate canonical files,
  import 5etools, reconcile the book registry — one button each, with a confirmation and the result shown.
- **Keycloak:** the app manages users through Keycloak's admin REST API with a service account on the `dnd-web`
  client (realm-management `manage-users`, `view-users`, `query-users`). The `Dnd` realm sends mail through SMTP —
  Mailpit in the PersonalCommandCenter stack for now (inbox at `http://mailpit.pcc.localhost`), Resend later by
  changing only the realm's SMTP settings.
- The existing `/admin` HTTP routes stay for scripts (admin key).

## Capabilities

### New Capabilities

- `admin-area`: the admin section, its tabs and who can reach them.
- `user-administration`: account states, the Users tab actions, guards and the purge job.
- `book-administration`: the Books tab, the book job tracker and per-book actions.
- `admin-maintenance`: the Maintenance tab.

### Modified Capabilities

- `companion-user-auth`: sign-in and live sessions refuse disabled and deleted users.
- `mcp-personal-keys`: keys and bearer tokens of disabled or deleted users are refused.
- `sidebar-navigation`: the Review link is replaced by an Admin link.
- `entity-verification-review`: the Review page lives at `/admin/review`.

## Impact

- New: Keycloak admin client, user-status columns + migration, purge hosted service, book job tracker, admin Blazor
  pages.
- Changed: sign-in, cookie validation, MCP auth middleware, book services (report to the tracker), MainLayout nav,
  Review page route.
- PersonalCommandCenter repo: Mailpit service + Traefik route; `Dnd-realm.json` gets the `dnd-web` service account,
  its realm-management roles and the SMTP settings; the live realm needs the same applied once.
- Out of scope: "view as user" (roadmap 0q), campaign members (0n), the eval tab (change 3).
