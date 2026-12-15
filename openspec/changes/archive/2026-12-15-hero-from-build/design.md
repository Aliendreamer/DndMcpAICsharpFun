# Design: hero from a build (roadmap 0r)

## Intent

A player picks one of the curated builds (Builds page) and makes a hero that follows it. The hero stays
linked to the build: every level-up pre-fills what the build says for that level, and when the player
picks something the build does not allow, the app asks them to confirm before the level is saved. The
hero card shows when it went off the build. The aim is staying on a plan you chose without having to
look the build up every session, while keeping full control of the hero.

## Goals

- Link a hero to one curated build: at creation (`/heroes/new`) or later from the hero page.
- Builds store, per level, the allowed **subclass** and **ASI/feat** choices in structured form, next to
  the class they already store.
- A linked hero's level-up wizard pre-fills class, subclass and ASI/feat from the build for that
  character level; spells, cantrips, invocations, metamagic and other picks stay manual, with the
  build's "gains" text shown as a hint.
- Choosing something off-build (class, subclass or ASI/feat) opens a confirm step before the level is
  saved: it lists each difference with "Keep my choice" and "Use the build's pick".
- The hero card and hero page show "On build: <name>" or "Off build since level N".
- Unlink at any time; linking an existing hero first compares its taken levels and shows
  "matches" or "off build since level N" before the player links or cancels.

## Non-goals

- Structuring spells, cantrips, invocations, metamagic, maneuvers or expertise in builds.
- Blocking off-build choices.
- Re-checking levels already saved when a build is edited.
- Making the chat or MCP tools (`plan_level_up`, `recommend_build`) aware of the link.
- Player-authored builds (builds stay curated; admins edit them as today).

## Anti-goals

- Stale drift flags: drift must always reflect the build's current version and the hero's current levels.
- Silently changing a hero: linking, unlinking, editing or deleting a build never alters a hero's levels.

## Decisions (owner)

- Link + notify on level-up; pre-fill the build's picks (owner: "auto choose its feats per level").
- Structured picks = class + subclass + ASI/feat (option B).
- Off-build pick → confirm step before saving the level (option B).
- Linking an existing hero is allowed, with the compare step.
- Approach A (below).

## Approaches

- **A. Link on the hero, drift computed on demand (chosen).** `ProgressionStep` gains optional allowed
  lists; the hero gets a nullable build link. Pre-fill, confirm and the marker are computed from the
  build's current version and the hero's levels. Nothing else is stored, so nothing goes stale.
- **B. Copy the build's plan onto the hero at link time.** Immune to build edits, but contradicts
  "follows the build's current version" and makes copies drift apart. Rejected.
- **C. Persist a drift flag per level when confirmed.** Cheaper markers, but flags go stale on build
  edits and earlier-level changes in the wizard. Rejected.

## How it works

### Data

- `ProgressionStep` (stored inside the build's JSON `Progression`) gains two optional lists:
  `Subclasses` (allowed subclass names; usually only on the level the class gets its subclass) and
  `Feats` (allowed ASI/feat values, only on ASI levels). Empty or missing = the build says nothing, so
  there is nothing to pre-fill or check for that choice. Order matters: the first entry is pre-selected.
- Values use exactly the names the level-up wizard's option lists use (`ChoiceListKind.Subclass` and
  `ChoiceListKind.Feat` lists for the build's edition), so pre-fill selects an existing option. An ASI
  entry uses the same value form the wizard stores for an ability-score increase.
- `Hero` gains a nullable `BuildId` (FK to `PopularBuilds`, on delete set null) plus a migration.
- The 19 seeded builds in `Data/popular-builds.json` get drafted `subclasses`/`feats` from their current
  "gains" text; the owner reviews this data. The seeder never overwrites a build, so it also fills these
  two lists on an existing seeded build when that build's rows have none — never touching other fields.

### Drift rule

For character level L of a linked hero, the build's row with `Level == L` is the reference. The level is
**on build** when the class matches and, where the row lists `Subclasses`/`Feats`, the hero's
`subclass`/`asi` choice for that level is in the list. A level past the build's last row is not checked.
"Off build since level N" = the lowest off-build level. Compared case-insensitively on names.

### Level-up wizard

- Linked hero: shows the build's row for the new level (class + "gains" text); pre-selects the class and,
  when the plan has subclass/ASI choices, the first allowed value. Everything stays editable.
- On save, if any of class/subclass/ASI is off-build, a confirm dialog lists the differences
  ("Build: Warlock — you chose: Fighter") with **Keep my choice** (saves) and **Use the build's pick**
  (switches those picks back, stays in the wizard).
- When the build's class for this level is not allowed (multiclass prerequisites), the wizard says so and
  pre-fills nothing for the class.

### Hero creation and hero page

- `/heroes/new`: optional "Follow a build" picker listing builds of the hero's edition; level 1 then
  pre-fills like a level-up.
- Hero page: "On build: Sorlock" / "Off build since level 6" + **Unlink**; without a link, **Link a build**
  opens a picker (same-edition builds), shows the compare result, then **Link** or **Cancel**.
- Hero list cards show the same short marker.

### Builds page

- The admin edit form gets two optional inputs per row: allowed subclasses and allowed feats
  (comma-separated, first = default). The detail view shows them.
- The Builds detail view gets **Make a hero from this build** → `/heroes/new?build=<slug>`.

## Constraints

- Hero edition must equal the build's edition to link.
- Ownership: a player links only their own heroes; builds are read-only for non-admins.
- Existing rules apply: Serena for code, no magic strings (choice keys come from the existing constants),
  TimeProvider, pages fit one screen, `.http`/insomnia updated if any route changes (none expected).

## Rules settled after the builder check (controller's calls)

1. **ASI/feat values** use the wizard's stored `asi` format. An entry `feat:<Name>` is on build when the
   hero's `asi` choice is that feat, compared by feat name only (ability sub-picks such as `|STR+1` or
   `#2:STR+1` are ignored). A plain ability entry such as `CHA+2` is on build when the hero took an
   ability increase (not a feat) that raises **every ability named in the entry**, whatever the split
   (`CHA+2` and `CHA+1|CON+1` both match `CHA+2`). Pre-fill uses the entry's exact value.
