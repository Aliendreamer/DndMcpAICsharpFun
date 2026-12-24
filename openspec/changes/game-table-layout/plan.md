# Game table layout — implementation plan

**Goal:** one line per fighter with Undo, fights that start from a linked encounter, an Encounters tab on the campaign page, dice picked by pressing.

**Spec:** `proposal.md`, `design.md`, `specs/` beside this file. The spec decides; this plan only says how.

## Global Constraints

- Players, viewers and public visitors never learn anything about encounters, hidden fighters or monster HP; a new field stays out of `PlayerFightView`.
- Writes go through `CampaignWriter` and announce after the commit; buttons use `UiAction`; a typed value is never dropped.
- `FightRules` and page rules are pure functions. The journal keeps results, not commands. A stored fight without the new fields still loads.
- No page scroll at 1280x800; at 390 px no sideways scroll; touch targets at least 40 px.
- Texts exactly: "Encounters", "Not used", "Defeated", "Set to not used", "Start fight", "Start an empty fight", "Encounter defeated", "Undo", "Clear".

## Review Focus

1. Two DMs press "Start fight" at the same time: one fight, no monsters from the second.
2. An encounter is removed while its fight runs: the fight ends normally.
3. Undo after a Co-DM changed the same fighter: refused, nothing changes.
4. The turn changes while a DM types in another fighter's row: the row and the text stay.
5. A role changes from Co-DM to Player with the Encounters tab open: tab and content go.

### Task 1: Fights know their encounter; Undo in the rules

**Files:** `Features/Combat/{Combat,CombatRepository,CombatService}.cs`, `Features/Combat/Live/*`, `Features/Encounters/EncounterLibraryRepository.cs`,
`AppDbContext`, one migration; tests in `Tests/Combat`, `Tests/Combat/Live`, `Tests/Encounters`.

- `Combat.CampaignEncounterId` (`long?`), `Combat.Defeated` (`bool`). Foreign key (CampaignId, CampaignEncounterId) to `CampaignEncounters`; removing the
  encounter clears only `CampaignEncounterId`, done the way the `CampaignSessions` migration does it (check that it works under FORCE RLS as `dnd_app`).
- `CampaignEncounterView` gets `bool Defeated`: an ended fight of it has `Defeated`.
- `EncounterLibraryRepository.SetNotUsedAsync(long campaignEncounterId, CancellationToken ct) : Task<EncounterResult>` sets `Defeated` to false on its ended
  fights. Owner and Co-DM of a live campaign only; announces `Encounters`.
- `StartEncounter(CampaignId, Caller, EncounterId, RollHp, Hidden, Edition, Deadline) : IExpiring`, handled where `StartFight` is.
  `FightService.StartEncounterAsync(long campaignId, long userId, long encounterId, DndVersion edition, bool rollHp, bool hidden) : Task<FightRefusal>`.
  The rows are read as the user; fight, monsters (numbered, initiative rolled, HP as `DraftMonstersAsync`) and the party (as `DraftPartyAsync`, HP from the
  locked state row, rows locked in hero id order) are written in **one** transaction. Name: `FightTrackerRules.EncounterFightName` as today (move the
  function if a feature would otherwise depend on the UI). New `FightRefusal.EncounterGone` when the encounter isn't there; `AlreadyRunning` adds nothing.
- `EndFight` and `FightService.EndAsync` get `bool defeated`; stored only when the fight has an encounter; ending such a fight announces `Encounters` too,
  without an id.
- `FightState` gets `long? CampaignEncounterId = null`, loaded from the row, never written by `SyncFightAsync` (say why in a comment).
- `HpStep(long FighterId, int Before, int After, string? ConcentrationBefore)`; `FightReply` gets `HpStep? Step = null`, set for an `AdjustHp` that changed
  something. `FightService.AdjustHpAsync(campaignId, userId, fighterId, delta) : Task<HpAdjusted>` with `HpAdjusted(FightRefusal Refusal, HpStep? Step)`.
- `UndoHp(HpStep Step) : FightCommand`, DM only: when the fighter's HP equals `Step.After`, HP becomes `Step.Before` and, if the hit ended it (fighter
  concentrates on nothing now), concentration `Step.ConcentrationBefore`; else `FightRefusal.HpChanged`.
- Tests: every spec scenario of `campaign-encounters` that is not about a page; roles; a failure in the middle of a start leaves no fight; two starts at
  once; 30 goblins and 5 heroes well under 5 s; undo rules; undo after a restart from the journal; old journal state without the new field.

