# Bastions Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or
> superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** 2024 DMG Bastions: book data from 5etools, Bastion records (shared, fun or campaign), a deterministic
planning + turn engine, and Bastions pages with Facilities / Summary / Turns / History.

**Architecture:** `books/canonical/dmg24.json` gains the missing facility data and tables (controller task). A cached
`IBastionDataSource` reads `BastionFacility` entities (entity store, edition 2024) and `StructuredTables`. A pure
`BastionEngine` takes a `BastionState` plus `ContributorFacts` and returns slots, qualification, prices, totals with
`ValueBreakdown`s, open order options, and turn results. `BastionRepository` persists `Bastion` (facilities and Stores
as JSON), `BastionHero` links and `BastionTurn` rows, scoped by `UserId`. Blazor pages call `BastionService` only.

**Tech Stack:** .NET 11, EF Core + Npgsql, Blazor Server, FusionCache, xunit v3 + AwesomeAssertions, Testcontainers.

**Spec:** `openspec/changes/bastions/specs/bastions/spec.md`; design `openspec/changes/bastions/design.md` (owner
decisions and builder-check answers at its end are binding).

## Global Constraints

- Bastions are 2024 only: only `DndVersion.Edition2024` heroes and campaigns link.
- Slots per contributor (from the Special Facility Acquisition table in the data, not code): level 5 → 2, 9 → 4,
  13 → 5, 17 → 6; below 5 → 0.
- Basic prices (from the data): add Cramped 500 GP / 20 days, Roomy 1,000 / 45, Vast 3,000 / 125; enlarge
  Cramped→Roomy 500 / 25, Roomy→Vast 2,000 / 80. The first two basic facilities (one Cramped, one Roomy) are free.
- Focus from class: Sorcerer, Warlock, Wizard → arcane; Cleric, Paladin → holy; Druid, Ranger → druid; Artificer →
  tool. Expertise = a feature named "Expertise: <skill>". Fighting Style / Unarmored Defense = a feature whose name
  starts with "Fighting Style" or equals "Unarmored Defense".
