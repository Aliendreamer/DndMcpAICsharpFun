# Level-up Choice Classes Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development to implement this plan
> task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** each of the 15 kinds of level-up choice is one class that offers, checks and applies its picks.

**Architecture:** `LevelUpEngine` builds a read-only `LevelChoiceContext`, asks an ordered list of `ILevelChoice` for
their offers, and calls the same objects to refuse and apply answers. A recording made before the move proves that
plans and sheets stay the same.

**Tech Stack:** C# / .NET 11, xunit v3, AwesomeAssertions.

**Spec:** `design.md` and `specs/level-up-choices/spec.md` in this folder.

## Global Constraints

- Keys are stored in saved heroes: never change one. Same choices, order, labels, counts, options, taken lists, notes.
- `LevelUpEngine`'s public members and constructor do not change.
- The recording (task 1) changes only in task 4, and only by the new note.
- No default case, no fallback for an unknown key at the end of task 3.
- Replay never refuses a saved answer by count or because the hero has it: `Refuse` is for new answers only
  (`ApplyStepAsync`, `AnswerStepAsync`).
- Warnings are errors. Serena tools for code edits. Commit messages end with
  `Co-Authored-By: Claude Opus 5.6 <noreply@anthropic.com>`.

## Review Focus

- A list with options and a wrong number of picks is refused, also where the page takes typed picks (maneuvers).
- A list with no options on file still takes a typed answer of any count (except `multiclassTools`, always counted).
- A subclass picked in this step decides the maneuvers, fighting style, cantrips and spells of the same step.
- Skills are applied before Expertise is checked, at level 1.
- A saved answer to a choice that is no longer due stays "Not a choice at …" and is not applied.

---

### Task 1: Recording and keys

**Files:** create `DndMcpAICsharpFun.Tests/LevelUp/LevelPlanRecordingTests.cs`, `…/LevelUp/Recorded/level-plans.txt`,
`DndMcpAICsharpFun.Tests/Architecture/ChoiceKeyGuardTests.cs`; modify `Features/LevelUp/ChoiceKeys.cs`, `LevelUpEngine.cs`,
`HeroLevelUpService.cs`, `MysticArcanum.cs`, `CompanionUI/Components/LevelStepPanel.razor`, `LevelUpWizard.razor`,
`CompanionUI/Pages/HeroCreate.razor`.

- [ ] Recording test. For every class of phb14 and phb24 and both editions it walks a hero from level 1 to 20: plan the
  level, write one block per level (key, label, count, free text, option names, taken names, notes), answer each choice with
  the first options not taken (typed names when there are none; `STR+2`-style increases that stay under the cap), apply,
  and at level 20 write the sheet's skills, tools, spells, feature names with descriptions, scores and maximum hit points.
  Extra walks: Fighter/Battle Master, Fighter/Eldritch Knight, Rogue/Arcane Trickster, Bard/College of Swords (subclass
  picked in its step), Warlock 1-20 (Mystic Arcanum), Fighter 1 then Rogue, Bard and Warlock. Data: class fields from
  `books/canonical` as `MulticlassEngineTests.FakeClassData` reads them; progression tables for all 20 levels and at least 40
  options per kind written in the test.
- [ ] `UPDATE_RECORDING=1` writes the file; without it the test compares and shows the first line that differs. Run twice:
  passes. Change one count in the file by hand: fails. Restore.
- [ ] `ChoiceKeys` gets `Skills, MulticlassSkills, MulticlassTools, Maneuvers, FightingStyle, Subclass, Asi, EpicBoon,
  Metamagic, Expertise, Invocations, WeaponMastery, Cantrips, Spells, MysticArcanum, SwapOut, SwapIn, HpRoll` with today's
  text; `MysticArcanum.ChoiceKey` and `LevelStepPanel.HpRollKey` are replaced by them.
- [ ] Guard test: none of these texts as a string literal in the files above or `Features/LevelUp/Choices/`, except in
  `ChoiceKeys.cs` and as the argument of `TryGetProperty(`. See it fail first.
- [ ] Recording unchanged; `~Tests.LevelUp`, `~Tests.Components.Level`, `~Tests.Architecture` pass. Two commits (recording, keys).

### Task 2: The frame and the named picks

**Files:** create `Features/LevelUp/Choices/{ILevelChoice,LevelChoiceContext,ApplyContext,LevelChoices,SheetEdits,NamedPickChoice}.cs`,
`DndMcpAICsharpFun.Tests/LevelUp/LevelChoiceContractTests.cs`; modify `LevelUpEngine.cs`.

**Produces:**

```csharp
internal interface ILevelChoice
{
    string Key { get; }
    Task<ChoiceOffer> OfferAsync(LevelChoiceContext ctx, CancellationToken ct);
    string? Refuse(StepChoice choice, string answer);
    Task ApplyAsync(ApplyContext ctx, StepChoice choice, string answer, CancellationToken ct);
}
internal sealed record ChoiceNote(string Text, bool Informational);
internal sealed record ChoiceOffer(StepChoice? Choice, IReadOnlyList<ChoiceNote> Notes)
{
    public static readonly ChoiceOffer None;              // no choice, no notes
}
internal static class LevelChoices { public static IReadOnlyList<ILevelChoice> All(IClassDataSource data, IEquipmentCatalog? equipment, ILogger? log); }
```

