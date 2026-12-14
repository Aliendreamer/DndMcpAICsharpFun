## Context

`/quality` (every signed-in user) and `/admin/eval` (admins) were split in the eval-tab change. Owner, 2026-12-14:
Quality is admin-only, and the two are merged.

## Decisions

- **One page, `/admin/eval`.** A compact control strip on top (set picker, Start with the GPU warning, Cancel, live
  progress, Import reports), then the history as on today's Quality page: latest tiles, the run-order chart with the
  90% goal line, the paged run table, and the selected run's failed questions. The page fits one screen; only the run
  table and the failed-questions list scroll inside themselves.
- **Reuse, don't rewrite.** The Quality page's markup and code move into a component (e.g. `EvalHistoryPanel`) that
  Admin ▸ Eval hosts, so the chart and table logic stay as they are. When a run finishes or is cancelled, the history
  reloads.
- **`/quality`** keeps a tiny admin-only page that redirects to `/admin/eval`, so bookmarks work. The sidebar link is
  removed (the Admin link already leads there).
- Admin policy, `<SignedOutGuard />`, and the admin-key exemption list follow the existing admin-page checklist
  (dev-flow skill).

## Risks

- One screen: the control strip must stay one row so the chart and table fit. If it can't, the strip wraps into two
  short rows; no window scroll either way.
