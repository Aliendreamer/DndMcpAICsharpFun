# Proposal

## Why

Every write to campaign data has the same steps: make the change, turn a database refusal into "not allowed", commit,
then tell the open pages. The refusal is caught by hand at 25 places in 10 repositories, and "announce after the commit"
is a rule only reviewers check. One mix-up has already reached users: saving a spell loadout without a change said "You
cannot change this hero's loadouts" (audit B1), because "nothing changed" was read as "refused".

This is pattern 3 (Template Method) of `docs/audits/2026-12-22-design-pattern-proposal.md`. Maps, the next campaign
feature, needs a new write path, so the shared steps should exist before it.

## What Changes

- One place runs the steps of a campaign write. The repository supplies only the change and whom to tell. Telling nobody
  has to be said, with a reason.
- The result separates four outcomes: saved, nothing to change, refused, and a conflict such as a name already in use.
- The history and notes repositories use it. They are the newest and simplest, and the closest model for Maps.
- A test stops new hand-written refusal handling. The other 8 repositories (19 places) are on its list and move over when
  they are next changed; the list can only get shorter.

Out of scope: Maps itself (it needs its own design; it will be the first new feature on these steps), converting the
other 8 repositories, and whom a private note is announced to (an open decision in the audit).

## Capabilities

### New Capabilities

- `campaign-writes`: what every write to campaign data guarantees about refusals, conflicts and telling open pages.

### Modified Capabilities

None.

## Impact

- New: `Features/Campaigns/Writes/` (the steps, the result, the live signals), tests, a guard test.
- Changed: `HistoryRepository.cs`, `NoteRepository.cs`. Their public methods stay the same, so no page changes.
- No database, HTTP endpoint, MCP tool or prompt change. No GPU run needed.
