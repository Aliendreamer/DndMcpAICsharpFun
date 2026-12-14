# Tasks

## 1. Infrastructure (PersonalCommandCenter repo)

- [x] 1.1 Add Mailpit to the PCC compose + Traefik route `mailpit.pcc.localhost`; extend `Dnd-realm.json` (dnd-web
  service account with `manage-users`, `view-users`, `query-users`; `smtpServer` → mailpit; `resetPasswordAllowed`);
  add the idempotent `apply-dnd-admin.sh` and run it on the live realm. Verify: the inbox opens at
  `http://mailpit.pcc.localhost`, a client-credentials token for `dnd-web` lists `/admin/realms/Dnd/users`, and a
  test email from the realm arrives in Mailpit.

## 2. Accounts

- [x] 2.1 User status model + migration + repository methods (list, get, create linked, set status, purge-due,
  last sign-in). Verify: repository tests against Postgres; migration replay leaves existing users Active.
- [x] 2.2 Keycloak admin client + test realm service account. Verify: integration tests against the Keycloak
  Testcontainer create, disable, role-grant, reset-password and delete a user.
- [x] 2.3 Access enforcement (sign-in refusal, cookie validation, circuit revalidation, MCP key and bearer) with the
  status cache. Verify: tests show a disabled user's cookie, key and bearer are refused and an active user's are not.
- [x] 2.4 `UserAdminService` (create, disable/enable, reset email, temporary password, admin role, soft delete,
  restore, self-protection). Verify: unit tests with a fake Keycloak client and real Postgres.
- [x] 2.5 Purge service + daily worker + EF-model coverage test. Verify: a due user's data and Keycloak account are
  gone, a not-due user is untouched, and every entity with `UserId` is covered.

## 3. Admin area UI

- [x] 3.1 Admin shell (`/admin/*` routes, tabs, sidebar Admin link, Review moved + `/review` redirect) and the Users
  tab. Verify: unit tests of the row-action/guard helpers; live screenshots of the Users tab.

## 4. Books

- [x] 4.1 Book job tracker + last-outcome columns + migration + queue workers reporting. Verify: tracker tests
  (one job per book, complete/fail persisted, worker reports).
- [x] 4.2 `BookAdminService` + Books tab (list, per-book actions, register upload, delete confirmation, coverage panel,
  render all with progress). Verify: service tests; live screenshots of the Books tab and a render-pages progress run.

## 5. Maintenance

- [x] 5.1 `MaintenanceService` + Maintenance tab (one action at a time, confirmations, results). Verify: service tests
  (gate, results, errors); live screenshot.

## 6. Docs

- [x] 6.1 CLAUDE.md (Sign-in: accounts are created in the app; Mailpit), README, the dev-flow and book-ingestion
  skills (admin UI as the normal way to run book actions). Verify: `pnpm lint:md` 0 errors.

## 7. Live check

- [x] 7.1 Rebuild; as `test`: create a user, the email lands in Mailpit, set the password through its link, sign in
  as that user in a second browser context; disable → the second context is signed out and MCP with their key is 401;
  enable; delete + restore; run one book action and one maintenance action from the UI.

## 8. Paged lists (owner follow-up 2026-12-14)

- [x] 8.1 Users: database paging (15), search, status and admins-only filters in the URL; admin-member list cached 1 min.
- [x] 8.2 Books: database paging (50), search and edition filter in the URL; page cache invalidated on register, delete
  and job end; `GET /admin/books` default 50 (max 200), search/edition params, `Cache-Control` + `ETag` / 304;
  `.http` and Insomnia updated.

## Workflow follow-up

- On "commit": `openspec archive admin-area-and-users -y`, then the `skill-optimizer` tune-up.
