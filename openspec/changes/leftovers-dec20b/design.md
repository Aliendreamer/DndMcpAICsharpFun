# Design

## Context

These are four small fixes that the owner approved on 2026-12-20, after a live check of each one.

## Decisions

1. **Entry search page.** Each row shows "p. N" from the entry's `PdfPage`, which `BookEntry` already carries, after
   the name and type. It is a display change only, with no grouping.
2. **Type override (owner chose option A over declining the entry).**
   - `OverrideMerger` accepts `field: "type"`, with a string value that is parsed once into `EntityType`. An unknown
     value is refused with a reason, like other bad values.
   - The entry id is not changed, so the id keeps "subclass". The owner accepted this.
   - Add one override to `tce.overrides.json`: `tce.subclass.beast-master-companions`, `type` = `Rule`,
     `extracted` = `Subclass`.
   - Apply the overrides for TCE only, through `apply-overrides`. This re-embeds the changed entry and takes seconds of
     GPU.
   - Check that the 5etools import or a re-extract does not undo it, the same way as name overrides.
3. **Planner without embedding.**
   - `LevelUpAdviceService` finds the class and the current subclass with the payload listing filtered by exact `Name`,
     type and edition. This is the way `ClassDataSource.FindExactAsync` works. It replaces the semantic
     `SearchDiagnosticAsync`, then the name match.
   - The grounding contract is unchanged: when no exact match exists, it still skips the class or gives the 2024 note.
4. **Option listings cached.**
   - `EntityOptionProvider` caches its listing results in a named FusionCache, keyed by the full query, for 1 hour.
   - The cache is cleared on book create and delete through a new `IBookListInvalidator`, and on `BookJobTracker.Ended`.
     This is the same pattern as `LibraryListInvalidator`.
   - The implementer times a warm and a cold call, and names any remaining slow step in the report. Any embedding
     search left in the plan path is reported, not removed blindly.
5. **Encounter cards.** When a tool result is an object with a `groups` array, `ChatCards.Pick` reads each
   `groups[].monster` as an entry of type Monster. The cap of 3 cards still applies.

## Risks

- The listing cache can serve stale options for up to 1 hour if a book changes outside the tracker hooks. This matches
  the Library cache today.
- If the 5etools import re-adds the subclass type, the override must win. A test covers this.
