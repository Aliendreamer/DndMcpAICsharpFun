# Tasks

## 1. Conditions and their effects

- [x] 1.1 `ConditionRules` (pure): rolls, automatic failure, speed, reminders, both editions, together with exhaustion; one table test per edition from the books
- [x] 1.2 Migration: `HeroStates.Conditions`, the trigger that refuses writes of anyone but the DMs, cleared on leaving a campaign
- [x] 1.3 `HeroStateRepository`: `HeroStep.SetCondition`; tests for who may and who may not
- [x] 1.4 `RollService`: the hero's conditions at the moment of the roll, from the fight or the state; results name them
- [x] 1.5 Fight: a hero brings its conditions in; the end review keeps or clears them

## 2. Death saves

- [x] 2.1 `FightRules`: counts, damage at 0, massive damage, healing, Undo, skipped turn, once a turn; the columns in `SyncFightAsync`
- [x] 2.2 The roll purpose in `RollService` and its hand-over to the fight
- [x] 2.3 Migration: columns on `Combatants`, `app_save_fight_hp` keeps a stable hero alive
- [x] 2.4 `PlayerFightView` shows the counts of heroes; a stored fight without counts still opens

## 3. Pages

- [x] 3.1 Game table: conditions in the Hero tab, reminders and death saves in the fight, the end review
- [x] 3.2 Hero page and hero cards: conditions, speed, locked during a fight
- [x] 3.3 The Simulate tab with the dice box, the hero fixed, and the text of what the roll would be
- [x] 3.4 The Encounter builder page without dice

## 4. Finish

- [x] 4.1 CLAUDE.md, README
- [x] 4.2 Browser check with temporary heroes: as DM and as player, desktop and phone width
- [x] 4.3 Tell the owner, full suite once, commit, archive
