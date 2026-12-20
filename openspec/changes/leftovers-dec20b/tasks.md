# Tasks

## 1. Entry search shows the page

- [x] 1.1 Show the page on each entry search row, and add a test

## 2. Type override and Beast Master Companions

- [x] 2.1 Add a `type` override field to `OverrideMerger` (parsed once, unknown value refused), with tests
- [x] 2.2 Add the TCE override, apply TCE overrides, and check live that a level-3 Ranger lists 8 archetypes

## 3. Faster level-up planner

- [x] 3.1 Look up the class and subclass by exact name through the payload listing
- [x] 3.2 Cache option listings, clear the cache on book changes, and time a cold and a warm call

## 4. Encounter cards

- [x] 4.1 Make `ChatCards.Pick` read `groups[].monster` as Monster entries, with tests

## 5. Wrap-up

- [x] 5.1 Run the full suite, rebuild the container, check live, and update the roadmap leftovers

Progress notes:
- Commits:
  - 1e0a719d: page on entry rows
  - edb99f37: type override and the TCE entry
  - b3b6009c: planner exact lookup and option cache
  - f06a8eb6: encounter cards
  - 8c10ed88: final-review fixes. Book changes clear the "levelup" class cache, and there is one fallback listing per type.
  - 992fc1fc and 4cd37683: scope added with the owner's OK. Only an approval waiving `lead-in` outranks the lead-in Lore rule.
  - 033a6641: TCE data
- Applying the TCE overrides found two old issues:
  - Transmuted Spell was wrongly declined as a lead-in. It now has an approval with `waivedChecks: ["lead-in"]`.
  - The Returning Weapon category correction was stale. It was replaced by "Artificer Infusions".
  - 16 genuine lead-ins in 9 books have old approvals and stay declined.
- The full suite passed, 6494/6494.
- Live on 2026-12-20:
  - Ranger 2→3 ("ranger") listed 8 archetypes, without Beast Master Companions, in 0.38 s cold with no embedding (it was 13.8 s).
  - Fighter 3→4 took 1.1 s. It does one feat-ranking embedding.
  - The MM reader search for "regional effects" showed p. 12/15/28/28/198/230/297.
  - Encounter cards were not checked in a live chat (that needs the GPU chat model). They are covered by a test that serializes the real BuiltEncounterView.
