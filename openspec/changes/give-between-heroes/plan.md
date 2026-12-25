# Give Between Heroes Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: superpowers:subagent-driven-development, task by task. Steps use checkbox (`- [ ]`) syntax.

**Goal:** A player hands items and coins of their own hero to another hero of the campaign; the DM does it between any two; the log remembers.

**Architecture:** Two checked `SECURITY DEFINER` functions move one item or one amount of coins and write the log entry, all in one transaction.
`HandOverRules` (pure) refuses worn and attuned items. `HeroHandOverRepository` calls both and announces. The hero page only draws.

**Spec:** `design.md` and `specs/` beside this file. They decide when this plan is unclear.

## Global Constraints

- Serena for every tracked code file (`replace_content`: literal mode, parameter `repl`); never sed, python or heredoc on code. Read `git diff` of each file before a commit.
- Failing test first, its output in the report. Only the tests of what changed (`--filter-class "*Name*"`); the whole suite runs once, in Task 5.
- Database tests: `[Collection("postgres")]`, `PostgresFixture`, as `dnd_app`. Model: `DndMcpAICsharpFun.Tests/Campaign/SecretGiftTests.cs`.
- A refusal never says what another player's hero owns. Never log a name, an item or an amount in the app's own logs.
- Enums, no magic strings. Warnings are errors. New `.cs` files end without a newline. No `git stash`, no `git add -A`.
- Never read `Config/appsettings.Production.json` or `.env`. No migration by hand on a shared database; tests migrate their own.
- Commits on `main`, ending `Co-Authored-By: Claude Opus 5.6 <noreply@anthropic.com>`. No push.

## Review Focus

- The sheet holds the same plain name twice (after two gifts), and the page shows one line of 2: giving 2 takes both (Task 1).
- Two pages give the same single item: it exists once afterwards (Task 1).
- Two shields, "Shield" and "Shield +1", one in use: the plain one goes, the +1 is refused (Task 2).
- A third player reads the log, the journal, both heroes and their version names after a secret item was passed on: no trace (Tasks 1, 3).
- The hero is raised, or a fight starts, while the form is open: refused with a reason, the form stays (Tasks 1, 4).

---

### Task 1: The database functions

**Files:** create the migration `HandOver` (`dotnet ef migrations add`), `DndMcpAICsharpFun.Tests/Campaign/HandOverFunctionTests.cs`; modify
`Domain/CampaignLogEntry.cs` (`CampaignLogKind.HandOver`, last in the enum).

**Produces** (names are the text answers, `HandOverResult` in Task 2 has the same ones):

- `app_hero_hand_over_item(giver bigint, taker bigint, seen bigint, item text, carried boolean, weight numeric, secret boolean, quantity integer) RETURNS text`
- `app_hero_hand_over_coins(giver bigint, taker bigint, coin text, amount integer) RETURNS text`; `coin` is a name of the enum `Coin`
- Answers: `Given`, `NotAllowed`, `InFight`, `Changed`, `NotEnough`, `CannotTake`, `Unreadable`

- [ ] **Step 1: Failing tests**, one method each unless it says table:
  - Table of who may: Owner and Co-DM from an active, former and dead hero; Player from own active only; not own former or dead, not another's hero;
    Viewer, watcher, stranger, admin without a role, archived campaign, taker of another campaign, former or dead taker, giver = taker. Refused = both sheets,
    both purses and the log unchanged.
  - Raised again: the DM gives from a dead hero, raises it, and the item stays with the taker.
  - 5 of 20 arrows to a hero with 10: 15 and 15, one line each. The last piece: the line is gone.
  - The giver's raw JSON has `"Rope"` twice: giving 2 leaves none; every other entry of both sheets is the same JSON as before.
  - A typed weight travels and does not join a line without it; `Carried` arrives true; a taker's line that would pass 9,999 gets a second line.
  - 0, -1 and one more than there are: `NotEnough`; an old `seen`: `Changed`.
  - Same single item twice at once, and two heroes giving to each other at once (two connections): never doubled, never lost, no deadlock.
  - A running fight with the giver, then with the taker: `InFight`.
  - Secret: a secret line at the taker, not joined to an open one; both new versions have an empty `SessionLabel`; the entry is hidden with `ForHeroId` = taker.
  - Coins: 25 gp give 10; 5 gp and 100 sp give 10 gp is `NotEnough`; a taker's purse over `Coins.Max` is `CannotTake` and nothing moves.
  - The entry gets the open session's `SessionId` from the trigger. A player's direct insert of a `HandOver` entry is refused.
