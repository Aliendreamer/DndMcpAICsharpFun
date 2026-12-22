# Design

## Context

See proposal.md for why. In `LevelUpEngine.cs` today:

- `PlanCoreAsync` (about 250 lines) builds the choices in a fixed order. `Add` keeps the first choice per key, so the
  subclass table's maneuver count wins over the one guessed from a feature name.
- `ApplyStepAsync` and `AnswerStepAsync` hold the same count check twice, with exceptions for `asi`, `epicBoon` and
  `multiclassTools`. `RefuseRepeatedPicks` has its own exceptions by key.
- `ApplyChoiceAsync` is a `switch` of 11 labels and a `default` that also catches any key nobody thought of.
- Some choices depend on others in the same step: Expertise is checked against the skills just picked, and a subclass picked now
  decides the spell and maneuver picks.
- Spells also add notes, some of them "informational" (not repeated as warnings on replay).

The kinds: `skills`, `multiclassSkills`, `multiclassTools`, `maneuvers`, `fightingStyle`, `subclass`, `asi`, `epicBoon`,
`metamagic`, `expertise`, `invocations`, `weaponMastery`, `cantrips`, `spells`, `mysticArcanum`.

## Goals / Non-Goals

**Goals:** all rules of one kind in one class; the same checks for every kind; identical plans and sheets for every
class and level in both editions, apart from the new note.

**Non-Goals:** splitting the rest of the engine (hit points, items, multiclass rules); new kinds of picks; changing how
the panel looks; a strategy per edition.

## Decisions

1. **The interface**, in `Features/LevelUp/Choices/ILevelChoice.cs`:

   ```csharp
   public interface ILevelChoice
   {
       string Key { get; }                                                    // stored in saved heroes: never change it
       Task<ChoiceOffer> OfferAsync(LevelChoiceContext ctx, CancellationToken ct);
       string? Refuse(StepChoice choice, string answer);                      // count, already on the hero, same pick twice
       Task ApplyAsync(ApplyContext ctx, StepChoice choice, string answer, CancellationToken ct);
   }
   ```

   `ChoiceOffer` holds a `StepChoice?` (null: this level does not ask) and notes, each marked informational or not.
2. **`LevelChoiceContext`** is what `PlanCoreAsync` works out before the first choice: the sheet, class data and rows, both
   levels, edition, the planner's delta, the subclass (held, or picked in this step) and its data, and the caster facts.
   It is read-only. **`ApplyContext`** carries the sheet being rebuilt, the class level, and the lists the replay collects
   (ability increases, feats taken, dropped choices).
3. **The order is written down in one list** (`LevelChoices.All`), with a comment for each dependency: skills before Expertise,
   subclass picks before the generic feature picks. The kinds that come from the planner's open choices (`subclass`, `asi`,
   `metamagic`, `expertise`, and fighting style or maneuvers named by a class feature) stay in the planner's order at their
   place in the list, as today. The recorded plans (see Risks) pin the result.
4. **The list is built inside the engine** from the services it already has (class data, equipment catalog, log), so the
   engine's constructor and its 19 test call sites do not change. *Alternative:* register each class in the container;
   rejected, because the container's order would then silently decide the order of the choices.
5. **Shared behaviour lives in small base classes:** `NamedPickChoice` (fighting style, maneuvers, metamagic,
   invocations), `SpellPickChoice` (cantrips, spells, Mystic Arcanum) and `FeatPickChoice` (`asi`, `epicBoon`). The other six stand alone.
6. **No default case.** A planned choice without a class cannot exist, because only the classes plan choices. A saved key
   that is not due stays a dropped choice with "Not a choice at …", as today. `swapOut`, `swapIn` and `hpRoll` are not choices
   and stay in the engine, as constants.
7. **Missing numbers are reported.** A kind may name the subclass features that imply it (for maneuvers `Combat Superiority`,
   a name ending in `Maneuvers`, or `Battle Master`, under which the books on file keep that text). When the level gives
   such a feature and no count is on file, it adds the note "The number of maneuvers for Battle Master
   is not on file; none are asked for." The note is a warning, so it also shows when an existing hero is replayed.
   The old rule that any feature with "Maneuver" in its name asks for two or three maneuvers is removed: with the real
   books it only hit the Swashbuckler (`Elegant Maneuver`) and the Cavalier (`Warding Maneuver`), which have none.
8. **Moved one kind at a time**, maneuvers and fighting style first. Until the last one is moved, the old code handles the
   kinds that have no class yet. The end state has no old code.
9. **The panel keeps its drawing code** and only uses the constants. Drawing is not a rule of the game, and moving it would pull
   the UI into `Features/`.

## Risks / Trade-offs

- [A plan changes without anyone noticing] → before any move, a test records the plan of every class at levels 1-20 in both
  editions, plus a list of subclass and multiclass cases, from fixed test data. Each move must leave the recording
  unchanged. The existing replay tests cover the sheets.
- [Test data differs from the real books] → after the last move, every hero in the live database is replayed read-only
  with the old and the new build, and the two results are compared.
- [Expertise at level 1 offers skills the hero may not take] → the shared test answers the choices of a step in their
  order, as a player does, instead of testing each kind alone.
- [Largest of the five changes, in code every hero uses] → one commit per kind; each can be reverted alone.

## Migration Plan

No data change. Rollback is a revert.

## Open Questions

None. The level 19 decision, if taken, changes only `EpicBoonChoice` and `AbilityIncreaseChoice` afterwards.