### Task 2: The Fight area

**Files:** `CompanionUI/Components/InitiativeTracker.razor`, `CompanionUI/Live/FightTrackerRules.cs`, `wwwroot/app.css`, tests in `Tests/Components/FightPanelsTests.cs`.

- One `li.combatant` per fighter: a line with the initiative field, a button (name, "Hidden" badge, conditions with rounds left, "Concentrating" mark), HP bar and HP;
  the open one adds `.c-open`: amount, Hit, Heal, AC, concentration field with its DC notice and question, condition chips with rounds, "+ Condition", "More"
  (what "⋯" held before).
- `FightTrackerRules.OpenRow(long? pressed, long? current, long? typingIn) : long?`. "Next turn" by this DM clears the pressed one. A fighter
  that left closes. Pressing the open one's line does not close it. Row values (amounts, pending concentration, DC) stay per fighter while closed.
- After a Hit or Heal with a step: `.fight-undo` under the list, "Ogre: Hit 7, now 34 HP" and "Undo". Cleared by a step that changed nothing, the
  end of the fight, another fight, or a finished Undo. `HpChanged` text: "Someone changed these hit points since. Nothing was undone."
- End review: tick box "Encounter defeated" only when the fight has an encounter; ticked at the start when every fighter that is no player has 0 HP
  (a monster whose HP was never set is not down); after the DM touched it, a refresh of the review keeps their choice.
- Without a fight: `[Parameter] RenderFragment? StartArea` above "Start an empty fight" with its name field.
- `AddMonstersAsync` of the tracker goes; `StartEncounterAsync(CampaignEncounterView, bool rollHp, bool hidden) : Task<bool>` takes its place.
- The list alone scrolls, the current row is scrolled into view on "Next turn" and when the turn changes from elsewhere, unless this DM is typing.

### Task 3: Encounters tab, start list, no Encounter tab

**Files:** `CampaignEncountersPanel.razor`, new `CompanionUI/Components/EncounterStartList.razor`, `CampaignDetail.razor`, `CampaignTable.razor`,
`CampaignDetailModel.cs`, `EncounterLibraryRules.cs`, `EncounterPanel.razor`, live plans, `wwwroot/app.css`, tests.

- `CampaignDetailModel.EncountersTab = "Encounters"` after Maps, for Owner and Co-DM (archived too, read only). `CampaignEncountersPanel` is its content: name,
  rating and monsters, source and adder, state badge, Remove, "Set to not used" on a defeated one, "Add from my encounters…". It follows live changes of
  `Encounters` and empties itself when the role goes. Unused adding to a fight, Roll HP and Hidden leave it.
- `EncounterStartList` (Game table, passed as `StartArea`): encounters not defeated, "Start fight" each, tick boxes "Roll HP" and "Hidden", and when empty a
  link to the campaign's Encounters tab. A start links the encounter to the open session as `LinkToSessionAsync` does today.
- `CampaignTableModel`: `EncounterTab` and `ShowEncounter` go; tabs are Fight, Map, Dice, Log. Remove from `EncounterPanel` what only the Game table used
  (adding to a fight, "Save to log", `CampaignId` paths) after checking that the Scratchpad doesn't use it; old log ratings still show in the log.

### Task 4: Dice by pressing

**Files:** `CompanionUI/Components/DiceBox.razor`, `CompanionUI/Live/DiceBoxRules.cs`, `wwwroot/app.css`, tests in `Tests/Components/DiceBoxTests.cs`.

- `.dice-buttons`: seven buttons, a press is `Picker.Add(size, 1)`, a count badge, disabled at 100 dice in total; label for screen readers "Add a d6, 2 picked".
- `.dice-dock` below the scrolling part of the pane: picked dice as buttons ("2d6 ✕", label "Take off one d6"), "Clear", and Roll, whose text is
  `DiceBoxRules.RollLabel(picker)` = "Roll 2d6 + 1d8". The history is what scrolls. Same on the Scratchpad.
- What only the number boxes used goes. The existing guards (a live reload never touches the picker, no roll without dice) keep their tests.

### Task 5 (coordinator): checks and finish

Full suite, one final review, app rebuilt, browser check at 1280 and 390 px with a temporary campaign (30 goblins included), CLAUDE.md, archive, roadmap.
