## 1. Scratchpad dice and layout
- [x] 1.1 DiceBox campaign-less mode on /scratch; remove DiceRollerPanel there; compact field widths
## 2. Encounter library
- [x] 2.1 Tables, RLS, repository, live announce; save/list/rename/delete; use in campaign (snapshot); links both ways
## 3. Real-hero party
- [x] 3.1 Party picker on the Encounter builder: Quick party, or Real heroes (any of my heroes, all heroes of a campaign I am in; chips, a line per hero from the latest sheet with AC, HP, weapon attack and damage, spell DC, attuned items; page-only Bless and Concentrating); book rating from real total levels; hero ids saved with the encounter (`SavedEncounters.PartyHeroIds`, restored when still readable); advisor always visible and told the party details; theme is a dropdown of creature types; the Game table shows the campaign's hero lines (no picker)
## 4. Fight estimate
- [x] 4.1 Pure estimator (`FightEstimate`, `MonsterOffenceParser`, DMG CR table `CrStatistics`) from sheets + stat blocks, shown under the book rating as "Fight estimate (rough)": verdict, rounds each way, most-at-risk hero, assumptions and unknowns; the advisor is told it; "Simulate one fight" plays one dice fight round by round (`FightSimulator`, nothing saved or logged)
## 4b. Manual picker (owner decision: the random build was not controllable)
- [x] 4b.1 Page tabs Dice / Encounter; manual monster picker (rules, environment, CR range, name combobox) from the cached monster list; chosen list with count boxes; live rating and room to the target; "Fill for me" keeps the old random build; the Game table's encounter pane uses the same picker

## 5. Model as advisor (replaces "variations + model")
- [x] 5.1 Comment (2-4 sentences) and Suggest (2-3 proposals from a free-text request); the app resolves names against the filtered list, rates every proposal itself, one click applies
