# Proposal

## Why

The full audit of 2026-12-22 left 15 questions for the owner. They were answered on 2026-12-24; this change builds the answers before 1.0.0.

## What Changes

Numbers are those of the list the owner answered (audit ids in brackets).

- **2 (A4)** Taking away an admin role ends that person's open sign-ins within a minute, as disabling an account does.
- **3 (A6)** The two eval routes always act as the seeded eval user; the `userId` field goes away.
- **5 (D3)** Registering a PDF that is already registered is refused.
- **6 (C4)** Armour class, speed and initiative count Defense, Draconic Resilience, Unarmored Movement and Alert, and can be corrected by hand.
- **7 (C12)** At level 19 (2024) a hero takes an Epic Boon or any other feat.
- **8 (B8)** 2024 encounters are rated with the budget as a maximum, and the builder spends up to it.
- **9 (B5)** Saving a private note tells only its writer's open pages.
- **10 (E10)** Saving a history entry that someone else changed meanwhile warns first.
- **12 (F12)** Deleting a log entry, removing an encounter from a campaign and changing an admin role ask first.
- **13 (F14, B10)** The campaign log and the review list show 50 at a time.
- **14 (D8, D10)** Admin ▸ Books shows a failed search update and work lost while waiting at a restart.
- **15 (D11)** The settings nothing reads (`Qdrant:ApiKey`, `Reranker:TopN`) are deleted.
- **New (owner, 2026-12-24)** The app rolls the hit die of a new level; the number is no longer typed.
- **New (owner, 2026-12-24)** The "Members" tab is named "Players", and a hero card shows its player's username.
- **New (owner, 2026-12-25)** "Start session" is on the Sessions tab, and the party rest is on the Game table only, with a new look.

Unchanged by decision: **1 (A3)** an admin's "View as" shows the viewed user's notes; the documents say so now. **4 (E3)** players do not open old sheets of
other heroes. **11 (F8)** "Hit" and "Heal" may be pressed twice; there is an Undo.

## Capabilities

### New Capabilities

None.

### Modified Capabilities

- `live-fight-view`, `campaign-sessions`, `campaign-hero-pages`, `campaign-members`, `session-attendance`, `user-administration`, `admin-security`, `admin-view-as-user`, `campaign-notes`, `campaign-history`, `campaign-log-history`, `campaign-encounters`,
  `encounter-design`, `level-up-choices`, `practice-heroes`, `book-source-registry`, `book-administration`, `entity-verification-review`.

## Impact

- HTTP: `POST /admin/eval/turn` and `/admin/eval/tool` lose `userId`; `DndMcpAICsharpFun.http` and `dnd-mcp-api.insomnia.json` follow.
- MCP: `build_encounter` and `rate_encounter` give other 2024 ratings; tool names, texts and parameters stay, so no eval run.
- Database: one column on `IngestionRecords`. No book data and no GPU.
