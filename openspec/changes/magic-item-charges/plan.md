# Magic Item Charges Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: superpowers:subagent-driven-development, task by task. Steps use checkbox (`- [ ]`) syntax.

**Goal:** The app counts the charges of a hero's magic items and gives them back at a long rest.

**Architecture:** Book list `itemCharges` to a rule table; pure `ItemChargeRules`; spent charges on `HeroStates`; one trigger keeps
them in step with the sheet.

**Spec:** `design.md` and `specs/` beside this file. They decide when this plan is unclear.

## Order

Task 1, then 2 and 3 at the same time, then 4 and 5 at the same time, then 6. Tasks 1, 3 and 5 add migrations, so they never
run at the same time. **Task 2 runs in the main folder** (`books/` is encrypted in a copy); 3, 4 and 5 may run in copies.

## Global Constraints

- Serena for every tracked code file; read `git diff` of each file before a commit.
- Failing test first. Only the tests of what changed (`--filter-class "*Name*"`); the whole suite runs once, in Task 6.
- Database tests: `[Collection("postgres")]`, `PostgresFixture`, as `dnd_app`.
- No item name or number in code. Never log an item name. Enums, no magic strings. Warnings are errors. No `git stash`,
  no `git add -A`. Never read `Config/appsettings.Production.json` or `.env`.
- Commits on `main` with the session's attribution line. No push.

## Review Focus

- A used secret item is revealed while an open one of the same name exists: both keep their charges (Task 3).
- A third player opens the hero, the party rest card, the log and an export: no trace of a secret item (Tasks 3, 4).
- Two of one name, one destroyed, the quantity lowered to 1: the good one stays (Task 3).
- Two spends of the last charge at once: one d20, the other is refused (Task 3).

---

### Task 1: Book format, table and source

**Files:** create `Domain/Entities/CanonicalItemCharge.cs`, `Features/Resolution/ItemChargeSource.cs`, migration `ItemCharges`;
modify `Domain/Entities/CanonicalJsonFile.cs`, `Features/Entities/CanonicalJsonLoader.cs`,
`Features/Ingestion/EntityExtraction/CanonicalJson.cs`, `Features/Ingestion/Programmatic/ProgrammaticExtractionRunner.cs`,
`Features/Resolution/StructuredFactProjector.cs`, `Infrastructure/Persistence/AppDbContext.cs`, the counts in
`Features/Admin/Books/` and `BooksAdminEndpoints.cs` (also `DndMcpAICsharpFun.http` and the Insomnia file), and the schema
generator's output if it covers the list. Follow `FeatureUses` and `ItemWeights` for each.

**Produces:**

- `enum ChargeTime { Dawn }`, `enum ChargeOutcome { Destroyed, LosesMagic, Changes, Regains }`
- `record ChargeResult(ChargeOutcome Result, int? On = null, string? Regain = null)`
- `record LastCharge(int? Die, IReadOnlyList<ChargeResult> Outcomes)`
- `record CanonicalItemCharge(string EntityId, int Charges, IReadOnlyList<string> Sentences, string? Regain = null, ChargeTime? When = null, LastCharge? LastCharge = null)`
- `CanonicalJsonFile.ItemCharges` (empty when absent, not written when empty)
- `record ItemCharge(string Name, int Max, string? Regain, LastCharge? LastCharge, IReadOnlyList<string> Sentences, bool NeedsAttunement)`
- `sealed class ItemChargeBook { ItemCharge? Find(string name, DndVersion edition); }` (same edition first, else the other)
- `interface IItemChargeSource { Task<ItemChargeBook> GetAsync(CancellationToken ct); }`, cached like `ItemWeightSource`

- [ ] **Tests:** the loader refuses (one table) an unknown entity, the same entity twice, `charges` below 1, `regain` that is not
      dice, `all` or a number, `regain` without `when`, no sentence, an outcome `on` without `die` or `Regains` without dice. The
      book picks the edition and falls back. A projection replaces a book's rows. Extraction keeps the list.
- [ ] Commit `feat(charges): the books' item charges as a rule table`.

### Task 2: The book data (main folder)

**Files:** `books/canonical/{bgg,dmg14,dmg24,egw,erlw,ftd,ggr,scc,tce,xge}.json`; create
`DndMcpAICsharpFun.Tests/Resolution/ItemChargeBookTests.cs` (model: `ItemWeightBookTests`).

The draft is `/tmp/claude-1000/s/295157919590/scratchpad/drafts/item-charges.json`: 160 entries by book and 9 left out with
reasons. If it is gone, make it again from the entries' text; every sentence is quoted word for word. `name` in the draft is
for reading only and is not written. Insert with a script that changes only the new list; check `git diff --stat`.

- [ ] Read every entry of the draft against its item's text before writing it, the last-charge rules above all.
- [ ] **Tests:** every sentence stands in its entity's `fields.entries`; every `Charges`, `Regain` and outcome number appears in
      one of its sentences; the files load.
- [ ] Commit `fix(books): charges of magic items`.

### Task 3: State, rules and the trigger

