# Aura of Protection and Dueling in the dice box: Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or
> superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Aura of Protection and Dueling add their real bonus in the dice box instead of "bonus unknown" (or a silently
missing aura bonus for allies).

**Architecture:** Pure rules in `Features/Dice` (`RollBonuses` + a new `AuraRules`) take the aura and the Dueling
choice as inputs. Aura state is a new RLS-guarded table read and written by a small repository that announces
`CampaignPart.Party`; `RollService` feeds both into the rules. The Game table shows the aura switches; the dice box
asks "One weapon in hand".

**Tech Stack:** .NET 11, EF Core + Npgsql (Postgres RLS), Blazor Server, xunit + AwesomeAssertions, Testcontainers.

**Spec:** `openspec/changes/table-aura-and-dueling/` — `proposal.md`, `design.md`, `specs/table-dice-box/spec.md`.

## Global Constraints

- Never guess a bonus: when an input the rule needs cannot be read, the roll is "bonus unknown" (`RollBonus.Value` null).
- Aura part label: `Aura (<paladin name>)`; Dueling part label: `Dueling`, +2. Aura bonus = the paladin's CHA modifier;
  several covering paladins → only the highest counts.
- Aura defaults: a paladin's `AuraOn` = true, everyone's `InAura` = false; a missing row means the defaults.
- Who may change aura state: campaign roles `Owner` and `CoDm` any hero of the campaign; `Player` only a hero they own
  that is in that campaign; `Viewer` never; archived campaigns never. Enforced by RLS; the page only hides switches.
- A paladin = a hero whose sheet has a feature whose name starts with `Aura of Protection` (existing rule). Range label
  `10 ft`, `30 ft` at paladin level 18+.
- Dueling is asked only for damage of a melee weapon that is not two-handed, for a hero with the `Dueling` feature;
  default ticked, remembered per hero in the picker state (memory only).
- Two-handed = 5etools weapon property code `2H`.
- No magic strings in logic: roles and parts are the existing enums; new names are constants.
- Every write announces after commit (`ILiveAnnouncer.CampaignChanged(campaignId, CampaignPart.Party, heroId)`); a
  page reloads only from the live callback and never replaces unsaved input.
- C# reads/edits through Serena. Warnings are errors. No HTTP endpoint changes (`.http`/Insomnia untouched).
- Database tests run as `dnd_app` against Testcontainers Postgres (Docker must run).

## Review Focus

1. A hero moved out of the campaign keeps an old aura row: reads must match the hero's current campaign (Task 2 test
   `Old_campaign_row_is_ignored_after_the_hero_moves`).
2. The aura data cannot be read when a save is rolled (database error): the save is "bonus unknown", the roll still
   happens (Task 3 test `Aura_data_unreadable_makes_save_unknown`).
3. A player sets another player's hero: refused by RLS, nothing saved, no announce (Task 2 test).
4. Look-only viewing session: the switch write fails as a refusal, not a crash (Task 2 test
   `Read_only_session_refuses_the_change`).
5. Dueling flag sent for a two-handed or ranged weapon (a crafted request): ignored, no +2 (Task 1 test
   `Dueling_flag_is_ignored_for_two_handed_and_ranged`).

---

### Task 1: Pure rules — two-handed weapons, Dueling, aura

**Files:**
- Modify: `Features/Dice/RollPurpose.cs` (`WeaponInfo`), `Features/Dice/WeaponLookup.cs` (set `TwoHanded` from code `2H`)
- Modify: `Features/Dice/RollBonuses.cs`
- Create: `Features/Dice/AuraRules.cs`
- Test: `DndMcpAICsharpFun.Tests/Dice/RollBonusesTests.cs` (add), `DndMcpAICsharpFun.Tests/Dice/AuraRulesTests.cs`,
  the existing `WeaponLookup` tests (add one)

**Interfaces:**
- Produces:
  - `WeaponInfo(string Name, string Category, string DamageDice, bool Finesse, bool Ranged, int MagicBonus = 0, bool TwoHanded = false)`
  - `public sealed record AuraSource(string PaladinName, int? ChaMod)` — null `ChaMod` = paladin sheet unreadable.
  - `RollBonuses.For(CharacterSheet sheet, DndVersion edition, RollPurpose purpose, WeaponInfo? weapon,
    IReadOnlyList<ItemBonus>? items = null, AuraSource? aura = null, bool? oneWeaponInHand = null)`
  - `RollBonuses.AsksDueling(CharacterSheet sheet, WeaponInfo? weapon) -> bool` (hero has Dueling, weapon melee and not two-handed)
  - `public sealed record AuraMember(long HeroId, string Name, CharacterSheet? Sheet)` and
    `public sealed record AuraState(bool InAura, bool AuraOn)` with `AuraState.Default` = (false, true)
  - `AuraRules.HasAura(CharacterSheet sheet) -> bool`, `AuraRules.RangeLabel(CharacterSheet sheet) -> string`
  - `AuraRules.Covering(long heroId, IReadOnlyList<AuraMember> party, IReadOnlyDictionary<long, AuraState> states) -> AuraSource?`
    — among paladins P in `party` (P.Sheet not null and `HasAura(P.Sheet)`; a hero with no sheet has no aura switch on
    the table, so it is not a paladin) whose state is AuraOn and who cover the hero (P itself, or the hero's state
    InAura), the one with the highest CHA mod; none → null. Missing states → `AuraState.Default`.

