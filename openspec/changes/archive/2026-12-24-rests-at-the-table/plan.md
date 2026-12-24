# Rests at the table — implementation plan

**Goal:** temporary hit points and exhaustion count in fights and rolls, and slots, uses and Hit Dice are spent from the Game table.

**Spec:** `proposal.md`, `design.md`, `specs/` beside this file. The spec decides; this plan only says how.

## Global Constraints

- Maximums and what exhaustion does are worked out, never stored on the hero; the sheet's own values never change.
- A fight journaled or stored before this change loads with 0 temporary hit points. New record members are last and optional.
- A new fighter field reaches players only through `PlayerFightViews.For`, on purpose. Never log a fight's state.
- Rules are pure functions. Writes announce after the commit; buttons use `UiAction`; typed values are never dropped.
- No page scroll at 1280x800, no sideways scroll at 390 px, touch targets at least 40 px.
- Texts exactly: "Hero" (tab), "Party rest" (as today), "Temporary HP", "Exhaustion 2: -4", "Exhaustion 1: disadvantage",
  "Exhaustion 3: cancels advantage", "dies at exhaustion 6".

## Review Focus

1. A hit wholly taken by temporary HP: hit points stay, Undo gives the temporary HP back, the concentration DC uses the whole damage.
2. Exhaustion 4 in 2014 during a fight, a rest, a sheet edit and on every card: always the halved maximum, never stored.
3. Bonus unknown with exhaustion: still "bonus unknown", and the exhaustion part is applied and named.
4. The DM's picked hero is removed, moved or changes owner while its panel is open.
5. A player's own short rest is open when a fight starts, and the page shows it.

### Task 1: Temporary hit points in the fight

`Features/Combat/**`, `HeroRepository.SaveFightHpAsync`, one migration, `InitiativeTracker`, `PlayerFightPanel`, `PlayerFightPanelRules`, `LivePageRules`.

- `Fighter(..., string? Concentration = null, int TempHp = 0)`; `Combatants.TempHp int not null default 0`, in `LoadFightAsync`, `SyncFightAsync`, `ToDmFight`.
- `TakeHeroHpAsync` takes the locked row's `TempHp` too. Every place that adds a hero's fighter goes through it.
- `AdjustHp` with a negative delta takes `TempHp` first, in long arithmetic. Healing never touches it. Concentration ends only at 0 hit points.
- `HpStep(long FighterId, int Before, int After, string? ConcentrationBefore, int TempBefore = 0, int TempAfter = 0)`. Undo needs both numbers unchanged
  since the step, else `HpChanged`, and restores both.
- `GainTempHp(long FighterId, int Amount) : FightCommand`: DM, or a player for their own fighter; hero's fighters only, 1 to `HeroStateRules.MaxAmount`,
  else `Invalid`; the larger number counts.
- `PlayerFighter(..., int TempHp = 0)`: filled under the same rule as `CurrentHp`. `FightHp(int Current, int Max, int Temp = 0)`, shown by the hero page.
- `app_save_fight_hp` gets the temporary HP as well (a new function signature, the old one dropped, same checks and grants); `SaveFightHpAsync(long
  combatantId, int hp, int tempHp)`. The end review shows "now 20, 3 temporary"; only the hit points can be typed.
- UI: "+3 temp" beside the HP in both fight panels when above 0; under "More" for the DM and beside Heal for the player a "Temporary HP" button that uses
  the row's amount. The Undo line names what is left of both.
- Tests: spec scenarios; restore of a journal written without the field (a literal old JSON for all three manifests); monsters refused; the rows and the end.

### Task 2: What exhaustion does to a hero

New `Features/Campaigns/State/ExhaustionRules.cs`; `HeroStateRules`, `RestRules`, `HeroSummary`, `HeroCardHp`, `CombatService`, hero page, cards.

