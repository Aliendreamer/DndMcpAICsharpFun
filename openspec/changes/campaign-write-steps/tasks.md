# Tasks

## 1. The shared steps

- [x] 1.1 `Features/Campaigns/Writes/`: `CampaignWriter`, `Change<T>`, `WriteResult<T>`, `LiveSignal` (design 1-6), test
  first. Verify: tests on `dnd_app` against the Testcontainer for insert, update and delete refused by row-level security,
  0 rows, unique and foreign key violation, nothing to change, look-only passes through, any other error passes through.
- [x] 1.2 Announcing: once, only after `Saved`, after the commit in both methods; a failing announcement keeps the save.
  Verify: tests in which the announcer reads the row on a second connection, and one with a throwing `announce`.
- [x] 1.3 `RunInTransactionAsync` under a retry. Verify: a test whose first try fails with a transient error stores one row and
  announces once.
- [x] 1.4 Guard test in `DndMcpAICsharpFun.Tests/Architecture` with the current count per file (design 9). Verify: it
  passes now, and fails for an invented file and for a stale entry.

## 2. First users (one commit each)

- [x] 2.1 `HistoryRepository`: add, update, delete; public methods unchanged; off the guard list. Verify: its repository, row-level
  security and announcement tests pass unchanged.
- [x] 2.2 `NoteRepository`: create, update, delete; the same. Verify: its tests pass unchanged.

## 3. Finish

- [x] 3.1 CLAUDE.md, "Live updates": the rule names `CampaignWriter` as the way to write campaign data. Verify: `pnpm lint:md` 0 errors.
- [ ] 3.2 Full test suite and build without warnings. Verify: `dotnet test` summary.
- [ ] 3.3 Rebuild the app; with one campaign open in two tabs, add, edit and delete a history entry. Verify: the other
  tab follows, app log has no errors.