- [ ] **Step 2:** Run `--filter-class "*HandOverFunction*"`: all fail because the functions don't exist.
- [ ] **Step 3: The migration.** Start as `Migrations/20261225175333_SecretGifts.cs` does (`SET LOCAL lock_timeout`, search path, `Rights`). Order of
  checks as design D2: user and input; both heroes in one live campaign and not the same; role; lock `7007` on the campaign; then read both standings again
  under the lock (giver dead or former: only Owner and Co-DM; giver active: also its owner as Player; taker active); `app_hero_in_fight` of both; both
  `HeroStates` rows `FOR UPDATE`, lower id first.
  - Item: newest version of the giver must be `seen`. An entry of `Equipment` is a string (1 piece, carried, no weight, open) or an object with the names of
    `EquipmentLine`; missing properties have its defaults. Entries match on trimmed name ignoring case, carried, weight, secret. An entry of another shape never
    matches and is never touched. Take pieces from the matching entries in order. A reduced or raised entry becomes an object; keep `Weight` and `Secret`.
  - Joining at the taker as design D4. An unreadable sheet: giver `Unreadable`, taker `CannotTake`.
  - Two new versions as `app_hero_give` makes them (stamp, `Level`, session number 0) and `HeroStates.UpdatedAt` of both. Labels "Gave 5 × Arrow to Tom" and
    "Got 5 × Arrow from Mira"; without "1 ×" for one piece; empty when secret.
  - Coins change `HeroStates` of both and `UpdatedAt`; no new version.
  - The entry: `Kind` `HandOver`, `UserId` the caller, `CreatedAt` `clock_timestamp()`, `PayloadJson` with the properties of `HandOverLogPayload` (Task 3).
