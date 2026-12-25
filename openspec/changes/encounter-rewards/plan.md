# Encounter Rewards Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: superpowers:subagent-driven-development, task by task. Steps use checkbox (`- [ ]`) syntax.

**Goal:** Every encounter can carry a reward rolled from the books, which the DM gives to the party once the fight is won and the campaign's log remembers.

**Architecture:** Treasure tables are a list in the two DMG book files and reach Postgres with "Rebuild rule tables". Pure `TreasureRules` roll and split. The reward is
a jsonb column on the saved encounter and its campaign copy. `RewardGiftRepository` gives it in one transaction.

**Spec:** `design.md` and `specs/` beside this file. They decide when this plan is unclear.

## Global Constraints

- Serena for every tracked file (`replace_content`: literal mode, parameter `repl`); never sed, python or heredoc on code. Read `git diff` of each file before a commit.
- No price, amount, count or table name of a book in code. What the books don't answer is named, never guessed.
- `IRandomSource` on the server rolls. Enums, no magic strings. Warnings are errors. New `.cs` files end without a newline.
- Writes to campaign data go through `CampaignWriter` and announce after the commit. Buttons that save use `UiAction`.
- Failing test first, its output in the report. Only the tests of what changed; the whole suite runs once, in Task 6. Database tests run as `dnd_app` with `PostgresFixture`.
- Never `git stash`, never `git add -A`, never read `Config/appsettings.Production.json` or `.env`. Never log a reward, a name or a coin amount.
- Commits on `main`, ending `Co-Authored-By: Claude Opus 5.6 <noreply@anthropic.com>`.

## Review Focus

- Two DMs give at once, or a retry after a lost connection: the party gets it once (Task 3).
- One hero of several can't take his part: nobody gets anything (Task 3).
- Encounters from before this change have no reward: the page offers to roll one, nothing breaks (Tasks 3, 4).
- Monsters changed after an edited reward: the edit is kept and the page says it is for other monsters (Task 4).
- A player asks the repository directly for the reward: gets nothing (Task 3).

---

### Task 1: Treasure tables in the book files

**Files:** create `Domain/Entities/CanonicalTreasureTable.cs`, `Features/Encounters/Treasure/TreasureBook.cs`, a migration `TreasureTables`; modify
`Domain/Entities/CanonicalJsonFile.cs`, `Features/Entities/CanonicalJsonLoader.cs`, `Features/Ingestion/EntityExtraction/CanonicalJson.cs`,
`Features/Ingestion/Programmatic/ProgrammaticExtractionRunner.cs`, `Features/Resolution/StructuredFactProjector.cs`, `Infrastructure/Persistence/AppDbContext.cs`,
`Features/Auth/Admin/UserPurgeService.cs` (the list of rule rows), `books/canonical/dmg14.json`, `books/canonical/dmg24.json`. Tests: `DndMcpAICsharpFun.Tests/Encounters/TreasureBookTests.cs`.
Follow `magicItemGuide` / `MagicItemGuideRow` / `StartingGearSource` at every place they appear.

**Produces:**

- `enum TreasureTableKind { Individual, Hoard, Gemstones, ArtObjects, MagicItems }`, `enum TreasureTheme { Arcana, Armaments, Implements, Relics }`
- `sealed record CanonicalTreasureTable(string EntityId, TreasureTableKind Kind, string Key, int? FromCr, int? ToCr, int? Worth, string? Rarity, TreasureTheme? Theme, IReadOnlyList<TreasureDice>? Coins, IReadOnlyList<TreasureTableRow> Rows)`.
  `EntityId` is the Lore entry that prints the table. `ToCr` null = no upper end.
- `sealed record TreasureDice(int Count, int Size, int Times, Coin? Coin = null, int Minus = 0)`
- `sealed record TreasureTableRow(int From, int To, IReadOnlyList<TreasureDice>? Coins, TreasureDraw? Valuables, IReadOnlyList<TreasureDraw>? Items, IReadOnlyList<string>? Names, string? Rarity)`;
  `sealed record TreasureDraw(string Table, TreasureDice Amount)`. `Table` is a `Key`; for 2024 the band's rarity table.