**Files:** create `Domain/ItemCharges.cs`, `Features/Campaigns/State/ItemChargeRules.cs`, migration `HeroItemCharges`; modify
`Domain/HeroState.cs`, `AppDbContext.cs`, `State/{HeroStep,HeroStateRules,HeroStateAccess,HeroStateRepository,FeatureUseRules}.cs`,
`Features/Campaigns/{HeroRepository,HeroJson}.cs`, `Features/Campaigns/Rests/RestRepository.cs` (only the books and the
seen sheet), DI. Tests `Campaign/{ItemChargeRulesTests,ItemChargeStateTests}.cs`.

**Produces:**

- `record CopyCharges(int Spent = 0, bool Gone = false)`
- `record ItemChargeState(string Name, bool Secret, List<CopyCharges> Copies)`; `HeroState.ItemCharges` (`List<ItemChargeState>`,
  jsonb, default `[]`); copied by `HeroStateRules.Copy`, `HeroStateAccess.SaveAsync` and `HeroRepository`'s given state
- `record ItemCounter(string Name, bool Secret, int Copy, int Max, int Left, bool Gone, bool NotAttuned, string? Regain)`
- `HeroNow.Items` (`IReadOnlyList<ItemCounter>`); `HeroBooks` gets `ItemChargeBook? Items = null`
- `ItemChargeRules.Read(CharacterSheet, HeroState, HeroBooks) : IReadOnlyList<ItemCounter>`
- `HeroStep.SpendCharge(string Name, bool Secret, int Copy, int Amount = 1, int Face = 0, int Regained = 0)` and
  `HeroStep.RestoreCharge(string Name, bool Secret, int Copy, int Amount = 1)`; neither waits for a fight. `Face` and `Regained`
  are the server's: the repository replaces what a caller puts there
- `record ChargeRoll(int Face, ChargeOutcome? Outcome, int Regained, string Sentence)`; `HeroStepResult.Charge`
- `HeroInfo.SeesSecrets` and `HeroInfo.Seen` (`SecretItems.For(Sheet, SeesSecrets)`): what is returned is built from `Seen`,
  what is saved from `Sheet`
- the trigger of design D4 (it may use `app_equipment_line`)

- [ ] **Tests:** rules: two copies, more than left, plus above the maximum, each outcome including 20 and no die, a gone copy,
      spent above a smaller maximum of another edition. Database: the trigger (quantity down with a destroyed copy, removed and
      added, reveal with an open one, unreadable sheet, `app_hero_give`); a fight; who may; two spends at once; another player
      reads no secret counter from `ReadAsync`, a dead hero's step or `Hero.State`; export for them; copy starts full.
- [ ] Commit `feat(charges): count the charges of a hero's items`.

### Task 4: Rests

**Files:** `Features/Campaigns/Rests/{RestRules,RestReads,RestRepository,RestLog}.cs`; tests `RestRulesTests`, `RestRepositoryTests`,
`RestLogTextTests`.

**Produces:**

- `record ItemBack(string Name, bool Secret, int Copy, int? Back, string Regain)`; `RestGains.Items`
- `RestRules.Long(..., LongRestOptions options, Func<string, int>? roll = null)`: `roll` gets the dice text; without it a dice
  amount has `Back` null and is not applied
- `RestLine.Charges` (charges given back to open items, 0 by default), worded "3 item charges"

- [ ] **Tests:** dice, all, a number, never and destroyed, capped at the maximum; preview rolls nothing; a short rest gives nothing;
      the party rest; only a secret item recharges and the entry says nothing; another player's preview has no secret item.
- [ ] Commit `feat(charges): a long rest gives item charges back`.

### Task 5: Hand-over

**Files:** migration `HandOverCharges` (drop the 8-argument `app_hero_hand_over_item`, create it with `copies integer[]`; `Down`
restores the old one, so keep the body in one place used by both), `Features/Campaigns/Gifts/HeroHandOverRepository.cs`; tests
`HandOverFunctionTests`, `HeroHandOverRepositoryTests`.

**Produces:** `GiveItemAsync(long giver, long taker, long seen, EquipmentLine line, int quantity, CancellationToken ct, IReadOnlyList<int>? copies = null)`;
design D5.

- [ ] **Tests:** a used copy arrives used; one of two by position; a secret copy stays apart from open ones; wrong positions are
      `Changed`; an `Attuned` refusal leaves both states as they were; a destroyed copy stays destroyed.
- [ ] Commit `feat(charges): charges go with a given item`.

### Task 6: Pages and finish

**Files:** create `CompanionUI/Components/ItemCharges.razor`; modify `HeroNowPanel.razor`, `TableHeroPanel.razor`,
`HeroNowModel.cs`, `RestPanel.razor`, `PartyRestCard.razor` if it lists gains, `HeroPageModel.Gifts.cs` and the give form,
`README.md`, `CLAUDE.md`; tests on the model and one component test per thing only a page can break.

**Produces:** `HeroNowModel.SpendChargeAsync(ItemCounter)`, `RestoreChargeAsync(ItemCounter)`, `string? ChargeNotice`. Buttons
through `UiAction`, only for who may change the hero, not on the hero page during a fight.

- [ ] **Tests:** the d20's sentence is shown and stays after a live reload; a viewer has no buttons; the give form asks which copy
      only when they differ and only when not all are given.
- [ ] One look at the changed pages with a DM and a player; no measuring.
- [ ] "Rebuild rule tables", `/lint-md`, the whole suite once, commit, archive.
