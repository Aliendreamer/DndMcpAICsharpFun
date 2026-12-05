# Proposal: level-up advice without a hero

## Why

`plan_level_up` needs a saved hero snapshot, so "what should my level 4 fighter take at 5?" never reaches the coach
when the player has no hero. Owner picked option (a) on 2026-12-05: the coach also plans from a class and a level.

## What Changes

- `plan_level_up` accepts `className` + `currentLevel` (and an optional `subclass`) instead of `heroSnapshotId`.
- Without a hero, the plan uses the chat's edition (MCP: the explicit `edition`), assumes no Constitution modifier for
  the HP gain and says so in a note, and offers no multiclass dips (they need ability scores; a note says so).
- With a hero, nothing changes.

## Impact

`LevelUpAdviceService`, `CompanionToolset` (`plan_level_up`), the MCP edition layer, tests, the chat tool snapshot.