- [ ] **Step 1: Write failing tests**
  - `AuraRulesTests`: `Ally_in_aura_gets_paladin_cha` (CHA 16 paladin on, fighter InAura → `AuraSource("<pal>", 3)`);
    `Ally_outside_aura_gets_none`; `Paladin_covers_self_when_on`; `Paladin_with_aura_off_covers_nobody`;
    `Two_paladins_take_highest` (+2 and +4 → 4); `Hero_without_sheet_is_not_a_paladin`;
    `Range_label_is_30_ft_from_level_18`.
  - `RollBonusesTests`: `Save_adds_aura_part` (part text `Aura (<pal>)`, value +3);
    `Paladin_save_is_known_without_aura_input` (no longer Unknown); `Save_with_unreadable_aura_is_unknown`;
    `Dueling_ticked_adds_two` (STR 16 Longsword damage → value 5, parts include `+2 Dueling`);
    `Dueling_unticked_adds_nothing_and_is_known`; `Dueling_flag_is_ignored_for_two_handed_and_ranged`;
    `AsksDueling_only_for_one_handed_melee`.
  - `WeaponLookup`: a weapon with property `2H|XPHB` reads `TwoHanded == true`.
- [ ] **Step 2: Run** `dotnet test DndMcpAICsharpFun.Tests --filter "FullyQualifiedName~Dice"` — expect the new tests to fail (compile errors count).
- [ ] **Step 3: Implement.** Remove `UncountedSaveFeatures` and the Dueling → Unknown branch; `SaveBonus` adds the aura
  part after proficiency when `aura` is given (`ChaMod` null → Unknown); `WeaponDamage` adds `+2 Dueling` only when
  `AsksDueling(sheet, weapon)` and `oneWeaponInHand == true`. Keep the class pure (no I/O).
- [ ] **Step 4: Run** the same filter — all pass.
- [ ] **Step 5: Commit** `feat(dice): Dueling and Aura of Protection count as rule inputs`

### Task 2: Aura state table, RLS and repository

**Files:**
- Create: `Domain/HeroAuraState.cs` (entity), `Features/Campaigns/HeroAuraRepository.cs`
- Modify: `Infrastructure/Persistence/AppDbContext.cs` (DbSet + mapping), registration where `HeroRepository` is registered
- Create: migration `AddHeroAuraStates` (`dotnet ef migrations add AddHeroAuraStates`), SQL in it for RLS following
  `Migrations/20261214220833_CampaignRowSecurity.cs` (Policies helper style, `{Sys}` system bypass, FORCE RLS, grants to
  the app role like the other tables)
- Test: `DndMcpAICsharpFun.Tests/Campaigns/HeroAuraRepositoryTests.cs` (Testcontainers, as `dnd_app`)

**Interfaces:**
- Consumes: `AuraState` (Task 1).
- Produces:
  - Entity `HeroAuraState { long HeroId (PK); long CampaignId; bool InAura; bool AuraOn; }`, FK HeroId → Heroes cascade
    delete, FK CampaignId → Campaigns cascade delete.
  - `HeroAuraRepository.ForCampaignAsync(long campaignId, CancellationToken ct) -> Task<IReadOnlyDictionary<long, AuraState>>`
    — only rows whose hero's current `CampaignId` equals `campaignId`.
  - `HeroAuraRepository.SetAsync(long campaignId, long heroId, bool? inAura, bool? auraOn, CancellationToken ct) -> Task<bool>`
    — upsert; null = leave as is (new row takes the default); false when refused (RLS / not in campaign / read-only
    session, i.e. `LookOnlyException`); announces `CampaignPart.Party` with the hero id only after a successful commit.
  - SQL function `app_aura_writable(hid bigint, cid bigint) boolean`: `NOT app_campaign_archived(cid) AND (app_campaign_role(cid)
    IN ('Owner','CoDm') OR (app_campaign_role(cid) = 'Player' AND EXISTS (hero hid with UserId = app_user_id() AND CampaignId = cid)))`;
    select policy: `{Sys} OR app_campaign_role("CampaignId") IS NOT NULL`; insert/update/delete: `{Sys} OR app_aura_writable("HeroId","CampaignId")`
    and the row's hero must be in `CampaignId`.

