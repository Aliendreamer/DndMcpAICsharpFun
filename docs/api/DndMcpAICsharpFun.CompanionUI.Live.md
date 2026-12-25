# <a id="DndMcpAICsharpFun_CompanionUI_Live"></a> Namespace DndMcpAICsharpFun.CompanionUI.Live

### Classes

 [AttendanceRules](DndMcpAICsharpFun.CompanionUI.Live.AttendanceRules.md)

What the pages show of who is in the session.

 [AttendanceText](DndMcpAICsharpFun.CompanionUI.Live.AttendanceText.md)

The words of who joins a session.

 [AuraPanelRules](DndMcpAICsharpFun.CompanionUI.Live.AuraPanelRules.md)

What the Game table's aura switches show and who sees a switch, as pure functions. The database (row-level
security) is the real gate; this only hides switches a user could not use.

 [BrowserTimes](DndMcpAICsharpFun.CompanionUI.Live.BrowserTimes.md)

Times in the reader's own time zone, which only the browser knows.

 [CarriedRules](DndMcpAICsharpFun.CompanionUI.Live.CarriedRules.md)

What the pages make of a typed quantity and weight, and the words about the carried weight.

 [CoinText](DndMcpAICsharpFun.CompanionUI.Live.CoinText.md)

What a number box of coins holds after something was typed in it.

 [DiceBoxRules](DndMcpAICsharpFun.CompanionUI.Live.DiceBoxRules.md)

Everything the dice box decides, as pure functions: who may roll, allow or reroll, the texts, and what is drawn.
Never logs a purpose, a name or a face.

 [DiceBoxState](DndMcpAICsharpFun.CompanionUI.Live.DiceBoxState.md)

What the box shows (read as the user) next to the picker. `ApplyReload` replaces the first only.

 [DicePicker](DndMcpAICsharpFun.CompanionUI.Live.DicePicker.md)

The picker's choices. Component state: a live reload never replaces it.

 [DrawnDie](DndMcpAICsharpFun.CompanionUI.Live.DrawnDie.md)

One die the box draws: its size and the face the server rolled.

 [EditNotice](DndMcpAICsharpFun.CompanionUI.Live.EditNotice.md)

The one rule for "someone else changed what I hold". Unsaved edits are never replaced: the page shows a notice and the
user decides. The page's own save is never a notice.

 [EditNoticeState](DndMcpAICsharpFun.CompanionUI.Live.EditNoticeState.md)

The notice on a page with edits open. It shows once a newer version is found; "Keep editing" hides it until a version
newer than the one it was hidden for arrives; loading the new version clears it.

 [EncounterLibraryRules](DndMcpAICsharpFun.CompanionUI.Live.EncounterLibraryRules.md)

The words and one-line summaries of the encounter library panels.

 [EncounterPages](DndMcpAICsharpFun.CompanionUI.Live.EncounterPages.md)

The user's saved encounters one page at a time, narrowed by a search text and an environment: what "My encounters" and
the campaign's picker share. A read that started later wins, however the two finish.

 [EncounterPanelState](DndMcpAICsharpFun.CompanionUI.Live.EncounterPanelState.md)

What the encounter panel shows right now, handed to the actions the page puts under the result.

 [FightEndReview](DndMcpAICsharpFun.CompanionUI.Live.FightEndReview.md)

The HP the DM approves at the end of a fight, per fighter. A fighter who joined after the review opened shows the current HP.

 [FightTrackerRules](DndMcpAICsharpFun.CompanionUI.Live.FightTrackerRules.md)

Plain sentences and the one rule of the fight tracker's live reloads.

 [HeroCardHp](DndMcpAICsharpFun.CompanionUI.Live.HeroCardHp.md)

The hit points on a hero card: the running fight's while the hero is in one, else the hero's own.

 [HeroCounterTexts](DndMcpAICsharpFun.CompanionUI.Live.HeroCounterTexts.md)

The words of the counters in the hero page's "Now" panel.

 [HeroLiveAccess](DndMcpAICsharpFun.CompanionUI.Live.HeroLiveAccess.md)