- `sealed record TreasureTableDbRow` (or the project's naming) with `SourceBook, Edition, Key, TableJson`, unique on `SourceBook, Key`
- `sealed class TreasureBook` with `bool Has(DndVersion)`, `CanonicalTreasureTable? Table(DndVersion, string key)`, `CanonicalTreasureTable? For(DndVersion, TreasureTableKind, double cr)`,
  `IReadOnlyList<CanonicalTreasureTable> Items(DndVersion, string rarity, TreasureTheme?)`; `interface ITreasureSource { Task<TreasureBook> GetAsync(CancellationToken ct); }`, cached like `StartingGearSource`

- [ ] Step 1: gather the lists with a script kept in the scratchpad: `individual`, `hoard`, `gems`, `artObjects`, `magicItems` of `5etools/loot.json`, source `DMG` for dmg14 and `XDMG` for dmg24. Leave out
  `dragon` and `dragonMundaneItems`. Tags such as `{@item Name|XDMG}` become plain names; `choose.fromItems`, `fromGroup`, `fromGeneric` and nested `table` become `Names`; `fromMatching.rarity` becomes `Rarity`.
- [ ] Step 2: compare every band's coins and every d100 row of the hoards with the printed text (`canonicalText`), and list each difference in the report. Where they differ, the printed average decides (dmg24 prints
  "8d8 × 10,000 (36,000)": the average says × 1,000). 2024 hoard amounts are 1d4−1, 1d3, 1d4 or as printed, and 1d6: check each against the page.
- [ ] Step 3: write the lists into the two canonical files as the `book-ingestion` skill says (owner uid 1654, .NET escaping); the diff has only added lines.
- [ ] Step 4: failing tests. On the real files: both editions have the four bands for both kinds; every table's rows cover 1 to its die without gap or overlap; every `Table` exists; `For(cr)` gives 0-4 for 0.25, 5-10 for 5, 17+ for 30.
  On small files: the loader refuses a gap, an unknown key and an unknown entity; projecting twice leaves one row per table; a re-extraction keeps the list.
- [ ] Step 5: implement, run the tests, build, format the touched files, commit.

### Task 2: Reward rules

**Files:** create `Features/Encounters/Treasure/{EncounterReward,TreasureRules}.cs`; test `DndMcpAICsharpFun.Tests/Encounters/TreasureRulesTests.cs`.

**Produces:**

- `enum RewardKind { None, Individual, Hoard }`
- `sealed record EncounterReward(RewardKind Kind, Coins Coins, IReadOnlyList<RewardValuable> Valuables, IReadOnlyList<RewardItem> Items, string? ForMonsters)` with `static EncounterReward Empty` and `bool IsEmpty`
- `sealed record RewardValuable(string Name, int Worth, int Count)`, `sealed record RewardItem(string Name, bool Known)`
- `TreasureRules.Roll(TreasureBook book, DndVersion edition, RewardKind kind, TreasureTheme? theme, IReadOnlyList<EncounterMonster> monsters, IReadOnlySet<string> giftNames, IRandomSource random) -> RewardRoll` (`sealed record RewardRoll(EncounterReward? Reward, string? Missing)`)
- `TreasureRules.Key(IReadOnlyList<EncounterMonster>) -> string` (what `ForMonsters` holds), `TreasureRules.Split(Coins total, int heroes) -> IReadOnlyList<Coins>`, `TreasureRules.Check(EncounterReward) -> string?`

- [ ] Step 1: failing tests with a fixed `IRandomSource`: goblins roll once times their count, a mixed group rolls per line; a hoard uses the highest CR; a 2014 row with valuables and items; a 2024 item rolls rarity then theme, and with a picked theme only
  that one; +1 weapon rows pick one name evenly; a name outside `giftNames` is `Known: false`; an edition without tables gives `Missing`. `Split`: 101 gp for 2 is 51 and 50, 5 for 3 is 2, 2, 1, every kind sums up again, 0 heroes gives nothing.
  `Check`: no negative number, at most `Coins.Max` of a kind, at most 50 valuables and 50 items, names 1 to 200 characters.
- [ ] Step 2: a test over the real book files and the real gift list writes the unmatched names of both editions into a recorded file (as `FeatureUseRecordingTests` does), so a new gap is seen.
- [ ] Step 3: implement, run, build, format, commit.

### Task 3: Saving and giving

**Files:** modify `Features/Encounters/{SavedEncounter,EncounterLibraryRepository}.cs`, `AppDbContext.cs`, `Domain/CampaignLogEntry.cs`, `Features/Campaigns/CampaignLogTexts.cs`, `Features/Campaigns/Sessions/SessionJournal.cs`,
`Features/Campaigns/Gifts/{HeroGiftRepository,MagicItemGifts}.cs`; create `Features/Encounters/Treasure/RewardGiftRepository.cs`, a migration `EncounterRewards`. Tests: `Campaign/EncounterRewardTests.cs`, `Campaign/RewardGiftTests.cs`, `Persistence/RlsPolicyMatrixTests.cs`.

