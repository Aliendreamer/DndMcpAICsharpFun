# Design: practice heroes and step-by-step level-up

## Intent

The owner wants to build a hero outside any campaign, "as an experiment", and take it to level 10, 16 or 20 to see
how it looks (2026-12-12). At every level the app shows what the classes and earlier choices allow — feats or ability
increases (and which modifiers go up), spells to choose from, the subclass when due — and fills in everything that
follows automatically. Multiclassing is first-class: choose the class for each new level, add or remove a class later.
At the end a summary says what the hero can do, its strengths, and how to play it.

## Goals

- Heroes without a campaign ("practice heroes"), listed in a "Practice" group on the Heroes page, movable into a
  campaign later.
- Level-1 creation on one screen: name, rules (2014/2024), species, background, first class, ability scores (standard
  array, point buy, or manual). 2024 backgrounds add their ability increases and origin feat.
- Step-by-step level-up to a target level: one level at a time; levels with nothing to choose pass on their own;
  campaign heroes get the same tool through the existing "Level up" tab.
- Multiclass: each new level asks which class gets it (default: the class levelled last); a class is offered only when
  its multiclass ability prerequisites are met; choices follow that class's level.
- Edit the class mix afterwards: change the class of any level, add a class, remove a class (its levels go to a class
  the user picks, default the main class); choices that still fit are kept, the rest are asked again.
- Automatic per level: HP (class hit die; average roll after level 1), proficiency bonus, spell slots (multiclass caster
  table when 2+ casters), class and subclass features at each class's own level, multiclass proficiencies (the limited
  set), spells known/prepared counts.
- Summary at the end: headline facts (attacks per turn, aura bonuses/range, highest slots, Sneak Attack dice, etc.),
  strengths and weak spots worked out from the sheet, the matching popular build's "how it works" when one matches,
  and an "Ask the companion" button that sends the sheet to the chat for a play guide.
- Every finished level is saved as a snapshot (History shows the growth).

## Non-goals

- Equipment, magic items, AC beyond what the sheet does today.
- Starting from a popular build (roadmap; later add-on).
- The chat creating heroes.
- Running the "Ask the companion" button live before the owner's GPU is free (built and unit-tested, smoke later).

## Anti-goals

- Inventing options: every offered feat, spell, subclass and feature comes from the corpus for the hero's edition,
  with its book source (same grounding contract as `recommend_build` / level-up advice).
- A level-up that silently changes earlier choices: any choice dropped by an edit is shown to the user.
- Slow steps: each level step should answer in about a second (no LLM in the engine).

## Constraints

- Rules engine in code, no GPU; uses existing pieces: `EntityOptionProvider` (subclass/feat/spell options),
  `SpellAccess` (which spell levels a class can learn), `MulticlassSpellcasting` + the multiclass slot table,
  `CharacterResolutionService` (features/slots from `StructuredTables`), multiclass prerequisite checks used by the
  `multiclass_prerequisites` tool, `LevelUpAdviceService` (current one-level planner).