What a hero page does when the campaign's access changed. An own hero that went back to practice (the owner lost the
campaign or became a Viewer) is still the owner's to edit: with an editor open it stays and says so, otherwise it goes to
its practice page. A hero that did not go back follows the normal rules.

 [HeroNowPanelRules](DndMcpAICsharpFun.CompanionUI.Live.HeroNowPanelRules.md)

The words of the hero page's "Now" panel.

 [HeroPlaceTexts](DndMcpAICsharpFun.CompanionUI.Live.HeroPlaceTexts.md)

What the pages say about who is the hero a person plays: the signs, the reasons and the refusals.

 [LatestRead](DndMcpAICsharpFun.CompanionUI.Live.LatestRead.md)

Keeps an older read from overwriting a newer one. Take a ticket before reading and ask `Accept` after: a
read that started later wins, however the two finish. `Supersede` is for a change the page itself just
saved: every read that started before it is stale. Used on a page's single dispatcher, so no lock is needed.

 [LiveAccess](DndMcpAICsharpFun.CompanionUI.Live.LiveAccess.md)

Decides whether a page of a campaign must close after a live change, from the access read again.

 [LiveChange](DndMcpAICsharpFun.CompanionUI.Live.LiveChange.md)

One live update for a page. `Part` null means "catch up": reload everything.

 [LiveReloadGate](DndMcpAICsharpFun.CompanionUI.Live.LiveReloadGate.md)

Holds a live reload back while something the user is doing would be disturbed by it (a busy write, an open review, a
typed field), and says when it may run. The reload then runs once, when the page is free.

 [LiveReloadQueue](DndMcpAICsharpFun.CompanionUI.Live.LiveReloadQueue.md)

Runs a page's live reloads one at a time. Messages that arrive during a reload wait: repeats of a part become one,
and a catch-up replaces everything waiting. The reload runs inside the caller's own call, so it keeps the page's user.

 [LookOnlyText](DndMcpAICsharpFun.CompanionUI.Live.LookOnlyText.md)

The text a page shows for a failed change: the look-only line while an admin is viewing, else the page's own text.

 [PageLifetime](DndMcpAICsharpFun.CompanionUI.Live.PageLifetime.md)

Whether a page still listens and may navigate. "Leaving": the user chose to go (Leave, Delete, Move), so the echo of
their own action shows nothing. "Disposed": the page was left, so a read that finishes late must not move the user
off the page they opened since.

 [PanelText](DndMcpAICsharpFun.CompanionUI.Live.PanelText.md)

Words every panel shares.

 [PlayerFightPanelRules](DndMcpAICsharpFun.CompanionUI.Live.PlayerFightPanelRules.md)

What the players' fight panel says and shows, and when a live reload has to wait. It works only on
`PlayerFightView`: nothing here can reach a value the view does not hold.

 [RestTexts](DndMcpAICsharpFun.CompanionUI.Live.RestTexts.md)

The words of short and long rests.

 [RewardEditModel](DndMcpAICsharpFun.CompanionUI.Live.RewardEditModel.md)

One encounter's reward while the DM looks at it and changes it. It is told the monsters and the edition, and knows
nothing of where they come from. A reward the DM didn't change is rolled again when they change.

 [RewardGiveModel](DndMcpAICsharpFun.CompanionUI.Live.RewardGiveModel.md)

Who gets what of one reward while the DM decides. The database judges the give again.

 [RewardItemPicker](DndMcpAICsharpFun.CompanionUI.Live.RewardItemPicker.md)

The item list opened for one line of a reward, or to add one.

 [SafeLive](DndMcpAICsharpFun.CompanionUI.Live.SafeLive.md)

Runs something a button or a live read starts outside the live queue: a failure is logged and never reaches the circuit.

 [ScratchTabMemory](DndMcpAICsharpFun.CompanionUI.Live.ScratchTabMemory.md)

What the Encounter builder keeps for the circuit, so leaving the page and coming back shows the same.
Nothing is stored in the database.

 [SessionChoice](DndMcpAICsharpFun.CompanionUI.Live.SessionChoice.md)

What one form's "Session" select holds: until the user picks, it shows what the form would get by itself.

 [SessionChoices](DndMcpAICsharpFun.CompanionUI.Live.SessionChoices.md)

