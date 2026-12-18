# Table Dice Box Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or
> superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** One shared dice box on the Game table: everyone watches each roll land, the app adds the hero's bonus, a
result counts at once, the DM can only allow a reroll, and a Rolls history keeps the final results.

**Architecture:** The server rolls from a cryptographic source into a mixed `DicePool`. A `RollsActor`, a child of the
campaign's existing `TableActor`, takes rolls and reroll allowances one at a time and writes each roll's final result
to the campaign log; `RollService` is the only way in and checks the role on every call. Pages read rolls back as
their own user after a `CampaignPart.Rolls` live message and draw SVG dice that land on the server's faces.

**Tech Stack:** .NET 11, Blazor Server, Akka.NET (existing table actors), EF Core/Npgsql with row-level security,
FusionCache, SignalR live hub, plain JS + CSS for the animation, xunit v3 + AwesomeAssertions + Testcontainers,
`node --test` for scripts.

**Spec:** `openspec/changes/table-dice-box/` — proposal.md, design.md, specs/table-dice-box, specs/dice-roller,
specs/campaign-log-history. Read design decisions 1–8 before any task.

## Global Constraints

- Die sizes: d4, d6, d8, d10, d12, d20, d100. Count per size 0–100, at most 100 dice per roll, never 0 dice.
- Advantage or disadvantage only when the roll has exactly one d20 (and may have other dice).
- The box draws at most 40 dice; above that it shows "+N more" (N = dice not drawn). Totals always count every die.
- Texts, exactly: "Allow reroll", "Reroll", "Roll", "Free roll", "DM", "bonus unknown", "rerolled", "+N more",
  "Rolls". Bonus shown as its own part: "d20 12 + 5 = 17".
- Only Owner and Co-DM: Allow reroll, roll as "DM" with free-text purpose (max 100 characters), no reroll on DM rolls.
- Players roll only for their own heroes in this campaign; without one only "Free roll". Viewers: no picker, a sent
  roll is refused. Archived campaigns refuse every roll.
- Allow reroll applies to a player's latest roll until that player rolls again; one reroll per allowance; the DM may
  allow again. An allowance is not stored: lost on restart or after the table actor's 30-minute idle stop.
- One `Roll` log entry per roll, saved revealed; a reroll updates that entry's result and sets rerolled; earlier
  results are not kept. Old `Roll` entries must still render.
- Faces come only from the server: `RandomNumberGenerator.GetInt32`. A page's faces or totals are ignored.
- Fairness test: chi-square per die size, ≥ 1,000 expected rolls per face, critical value at p = 0.001, a die fails only
  when two independent runs both exceed it.
- Skin B: dark leather box, purple felt, faceted bone d20, sapphire other dice, gold-edged buttons, red Roll. Animation
  about 1.2 s; `prefers-reduced-motion` shows the landed dice without motion.
- No new SQL functions. Writes go through the actor; reads as the user (RLS). Announce after commit
  (`ILiveAnnouncer.CampaignChanged(campaignId, CampaignPart.Rolls, entryId)`); messages carry ids, never content.
- Repo rules: Serena for every code edit (no sed/python on tracked files), warnings are errors, new .cs files end
  without a trailing newline, `TestContext.Current.CancellationToken` in async tests, AwesomeAssertions, no magic
  strings in logic (enums parsed once), FusionCache for caches, the page never scrolls (only inner lists), never
  `git stash`, commit on `main` staging files by name, never stage `Config/` or `.claude/`.

## Review Focus

1. A player sends a roll for a hero that is not theirs, or not in this campaign (removed or moved): refused, nothing
   logged. → Task 6 test `Rolling_for_someone_elses_hero_is_refused`.
2. A live roll arrives while the player has dice picked and a purpose chosen: the picker keeps its selection; only the
   box and history change. → Task 8 test in `DiceBoxRulesTests.Live_reload_keeps_the_picker`.
3. The DM allowed a reroll and the player then lost the Player role (made Viewer or removed): the reroll is refused.
   → Task 6 test `Reroll_after_losing_the_player_role_is_refused`.
4. A reroll pressed after an app restart (allowance gone): refused with "It isn't allowed any more." and the page
   reloads to the saved result. → Task 6 test `Reroll_after_restart_is_refused`; text in Task 8 rules.
