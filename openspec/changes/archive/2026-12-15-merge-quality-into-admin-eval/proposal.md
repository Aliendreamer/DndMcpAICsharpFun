## Why

The owner decided the chat-quality history is for admins only, and that the Quality page and Admin ▸ Eval are one
thing shown twice. Players have no use for eval scores.

## What Changes

- The Quality history (tiles, chart, run table, failed questions) moves onto **Admin ▸ Eval** (`/admin/eval`), under
  the existing run controls (start, cancel, live progress, import). One admin-only page.
- `/quality` is removed. Its sidebar link goes away, and the old address redirects to `/admin/eval` for admins
  (non-admins get the normal not-allowed page).
- **BREAKING (UI only):** players no longer see eval scores anywhere.

## Capabilities

### Modified Capabilities

- `eval-history`: the history page is admin-only and lives on Admin ▸ Eval.

## Impact

- `CompanionUI/Pages/Quality.razor` (removed; its parts move), `CompanionUI/Pages/Admin/AdminEval.razor`,
  `CompanionUI/Layout/MainLayout.razor` (nav), README and CLAUDE.md eval sections. No API or data change.
