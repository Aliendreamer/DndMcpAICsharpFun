# Tasks

## 1. Encounter and fight

- [x] 1.1 `Combats.CampaignEncounterId` and `Defeated`, foreign key (campaign, encounter); tests as Owner, Co-DM, Player, Viewer
- [x] 1.2 `StartEncounterAsync`: fight, monsters and party in one transaction, read as the user; tests: half a failure leaves nothing, a second DM, 30 goblins
- [x] 1.3 "Encounter defeated" at the end of a fight; state in the list; "Set to not used"; live announcements
- [x] 1.4 `UndoHp` in `FightRules`, with the journal and restart tests

## 2. Campaign page

- [x] 2.1 Encounters tab: list with state, add from my encounters, remove, set to not used; read only when archived; link `?tab=Encounters`

## 3. Game table

- [x] 3.1 Fight area without a fight: linked encounters with "Start fight", Roll HP, Hidden, empty fight
- [x] 3.2 One line per fighter, the open row's rule, initiative in the line
- [x] 3.3 Undo line
- [x] 3.4 The Encounter tab and its unused code removed; the session link of a started encounter kept
- [x] 3.5 Dice: press to add, picked dice next to Roll, Roll always in view; Scratchpad too

## 4. Finish

- [x] 4.1 Full tests, app rebuilt, browser check at 1280 and 390 px with a temporary campaign, 30 goblins included
- [x] 4.2 CLAUDE.md, specs, roadmap