2. **Multiclass:** only character level `L` is the key. `ClassLevel` is not compared. Pre-fill keeps
   using the build's row for `L` after the hero diverged (agreed with the owner: suggestions continue by
   character level).
3. **Gaps:** every curated build skips some levels (15–19 rows over 1–20). A level with no row is neither
   pre-filled nor checked, the same as a level past the last row. The wizard says "the build has no
   guidance for this level".
4. **Validation:** the admin form and the seeder accept `Subclasses`/`Feats` values only when they exist
   in the edition's option lists (`ChoiceListKind.Subclass` / `ChoiceListKind.Feat`) or are a valid
   ability entry; unknown values are rejected with the offending value named. Seed drafts use only
   values that pass.
5. **Seeder backfill:** once per build. `SeededBuildSlug` gains a nullable `PicksSeededAt`; the seeder
   fills the two lists of an existing seeded build only when `PicksSeededAt` is null, touching only rows
   whose lists are empty, then sets it. An admin who clears a list later is never re-filled.
6. **Creation:** choosing a build (picker or `?build=<slug>`) sets and locks the hero's edition to the
   build's, and pre-selects the build's level-1 class (still changeable). An off-build class at level 1
   opens the same confirm dialog.
7. **Comparing saved levels:** levels come from the latest snapshot's `CharacterSheet` steps. A missing
   or blank `subclass`/`asi` choice is "unknown", not off build.
8. **Build deleted:** the hero is unlinked (FK set null) and simply shows no build. **Edition change** of a
   build with linked heroes is refused in the admin form ("N heroes follow this build").
9. **Hero moves into a campaign of another edition:** the link stays but is inactive — no pre-fill or
   check; the hero page shows "Build is for 2014 — Unlink". Level removal or changes recompute the marker
   naturally.

## Left to the builder

- Exact component split for the confirm dialog and pickers (reuse `.spell-dialog`).
- Where the drift computation lives (a small service over `PopularBuildRepository` + hero snapshot).
- The value format for ASI entries, matching the wizard's stored value.

## Addendum (owner, 2026-12-14): minimum ability scores

Found in the live walk-through: a Sorlock made with the default standard array has Charisma 10 and can never take its
Warlock levels. Owner decisions:

- Every build shows the minimum ability scores it needs to reach level 20: the multiclass requirement of every class in
  its progression, worked out from the class data the level-up wizard already uses (`MulticlassRules`), never typed by
  hand. A single-class build needs none. "Or" requirements stay "or" ("Strength 13 or Dexterity 13").
- Creating a hero from a build is **refused** while the level-1 scores (base scores plus origin increases) miss any of
  them; the form names each missing score ("Sorlock takes Warlock at level 4, which needs Charisma 13; you have Charisma 10").
- The Builds page detail, the new-hero form and the Link a build panel show the same "Needs ..." text. Linking an
  existing hero only shows it (it is not refused).
- Controller's call: each build gets an optional ability order (e.g. Sorlock: CHA, CON, DEX) that places the standard
  array when the hero is made from the build, so the usual case passes at once. Admins edit it; the seeder fills it
  once for the curated builds (same once-only rule as the picks). Point-buy and rolled scores are not changed.