- Edition is "2014" or "2024" per hero (campaign heroes take the campaign's edition).
- Window never scrolls; theme tokens only; phone breakpoint 820px.

## Approaches

1. **Rules engine in code (picked).** Deterministic, cited, instant, no GPU. More code.
2. Chat model fills each level and writes the summary: less code, but slow, can invent, GPU busy. Rejected.

Storage:

1. **Same `Hero`, `CampaignId` optional (picked).** Reuses sheet, snapshots, History, Build review; "move to campaign"
   sets the id. The ordered level list and choices live in the sheet JSON.
2. A separate practice-hero table and pages: every hero feature built twice. Rejected.

## Decided shape

- `CharacterSheet` gains `LevelHistory: List<LevelStep>`; `LevelStep { int Level; string Class; int ClassLevel;
  Dictionary<string,string> Choices }` (choice keys like `asi`, `feat`, `subclass`, `spells:new`, `cantrips:new`,
  `fightingStyle`, `expertise` …). The sheet's derived fields (HP, slots, features, proficiencies, `Classes`) are
  recomputed from `LevelHistory` + base (species, background, scores) by one engine call.
- Engine: `LevelUpEngine.NextStep(sheet, class, edition)` → the choices due at that step, each with its options (cited);
  `LevelUpEngine.Apply(sheet, step)` → recomputed sheet; `LevelUpEngine.Replay(sheet)` → recompute from history,
  reporting choices that no longer fit.
- Staged delivery, each stage usable alone:
  1. practice heroes (optional campaign, Practice group, move to campaign) + level-1 creation;
  2. step-by-step level-up, single class;
  3. multiclass: class per level, prerequisites, add/remove a class, replay;
  4. summary: facts, strengths/weak spots, matching popular build, "Ask the companion".

## Left to the builder

- Exact choice catalogue per class/edition (which levels grant what choice) — derived from class data, not hand-coded
  per class where the data allows.
- HP rule for multiclass first levels (average per class die) and Constitution changes recomputing HP.
- The strengths/weak-spot rules (a small, testable rule list).

## Calls made after the builder check (the designer's, not the owner's — check while reading)

- **Choice catalogue source:** derived from the class/subclass feature tables already in `StructuredTables`
  (features named "Ability Score Improvement", subclass feature levels, Fighting Style, Expertise, Eldritch Invocations,
  Metamagic, Epic Boon …); a small hand table fills any gap the data lacks, with a test listing every class × edition.
- **Ability scores:** the sheet stores the base scores (as rolled/bought) separately; totals = base + species/background
  increases + ASI choices, recomputed on every replay. 2014: species increases as written, with Tasha's "custom origin"
  (+2/+1 anywhere) as an option. 2024: background increases (+2/+1 or +1/+1/+1).
- **Species and backgrounds:** from the corpus for the hero's edition, all ingested books.
- **Spells:** a choice exists only where the class *learns* spells (known casters, Wizard spellbook additions,
  cantrips, Warlock invocations/pact); prepared casters (Cleric, Druid, Paladin, 2024 prepared lists) get no per-level
  pick — the sheet shows how many they prepare and from which list. Swapping a known spell on level-up is an optional
  choice. Capstones are automatic; the 2024 Epic Boon at 19 is a feat choice.
- **Multiclass prerequisites:** enforced when the level is taken; a later edit that breaks one shows a warning, it does
  not delete levels.
- **Snapshots after an edit:** old snapshots stay as history; the edited result is saved as a new snapshot.
- **Move to campaign:** only campaigns with the hero's edition are offered.
- **Engine-owned fields:** HP max, proficiency bonus, slots, features, proficiencies, `Classes`, ability totals, spell
  save DC/attack. Kept untouched: current HP, used slots, equipment, worn armour, notes.

## Owner decisions (2026-12-12)

- **Existing campaign heroes: start from today.** A hero without `LevelHistory` gets a frozen baseline (its current
  sheet, its current class levels); the tool appends levels on top. Class-mix and choice edits apply only to levels the
  tool added; the baseline is never rewritten. Practice heroes always have a full history from level 1.
- The calls listed above were accepted by the owner as written.

## Item bonuses (owner-approved 2026-12-13)

Magic items in the hero's equipment add their bonuses to the computed values, from data, not code tables.

- **Data:** the 5etools field-fill also fills MagicItem bonus fields (`bonusAc`, `bonusSpellAttack`,
  `bonusSpellSaveDc`, `bonusSavingThrow`, `bonusAbilityCheck`, `bonusProficiencyBonus`, `bonusWeapon`,
  `bonusWeaponAttack`, `bonusWeaponDamage`, `ability`, `modifySpeed`, `resist`), never overwriting.
- **Attunement:** items whose record has `reqAttune` count only while attuned; the sheet keeps the attuned item
  names (at most 3, refused above that). Items without `reqAttune` count while they are in Equipment.
- **Applied by the engine:** AC, spell save DC, spell attack, ability scores (`static` = "becomes N" if higher,
  plain = add), walking speed (`static`, `bonus`, `multiply`), proficiency bonus. Each ⓘ names the item
  ("+2 Robe of the Archmagi"). Saving throws, weapon bonuses and resistances are stored data only for now (the
  sheet has no field for them).
- Only engine-managed heroes; hand-typed campaign heroes keep their typed values.