**Produces:**

- `SavedEncounter.Reward`, `CampaignEncounter.Reward` (`EncounterReward?`, jsonb), `CampaignEncounter.RewardGivenAt` (`DateTime?`); `Reward` on `EncounterDraft` and both views, `RewardGivenAt` on `CampaignEncounterView`
- database functions `app_encounter_reward_set(eid bigint, reward jsonb) RETURNS text` and `app_encounter_reward_take(eid bigint) RETURNS text`: `SECURITY DEFINER`, fixed `search_path`, no rights for PUBLIC; answers `Done`, `NotAllowed`, `Given`. `take` locks the row, refuses while a fight of
  that encounter runs, and sets the time. The update policy stays as it is.
- `EncounterLibraryRepository.SetCampaignRewardAsync(long campaignEncounterId, EncounterReward reward, CancellationToken ct) -> EncounterResult`
- `RewardGiftRepository.ReadAsync(long campaignEncounterId, CancellationToken ct) -> RewardOffer?` (the reward, the active heroes of the encounter's newest ended fight, the proposed split) and `GiveAsync(long campaignEncounterId, IReadOnlyList<HeroShare> shares, CancellationToken ct) -> RewardGiveResult`;
  `sealed record HeroShare(long HeroId, Coins Coins, IReadOnlyList<int> Items)` (positions in the reward's items)
- `CampaignLogKind.Reward`, `JournalKind.Reward` (last in the enum), `sealed record RewardLogPayload(string Encounter, IReadOnlyList<RewardLogHero> Heroes, IReadOnlyList<RewardValuable> Valuables, IReadOnlyList<string> NotGiven)`; `GiftLogPayload` gains `string? Encounter = null`

- [ ] Step 1: failing tests for storing: a save keeps exactly the draft's reward; the copy has it and keeps it when the source changes or goes; an old row reads as null; Owner and Co-DM change the copy's reward, a player, a viewer, an outsider and an archived campaign are refused; a given one is refused.
- [ ] Step 2: failing tests for giving: coins and items arrive and the log has one `Reward` and one `Gift` per item, filed into the open session; an unreadable sheet, a dead hero, a hero in a new fight and a hero of another campaign each undo everything; more coins or the same item twice is refused; two gives at once give once; players and viewers are refused; after "Set to not used" and another fight it is still given; a roleplay gift has no encounter.
- [ ] Step 3: implement. One transaction: advisory lock 7007 of the campaign, `take`, then heroes by id: `HeroStateAccess.LockAsync` with `HeroStateRules.Apply` of `HeroStep.AddCoins`, then `app_hero_give`. Share the inside of `HeroGiftRepository.GiveAsync` instead of copying it. Announce `Encounters`, `Party` and `Log` once.
- [ ] Step 4: run, build, format, commit.

### Task 3b: Secret gifts

**Files:** modify `Domain/{EquipmentLine,CampaignLogEntry}.cs`, `Features/Campaigns/Gifts/{HeroGiftRepository,MagicItemGifts}.cs`, `Features/Encounters/Treasure/RewardGiftRepository.cs`, `CampaignLogRepository.cs`, `SessionJournal.cs`,
`CampaignPermissions.cs`, `HeroRepository.cs`, `HeroJson.cs`, `EquipmentLinesConverter.cs`, `RollService.cs`, `HeroPageModel.cs`, `HeroDetail.razor`; a migration `SecretGifts`. Tests: `Campaign/SecretGiftTests.cs`, `Components/HeroPageModelGiftTests.cs`, `Persistence/RlsPolicyMatrixTests.cs`.

**Produces:** `EquipmentLine.Secret` (`bool`, false when missing in old sheets); `CampaignLogEntry.ForHeroId` (`long?`, only with `Hidden`); `HeroShare` gains `IReadOnlyList<int> SecretItems`; `GiveAsync(heroId, item, bool secret, ct)`;
`HeroGiftRepository.RevealAsync(long heroId, string item, CancellationToken ct) -> GiftResult`; pure `SecretItems.For(CharacterSheet sheet, bool seesSecrets) -> CharacterSheet`.

Places found by a search of the code on 2026-12-25 (file and line in the ledger's report); all of them are in this task:

- `EquipmentLinesConverter` reads and writes the properties by hand: without `Secret` there, every save drops the mark. Do this first. `EquipmentLines.Add` matches on `Secret` too. `HeroJson` checks its type on import.
- `SecretItems.For` is applied in `HeroRepository.GetByCampaignAsync` and `GetVisibleAsync`: it takes out the line, its name in `AttunedItems` and `WornArmor`, and breakdown texts that name it, line by line, so an open line of the same name stays. That covers the
  hero page, weights, attuned count, party cards, `PartyService` and the advisor. Sees secrets: the hero's owner, Owner, Co-DM, admin. A filtered sheet is never saved.
- `app_hero_give` gets the flag, writes the line as an object with `Secret`, and names the saved version like an ordinary save, without the item.
- The log's select policy and both reads (`CampaignLogRepository`, `SessionJournal`) let the owner of `ForHeroId` read that entry. Hidden entries without it stay DM only.
- `RollService`: a roll with a secret weapon is saved and shown as "Weapon attack" or "Weapon damage", without its name.
- `RevealAsync` changes the sheet's mark and the log entry in one transaction. The log's own "Reveal" button does the same for such an entry.

- [ ] Step 1: failing tests: a sheet with a secret line survives saving, a level-up, export and import, and Copy to campaign; a secret item doesn't join an open line of that name, nor the other way round.
- [ ] Step 2: failing tests: Owner, Co-DM, admin, hero's owner, another player, viewer and watcher read hero page, party list, log and journal with an open and a secret item; the version's name and the live message don't tell it; another player's Encounter builder and a roll with a secret weapon don't name it.
- [ ] Step 3: failing tests: revealing by DM and hero's owner opens sheet and log together; another player is refused; in a running fight it is refused like every sheet change; no path saves a filtered sheet.
- [ ] Step 4: implement; the tick box "Only for the DM and this hero" in "Give magic item", with the sentence that armour class and bonuses still show. Run, build, format, commit.

### Task 4: The reward in the Encounter builder

**Files:** create `CompanionUI/Live/RewardEditModel.cs`, `CompanionUI/Components/RewardEditor.razor`; modify `EncounterPanel.razor`, `EncounterSaveBar.razor`, `CompanionUI/Live/EncounterLibraryRules.cs`, `wwwroot/app.css`. Tests: `Live/RewardEditModelTests.cs`, `Components/RewardEditorTests.cs`.

**Produces:** `RewardEditor` with `[Parameter] EncounterReward? Reward`, `DndVersion Edition`, `IReadOnlyList<EncounterMonster> Monsters`, `EventCallback<EncounterReward> RewardChanged`, `bool Locked`.

- [ ] Step 1: failing model tests: a new built encounter gets individual treasure; switching the kind rolls again; an edited reward is not replaced when monsters change, and the model says it is for other monsters; "No reward" stays none; a loaded encounter shows its saved reward and never rolls by itself.
- [ ] Step 2: page tests for what only the page can break: unsaved edits survive a live reload; saving sends the shown reward.
- [ ] Step 3: implement (kind, theme for a 2024 hoard, "Roll again", coins, valuables, items with a picker of the gift list). No page scrollbar at 390 px and 1280 px. Run, build, format, commit.

### Task 5: Giving it on the pages

**Files:** create `CompanionUI/Components/RewardCard.razor`, `CompanionUI/Live/RewardGiveModel.cs`; modify `CampaignEncountersPanel.razor`, `CampaignTable.razor`, `InitiativeTracker.razor` (tells the page which encounter was defeated). Tests: `Live/RewardGiveModelTests.cs`, `Components/RewardCardTests.cs`.

- [ ] Step 1: failing model tests: the proposed split; typed numbers above the reward are refused; an unknown item can't be given until swapped; an item can be marked secret; items without a hero are named before giving; no hero left says so.
- [ ] Step 2: page tests: the card shows after a defeated fight with a reward not given, to Owner and Co-DM only; not for a fight ended without "Defeated"; a refused give shows the hero and keeps the typed numbers; the Encounters tab shows "Reward given".
- [ ] Step 3: implement, run, build, format, commit.

### Task 6: Finish

- [ ] Step 1: README and CLAUDE.md (a short "Encounter rewards" part with its rules), `/lint-md` with 0 errors. `.http` and insomnia only when an endpoint changed.
- [ ] Step 2: one review of the whole change by the most capable model; fix what it finds.
- [ ] Step 3: rebuild the app, "Rebuild rule tables" for both DMGs, live check with new test heroes at desktop and phone width; tell the owner it is live.
- [ ] Step 4: whole suite once, commit, archive.
