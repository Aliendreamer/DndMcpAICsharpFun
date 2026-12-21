## 1. Buff rules and roll pipeline

- [x] 1.1 `RollBuff` enum and pure `RollBuffs` (applies-to, dice, label) with tests
- [x] 1.2 `RollRequest.Buffs`; the rolls actor rolls applicable buff dice server-side, once, also on reroll; the log entry names them; tests

## 2. Dice box buff toggles

- [x] 2.1 Tick boxes shown only for applicable purposes, remembered per hero on the page; bUnit tests

## 3. Concentration state

- [x] 3.1 `Fighter.Concentration`, `SetConcentration` command, auto-end rules, `ConcentrationSaveDc`, journal compat, `Combatants.Concentration` column + migration + sync, `FightService` role check, `PlayerFightView`; tests

## 4. Fight tracker concentration UI

- [x] 4.1 Tracker row: set/clear concentration, replace confirm, DC notice after damage; player panel shows own; bUnit tests

## 5. Finish

- [x] 5.1 Full suite, CLAUDE.md fight rule line if needed (lint), app rebuild, archive, roadmap 41 (1)+(2) done