5. 100d100 on a 390 px screen: 40 dice drawn, "+60 more", total of all 100, no sideways scroll. → Task 7 script test
   `layout_100_dice`, Task 8 browser item.

---

### Task 1: Fair dice

**Files:**
- Modify: `Features/Dice/IRandomSource.cs` (add `CryptoRandomSource`, remove `SystemRandomSource`)
- Modify: `Extensions/ServiceCollectionExtensions.cs:401` (register `CryptoRandomSource`)
- Test: `DndMcpAICsharpFun.Tests/Dice/DiceFairnessTests.cs`

**Interfaces:**
- Produces: `public sealed class CryptoRandomSource : IRandomSource` (`Next(min, maxExclusive)` =
  `RandomNumberGenerator.GetInt32(min, maxExclusive)`); `internal static class ChiSquare { static double Statistic(
  IReadOnlyList<long> counts); static double Critical001(int degreesOfFreedom); }` in the test project.

- [ ] **Step 1: Write the failing tests**

```csharp
[Theory, InlineData(4), InlineData(6), InlineData(8), InlineData(10), InlineData(12), InlineData(20), InlineData(100)]
public void Every_face_is_equally_likely(int die)
{
    // up to two runs of die * 1000 rolls; fail only when both exceed the p = 0.001 critical value
    (FairOnce(new CryptoRandomSource(), die) || FairOnce(new CryptoRandomSource(), die)).Should().BeTrue();
}

[Fact]
public void A_biased_source_fails()  // returns 1 one time in five extra, d6
    => FairOnce(new BiasedSource(), 6).Should().BeFalse();

[Fact]
public void The_app_rolls_with_the_crypto_source()
    => BuildServices().GetRequiredService<IRandomSource>().Should().BeOfType<CryptoRandomSource>();
```

Critical values: compute from the chi-square inverse with df = die − 1 (Wilson–Hilferty approximation is enough:
`df * (1 - 2/(9df) + 3.0902 * sqrt(2/(9df)))^3`).

- [ ] **Step 2: Run, expect FAIL** — `dotnet test --project DndMcpAICsharpFun.Tests --filter-class "*DiceFairnessTests*"`:
  `CryptoRandomSource` does not exist.
- [ ] **Step 3: Implement** `CryptoRandomSource`, swap the registration, delete `SystemRandomSource` (fix its
  references with Serena `find_referencing_symbols`).
- [ ] **Step 4: Run, expect PASS**, then the whole `*Dice*` filter.
- [ ] **Step 5: Commit** `feat(dice): fair dice from a cryptographic source`

### Task 2: Mixed dice pools

**Files:**
- Create: `Features/Dice/DicePool.cs`
- Modify: `Features/Dice/DiceRoller.cs`, `Features/Dice/RollResult.cs` (add `PoolResult`)
- Test: `DndMcpAICsharpFun.Tests/Dice/DicePoolTests.cs`

**Interfaces:**
- Produces:
  `public sealed record DicePool(IReadOnlyDictionary<int,int> Counts, RollMode Mode, int Bonus)` with
  `public static bool TryCreate(IReadOnlyDictionary<int,int> counts, RollMode mode, int bonus, out DicePool pool,
  out DicePoolError error)`, `public int DiceCount`, `public const int MaxPerSize = 100, MaxDice = 100`;
  `public enum DicePoolError { None, Empty, UnknownSize, TooManyOfOneSize, TooManyDice, ModeNeedsOneD20 }`;
  `public sealed record RolledDie(int Size, int Face, bool Kept)`;
  `public sealed record PoolResult(DicePool Pool, IReadOnlyList<RolledDie> Dice, int Bonus, int Total)`;
  `DiceRoller.Roll(DicePool pool) : PoolResult` — dice in size order d20 first then ascending; advantage or
  disadvantage rolls a second d20 and marks the dropped one `Kept = false`; Total = sum of kept faces + Bonus.

- [ ] **Step 1: Failing tests** with a scripted `IRandomSource`: `Mixed_sizes_roll_in_one_pool` (1d20+2d6+1d8, faces
  12,3,5,7 → Total = 27 + bonus 5 = 32), `Advantage_keeps_the_higher_d20` (faces 4,15 → kept 15, dropped 4 marked),
  one test per `DicePoolError` (`Empty`, size 7 → `UnknownSize`, 101 d6 → `TooManyOfOneSize`, 60 d6 + 41 d4 →
  `TooManyDice`, advantage with 2 d20 → `ModeNeedsOneD20`), `Exactly_100_dice_is_allowed`.