- Turn length default 7 days, stored per Bastion.
- No rules tables in code; no language model; no HTTP endpoints (so `.http` files don't change).
- Facilities that stop qualifying are kept and flagged (`Unqualified` with reason), never auto-deleted.
- Ownership: every read/write scoped by `UserId`; another user's id behaves as not found.
- UI: hero-page look (breadcrumbs, `.hero-toolbar` above tabs, `.sheet-columns`, `InfoTip` on computed numbers,
  shared chip style); window never scrolls; 820px phone breakpoint; theme tokens only.
- Subagents: Serena for code edits, `replace_content` LITERAL mode, check `git diff` per file before committing; never
  `git stash`; never touch `Config/*`, `.env`, `.vscode/*`, `.claude/*`, `books/canonical/*`; stage by name; no
  container rebuild; no subagents.
- Tests: `dotnet test --project DndMcpAICsharpFun.Tests --filter-class "*X*"`; persistence tests need Docker; pass
  `TestContext.Current.CancellationToken`.

## Review Focus

1. A linked hero levels down or is unlinked: its facilities are flagged / removed with confirm, the turn log is
   unchanged. Tests in Task 4 (flag) and Task 2 (unlink keeps turns).
2. Two contributors pick the same special facility: refused with "Already in this Bastion". Test in Task 4.
3. A typed event roll outside 1–100 or a non-number: refused, nothing saved. Test in Task 7.
4. Turns requested when the campaign is unticked or the Bastion has no campaign: refused by the service, not only
   hidden. Test in Task 7.
5. Linking a hero from another campaign, a 2014 hero, or another user's hero: refused. Test in Task 2.

---

### Task 1: Book data (controller, not a subagent)

- [ ] Script in the scratchpad reading `5etools/bastions.json` (XDMG only) and `5etools/book/book-xdmg.json`:
  - add the 6 basic facilities as `BastionFacility` entities (id `dmg24.bastionfacility.<slug>`, page, entries,
    `canonicalText`), mark `_handAddedFields`;
  - add to every XDMG facility, only if missing: `facilityType`, `prerequisite` (5etools shape), `space` (list),
    `orderOptions` = list of `{order, option, minLevel?, costGp?, days?, text}` parsed from the "X Options" entry
    lists (option name from the item's `entry` before the first ".");
  - add `tables`: "Basic Facility Costs", "Basic Facility Enlarging", "Special Facility Acquisition",
    "Magic Item Crafting" (rarity, GP, days), "Bastion Events" (d100 range → event name, text).
- [ ] Diff-check (only additions), copy into the app container, commit, `ingest-entities` book 20 and wait for
  `Completed IngestEntities for book 20`.

### Task 2: Records, campaign flag, migration, repository

**Files:** Create `Domain/Bastion.cs`, `Features/Bastions/BastionRepository.cs`, migration `AddBastions`;
modify `Domain/Campaign.cs`, `Infrastructure/Persistence/AppDbContext.cs`; tests `DndMcpAICsharpFun.Tests/Bastions/BastionRepositoryTests.cs`.

**Interfaces — Produces:**
- `Bastion { long Id; long UserId; string Name; long? CampaignId; int FunLevel; FocusTicks FunTicks; int TurnDays = 7;
  int Day; BastionLayout Layout (JSON); List<StoreItem> Stores (JSON); int StoreGold; DateTime CreatedAt }`
- `BastionLayout { List<SpecialPick> Special; List<BasicPick> Basic }`;
  `SpecialPick(string Facility, long? HeroId, string Space)`; `BasicPick(string Facility, string Space, bool Free)`;
  `StoreItem(string Name, int Quantity)`; `FocusTicks(bool Arcane, bool Holy, bool Druid, bool Tool, bool Any,
  bool Expertise, bool FightingStyle)`.
- `BastionHero(long BastionId, long HeroId)`; `BastionTurn { long Id; long BastionId; int Number; int Day;
  BastionTurnRecord Record (JSON); DateTime CreatedAt }`.
- `Campaign.UsesBastions` (bool, default false).
- `BastionRepository`: `CreateAsync(userId, name)`, `ListAsync(userId)`, `GetAsync(id, userId)`,
  `SaveAsync(Bastion, userId)`, `DeleteAsync(id, userId)`, `LinkHeroAsync(id, heroId, userId) → LinkResult`,
  `UnlinkHeroAsync(id, heroId, userId)` (removes that hero's `SpecialPick`s, keeps turns),
  `SetCampaignAsync(id, campaignId?, userId) → LinkResult`, `AddTurnAsync(id, BastionTurn, userId)`,
  `ListTurnsAsync(id, userId)`, `ListForHeroAsync(heroId, userId)`, `ListForCampaignAsync(campaignId, userId)`.
- `LinkResult` enum: `Ok, NotFound, WrongEdition, OtherCampaign`.

- [ ] Tests first: create/list/get scoped by user; link refuses 2014 hero (`WrongEdition`), another user's hero
  (`NotFound`), a hero of another campaign when the Bastion has a campaign (`OtherCampaign`); unlink removes only that
  hero's picks and keeps turns; deleting a hero or campaign leaves the Bastion (links dropped / campaign null).
- [ ] Implement, migration, run tests, commit.

### Task 3: Bastion data source

**Files:** Create `Features/Bastions/IBastionDataSource.cs`, `BastionDataSource.cs`; tests `BastionDataSourceTests.cs`.

**Produces:** `IBastionDataSource`: `GetFacilitiesAsync(ct) → IReadOnlyList<FacilityData>`,
`GetRulesAsync(ct) → BastionRules`. `FacilityData(string Name, string Type /*basic|special*/, int Level,
IReadOnlyList<Prerequisite> Prerequisites, IReadOnlyList<string> Spaces, int Hirelings, IReadOnlyList<string> Orders,
IReadOnlyList<OrderOption> Options, string Text, string Source, int Page)`; `Prerequisite(string Kind /*focus|expertise|fightingStyle|other*/, IReadOnlyList<string> Values, string Label)`;
`OrderOption(string Order, string Name, int? MinLevel, int? CostGp, int? Days, string Text)`;
`BastionRules(slots by level, add/enlarge prices, crafting by rarity, events d100 rows)`.
Cache key `bastion:facilities:2024` / `bastion:rules:2024`, 6 h; empty result kept 30 s (as `ClassDataSource`).

- [ ] Tests with a fake `IEntityRetrievalService` and seeded `StructuredTables`: parses prerequisite kinds; missing
  table → empty rules not exception; second call hits the cache.
- [ ] Implement, register in DI, warm on startup with the class-data warm-up, commit.

### Task 4: Planning engine

**Files:** Create `Features/Bastions/BastionEngine.cs`, `ContributorFacts.cs`; tests `BastionEngineTests.cs`.

**Produces:** `ContributorFacts(long? HeroId, string Label, int Level, IReadOnlySet<string> Foci, bool Expertise,
bool FightingStyle)`; `ContributorFacts.FromSheet(long heroId, string name, CharacterSheet sheet)`;
`ContributorFacts.FromTicks(int level, FocusTicks ticks)`.
`BastionEngine.Plan(BastionLayout, IReadOnlyList<ContributorFacts>, IReadOnlyList<FacilityData>, BastionRules) →
BastionPlan(IReadOnlyList<ContributorSlots> Slots, IReadOnlyList<FacilityOption> Options /* per contributor, with
Qualifies + Reason */, IReadOnlyList<PickStatus> Picks /* Unqualified flags */, int TotalGp, int TotalDays,
ValueBreakdown GpBreakdown, ValueBreakdown DaysBreakdown)`; `BastionEngine.CanAdd(...) → string? error`.

- [ ] Tests: slots 2/4/5/6 at 5/9/13/17 and 0 at 4; Fighter without focus → Arcane Study reason text; Wizard
  qualifies; expertise and Fighting Style prerequisites; same facility twice → "Already in this Bastion"; hero now
  level 5 with 4 picks → 2 flagged; two free basics cost 0; Roomy Storage added → +1,000 GP / +45 days; enlarge
  Cramped→Roomy → +500 / +25; breakdown text lists each paid item.
- [ ] Implement, commit.

### Task 5: Bastions pages (planning)

**Files:** Create `CompanionUI/Pages/Bastions/Bastions.razor` (`/bastions`), `BastionDetail.razor`
(`/bastions/{id}`, `?edit=True` like heroes), `Features/Bastions/BastionService.cs`; modify sidebar
(`MainLayout.razor`), `wwwroot/app.css`.

- [ ] List page: own Bastions (name, heroes, campaign, special n/total), "New Bastion" (name → fun mode level 5).
- [ ] Detail: breadcrumbs `Bastions › <name>`; toolbar (Edit, Delete with confirm); tabs Facilities | Summary |
  History (Turns added in Task 8).
  - Facilities: contributors row (linked heroes with "n / m special", "+ link hero", unlink with confirm; fun mode
    shows level 5–20 and focus ticks); special picks per contributor with a dropdown of options (greyed + reason);
    basic picks (choose the two free ones, add/enlarge with price), chips with ×.
  - Summary: per facility space, hirelings, orders, book text; totals with `InfoTip`.
  - History: plan changes (snapshot of layout per save, like hero history).
- [ ] bUnit/service tests for the service methods (link, add, remove, save); commit.

### Task 6: Campaign tick box and links

- [ ] Campaign edit gets "This campaign uses Bastions" (2024 campaigns only); campaign page lists its Bastions when
  ticked; hero page shows "Bastion: <name> →" links. Bastion detail lets you set/clear the campaign (own 2024
  campaigns). Tests on the service; commit.

### Task 7: Turn engine

**Files:** Create `Features/Bastions/BastionTurns.cs`; tests `BastionTurnTests.cs`.

**Produces:** `BastionTurnRequest(IReadOnlyList<FacilityOrder> Orders /*facility, order, option, typedGp?*/,
bool Maintain, int? EventRoll)`; `BastionTurnRecord(int Number, int Day, IReadOnlyList<OrderResult> Orders,
EventResult? Event, int GoldIn, int GoldOut, IReadOnlyList<StoreItem> Produced)`;
`BastionTurns.Resolve(Bastion, BastionPlan, BastionTurnRequest, BastionRules, IReadOnlyList<FacilityData>,
Func<int,int> roll) → (BastionTurnRecord? Record, string? Error)`; busy facilities tracked in `Layout.Special[i].BusyUntilDay`.

- [ ] Tests: order on a busy facility refused; option above contributor level refused; craft of an Uncommon item →
  200 GP out and 10 days (from the crafting table) with product in Stores when done; Maintain with roll 47 → that
  row's event; roll 0/101/"x" refused; Turns refused when no campaign or campaign unticked; day advances by
  `TurnDays`.
- [ ] Implement, commit.

### Task 8: Turns tab and Stores

- [ ] Turns tab (only when campaign ticked): "Take a Bastion turn" form (per facility order + option dropdowns, typed
  GP where the book has none, or Maintain + roll / type roll), turn log list, Stores card (items with quantity, gold,
  "Give to hero ▾" moving one item into the hero's Equipment via a new snapshot). Service tests for give-to-hero;
  commit.

### Task 9: Verification

- [ ] Full suite green; rebuild container; browser check at 1280 and 390 px: fun Bastion, link Level Tester,
  qualification reasons, prices, campaign tick, one craft turn, one Maintain turn, give to hero; window never scrolls.
