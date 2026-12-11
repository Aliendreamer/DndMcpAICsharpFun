# Level-up spell lists: implementation plan

**Goal:** level-up and build advice only offer spells the class can learn.
**Spec:** `openspec/changes/level-up-spell-lists/` (design.md, specs/).

## Global constraints

- Warnings are errors. New `.cs` files end without a trailing newline. Tests pass
  `TestContext.Current.CancellationToken` to async calls.
- TDD: every new test must fail on the old behaviour before the fix.

## Task 1

**Files:** create `Features/CharacterAdvice/SpellAccess.cs`; modify `EntityOptionProvider.cs`, `LevelUpPlanner.cs`,
`LevelUpAdviceService.cs` in the same folder; tests in `DndMcpAICsharpFun.Tests/CharacterAdvice/`.

- [ ] **1. `SpellAccess`**

  ```csharp
  /// SpellList null and HighestLevel 0 = learns no spells.
  public sealed record SpellAccess(string? SpellList, int HighestLevel)
  {
      public static SpellAccess For(ClassLevel c, DndVersion edition);
  }
  ```

  By `MulticlassSpellcasting.Classify(c)`: None → `(null, 0)`; Pact → class name and `WarlockPact([c])` slot level;
  Third → "Wizard"; Full/Half → class name. Highest level = last non-zero of
  `MulticlassSlotTableSeeder.SlotsForCasterLevel(ResolveSlotSource([c], edition), edition)`. Highest level 0 → `(null, 0)`.

  Tests (one per classification): Bard 3 → ("Bard", 2); 2014 Paladin 1 → (null, 0); 2024 Paladin 1 → ("Paladin", 1);
  Fighter/Eldritch Knight 7 → ("Wizard", 2); Fighter/Champion 7 → (null, 0); Warlock 3 → ("Warlock", 2);
  Artificer 5 → ("Artificer", 2).

- [ ] **2. `LevelUpPlanner`**: the Spells choice opens when `SpellAccess.For` of the advanced class rises from before to
  after (before = level 0 = none for a dip). Label unchanged: `New level-{n} spells`. Slot before/after fields unchanged.

  Tests: Warlock 2→3 opens "New level-2 spells"; Cleric 3/Wizard 1 advancing Wizard opens no Spells choice;
  Cleric 4/Wizard 2 advancing Wizard opens "New level-2 spells".

- [ ] **3. `EntityOptionProvider.SpellOptions`** (same signature; `className` is the spell list). Allowed =
  `retrieval.ListAsync(query with Type Spell, SpellLevel, Edition, CastableByClass = className, cap 200)`.
  No concept: allowed rows ordered by name then source, distinct by name (case-insensitive). Concept: `SearchAsync` as
  now, keep hits whose id is allowed, distinct by name; if none, the no-concept list. No search call when there is no
  concept or the allowed list is empty. Update the stale doc comment.

  `FeatOptions` keeps only `Type == EntityType.Feat` hits; `SubclassOptions` only `EntityType.Subclass`.

  Tests (hand-rolled fake retrieval): no concept → class list, sorted, duplicate name once, no search made; concept →
  hit order kept, foreign spell and Class hit dropped; concept with no allowed hit → class list; feat hits of another
  type dropped; subclass-shaped hit of another type dropped. Fix `BuildRecommenderServiceTests` fakes so `ListAsync`
  returns the class list (assertions stay).

- [ ] **4. `LevelUpAdviceService`**: the Spells choice uses `SpellAccess.For` of the advanced class (new class level,
  the hero's subclass in it, campaign edition) for list and level; remove its own `HighestSlotLevel`.

  Test through `PlanForClassAsync`: Fighter / Eldritch Knight at 6 → the list query has `CastableByClass` "Wizard" and
  `SpellLevel` 2; Warlock 2 → "Warlock", 2.

- [ ] **5.** `dotnet build` 0 warnings; `dotnet test --project DndMcpAICsharpFun.Tests --filter
  "FullyQualifiedName~CharacterAdvice|FullyQualifiedName~Chat"` green; commit by file name:
  `fix(advice): offer only spells the class can learn`.
