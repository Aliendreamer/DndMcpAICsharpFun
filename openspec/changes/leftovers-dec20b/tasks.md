# Tasks

## 1. Entry search shows the page

- [ ] 1.1 Show the page on each entry search row, and add a test

## 2. Type override and Beast Master Companions

- [ ] 2.1 Add a `type` override field to `OverrideMerger` (parsed once, unknown value refused), with tests
- [ ] 2.2 Add the TCE override, apply TCE overrides, and check live that a level-3 Ranger lists 8 archetypes

## 3. Faster level-up planner

- [ ] 3.1 Look up the class and subclass by exact name through the payload listing
- [ ] 3.2 Cache option listings, clear the cache on book changes, and time a cold and a warm call

## 4. Encounter cards

- [ ] 4.1 Make `ChatCards.Pick` read `groups[].monster` as Monster entries, with tests

## 5. Wrap-up

- [ ] 5.1 Run the full suite, rebuild the container, check live, and update the roadmap leftovers
