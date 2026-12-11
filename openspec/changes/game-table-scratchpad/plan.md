# Game table and Scratchpad Implementation Plan

> **For agentic workers:** superpowers:subagent-driven-development. Read `design.md` and `specs/` beside this file.

**Goal:** Fight first on the Game table, one-tap dice, a tidy Scratchpad, and four small fixes.

## Global Constraints

- Work on `main`; stage by file name; never `Config/*`, `.vscode/*`, `.claude/*`, `.playwright-mcp/*`; do not push.
- Tracked files are read and edited through Serena only. Never `git stash` / `git stash pop`.
- Existing colour, spacing and font tokens only; display font only on `h1` and the combat name.
- Every class in markup has a self-sufficient rule in `wwwroot/app.css`; delete rules nothing uses any more.
- The window never scrolls. No sideways scroll at 1280 or 390 px. Phone breakpoint: `max-width: 820px`.
- Warnings are errors; new `.cs` files end without a trailing newline; tests pass
  `TestContext.Current.CancellationToken` to async calls that take one.

## Review Focus

- A fighter with max HP 0 (unknown) or no initiative: row still usable, not shown as down.
- "Add to the fight" or "+ Party" pressed twice quickly adds once.
- A failed add (fight ended in another tab): error shown, button usable again.
- Long names and five conditions on one fighter at 390 px: wraps, nothing cut off or wider than the page.
- A fight with 12 fighters, and the end-fight review with 6 heroes: list scrolls inside, buttons reachable.

### Task 1: Fight rules

**Files:** `Features/Combat/CombatService.cs`, new `Features/Combat/MonsterNames.cs`,
`Features/Encounters/EncounterAssessment.cs`, `Features/Encounters/EntitySearchMonsterSource.cs`,
`Features/Encounters/EncounterDesignService.cs`, `CompanionUI/Components/CampaignLog.razor`. Tests in
`DndMcpAICsharpFun.Tests/Combat/` (`CombatServiceDraftingTests`, new `MonsterNamesTests`), `Encounters/` (new
`MonsterAcTests`), `Campaign/CampaignLogFormattingTests`.

**Produces:** `static class MonsterNames { IReadOnlyList<string> Number(IReadOnlyList<string> joining,
IReadOnlyList<string> present) }`; `MonsterRef(..., string? HpFormula = null, [property: JsonIgnore] int? Ac = null)`;
`internal static class MonsterAc { bool TryRead(JsonElement fields, out int ac) }` beside `MonsterHp`.

- [ ] Failing tests, seen failing:
  - `DraftPartyAsync` twice gives one combatant per hero; a hero added to the campaign in between joins.
  - `Number(["Ogre","Goblin","Goblin"], [])` = Ogre, Goblin 1, Goblin 2; `Number(["Goblin"], ["Goblin 1","Goblin 2"])`
    = Goblin 3; `Number(["Goblin"], ["Goblin"])` = Goblin 2; `Number(["Goblin"], ["Goblin Boss"])` = Goblin. Names
    compare ignoring case.
  - `DraftMonstersAsync` numbers copies and sets `Combatant.Ac`.
  - `MonsterAc.TryRead`: `{"ac":[15]}` = 15; `{"ac":[{"ac":17,"from":["plate"]}]}` = 17; `{"ac":[{"special":"x"}]}`,
    `{"ac":[]}` and no `ac` = false.
  - `JsonSerializer.Serialize(new MonsterRef(..., Ac: 15))` does not contain `"Ac"`.
  - `CampaignLog.FormatEntry` with a null or blank label gives no leading ` · ` for rolls and encounters.
- [ ] Implement; both `EncounterDesignService` sites and `EntitySearchMonsterSource` fill `Ac`.
- [ ] Build, run the touched test classes, `dotnet format` on touched files, commit
  `fix(combat): party joins once, copies numbered, monster armor class`.

### Task 2: The pages

**Files:** `CompanionUI/Pages/Campaigns/CampaignTable.razor`, `CompanionUI/Pages/Scratch.razor`,
`CompanionUI/Components/{DiceRollerPanel,EncounterPanel,InitiativeTracker,CampaignLog}.razor`, `wwwroot/app.css`,
`wwwroot/app.js`. `PageTabs.razor` is reused unchanged.