- [ ] **Step 4:** The tests pass; `Down` drops both functions and the entries of the new kind (an old app can't read the name).
- [ ] **Step 5:** Commit `feat(hand-over): move an item or coins between two heroes in one checked step`.

### Task 2: Rules and repository

**Files:** create `Features/Campaigns/Gifts/HandOverRules.cs`, `Features/Campaigns/Gifts/HeroHandOverRepository.cs`, tests `Campaign/HandOverRulesTests.cs`,
`Campaign/HeroHandOverRepositoryTests.cs`; register in `Extensions/DatabaseExtensions.cs:28`.

**Produces:**

- `enum HandOverResult { Given, NotAllowed, InFight, Changed, NotEnough, CannotTake, Unreadable, Worn, Attuned }`
- `static HandOverResult? HandOverRules.Refusal(CharacterSheet sheet, EquipmentLine line, int quantity)`; null = may go
- `HeroHandOverRepository.GiveItemAsync(long giver, long taker, long seen, EquipmentLine line, int quantity, CancellationToken ct)` and
  `GiveCoinsAsync(long giver, long taker, Coin coin, int amount, CancellationToken ct)`, both `Task<HandOverResult>`

- [ ] **Step 1: Failing tests.** One table in an `AssertionScope` for `Refusal`: worn "Chain Mail" once / twice / two lines of it; "Chain Mail +1" worn and
  "Chain Mail" given; shield in use with one shield, with "Shield" and "Shield +1" (each given), with "Shield +1" twice; shield not in use; attuned once / twice;
  names in another case. Repository: a refused worn item changes nothing; a gift announces `Party` for both heroes and `Log` once; a refusal announces nothing;
  a "View as" session throws `LookOnlyException`.
- [ ] **Step 2:** They fail to compile, then fail.
- [ ] **Step 3:** The repository reads the version `seen` as the user (none: `NotAllowed`; `Unreadable` sheet: `Unreadable`), asks `HandOverRules`, then calls the
  function inside `CampaignWriter.RunInTransactionAsync`, as `HeroGiftRepository.GiveAsync` does.
- [ ] **Step 4:** Tests pass, with `*CampaignWriteGuard*` and `*PartyReadGuard*`.
- [ ] **Step 5:** Commit `feat(hand-over): refuse worn and attuned items, announce both heroes`.

### Task 3: Log and journal

**Files:** create `Features/Campaigns/Gifts/HandOverLog.cs`; modify `Features/Campaigns/CampaignLogTexts.cs:53`, `Features/Campaigns/CampaignLogRepository.cs:170-200`
(`RevealAsync` takes only `Gift` today), `Features/Campaigns/Sessions/SessionJournal.cs:12,66-75` (`JournalKind.HandOver`, last); tests in
`Campaign/SecretGiftTests.cs` or a new `Campaign/HandOverLogTests.cs`.

**Produces:** `record HandOverLogPayload(long FromHeroId, string From, long ToHeroId, string To, string? Item, int Quantity, Coin? Coin)` and
`static LogText? HandOverLog.Read(string payloadJson)`. Title "Handed over", detail "Mira gave Tom 3 × Potion of Healing" or "Mira gave Tom 10 gp".

- [ ] **Step 1: Failing tests.** An open gift is in the log and the session's journal for every member. After a secret one the taker's owner, Owner, Co-DM and admin read the
  entry; the giver's player, a third player, a viewer and a watcher read neither the entry nor the item on `GetVisibleAsync`, `GetPartyAsync` or the version list.
  "Reveal" from the log opens the entry and the item. The entry still reads after the giving hero is renamed or deleted. A payload written by the function reads
  back through `HandOverLog.Read`, `Coin` too (check how `Coin` is written in JSON and use the same in SQL).
- [ ] **Step 2:** They fail. **Step 3:** Implement. **Step 4:** Pass, with `*SecretGift*`, `*RewardGift*`, `*SessionJournal*`, `*CampaignLog*`.
- [ ] **Step 5:** Commit `feat(hand-over): show gifts between heroes in the log and the journal`.

### Task 4: The hero page

**Files:** create `CompanionUI/Pages/Campaigns/HeroPageModel.HandOver.cs`, `CompanionUI/Pages/Campaigns/HandOverForm.cs`, `CompanionUI/Components/HandOverPanel.razor`; modify
`IHeroPageSource.cs` and `HeroPageSource`, `HeroDetail.razor:696-727`, `HeroNowPanel.razor`; tests `Components/HeroPageModelHandOverTests.cs` with the fake source.

**Produces:** `HandOverForm` (what is given: a line or coins; `Takers`, `Taker`, `Quantity`, `Coin`), `HeroPageModel.CanHandOver`, `HandOverAction` (`UiAction`),
`StartHandOverAsync(EquipmentLine? line)` (null = coins), `HandOverAsync()`, `CancelHandOver()`; source: `TakersAsync(long heroId, long campaignId, CancellationToken)` (the party without this
hero, id and name, from `HeroRepository.GetPartyAsync`), `HandOverItemAsync`, `HandOverCoinsAsync`.

- [ ] **Step 1: Failing model tests.**
  - `CanHandOver` as a table: own active hero; own former and dead: no; Owner and Co-DM on an active, former and dead hero; viewer; practice hero; archived; in a
    fight; editing; an old version open; a sheet that can't be read.
  - The form sends the version shown, the line and the number; a number over the line's quantity is refused before the call.
  - A refusal keeps the form and what was typed; `Given` closes it, reads the hero again and says "5 × Arrow went to Tom."
  - Another hero opened while the call runs: nothing of the answer is shown there.
  - A live reload keeps an open form; if its line is gone the form closes with "This item is not here any more."
- [ ] **Step 2:** They fail. **Step 3:** Implement. Texts:
  - `Worn`: "It is worn. Take it off first (Edit)." `Attuned`: "The hero is attuned to it. End the attunement first (Edit)."
  - `CannotTake`: "{taker} can't take that now." `NotEnough`: "There isn't that much." `Changed`: "The hero was changed. Look again and give it once more."
  - `InFight`: `HeroNowPanelRules.InFightText`. No other hero in the campaign: the button is not shown.
  - Button "Give to…" on each equipment line and beside the coins (only with `CanSeeCoins`). One form open at a time, under what is given: hero, number, "Give",
    "Cancel". For a secret line a note: "It stays secret. You won't see it on the other hero." (not for a DM).
- [ ] **Step 4:** Pass, with `*HeroPage*` and `*SaveActionGuard*`.
- [ ] **Step 5:** Commit `feat(hand-over): give items and coins from the hero page`.

### Task 5: Finish (coordinator)

- [ ] README and the CLAUDE.md paragraph "Magic items from the DM" (add the hand-over rule); `lint:md` 0 errors.
- [ ] One review of the whole change by the most capable model: who may, locks, secrets, doubled or lost things.
- [ ] Rebuild the app, check in the browser at 1280 and 390 px with two users and a third who must not see the secret item. Delete the test data.
- [ ] The whole suite once, `dotnet format` on the touched files, tick `tasks.md`, archive, roadmap and memory.