- [ ] **Step 2: Run, expect FAIL** (types missing).
- [ ] **Step 3: Implement** in the files above. `DiceExpression` stays unchanged for the Scratchpad.
- [ ] **Step 4: Run, expect PASS.**
- [ ] **Step 5: Commit** `feat(dice): mixed dice pools`

### Task 3: Bonuses from the hero sheet

**Files:**
- Create: `Features/Dice/RollPurpose.cs`, `Features/Dice/RollBonuses.cs`
- Test: `DndMcpAICsharpFun.Tests/Dice/RollBonusesTests.cs`

**Interfaces:**
- Consumes: `CharacterSheet` (`Domain/CharacterSheet.cs`: ability scores, `ProficiencyBonus`, `SkillProficiencies`,
  `WeaponProficiencies`, `SpellAttackBonus`, `Initiative`, `Features`), `SavingThrowProficiencies.For`
  (`Features/Resolution`), `DndVersion`.
- Produces:
  `public enum RollPurposeKind { Free, Skill, Save, Ability, Initiative, SpellAttack, WeaponAttack, WeaponDamage, Dm }`;
  `public enum Ability { Strength, Dexterity, Constitution, Intelligence, Wisdom, Charisma }`;
  `public sealed record RollPurpose(RollPurposeKind Kind, string? Name)` (Name = skill, ability, weapon or DM text);
  `public sealed record WeaponInfo(string Name, string Category, string DamageDice, bool Finesse, bool Ranged)`;
  `public sealed record RollBonus(int? Value, IReadOnlyList<string> Parts)` (`Value` null = "bonus unknown");
  `public static class RollBonuses { static RollBonus For(CharacterSheet sheet, DndVersion edition, RollPurpose
  purpose, WeaponInfo? weapon); static IReadOnlyList<RollPurpose> Choices(CharacterSheet sheet,
  IReadOnlyList<WeaponInfo> knownWeapons); static Ability AbilityOf(string skill); }`.
  Rules: skill = ability mod + proficiency if in `SkillProficiencies`, doubled if a feature is named exactly
  `Expertise: <skill>`; Jack of All Trades (feature "Jack of All Trades") adds half proficiency rounded down to ability
  and skill checks without proficiency (and to initiative in 2024); save = mod + proficiency if proficient; initiative
  = `sheet.Initiative`; spell attack = `SpellAttackBonus`, unknown when the hero has no spellcasting ability; weapon
  attack = Str mod, or Dex if ranged, or the better of both if finesse, + proficiency if `WeaponProficiencies` holds the
  weapon name or its category ("simple"/"martial", case-insensitive); weapon damage = same ability mod; no
  `WeaponInfo` → unknown. `Choices` lists 18 skills, 6 saves, 6 ability checks, initiative, spell attack (only with a
  spellcasting ability), attack + damage per known weapon in the sheet's `Equipment`, and Free.

- [ ] **Step 1: Failing tests** with real numbers: `Stealth_proficient_dex16_level5` → +6, `Stealth_with_expertise` →
  +9, `Jack_of_all_trades_unproficient_check` (level 5, Int 10) → +1, `Save_proficient`, `Initiative_from_sheet`,
  `Spell_attack_without_spellcasting_is_unknown`, `Finesse_uses_the_better_ability` (Str 10, Dex 16 → +3 + prof),
  `Ranged_uses_dex`, `Proficiency_by_category`, `Weapon_without_data_is_unknown`, `Every_skill_maps_to_an_ability`
  (all 18 PHB skills), `Choices_offer_only_known_weapons`. Both editions where the rule differs.
- [ ] **Step 2: Run, expect FAIL.**
- [ ] **Step 3: Implement** as pure static code, no I/O.
- [ ] **Step 4: Run, expect PASS.**
- [ ] **Step 5: Commit** `feat(dice): bonuses from the hero sheet`

### Task 4: Weapon data

**Files:**
- Create: `Features/Dice/WeaponLookup.cs`
- Modify: the dice service registration (same file as Task 1)
- Test: `DndMcpAICsharpFun.Tests/Dice/WeaponLookupTests.cs`, `DndMcpAICsharpFun.Tests/Dice/WeaponCoverageTests.cs`