- `LevelChoiceContext`: sheet, class data, row and previous row with `Diff`, both levels, edition, delta, features gained
  (class and subclass), subclass name and data (held or picked now), `SubclassSpellTable?`, caster facts, `EpicBoonDue`,
  `Options(kind, spellLevel, listClass)`.
- `ApplyContext`: sheet, class level, level, edition, `Source` text, and `Increases`, `FeatsTaken`, `Dropped`.
- `SheetEdits`: `Split`, `AddUnique`, `AddFeature`, moved from the engine.
- [ ] Shared test, one case per key (a hero and a step that ask for it; a key in `All` without a case fails by name):
  offered options are accepted and change the sheet; one pick too few and too many is refused; an option in `Taken` is
  refused; the same pick twice is refused; each key has one class. `asi` and `epicBoon` answer in their own format. Prove it fails
  with a broken test kind (offers what it refuses; accepts without applying).
- [ ] Frame in the engine: classes first, old code for keys without a class. The order of `All` is `skills,
  multiclassSkills, multiclassTools, maneuvers, fightingStyle, asi, subclass, metamagic, expertise, epicBoon,
  invocations, weaponMastery, cantrips, spells, mysticArcanum`, with a comment per dependency. While both exist, the engine sorts
  the choices as the old code did. If the recording shows another order for a real class, stop and report it.
- [ ] `NamedPickChoice` with maneuvers, fighting style (one commit), metamagic, invocations (one commit). The count is
  checked whenever the choice has options. Test: three maneuvers due, two named: refused with "Maneuvers needs 3 pick(s), got 2."

### Task 3: The other kinds, and the old code goes

**Files:** create in `Features/LevelUp/Choices/`: `SubclassChoice`, `FeatPickChoice`, `SkillChoices` (skills, multiclass
skills, multiclass tools), `ExpertiseChoice`, `SpellPickChoice` (cantrips, spells, Mystic Arcanum, with their notes),
`WeaponMasteryChoice`; modify `LevelUpEngine.cs`.

- [ ] One commit per file, in that order; after each: recording unchanged, shared test, `~Tests.LevelUp`.
- [ ] Remove `ApplyChoiceAsync`, `RefuseRepeatedPicks`, both count checks, `ClassSpecificKeys` and the engine's choice helpers.
  `ApplyStepAsync` and `AnswerStepAsync` share one method that calls `Refuse`. Texts of refusals stay as they are.
- [ ] Verify: no `switch` on a key and no fallback left in the engine.
- [ ] Last, own commit: a Weapon Mastery or a multiclass tool the hero already has is refused when it is typed. Today it is
  accepted and a mastery is added twice. `Taken` holds what the hero has; the options stay as they are. In the recording
  only `taken` lines of these two kinds are new. The contract test covers both (`HasTaken`).

### Task 4: The note for a missing number

- [ ] Test first: Fighter 3 picks Battle Master whose data has no maneuver progression → the note "The number of maneuvers for
  Battle Master is not on file; none are asked for." is in the plan, the level can be saved, and a replay warns with it. With
  the progression: no note. At level 4: no note.
- [ ] The books on file have no feature `Combat Superiority`: phb14 and phb24 keep its text in a subclass feature named
  `Battle Master` at level 3. The rule: the level gives a **subclass** feature named exactly `Combat Superiority` or
  `Battle Master`, or whose name ends with `Maneuvers`, and no maneuver count is on file for this level.
- [ ] Test with the real subclass entities of `books/canonical/phb14.json` and `phb24.json`: the note is there at level 3.
- [ ] Add a "Battle Master without a count" walk to the recording. Commit.
- [ ] Own commit, a bug fix: a feature's name alone never asks for maneuvers (it asked with a guessed 3 or 2). Remove the
  `Maneuver` marker from `LevelUpPlanner` and what reads it; maneuvers come from `optionalfeatureProgression` only.
  Failing tests first: Rogue/Swashbuckler 13 (`Elegant Maneuver`) and Fighter/Cavalier 7 (`Warding Maneuver`), with the real
  entities, ask for no maneuvers and give no note; both could not be saved without two Battle Master maneuvers before.
- [ ] In the recording only the Old Tactician walks lose their maneuvers and gain the note; every other walk is unchanged.
- [ ] Own commit: `LevelChoices.Order` and the engine's `OrderBy` go; the order of `LevelChoices.All` is the order. It existed
  only for maneuvers asked by a feature name. The recording is unchanged by this commit.

### Task 5: Finish (coordinator)

- [ ] Every hero in the live database replayed read-only with the old and the new build: no difference apart from the note.
- [ ] Full suite, build without warnings, app rebuilt, Fighter levels 1-4 in the browser, tasks ticked, change archived.