- [ ] **Step 1: Write failing tests:** `Dm_sets_any_hero`; `CoDm_sets_any_hero`; `Player_sets_own_hero`;
  `Player_cannot_set_other_hero` (false, row absent, no announce); `Viewer_cannot_set`; `Archived_campaign_refuses`;
  `Read_only_session_refuses_the_change`; `Members_read_states`; `Missing_row_reads_as_absent` (caller applies
  `AuraState.Default`); `Old_campaign_row_is_ignored_after_the_hero_moves`; `Announces_party_after_commit`.
- [ ] **Step 2: Run** `dotnet test DndMcpAICsharpFun.Tests --filter "FullyQualifiedName~HeroAuraRepository"` — fail.
- [ ] **Step 3: Implement** entity, mapping, migration (+ RLS SQL and its `Down`), repository (use
  `IDbContextFactory<AppDbContext>` like `HeroRepository`; current user comes from `DbSessionContext` as elsewhere).
- [ ] **Step 4: Run** the filter, then the RLS guard tests (`--filter "FullyQualifiedName~RowSecurity|FullyQualifiedName~DbRole"`) — pass.
- [ ] **Step 5: Commit** `feat(campaigns): aura state per hero with row security`

### Task 3: RollService uses aura state and the Dueling choice

**Files:**
- Modify: `Features/Dice/RollService.cs` (`RollRequest`, `PreparePlayerAsync`, `BonusAsync`)
- Test: `DndMcpAICsharpFun.Tests/Dice/RollServiceTests.cs` (add)

**Interfaces:**
- Consumes: Task 1 `RollBonuses.For(..., aura, oneWeaponInHand)`, `AuraRules.Covering`; Task 2 `HeroAuraRepository.ForCampaignAsync`.
- Produces: `RollRequest(IReadOnlyDictionary<int,int> Counts, RollMode Mode, RollPurpose Purpose, long? HeroId, bool? OneWeaponInHand = null)`.

- [ ] **Step 1: Failing tests:** `Save_of_hero_in_aura_adds_paladin_cha` (party read as the roller: paladin of another
  player, states from the repository); `Save_outside_aura_has_no_aura_part`; `Dueling_choice_reaches_the_bonus`;
  `Aura_data_unreadable_makes_save_unknown` (repository throws → `Bonus` null, roll still made).
- [ ] **Step 2: Run** `--filter "FullyQualifiedName~RollService"` — fail.
- [ ] **Step 3: Implement.** Only for `RollPurposeKind.Save`: read the campaign's heroes (with latest sheets) and aura
  states, build `AuraMember`s, call `AuraRules.Covering`, pass the result. For weapon damage pass `request.OneWeaponInHand`.
- [ ] **Step 4: Run** the filter — pass.
- [ ] **Step 5: Commit** `feat(dice): saves read the table's aura; damage reads the Dueling choice`

### Task 4: Game table switches and the dice box tick box

**Files:**
- Modify: `CompanionUI/Pages/Campaigns/CampaignTable.razor` (party list), `CompanionUI/Components/DiceBox.razor`,
  `CompanionUI/Live/DiceBoxRules.cs` / the picker state class (remembered Dueling choice per hero), `wwwroot/app.css` if needed
- Test: bUnit/rules tests next to the existing `DiceBoxRules` and `CampaignTable` tests

**Interfaces:**
- Consumes: Task 1 `AuraRules.HasAura`, `AuraRules.RangeLabel`, `RollBonuses.AsksDueling`; Task 2 repository; Task 3 `RollRequest.OneWeaponInHand`.
- Produces: UI text constants `AuraOnText = "Aura: on"`, `AuraOffText = "Aura: off"`, `InAuraText = "In aura"`,
  `OneWeaponText = "One weapon in hand"`.

- [ ] **Step 1: Failing tests:** paladin row shows `Aura: on (10 ft)` and a toggle for DM; other heroes show `In aura`
  switch; a player sees a switch only on their own hero, a viewer none; the dice box shows `One weapon in hand`
  (checked) only for a Dueling hero's one-handed melee damage; unticking is kept when switching hero and back; the
  request carries `OneWeaponInHand`.
- [ ] **Step 2: Run** the UI test filter — fail.
- [ ] **Step 3: Implement.** Switch click → `HeroAuraRepository.SetAsync`; refusal shows the page's usual refusal
  message (look-only bar in a view-as session). The party list reloads only from the live callback
  (`CampaignPart.Party`) and keeps `@key` on rows; the picker's Dueling choice is never reset by a live reload.
- [ ] **Step 4: Run** the filter, then the full suite `dotnet test DndMcpAICsharpFun.Tests` — all pass.
- [ ] **Step 5: Commit** `feat(table): aura switches on the Game table; Dueling tick box in the dice box`

### Task 5: Live check (coordinator)

- [ ] Rebuild the app container, confirm it is newer than the last commit.
- [ ] Browser: as DM, mark a hero "In aura" — a second signed-in page sees it live; roll that hero's save as its player
  → `Aura (<paladin>)` part; untick "One weapon in hand" → no Dueling part; a player cannot see switches on others' heroes.
- [ ] Tick `tasks.md`, archive the change, update the roadmap (14 done).