**Interfaces:**
- Consumes: `IEntityRetrievalService.ListFullAsync` with `EntityType.Weapon` and the edition; weapon fields `dmg1`,
  `property` (codes; `F` finesse, `A` or a `range` field = ranged), `weaponCategory` as in `books/canonical/phb14.json`
  and `phb24.json`.
- Produces: `public sealed class WeaponLookup { Task<IReadOnlyList<WeaponInfo>> ForEquipmentAsync(
  IReadOnlyList<string> equipment, DndVersion edition, CancellationToken ct); }` — matches equipment names to weapons
  by exact name, case-insensitive, ignoring a trailing "(…)"; unknown names are left out. The edition's weapon list is
  cached with FusionCache for 1 hour.

- [ ] **Step 1: Failing tests**: lookup over a fake retrieval service (`Longsword` → martial, 1d8, not finesse;
  `Rapier` → finesse; `Shortbow` → ranged; `Longsword (+1)` matches; `Frying pan` left out); cache hit on the second
  call. Coverage test reads the real `books/canonical/phb14.json` and `phb24.json` weapons and asserts every PHB weapon
  parses into a `WeaponInfo` with a damage die.
- [ ] **Step 2: Run, expect FAIL.**
- [ ] **Step 3: Implement.**
- [ ] **Step 4: Run, expect PASS.**
- [ ] **Step 5: Commit** `feat(dice): weapon data for rolls`

### Task 5: Rolls in the campaign log

**Files:**
- Modify: `Features/Campaigns/CampaignLogPayloads.cs` (`RollLogPayload` gains optional trailing fields),
  `Features/Campaigns/CampaignLogRepository.cs`
- Test: `DndMcpAICsharpFun.Tests/Campaign/TableRollLogTests.cs` (Testcontainers, as `dnd_app`)

**Interfaces:**
- Produces: `RollLogPayload(..., string? Roller = null, string? Purpose = null, IReadOnlyList<RolledDieLog>? Pool =
  null, int? Bonus = null, bool BonusUnknown = false, bool Rerolled = false, long? HeroId = null)` with
  `RolledDieLog(int Size, int Face, bool Kept)`; old fields (`Expression`, `Breakdown`, `Total`, `Dice`, `Kept`, `Mode`)
  are filled for new rolls too so old readers keep working. Repository, for the actor only, in system mode with a fixed
  reason `"table roll"` (quiet):
  `Task<long> AddTableRollAsync(long campaignId, long userId, PoolResult result, RollLogPayload payload, string label)`,
  `Task UpdateTableRollAsync(long entryId, long campaignId, PoolResult result, RollLogPayload payload)` (only `Kind ==
  Roll` of that campaign; sets `Rerolled = true`); for pages, as the user:
  `Task<IReadOnlyList<CampaignLogEntry>> GetRollsAsync(long campaignId, long userId, int take = 50)` newest first.

- [ ] **Step 1: Failing tests**: add then update keeps one entry with the last result and `Rerolled`; an old-format
  `Roll` entry still deserializes; `GetRollsAsync` is empty for a user with no access and filled for a viewer of a
  public campaign; update of an entry of another campaign changes nothing.
- [ ] **Step 2: Run, expect FAIL.**
- [ ] **Step 3: Implement.** Writes do not announce; the actor announces (Task 6).
- [ ] **Step 4: Run, expect PASS.**
- [ ] **Step 5: Commit** `feat(dice): table rolls in the campaign log`

### Task 6: Rolls through the table actor

**Files:**
- Create: `Features/Combat/Live/RollsActor.cs`, `Features/Combat/Live/RollMessages.cs`, `Features/Dice/RollService.cs`
- Modify: `Features/Combat/Live/TableActor.cs` (route `IRollMessage` to a child named `rolls` before any fight logic),
  `Features/Combat/Live/TablesActor.cs` (`FightServices` gains `CampaignLogRepository Logs`, `DiceRoller Dice`),
  `Features/Live/CampaignPart.cs` (add `Rolls`), `Extensions/AkkaExtensions.cs` (register `RollService`)
- Test: `DndMcpAICsharpFun.Tests/Combat/Live/RollsActorTests.cs` (real host via `FightHarness`)