**Dice panel.** Top to bottom: latest result (`dice-result-latest`; before the first roll, muted "Tap a die to roll");
seven die buttons in a 4-column grid, at least 48 px tall, each rolling at once; count stepper with Adv / Dis toggles
(enabled while count is 1, applied to d20 only, never an error on other dice); "Add to roll" number and a "What for?"
label text box with the quick-pick select; `<details>` "Type a roll, like 2d6+3" with text box and Roll; recent rolls.
Heading `Dice` only where `ShowTitle` is true (parameter, default true; the table passes false, its tab names it).
Rolling, logging and the error handling around them stay as they are. Remove state nothing uses any more.

**Encounter panel.** New parameters: `DndVersion? Edition` (set: use it and hide the year select), `RenderFragment?
PartyInputs` (rendered above the difficulty row), `Func<BuiltEncounter, bool, Task<bool>>? AddToFight` (second argument:
roll HP; result: added), `bool ShowTitle = true`. Removes `OnBuilt`. After a build: difficulty, XP, monsters, note; then, if
`AddToFight` is set, a "Roll monster HP" checkbox and primary "Add to the fight" (disabled while running, and reading
"Added" once it returned true, until the next build); then the existing label / Hidden / "Save to log" row. Saving must
not stop adding: keep `_built` after a save and show muted "Saved to the log." instead of the row until the next build.
"Build" shows "Building…" and is disabled while it runs.

**Fight panel** (`InitiativeTracker`). New parameter `DndVersion Edition`; `AddMonstersAsync(IReadOnlyList<MonsterRef>
monsters, bool rollHp, string fightName)` returns `Task<bool>`, starts a fight when none is active (reload first: one may
have been started elsewhere), and reports failure in `_error`. Every write handler that can throw shows the message.
A `_busy` flag guards party and start.
- No fight: muted "No fight running." and a row: name box (placeholder "Name, like Goblin Ambush"), "Start fight". A
  blank name becomes "New fight".
- Fight: head (`strong` name in the display font, `Round n`, primary "Next turn" pushed right); scrolling
  `.combatant-list`; foot with "+ Party", "+ Someone else" (toggles the add row: name, HP, Player, Add) and, pushed right,
  "End fight". The end review replaces the foot, with its own max height and scroll. Past fights `<details>` at the bottom.
- Row: initiative input (borderless until hover or focus); name and a sub line (`AC n` if known, "Monster" unless a
  player, condition chips with their rounds box and remove); `current / max HP` with the bar; amount, Hit, Heal, "⋯"
  (`aria-expanded`, `aria-label="More for {name}"`). Down (`MaxHp > 0 && CurrentHp == 0`): muted, struck-through name.
  Open "⋯" row below: Max HP, "+ Condition" (toggles the 15 buttons inline, never an absolute popover, which the
  scrolling list would cut off), "Move up" / "Move down" only when tied, Remove. One row open at a time.
- After "Next turn", scroll the current row into view: `window.scrollCurrentFighter` in `app.js`, `block: "nearest"`,
  called in `OnAfterRenderAsync` behind a flag and ignoring `JSDisconnectedException`.

**Game table.** `.campaign-table` fills the height of `.main-content`. Head: back link and `h1` "Game table". Then
`<div class="table-layout" data-tab="@_tab">` with `.table-fight` and `.table-side` (350 px; `PageTabs` with Fight, Dice,
Encounter, Log, then `.table-pane`s `pane-dice`, `pane-encounter`, `pane-log`, all always rendered). `_tab` starts as
"Fight". CSS: wide, the Fight tab button is hidden, and `data-tab="Fight"` shows the dice pane with the Dice tab lit;
narrow, the tabs sit on top and the open tab alone shows. `.table-fight` has `min-height: 360px` so a short window
scrolls `.main-content` instead of squashing the list. `AddToFight` calls the tracker with the theme as the fight name.

**Scratchpad.** `h1` "Scratchpad" (no emoji), the muted line, and a two-column `.scratch-layout` of the dice and encounter
panels; party size and level go in `PartyInputs`.

**Log panel.** Title only with `ShowTitle`; Delete becomes a small "✕" with `aria-label="Delete entry"`.

- [ ] Implement, build with 0 warnings, run `FullyQualifiedName!~Persistence`, `dotnet format` on touched `.cs`.
- [ ] Check that every class used in the touched markup has a rule, and remove rules left unused.
- [ ] Commit `feat(ui): game table and scratchpad redesign`.

### Task 3: Check (controller)

Full test run, diff review, rebuild, browser check at 1280 and 390 px against Review Focus, delete the sample campaign.
