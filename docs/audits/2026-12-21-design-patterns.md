# Design-pattern review — 2026-12-21

Roadmap item 9. Reviewed commit: `545469dc92e6645e864f736c4acd7de2ee1428ef`. A read-only pass over `Features/`,
`Infrastructure/`, `CompanionUI/` and `Extensions/`: which patterns the code uses, where features
follow or leave them, and which differences are worth fixing. The item says to refactor only
where it pays off, so the section "What was fixed" lists the small fixes made with this review;
everything else stays here as a reference for when that code is next touched.

Scope: Features/*, Infrastructure/*, CompanionUI/*, Extensions/*. Evidence is from grep and symbol reads; nothing was built or run.
Line numbers are 1-based and were read on 2026-12-21.

Short verdict: the five named patterns exist and are mostly applied well. The weakest spot is the data-source/cache family:
it has been copied rather than shared, and two of its caches are never invalidated. The repository + announce pattern is the
most consistent. The Blazor split is the most uneven.

---

## 1. Patterns found

### P1. Data source + named FusionCache (read-through over the entity store)

Canonical form. A class takes `IEntityRetrievalService` (and sometimes `IDbContextFactory<AppDbContext>`) plus an `IFusionCache`,
and exposes async getters that wrap `cache.GetOrSetAsync(key, factory)`. A missing or empty answer gets a short TTL by setting
`ctx.Options.Duration` inside the factory. It is registered by a per-feature `Add*` method that calls
`AddFusionCache(name).WithDefaultEntryOptions(...)` and builds the class as scoped (the retrieval service is scoped) with the cache
from `IFusionCacheProvider.GetCache(name)`. A hosted warmup pre-loads it. Exemplars:
`Features/Bastions/BastionServiceCollectionExtensions.cs:12-29`, `Features/Bastions/BastionDataSource.cs:27-54`,
`Features/LevelUp/ClassDataSource.cs:28-60`, `Features/LevelUp/ClassDataWarmup.cs`.

| Feature | Follows | Deviation |
| --- | --- | --- |
| Bastions | yes (reference form) | Own cache `bastions`; key has a `:v3` suffix (`BastionDataSource.cs:31`), which means nothing for an in-memory cache. |
| LevelUp (class data, spell info) | yes | One cache `levelup` shared by three sources. Missing TTL 5 min, empty list 30 s (`ClassDataSource.cs:28-29,51`), `SpellInfo.cs:28` has its own 5 min. |
| Equipment | partly | Registered inside `AddLevelUp` (`LevelUpServiceCollectionExtensions.cs:24`), not by its own feature. Empty TTL 30 s hard-coded (`EquipmentCatalog.cs:53`). |
| Dice (WeaponLookup) | partly | Cache `dice` registered in `Extensions/ServiceCollectionExtensions.cs:391-409` with an `if (services.All(...))` idempotence hack, not in `Features/Dice`. Duration set twice (default and per call, `WeaponLookup.cs:95`). |
| CharacterAdvice (EntityOptionProvider) | partly | Own cache `level-up-options`, 1 h, tag-based invalidation (`EntityOptionProvider.cs:22,110`); built with `ActivatorUtilities` (`CharacterAdviceServiceCollectionExtensions.cs:20`). Same listings are cached a second time by ClassDataSource (see I2). |
| Encounters | no | `EntitySearchMonsterSource` (`Features/Encounters/EntitySearchMonsterSource.cs:20`) queries retrieval on every call; no cache, no warmup. |
| Rules, Downtime, Lore, Resolution, BuildCritique | no | Call retrieval or `AppDbContext` directly per request (`CharacterResolutionService.cs:99,376,433,503,581`). Acceptable for one-off lookups; costly for resolution, which reads tables several times per call. |
| Crafting | n/a | No data; pure math. |

### P2. Pure engine over loaded data

Canonical form. A `static` class of pure functions (or a class with no I/O) takes already-loaded facts and returns a plan or
verdict; a thin service loads the data and calls it. Exemplars: `Features/Bastions/BastionEngine.cs:28` (static, data passed in),
`Features/Encounters/EncounterMath.cs:11`, `Features/Crafting/CraftingMath.cs:9`, `Features/Combat/Live/FightRules.cs:9`,
`Features/Dice/RollBonuses.cs:10`, `Features/Dice/AuraRules.cs:19`, `Features/LevelUp/HandEditSync.cs:8`.

| Feature | Follows | Deviation |
| --- | --- | --- |
| Bastions, Encounters (math + assessor), Crafting, Dice, Combat rules | yes | - |
| LevelUp engine | no (by design, but different shape) | `LevelUpEngine` (`Features/LevelUp/LevelUpEngine.cs:15`) is an instance class that awaits `IClassDataSource` inside planning and replay (`:39,311,365,...`). The sheet replay is pure given the data, but a test needs a fake data source. Seams exist (`IClassDataSource`), so test cost is moderate. |
| EncounterGenerator | no | Takes `IEncounterMonsterSource` (`EncounterGenerator.cs:26`); I/O inside the generator. Has a seam. |
| CharacterResolutionService | no | 700 lines mixing queries on `AppDbContext` and the arithmetic (`CharacterResolutionService.cs:32`). No seam; tests need Postgres. |
| Crafting tool | no | The orchestration (validation, edition switch, citation text, result shape) lives in a lambda inside `CompanionToolset.cs:259-350`; there is no `CraftingService`. Only the math is testable on its own. |

### P3. Repository over `IDbContextFactory<AppDbContext>` with announce-after-commit

Canonical form. Singleton class, constructor takes `IDbContextFactory<AppDbContext>`, `TimeProvider`, `CampaignAccess` and an
optional `ILiveAnnouncer? live`. Every method opens `await using var db = await dbf.CreateDbContextAsync()`. Row-level security
refusals (SQLSTATE 42501) become `false`/`null`/`NotFound`. After the commit it calls `live?.CampaignChanged(campaignId, part, id)`.
Lookups needed only for the announcement go through `LiveLookup.BeforeWriteAsync/AfterCommitAsync` so they never fail the save.
Exemplars: `Features/Campaigns/HeroRepository.cs:136-162` (AnnounceParty, AnnounceHeroLeft, CampaignOfHeroAsync),
`Features/Bastions/BastionRepository.cs:26-28`, `Features/Live/LiveLookup.cs`.

| Feature | Follows | Deviation |
| --- | --- | --- |
| Campaign, Hero, Note, Log, Aura, Bastion, Members | yes | Every write path I read announces after commit (Hero, Campaign, Note, Log, Bastion, Members, Combat). Good. |
| Combat | yes | Fight rows are written by the actor in system mode by design. |
| Chat, Eval, PopularBuilds, McpApiKey, Reading position | n/a | Not campaign data; no announce needed. |
| `ct` parameter | inconsistent | New code takes `CancellationToken` (HeroAura, Combat sync, Members); Hero, Campaign, Note, Bastion, Log repositories take none (`HeroRepository.cs:17-362`, `BastionRepository.cs:31-436`). |
| 42501 handling | hand-rolled | 15 sites in 6 repositories, each mapping to a different result (`BastionRepository` 3, `CampaignRepository` 3 plus `GuardedAsync` at `CampaignRepository.cs:402`, `HeroRepository` 3, `NoteRepository` 3, `HeroAuraRepository` 2, `CampaignLogRepository` 1). Some inserts have none: `CombatRepository.cs:236` (AddCombatantAsync), `HeroRepository.cs:103,105,118,120`. |
| Registration | scattered | Most in `Extensions/DatabaseExtensions.cs:22-47`; `BastionRepository` in `BastionServiceCollectionExtensions.cs:16`; reading position in `LibraryExtensions.cs:18`. |
| Duplicate lookup | yes | "pending invitees of a campaign" is written twice: `CampaignRepository.cs:~380` (`PendingInviteesAsync`) and `CampaignMemberService.cs:62-69` (`AnnounceInviteAsync`). |

### P4. Blazor page / component split

Canonical form (as practised by the best-factored pages). A routed page is thin markup that inherits `ViewAwareComponent`
(look-only handling), shows `LookOnlyBar`, embeds `<LiveUpdates>` for open-page refresh, and delegates logic to a plain C# model
behind small interfaces plus static `*Rules` classes under `CompanionUI/Live` or next to the page. Sub-areas are components with
parameters/callbacks. Exemplars: `CompanionUI/Pages/Campaigns/CampaignDetail.razor` + `CampaignDetailModel.cs` (591 lines,
interface-seamed sources, `:17,40`), `CampaignsPageModel.cs`, `Pages/Admin/BooksTabModel.cs`, `UsersTabModel.cs`,
`CompanionUI/Live/*Rules.cs`.

| Page / component | Lines (razor) / `@code` starts at | Follows | Deviation |
| --- | --- | --- | --- |
| CampaignDetail, Campaigns, Admin books/users tabs | 843 / 335 | yes (model class) | CampaignDetail still has 415 lines of `@code` besides the model. |
| HeroDetail | 1564 / `@code` at 692 | no model | 15 injected services (`HeroDetail.razor:15-29`), ~870 lines of `@code`; only `HeroPageRules.cs` is extracted. |
| HeroCreate | 1063 / 326 | no model | 13 injected services (`HeroCreate.razor:12-24`); no `LiveUpdates`. |
| LevelUpWizard (component) | 1016 / 249 | no model | 770 lines of logic in a component; not view-aware itself (errors use `LookOnlyText.For`, `:614,736`). |
| BastionDetail | 932 / 449 | no model | 480 lines of `@code`; `BastionTurnsTab.razor` (446) is a child component, a good split. |
| InitiativeTracker, Review, AdminBooks, Builds, AdminUsers | 644, 618, 605, 545, 511 | no model | Logic in `@code`. |
| Heroes.razor, Bastions.razor (lists) | 111 | yes (thin) | No `LiveUpdates`; they do not follow `Party`/`Bastions` announcements (low value). |
| Render mode | - | mixed | `InteractiveServer` (prerender on) on most user pages; `InteractiveServerRenderMode(prerender: false)` on HeroCreate, Builds, News, Reader and admin pages; `prerender: true` only on `AdminUsers.razor`. Prerender runs a second data load per page. |
| Look-only handling | - | two routes | `ViewAwareComponent` catches unhandled refusals; pages also catch per handler with `LookOnlyText.For`. Both are valid; child components rely on their own catch (`DiceBox.razor:362`, `EncounterPanel.razor:187,225`, `AuraPanel.razor:120-127`). |

### P5. Hand-added JSON + fill-fields (canonical entity data)

Canonical form. `books/canonical/<slug>.json` is the source of truth. The extractor writes prose-derived fields; the 5etools
field-fill (`POST /admin/books/{id}/fill-fields`, `BookAdminService.cs:245`) copies only allow-listed structured fields per entity
type (`Features/Ingestion/FivetoolsIngestion/FieldFillAllowlist.cs`, full map `:12-34`, programmatic subset `:36-55`). Fields that
5etools lacks (for example `hpPerLevel`, Bastion `orderOptions`) are hand-added in the JSON and read by a data source
(`ClassDataSource.cs:82` hpPerLevel, `BastionDataSource.cs:94` orderOptions). Schema overrides are in `Schemas/canonical/*Fields.schema.json`.

| Consumer | Follows | Deviation |
| --- | --- | --- |
| Class / Subclass / Race / Feat / Background / MagicItem fields read by LevelUp | yes | Allow-list entry per field, comment saying who reads it. |
| Bastion facility fields | partly | `BastionFacility` is not in the allow-list (no 5etools source), so every field is hand-added; parsing is defensive and warns once per load (`BastionDataSource.cs:64-69`). Consistent with the pattern but the only consumer that logs bad hand data. |
| `hpPerLevel` | partly | Hand-added, not in the allow-list (correct), but parsing failures are silent (a null just gets a short TTL, `ClassDataSource.cs:87`). |

### P6. Other repeated patterns

1. **Service registration extension per feature** (`Add<Feature>`). Registered in `Features/<F>/<F>ServiceCollectionExtensions.cs` for
   Bastions, LevelUp, CharacterAdvice, Downtime, Lore, Rules, SessionPrep, Npc, Live, Library; in `Extensions/` for Dice, Combat,
   Encounters (`ServiceCollectionExtensions.cs:272`), News, Auth, Eval, Chat, Langfuse, Books and Users admin. Chat pulls five features in
   through `ChatExtensions.cs:23-32`. Mixed, not harmful.
2. **Options classes**: `AddOptions<T>().BindConfiguration(...).ValidateDataAnnotations().ValidateOnStart()`, used by about 15 options
   (`Extensions/ServiceCollectionExtensions.cs:51-62,153-160,228-256,286-303`, `Program.cs:41-48`). A few skip validation
   (`ChatPersonaOptions`, `EmbeddingCacheOptions`, `BookExtractorOptions`, `QueryRouterOptions`, `LangfuseOptions`, `EvalOptions`) and
   section names are sometimes a constant, sometimes a literal. Cosmetic.
3. **Endpoint mapping extension methods**: `Map*Endpoints(this WebApplication)` (`RetrievalEndpoints.cs:11`, `BookPagesEndpoints.cs:14`,
   `EntityRetrievalEndpoints.cs:10`). One outlier: `ViewAsEndpoints.MapViewAsEndpoints(WebApplication app)` is not an extension
   (`ViewAsEndpoints.cs:106`, called as `ViewAsEndpoints.MapViewAsEndpoints(app)` in `AppExtensions.cs:52`). Cosmetic.
4. **MCP tool wrappers**: two mechanisms. The six lookup tools are `[McpServerTool]` methods in `Features/Mcp/DndMcpTools.cs` (637 lines).
   The 14 companion tools are `AIFunctionFactory.Create` lambdas in one 400-line method, `CompanionToolset.CompanionTools`
   (`CompanionToolset.cs:62-426`), re-exposed to MCP through `McpCallerTools.cs:93,151`. Each lambda repeats
   `await ToolEditionAsync(campaigns, uid, campaignId, edition)` (`:33`). Works; the cost is the size of one method.
5. **Rules as pure static classes** (`AuraRules`, `FightRules`, `CampaignPermissions`, `DiceBoxRules`, `PlayerFightPanelRules`,
   `LivePageRules`, `HeroPageRules`): consistent and well tested. No action.
6. **Invalidation via `IBookListInvalidator`** (`Features/Ingestion/Tracking/BookListing.cs:42`): three unrelated implementers
   (`BookListCache`, `LibraryListInvalidator`, `LevelUpOptionsInvalidator`). The name says "list"; the third one clears entity caches.

---

## 2. Ranked inconsistencies worth fixing

| # | What | Where | Why it matters | Size | Pays off? |
| --- | --- | --- | --- | --- | --- |
| 1 | Bastion and dice caches are never invalidated when a book is added, changed or deleted. `LevelUpOptionsInvalidator` clears only `level-up-options` and `levelup`. | `Features/CharacterAdvice/LevelUpOptionsInvalidator.cs:27-31`; caches at `BastionServiceCollectionExtensions.cs:17`, `Extensions/ServiceCollectionExtensions.cs:399` | Bug risk. After re-ingesting the 2024 DMG, Bastion facilities and rules stay stale for 6 h, weapon aliases for 1 h, unless the app restarts. Facilities are the hand-added/fill-fields data this repo edits most. | S (add the two caches to the invalidator, or give each source a `BookJobTracker.Ended` hook) | Yes, do first |
| 2 | The same option listings are built and cached twice: `ClassDataSource` creates its own `new EntityOptionProvider(retrieval)` with no cache (`ClassDataSource.cs:39`) and wraps it in the 6 h `levelup` cache, while CharacterAdvice gets an `EntityOptionProvider` cached for 1 h under `level-up-options` (`CharacterAdviceServiceCollectionExtensions.cs:14-21`). Two TTLs, two invalidation paths, and two `FindExactAsync` implementations (`ClassDataSource.cs:~160`, `EntityOptionProvider.cs:67`). | LevelUp vs CharacterAdvice | Bug risk (the hero creator and the chat advisor can show different lists for up to 6 h) and readability (two code paths to the same data). | M | Yes, after #1 |
| 3 | The "empty or missing answer gets a short TTL" rule is hand-written in about nine places with different numbers (30 s, 5 min, `Min` of both). | `ClassDataSource.cs:60,74,87,99,110,138,153`, `EquipmentCatalog.cs:62`, `SpellInfo.cs:38`, `BastionDataSource.cs:44,52`, `WeaponLookup.cs:93` | Readability and drift: a new source copies whichever variant it saw first. A small helper (`cache.GetOrSetWithShortMissAsync(key, factory, isEmpty, missTtl)`) would also give one place to test. | S-M | Yes, cheap |
| 4 | A new data source needs 4 hand-written steps (cache name constant, `AddFusionCache`, scoped factory with `GetCache`, optional warmup), already copied in 8 places with small differences (`new X(...)` vs `ActivatorUtilities`; registration in `Features/` vs `Extensions/`). Dice/WeaponLookup uses an idempotence hack (`ServiceCollectionExtensions.cs:396`). | `BastionServiceCollectionExtensions`, `LevelUpServiceCollectionExtensions`, `CharacterAdviceServiceCollectionExtensions`, `ServiceCollectionExtensions.cs:391-409`, `NewsExtensions`, `AuthExtensions.cs:167`, `UserAdministrationExtensions.cs:13`, `BookAdministrationExtensions.cs:17` | Readability only; no bug seen. Do it only together with #3. | M | Only bundled with #3; otherwise skip |
| 5 | Structured-table reading (CanonicalId lookup, column/cell mapping into row maps) is written four times. | `BastionDataSource.cs:197-212`, `ClassDataSource.cs:209-225`, `EquipmentCatalog.cs:80-87`, `CharacterResolutionService.cs:99,179-218,286-290,376-595` | Bug risk when the table JSON shape changes (the `:v3` Bastion bump shows it does). LevelUp also depends on a `internal static` of the Resolution feature (`ClassDataSource.cs:209`). | M | Yes, a `StructuredTableReader` in Resolution or Infrastructure |
| 6 | `TitleCase` is copied four times. | `ClassDataSource.cs:190`, `EquipmentCatalog.cs:196`, `SpellInfo.cs:62`, `EntityOptionProvider.cs:92` | Small, but the copies are the kind that diverge (case-insensitive lookups depend on them). | S | Yes, 10-minute job |
| 7 | RLS refusal handling (42501 to false/null/NotFound) is hand-rolled in 15 places, and several inserts have none. | see table in P3; missing at `CombatRepository.cs:236`, `HeroRepository.cs:103-120` | Bug risk: a refused insert surfaces as an exception (page error) instead of a quiet "not allowed". A `Rls.TryWriteAsync(...)` helper would make each repository one line shorter and the missing sites visible. | M | Yes, but only for new/missing sites; do not rewrite working ones |
| 8 | `HeroDetail`, `HeroCreate`, `BastionDetail`, `LevelUpWizard` hold 400-870 lines of logic in `@code` and inject 13-15 services, while CampaignDetail/Campaigns already use a model class. | see P4 table | Test cost (roadmap 44 needs component tests; logic in `@code` is hard to reach) and readability. | L per page | Only HeroDetail (largest, most changed) and only when next touched; a blanket refactor does not pay off |
| 9 | Crafting has no service; the tool lambda holds the rules orchestration and citations. | `CompanionToolset.cs:259-350` | Test cost: result shapes and citation strings can only be tested through the toolset. Also the 14-tool method is 360 lines. | S (move to `CraftingService` returning a record) | Marginal; do it if the toolset is split |
| 10 | `IBookListInvalidator` is used for entity-cache invalidation but named and documented as a list invalidator; three unrelated implementers. | `BookListing.cs:42`, `LevelUpOptionsInvalidator.cs`, `LibraryListInvalidator.cs`, `BookListCache.cs` | Readability; it is also why #1 happened (the Bastion cache had no obvious slot). Rename to `IBookChangeListener` when doing #1. | S | Yes, with #1 |

Not worth fixing (cosmetic): options-binding style, `Map*Endpoints` outlier, `:v3` key suffixes, prerender mix, `ct` parameters on
old repositories (add only when a method is next touched), registration file location, duplicated XML summary at
`NoteRepository.cs:59-60`, empty `Infrastructure/Sqlite` directory (CLAUDE.md says no SQLite; the directory is empty and untracked).

---

## 3. Suspected real bugs

1. **Stale Bastion and weapon caches after a book change** - see ranked item 1. `Features/CharacterAdvice/LevelUpOptionsInvalidator.cs:27-31` clears two caches; `bastions` (6 h) and `dice` (1 h) are never cleared (no `Clear`/`RemoveByTag` for them anywhere in `Features` or `Extensions`).
2. **Cold class cache after every book job.** `LevelUpOptionsInvalidator.Invalidate` empties the whole `levelup` cache (`:30`), but `ClassDataWarmup` only runs at startup, so after a book job the next hero creation or level-up pays the 30 s class lookups the warmup comment describes (`ClassDataWarmup.cs:8-12`).
3. **Orphan hero without a snapshot.** `HeroRepository.CreatePracticeAsync` (`Features/Campaigns/HeroRepository.cs:111-122`) saves the hero, then saves its first snapshot in a second `SaveChangesAsync` with no transaction. A failure in between leaves a hero with no snapshot. The obsolete test-only `CreateAsync` (`:94-109`) has the same shape and is still compiled into the production class.
4. **Any `DbUpdateException` read as "lost the race".** `CombatRepository.StartAsync` (`Features/Combat/CombatRepository.cs:150-164`) returns null for every `DbUpdateException`, so a real database failure (or an RLS refusal) looks like "a fight is already running". Check the unique-index SQLSTATE (23505) instead.
5. **Unprotected insert** at `CombatRepository.cs:236` (`AddCombatantAsync`) and the snapshot inserts above: unlike the other repositories they do not catch the RLS refusal (42501); they rely on the earlier `CanRunAsync` check in C#, so a role change between the check and the write surfaces as an exception.

Not a bug but worth knowing: every announcement I traced is sent after the commit (Bastion `SaveAsync`, `SetCampaignAsync`, Hero, Campaign, Note, Log, Members); no violation of the announce-after-commit rule found.

## What was fixed

Fixed with this review (2026-12-21):

- **Ranked item 1 and bug 1.** A book change now also clears the `bastions` and `dice` caches
  (`a28b0481`).
- **Bug 2.** After a book job the class data is warmed again in the background, so the next hero
  creation does not pay the cold lookups (`a28b0481`, with a follow-up for a stale-data race).
- **Bug 3.** A hero and its first snapshot are saved in one transaction (`d343ffe0`).
- **Bug 4.** Starting a fight reads only a unique violation (23505) as "a fight is already running";
  a row-security refusal stays a quiet refusal and any other database error now surfaces (`a927a9c0`).

Left for when the code is next touched: ranked items 2 to 9 (shared option listings, a short-miss
TTL helper, a data-source registration helper, a shared structured-table reader, one `TitleCase`,
an RLS refusal helper for new write paths, page models for the large hero and Bastion pages, a
crafting service). Bug 5 (inserts without a 42501 catch) is covered by the earlier permission check
in C# and is left as is.