**Interfaces:**
- Consumes: Tasks 2, 3, 4, 5; `CampaignAccess.ForAsync`; `HeroRepository.GetByCampaignAsync` (latest snapshot sheet);
  `FightDeadline`, `IExpiring`, `FightCaller`.
- Produces:
  `public enum RollRefusal { None, NotAllowed, NotYourHero, NoReroll, Invalid }`;
  `public sealed record RollRequest(IReadOnlyDictionary<int,int> Counts, RollMode Mode, RollPurpose Purpose, long?
  HeroId)` (no faces, no total);
  `public sealed record RollOutcome(RollRefusal Refusal, long? EntryId)`;
  `RollService.RollAsync(long campaignId, long userId, RollRequest request) : Task<RollOutcome>`,
  `RollService.AllowRerollAsync(long campaignId, long userId, long entryId) : Task<RollRefusal>`,
  `RollService.RerollAsync(long campaignId, long userId, long entryId) : Task<RollOutcome>`,
  `RollService.GetAsync(long campaignId, long userId) : Task<TableRolls?>` with
  `public sealed record TableRolls(IReadOnlyList<CampaignLogEntry> History, IReadOnlySet<long> RerollAllowedFor)`
  (`RerollAllowedFor` holds entry ids with an unused allowance). Messages: `RollDice`, `AllowReroll`, `Reroll` (all
  `IExpiring`, with `FightCaller`), `GetRerolls` (read). The actor keeps `Dictionary<long userId, long entryId>`
  latest player roll and `HashSet<long entryId>` allowances; a new roll by a player clears that player's allowance.
  The service computes the bonus (hero sheet + weapon lookup) before asking the actor; the actor rolls, writes, then
  announces `CampaignPart.Rolls`.

- [ ] **Step 1: Failing tests**: one per role (Owner and Co-DM roll as DM, Player for own hero, Viewer `NotAllowed`,
  archived `NotAllowed`, stranger `NotAllowed`); `Rolling_for_someone_elses_hero_is_refused`;
  `Free_roll_without_a_hero`; `Reroll_without_allowance_is_refused`; `One_allowance_gives_one_reroll` (two `Reroll`
  sent at once → exactly one changes the entry); `Allowing_and_rerolling_at_the_same_moment` (concurrent; final state
  has at most one reroll per allowance); `Rolling_again_ends_the_allowance`; `DM_rolls_cannot_be_rerolled`;
  `Reroll_after_losing_the_player_role_is_refused`; `Reroll_after_restart_is_refused` (stop and start the host);
  `A_roll_announces_after_commit`; `Expired_roll_is_dropped`. Fake faces through a scripted `IRandomSource`.
- [ ] **Step 2: Run, expect FAIL.**
- [ ] **Step 3: Implement.** Role check through `CampaignAccess` on every call (as `FightService.LiveAsync`), one
  deadline per request, the same fixed timeout and failure texts as `FightService`; never log faces, purposes or names.
- [ ] **Step 4: Run, expect PASS**, plus `--filter-class "*Fight*"` to show the fight is untouched.
- [ ] **Step 5: Commit** `feat(dice): rolls and rerolls through the table actor`

### Task 7: Dice art and animation

**Files:**
- Create: `wwwroot/dice-box.js` (ES module), `DndMcpAICsharpFun.Tests/Live/Js/dice-box.test.mjs`
- Modify: `wwwroot/app.css` (skin B: `.dice-box`, `.dice-felt`, `.dice-picker`, `.dice-history`, die classes)

**Interfaces:**
- Produces: `export function layout(count, width, height, seed)` → array of `{x, y, rotation}` for
  `min(count, 40)` dice with no two closer than one die size; `export function dieSvg(size, face, material)` → SVG
  string (d4 triangle, d6 rounded square, d8 diamond, d10 kite, d12 pentagon, d20 faceted hexagon, d100 = two d10
  showing tens and units); `export function play(element, dice, { reducedMotion })` → animates and resolves when
  landed (about 1.2 s; no motion when reduced). Blazor calls `play` through `IJSRuntime` with the dice from the server.

- [ ] **Step 1: Failing script tests**: `layout_8_dice` none overlap; `layout_100_dice` returns 40 positions and the
  caller shows "+60 more"; `dieSvg` contains the face text for every size; `d100_shows_tens_and_units` (face 47 →
  "40" and "7"; face 100 → "00" and "0"); `reduced_motion_resolves_at_once`.