- `ExhaustionRules.MaxHp(DndVersion edition, int level, int sheetMax) : int`, `Speed(DndVersion edition, int level, int speed) : int` (rounded down, never
  below 0), and `ForRoll(DndVersion edition, int level, RollPurposeKind kind) : ExhaustionOnRoll?` with `ExhaustionOnRoll(int Level, bool Disadvantage, int
  Penalty)`; null when it does nothing (level 0, damage, free, DM). Initiative is an ability check.
- `HeroBooks` gets the edition (or the rules a parameter: choose the smaller change). Every place that reads the sheet's maximum as a hero's limit now
  uses the worked-out one: `Read`, damage, heal, rests, joining a fight, cards, the party tab. Sheet editing, level-up and JSON keep the sheet's.
- A long rest works out the maximum after the exhaustion it takes away, and the preview shows the same.
- `HeroStep.SetExhaustion(int Level)`, 0 to 6, else a refusal.
- After a step or a rest changed the worked-out maximum of a hero in a running fight, the fighter follows: an internal message to the fight actor (not a
  `FightCommand` a page can send). Sent after the commit; a failure is logged by id and does not fail the step.
- Hero page: speed, and in 2014 the maximum, with "Exhaustion 4" named beside the changed number. At level 6 "dies at exhaustion 6" as today.
- Tests: the table of design 6 for both editions as theories, odd numbers, spec scenarios, the running fight with a real actor.

### Task 3: Exhaustion in rolls

`Features/Dice/RollService.cs`, `CampaignLogPayloads`, `DiceBoxRules`, `DiceBox.razor`.

- One helper used by `RollAsync` and `RollUnsavedAsync`: exactly one d20 and `ForRoll` not null. 2024: the penalty joins the pool's bonus. 2014: normal
  becomes disadvantage, advantage becomes normal, disadvantage stays.
- `RollLogPayload` gets `int? Exhaustion = null`, `int ExhaustionPenalty = 0`, and whether advantage was cancelled. `DiceBoxRules.Summary` shows the bonus
  without the penalty and names exhaustion after the total. Old entries read as before. A reroll keeps what the roll had.
- The picker shows one line above Roll when the chosen hero and "For" are affected, with the same text; it follows a live change of the state.
- Tests: spec scenarios, bonus unknown, two d20, reroll, scratchpad, old payload.

### Task 4: "Hero" on the Game table

New `CompanionUI/Pages/Campaigns/HeroNowModel.cs`, `CompanionUI/Components/TableHeroPanel.razor`; `HeroPageModel`, `HeroNowPanel`, `HeroCounters`,
`CampaignTable`, `CampaignTableModel`, `TablePlan`, the fight panels.

- The state part of `HeroPageModel` (read, step, counters) moves to `HeroNowModel`, used by the hero page and the table; no rule is written twice and the
  hero page's behaviour and tests stay. `HeroNowModel` has no Blazor types and drops answers for a hero no longer chosen.
- `CampaignTableModel.HeroTab = "Hero"` between Dice and Log for Owner, Co-DM and Player of a live campaign.
- `TableHeroPanel`: a player's own heroes, or every hero for the DM; a picker only with more than one; slots, warlock slots, counters (spend and give back;
  own counters are edited on the hero page), Hit Dice, exhaustion, and a link to the hero page. With an open short rest it says so and links there.
- `PartyRestCard` on the same tab for the DM while no fight runs.
- `TablePlan`: Party and Combat read the hero panel again; Party also the fight panels. The chosen hero and typed text stay.
- Exhaustion in the fight: `PlayerFighter.Exhaustion` and the DM's rows show "Exhaustion 2" for a hero's fighter from the hero's state. In "+ Condition",
  "Exhaustion" on a hero's fighter opens the levels 0 to 6 and takes `HeroStep.SetExhaustion`; on other fighters it stays a tag.
- Tests: roles (a viewer has no tab and is refused), a live change from another user, the picked hero leaving, a fight starting with the rest card open.

### Task 5: Finish (coordinator)

Full suite in parts, one review of the whole change, app rebuilt, browser check at 1280 and 390 px with a temporary campaign, CLAUDE.md, README, archive.