The sessions a "Session" select offers: the newest page, the open one, and the one the edited row is in. Empty (no
select) when the campaign has none.

 [SessionText](DndMcpAICsharpFun.CompanionUI.Live.SessionText.md)

The words of sessions, shared by the Sessions tab, the Game table and the "Session" selects.

 [SpellLoadoutsPanelRules](DndMcpAICsharpFun.CompanionUI.Live.SpellLoadoutsPanelRules.md)

The words of the spell loadouts panel.

 [StartingGearModel](DndMcpAICsharpFun.CompanionUI.Live.StartingGearModel.md)

The "Equipment" part of the New hero page: what the books give the class and background picked, what was chosen
of it, the gold and the basket. The rules are `StartingEquipmentRules`.

 [TableMapRules](DndMcpAICsharpFun.CompanionUI.Live.TableMapRules.md)

The Game table's "new" mark on the Map tab.

 [UiAction](DndMcpAICsharpFun.CompanionUI.Live.UiAction.md)

The steps of a button that saves, one per component and area: a second press does nothing while the first runs, and the
message is the one of the last action. A cancellation or a closed browser passes through after unlocking.

 [UiActionOptions](DndMcpAICsharpFun.CompanionUI.Live.UiActionOptions.md)

What one kind of save says and does around the work. The component decides what is logged and how.

 [ViewAsUi](DndMcpAICsharpFun.CompanionUI.Live.ViewAsUi.md)

The fixed texts of the look-only view: the banner, the user's notice and the recent-views reason.

 [WizardProgress](DndMcpAICsharpFun.CompanionUI.Live.WizardProgress.md)

What the level-up planner holds that a reload must not replace, and what locks its buttons.

### Structs

 [BastionPagePlan](DndMcpAICsharpFun.CompanionUI.Live.BastionPagePlan.md)

What a Bastion page reads again. A Bastions change counts when it names this Bastion (or none).

 [CampaignPagePlan](DndMcpAICsharpFun.CompanionUI.Live.CampaignPagePlan.md)

What the campaign page reads again for one live change. A catch-up (no part) reads everything. Sessions is the list of
sessions; Journal is the open session's journal, which shows rows of most parts.

 [EncountersTabPlan](DndMcpAICsharpFun.CompanionUI.Live.EncountersTabPlan.md)

What the Encounters tab reads again for one live change.

 [HeroAccessDecision](DndMcpAICsharpFun.CompanionUI.Live.HeroAccessDecision.md)

 [HeroPagePlan](DndMcpAICsharpFun.CompanionUI.Live.HeroPagePlan.md)

What a hero page reads again. A Party change counts when it names this hero (or no hero). Now is the current state
alone; a Reload reads it too.

 [MapsPagePlan](DndMcpAICsharpFun.CompanionUI.Live.MapsPagePlan.md)

What the Maps tab reads again for one live change.

 [TablePlan](DndMcpAICsharpFun.CompanionUI.Live.TablePlan.md)

What the Game table reads again for one live change.

 [TypingIn](DndMcpAICsharpFun.CompanionUI.Live.TypingIn.md)

The field being typed in: which one, on which fighter.

### Enums

 [AttendanceDot](DndMcpAICsharpFun.CompanionUI.Live.AttendanceDot.md)

The dot of an avatar; a person who is not in the session has none.

 [DiceBoxMode](DndMcpAICsharpFun.CompanionUI.Live.DiceBoxMode.md)

Where the dice box is: a campaign's table (shared, logged) or off it, on the hero page's Simulate tab (one
own hero, nothing saved).

 [HeroAccessAction](DndMcpAICsharpFun.CompanionUI.Live.HeroAccessAction.md)

 [JoinOffer](DndMcpAICsharpFun.CompanionUI.Live.JoinOffer.md)

What a person is asked about the open session.

 [LiveEditAction](DndMcpAICsharpFun.CompanionUI.Live.LiveEditAction.md)

What a page does with a live change to the hero or Bastion it holds.

 [PlayerField](DndMcpAICsharpFun.CompanionUI.Live.PlayerField.md)

The fields a player can type in.

 [ScratchTab](DndMcpAICsharpFun.CompanionUI.Live.ScratchTab.md)

The two tabs of the Encounter builder page: the encounter being built, then the saved encounters.