- [ ] **Step 2: Run, expect FAIL** — `node --test DndMcpAICsharpFun.Tests/Live/Js/`.
- [ ] **Step 3: Implement**, matching the approved mockup (skin B colours as CSS variables, gradients and a soft
  drop shadow; CSS transforms only).
- [ ] **Step 4: Run, expect PASS** (all script tests).
- [ ] **Step 5: Commit** `feat(dice): dice art and landing animation`

### Task 8: The dice box on the Game table

**Files:**
- Create: `CompanionUI/Components/DiceBox.razor`, `CompanionUI/Live/DiceBoxRules.cs`
- Modify: `CompanionUI/Pages/Campaigns/CampaignTable.razor` (Dice tab holds `DiceBox`, no `DiceRollerPanel`; badge
  with the newest total on the Dice tab when another tab is open), `CompanionUI/Pages/Campaigns/CampaignDetailModel.cs`
  (viewers get the Dice tab without picker), `CompanionUI/Live/LiveReloadPlans.cs` (`CampaignPart.Rolls` reloads the
  box), README.md, CLAUDE.md
- Test: `DndMcpAICsharpFun.Tests/Live/DiceBoxRulesTests.cs`, `DndMcpAICsharpFun.Tests/Campaign/CampaignLivePageModelTests.cs`

**Interfaces:**
- Consumes: `RollService` (Task 6), `RollBonuses.Choices` + `WeaponLookup` for "For", `dice-box.js` (Task 7).
- Produces: `DiceBoxRules` (pure): `CanRoll(role)`, `CanAllow(role, entry)`, `CanReroll(userId, entry,
  allowedIds)`, `ShowsBadge(activeTab, newestId, seenId)`, `Text(RollRefusal)` (`NotAllowed` → "You can't roll
  here.", `NotYourHero` → "That hero isn't yours.", `NoReroll` → "It isn't allowed any more.", `Invalid` → "Pick at
  least one die.", timeout → "No answer yet. Check the rolls before trying again."), `Summary(entry)` ("d20 12 + 5 =
  17", "bonus unknown", "rerolled"), `HistoryLine(entry)`; `Live_reload_keeps_the_picker` (picker state is component
  state; a reload replaces only box and history).

- [ ] **Step 1: Failing tests** for every rule above, plus the model test that a Viewer has the Dice tab and no picker,
  and that `CampaignPart.Rolls` maps to a box reload.
- [ ] **Step 2: Run, expect FAIL.**
- [ ] **Step 3: Implement** the component (thin; picker with die buttons and per-size counts, adv/dis enabled only
  with exactly one d20, hero choice when the player has several heroes, "For" from `Choices`, DM free text, Roll with a
  busy guard; box with "+N more"; Allow reroll for DMs on players' latest rolls; Reroll for the player when allowed;
  history scrolling inside its column, `@key` by entry id; animate only rolls newer than the one shown; a page opened
  later shows the newest roll without animation). Accessible names on every control; colour never the only sign;
  touch targets at 390 px; no sideways scroll; the page never scrolls. Update README (what players see and do) and
  CLAUDE.md (rolls go through `RollService`; the table actor's `rolls` child), then
  `node_modules/.bin/markdownlint-cli2 README.md CLAUDE.md` → 0 errors.
- [ ] **Step 4: Run, expect PASS**, then the full suite once: `dotnet test --project DndMcpAICsharpFun.Tests`, and
  `node --test DndMcpAICsharpFun.Tests/Live/Js/`.
- [ ] **Step 5: Commit** `feat(dice): the shared dice box on the Game table`

### Task 9: Check

- [ ] **Step 1:** Full suite green with zero warnings; script tests green; `dotnet format DndMcpAICsharpFun.slnx
  --verify-no-changes` clean on touched files; `openspec validate table-dice-box --strict` valid.
- [ ] **Step 2:** Rebuild the app (`docker compose -f docker-compose.yml up -d --build app`) — needs the
  PersonalCommandCenter stack; ask the owner first.
- [ ] **Step 3:** Live check: DM, two players and a viewer in separate browsers; a roll seen by all within a second;
  reroll allowed and used once; 100d100 at 390 px; restart and the history is still there; accounts removed.
- [ ] **Step 4:** Tick `tasks.md`.
