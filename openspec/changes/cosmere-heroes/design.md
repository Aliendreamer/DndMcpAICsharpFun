# Design

## What the books give (checked 2026-12-29)

- Both handbooks have the level table (21 rows), the 6 attributes, 18 skills with their attribute, ancestries with their benefits, cultures
  with their expertise, starting kits, weapons, armor and equipment with prices.
- 757 talents (334 and 423), each with its tree, what it costs to use, whether it is a key talent, and its prerequisites as skills with a
  rank, talents and other conditions. Of the 554 links from one talent to another all but 2 lead to exactly one talent: 460 by the exact
  name and 92 by the name without the addition in brackets. The 2 and one wrongly read activation are corrected first.
- About 70 other conditions, in few forms: a level, an ancestry, an ideal, a power, "no other talent of a kind", and things of the story.
- 12 ready-made heroes with every number printed.

## Decisions

### 1. One table of heroes, two kinds of sheet

`Heroes` stays the one table: owner, campaign, name, standing, one active hero per person and campaign, requests, attendance. It gets
`Game`, and for a Cosmere hero its `World` and `Era`, which are its campaign's. The sheet's versions and the current values of a Cosmere hero are in `CosmereSheets` and `CosmereHeroStates`, not in the D&D tables.

Weighed against it: one sheet for both games would put empty D&D fields on every Cosmere hero and make each D&D rule ask for the game. Two
tables of heroes would copy the rules about standing, requests and attendance, which are the same.

### 2. A sheet keeps choices, not results

Kept: attribute points, skill ranks, talents by their record's id with the level they were taken at, ancestry, culture, expertises, goals,
equipment, money, and differences set by hand. Worked out by pure rules at every read: maximum health, defenses, focus, Investiture,
movement, recovery die, carrying, skill modifiers. A corrected book corrects every hero.

### 3. No number of a book in code

The level table comes from its record. The few formulas (defenses, focus, movement by speed and so on) are a hand-checked list
`Config/cosmere/<slug>.hero-rules.json`, encrypted like the records (whose folder belongs to the app and is written by it alone), each entry with the sentence that says it. The names of talents, paths
and kits are never in code either.

**The proof:** the 12 ready-made heroes. For each of them the app must work out the printed health, focus, defenses, movement, recovery die
and skill numbers from its attributes, skills and talents. A difference is looked up in the book, and named when the book itself is wrong.
The test reads the encrypted files and is skipped where they are locked; it names no hero and no number in its message.

### 4. Talents

`TalentRules` (pure) answers for a sheet and a talent: taken, free, or closed with what is missing. Skills, talents, level, ancestry,
ideals and powers are worked out. A condition of the story is shown in the book's words with a tick "The GM agrees", and that tick is kept
with the talent. Only talents of the campaign's books, world and era are offered.

The page shows a tree as rows by depth with the lines between them; on a phone as a list in the same order. A press opens the text of the
talent from the catalog.

### 5. The build plan

Marked talents are a list on the sheet. `BuildPath` (pure) works out the levels: which talent can be taken when, which skill rank or
attribute it waits for, and what does not fit any more. It proposes an order; taking a level stays the player's choice.

### 6. Level-up

`CosmereLevels` (pure) reads the row of the level: what it gives and what is still open. The wizard takes one level at a time and saves one
version, by the same road as the D&D wizard: a version saved in between refuses.

### 7. In the campaign

What does not look into a sheet works for both games as it is: standing, requests, attendance, sessions. What looks into one gets its
Cosmere counterpart: party cards, the DM's correction, giving items, secret items. The database asks that the hero's game is the
campaign's.

## Risks

- **It is big.** Four steps, each usable on its own and committed on its own: make a hero and see the sheet; talents and level-up; the build
  plan; the campaign's side.
- **D&D code that reads every hero.** `AppDbContext.Heroes` has a query filter and gives D&D's heroes only; what is the same in every game
  (counting, attendance, requests, the log, deleting an account) asks `HeroesOfAnyGame`. A forgotten read misses a hero instead of mixing games.
- **A talent that changes a number.** Its effect is prose. The list of rules names those that change a maximum or a defense; every other
  one is shown as text and changes no number silently.
