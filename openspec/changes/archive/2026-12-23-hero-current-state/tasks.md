# Tasks

## 1. Data

- [x] 1.1 `HeroStates` with policies and limits, made with each hero, filled from the latest versions; tests for every role
- [x] 1.2 Rules as pure functions: maximums from the sheet, warlock slots apart, Hit Dice per size, damage, healing, temporary HP
- [x] 1.3 Repository with one locked step per change, live announcement, two callers at once

## 2. Readers and writers of current HP

- [x] 2.1 Hero cards, campaign page, fight start and level-up read the state; a source test forbids new reads from the sheet
- [x] 2.2 `app_save_fight_hp` writes the state; no "Post-combat" version any more
- [x] 2.3 Export and import

## 3. Page

- [x] 3.1 The panel, in `HeroPageModel` with the fake source first
- [x] 3.2 "Current HP" leaves the editor

## 4. Finish

- [x] 4.1 Full tests, app rebuilt, browser check at 1280 and 390 px with a temporary hero
- [x] 4.2 CLAUDE.md and specs
