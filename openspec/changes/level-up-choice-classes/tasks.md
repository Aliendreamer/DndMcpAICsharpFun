# Tasks

## 1. Safety net

- [ ] 1.1 Recorded plans: a test that writes the plan (key, label, count, options, taken, free text, notes) of every class
  at levels 1-20 in both editions, plus subclass cases (Battle Master, Eldritch Knight, Arcane Trickster), multiclass
  entries and Mystic Arcanum, from fixed test data, and compares it with a committed file. Verify: it passes twice in a row, and
  changing one count by hand makes it fail.
- [ ] 1.2 All keys as constants in `ChoiceKeys` (with `swapOut`, `swapIn`, `hpRoll`), used in the engine, `HeroLevelUpService`,
  `LevelStepPanel`, `LevelUpWizard` and `HeroCreate`. Verify: a test finds no key written as plain text outside
  `ChoiceKeys`; recorded plans unchanged.

## 2. The frame

- [ ] 2.1 `ILevelChoice`, `ChoiceOffer`, `LevelChoiceContext`, `ApplyContext`, `LevelChoices.All` in
  `Features/LevelUp/Choices/`; the engine asks the classes first and falls back to the old code (design 1-4, 8). Verify:
  recorded plans and all level-up tests unchanged.
- [ ] 2.2 Shared test over `LevelChoices.All`: what is offered is accepted, what is accepted changes the sheet, what was
  taken is refused, a wrong count and a repeated pick are refused, every key has exactly one class. Verify: it fails for a
  deliberately broken test kind.

## 3. Move the kinds (one commit each; recorded plans unchanged after every one)

- [ ] 3.1 Maneuvers and fighting style (`NamedPickChoice`). Verify: shared test, `LevelUpChoiceRulesTests`.
- [ ] 3.2 Metamagic and invocations. Verify: shared test, `ClassSpecificOptionsTests`.
- [ ] 3.3 Subclass. Verify: shared test, the placeholder feature is still replaced.
- [ ] 3.4 Ability increase and Epic Boon (`FeatPickChoice`). Verify: shared test, `FeatAbilityReadTests`, repeatable feats.
- [ ] 3.5 Skills, multiclass skills, multiclass tools, Expertise. Verify: shared test, `MulticlassEngineTests`.
- [ ] 3.6 Cantrips, spells, Mystic Arcanum (`SpellPickChoice`, with their notes). Verify: shared test, spell tests.
- [ ] 3.7 Weapon Mastery. Verify: shared test, `WeaponMasteryOptionsTests`.
- [ ] 3.8 Remove the old code: the `switch`, `RefuseRepeatedPicks`, both copies of the count check and
  `ClassSpecificKeys`. Verify: no fallback left, all level-up tests pass.

## 4. The new note

- [ ] 4.1 "Not on file" note for maneuvers (design 7). Verify: tests with and without the count; recorded plans change only by
  this note.
- [ ] 4.2 Bug fix: a feature's name alone never asks for maneuvers (Swashbuckler 13, Cavalier 7). Verify: tests with the
  real book entries.

## 5. Finish

- [ ] 5.1 Replay every hero of the live database read-only on the old and the new build and compare. Verify: no difference
  apart from the note and the two subclasses of 4.2.
- [ ] 5.2 Full test suite and build without warnings. Verify: `dotnet test` summary.
- [ ] 5.3 Rebuild the app; create a Fighter and take levels 1-4 in the browser. Verify: the choices appear as before.
