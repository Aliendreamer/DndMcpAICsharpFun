# Design: level-up spell lists

## Context

`EntityOptionProvider.SpellOptions` runs a vector search with the class name as query text, and
`EntityRetrievalService` adds anything the query names (the Bard class) to the hits. `ListAsync` with
`CastableByClass` already joins spells to classes through `SpellClassIndex` (5etools, both editions).

## Approaches

1. **Filter the search hits by class.** Small, but only 25 hits are searched, so most of the list would be missing.
2. **Use the class list (chosen).** Complete, deterministic, no embedding or reranking.

## Decisions

- `SpellAccess.For(ClassLevel, DndVersion)` says which class's list applies and the highest spell level that class
  level alone can learn: Warlock by pact slot level, third casters by their own slots with the Wizard list, other
  casters by their own slots, non-casters none.
- `LevelUpPlanner` opens a Spells choice when that highest level rises, comparing the advanced class before and after.
- Without a concept, `SpellOptions` returns every castable spell of the level, sorted by name and deduplicated by name.
- With a concept, it keeps the concept search hits that are in the class list. When none are, it returns the class list.
- When the class list is empty (no index), options are empty: no option is better than a wrong one.

## Non-goals

- Planner speed, Mystic Arcanum (Warlock 11+), and spells granted only by a subclass.
