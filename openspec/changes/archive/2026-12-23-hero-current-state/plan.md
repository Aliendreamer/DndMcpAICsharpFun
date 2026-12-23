# Hero Current State Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development to implement this plan
> task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** hit points, temporary hit points, spell slots, warlock slots, Hit Dice and exhaustion of a hero are kept apart from its sheet and changed with one
press on the hero page.

**Architecture:** one `HeroStates` row per hero, made by a trigger with the hero's first version. Pure rules (`HeroStateRules`) turn sheet + row into
what is shown and apply one step; the repository locks the row, applies the step and announces. The sheet's `CurrentHitPoints` becomes a copy
written at save time and is no longer read.

**Tech Stack:** .NET 11, Blazor Server, EF Core + Npgsql, xunit v3, AwesomeAssertions, bUnit, Testcontainers.

**Spec:** `openspec/changes/hero-current-state/` (proposal.md, design.md, specs/)

## Global Constraints

- Spending never adds a `HeroSnapshot`. No value below 0 or above what the sheet allows; exhaustion 0 to 6.
- Writers: the hero's owner, and Owner and Co-DMs of its campaign; nobody in an archived campaign. Readers: whoever can read the hero. The database enforces both.
- Writes through `CampaignWriter`, announced once after the commit as `CampaignPart.Party` with the hero id; a practice hero announces nothing. Buttons through `UiAction`.
- A Hit Die size comes only from the class entry (`ClassFields.Hd`); unknown = the class is named, no size guessed.
- No magic strings; enums or constants. Pages fit one screen at 1280x800 and 390x844; only inner lists scroll.
- Never log hit points, slots or names of heroes; ids are fine.

## Review Focus

- Two people spend the last slot at the same moment → one succeeds, the other is told none is left (task 1).
- The sheet's maximum drops below the current hit points or used slots (level removed) → shown as "at most the maximum", no negative "left" (task 1).
- A Warlock whose typed slots are fewer than Pact Magic gives (imported sheet) → no negative normal slots (task 1).
- A hero joins a fight while its page is open and Heal is pressed → refused with the reason, nothing changes (tasks 1 and 3).
- A new hero with no maximum gets 20 in the editor → it has 20 of 20, not 0 of 20 (task 2).

---

### Task 1: Data, rules, repository

**Files:**

- Create: `Domain/HeroState.cs`, `Features/Campaigns/State/HeroStateRules.cs`, `Features/Campaigns/State/HeroStep.cs`,
  `Features/Campaigns/State/HeroStateRepository.cs`, migration `HeroStates`
- Modify: `AppDbContext`, `UserPurgeService` (table classification, if it lists tables), service registration
- Test: `Campaign/HeroStateRulesTests`, `Campaign/HeroStateRepositoryTests`, `Persistence/HeroStatesMigrationTests`; `RlsPolicyMatrixTests` if it demands every table

**Interfaces (produces):**

```csharp
public sealed class HeroState   // Domain; key HeroId, cascade with the hero
{ long HeroId; int CurrentHp; int TempHp; int[] UsedSlots /* 9 */; int UsedPactSlots; Dictionary<int,int> SpentHitDice /* size -> spent, jsonb */; int Exhaustion; DateTime UpdatedAt; }

public sealed record SlotsLeft(int SlotLevel, int Left, int Total);
public sealed record HitDiceLeft(int Size, int Left, int Total);
public sealed record HeroNow(int CurrentHp, int MaxHp, int TempHp, IReadOnlyList<SlotsLeft> Slots, SlotsLeft? Pact,
    IReadOnlyList<HitDiceLeft> HitDice, IReadOnlyList<string> ClassesWithoutHitDie, int Exhaustion);

public abstract record HeroStep   // nested or sibling records
// Damage(int Amount), Heal(int Amount), GainTempHp(int Amount), SpendSlot(int SlotLevel), RestoreSlot(int SlotLevel), SpendPactSlot, RestorePactSlot,
// SpendHitDie(int Size), RestoreHitDie(int Size), RaiseExhaustion, LowerExhaustion;  bool ChangesHp => Damage, Heal, GainTempHp

public enum StepRefusal { None, NothingLeft, AlreadyFull, InvalidAmount, InFight, NotAllowed }

public static class HeroStateRules
{
    public const int MaxExhaustion = 6;
    HeroNow Read(CharacterSheet sheet, HeroState state, IReadOnlyDictionary<string, int?> hitDieByClass);
    (HeroState Next, StepRefusal Refusal) Apply(CharacterSheet sheet, HeroState state, HeroStep step, IReadOnlyDictionary<string, int?> hitDieByClass); // never changes its input
    int HpAfterNewMaximum(int current, int oldMax, int newMax, bool practice);
}

public sealed record HeroNowRead(HeroNow Now, bool InFight, long? CampaignId);
public sealed record HeroStepResult(HeroNow? Now, StepRefusal Refusal);
public sealed class HeroStateRepository
{
    Task<HeroNowRead?> ReadAsync(long heroId, CancellationToken ct);              // null: hidden or gone
    Task<HeroStepResult> StepAsync(long heroId, HeroStep step, CancellationToken ct);
}
```

**Decisions:**

- Normal slots per level = `SpellSlots[level] - pact`, pact = min(`WarlockPact(classes).SlotCount`, `SpellSlots[pact level]`). `Pact` is null when that is 0.
- Damage 0 or less, Heal 0 or less, GainTempHp 0 or less, any amount above 9999: `InvalidAmount`. Heal at full: `AlreadyFull`. Restoring with none spent: `AlreadyFull`.
  Spending with none left: `NothingLeft`. GainTempHp lower than what is there: no change, `None`. Values above the maximum are first brought down to it.
- Hit Dice: one per class level; classes with the same size share a pool; largest size first. Class names compare without case.
- Migration: table with check constraints (`>= 0`, exhaustion 0..6, nine slots); fill from each hero's newest version (`CharacterJson::jsonb ->> 'CurrentHitPoints'`,
  at least 0, 0 when missing), nothing else spent, a hero without a version gets 0; then a trigger `AFTER INSERT ON "HeroSnapshots"` (SECURITY DEFINER,
  search_path as in the others) that adds the row if it is missing. `Down` drops all of it.
- `app_hero_state_writable(hid)`: not archived and (`h."UserId" = app_user_id()` or `app_campaign_role(h."CampaignId") IN ('Owner','CoDm')`). FORCE RLS, grants
  and policies in the style of `20261221045618_AddHeroSpellLoadouts`. Select: the hero is visible.
- `app_hero_in_fight(hid)` SECURITY DEFINER: a combatant with that hero in a combat with status Active; false when the caller can't see the hero.
- `StepAsync`: `RunInTransactionAsync`; `SELECT … FOR UPDATE` of the row (RLS hides it from non-writers → `NotAllowed`), newest sheet, `Apply`, save. A step with
  `ChangesHp` while `app_hero_in_fight` → `InFight`. A look-only session throws `LookOnlyException` as elsewhere.
- Hit die sizes come from `IClassDataSource.GetClassAsync(class, edition, ct)`, read before the transaction.

- [ ] **Step 1:** Failing tests for `HeroStateRules`: every scenario of `specs/hero-current-state/spec.md` that is a rule, each line of "Decisions" above, and the
  Review Focus lines of task 1 (Fighter 3/Wizard 2 → 3d10 and 2d6; Warlock 3/Sorcerer 3 → pact 2 at level 2, normal 4 and 2; 20 HP + 5 temp − 8 → 17 and 0;
  8 temp + gain 5 → 8; `HpAfterNewMaximum(0,0,20,false)=20`, `(12,12,20,true)=20`, `(12,12,20,false)=12`, `(9,12,20,true)=9`, `(20,20,12,false)=12`).
- [ ] **Step 2:** Run them (`--filter "FullyQualifiedName~HeroStateRulesTests"`), see them fail; write the rules; see them pass. Commit.
- [ ] **Step 3:** Failing tests for the repository as real users: owner, another player, Viewer, Owner, Co-DM, stranger, archived campaign, practice hero; two
  parallel `SpendSlot` on the last slot (one `None`, one `NothingLeft`); `InFight`; announcement once and none for a practice hero; no new version; look-only.
- [ ] **Step 4:** Entity, migration, repository, registration; tests pass. Migration test: 12 of 30 is kept, hero without a version, Down then Up. Commit.

### Task 2: Everything that reads or writes current HP

**Files:**

- Modify: `Domain/Hero.cs`, `Features/Campaigns/HeroRepository.cs`, `Features/Combat/CombatService.cs`, `Features/LevelUp/HeroLevelUpService.cs`,
  `Features/Campaigns/HeroJson.cs`, `Features/Campaigns/HeroTransferService.cs`, `CompanionUI/Pages/Heroes.razor`,
  `CompanionUI/Pages/Campaigns/CampaignDetail.razor`, migration `FightHpToHeroState`
- Test: the existing tests that name `CurrentHitPoints`, `Architecture/CurrentHpGuardTests`

**Interfaces:** consumes task 1. Produces `Hero.State` (`HeroState?`, ignored by EF, filled wherever `LatestSnapshot` is).

**Decisions:**

- `app_save_fight_hp` is replaced (same name, arguments and refusals): it updates `HeroStates."CurrentHp"` to at least 0 and adds no version. `Down` restores the old body.
- `SaveSnapshotAsync` runs in a transaction: reads the previous newest maximum and the state, sets the state's HP by `HpAfterNewMaximum`, writes that value into the
  new version's `CurrentHitPoints`, saves both. The two "practice at full health" branches in `HeroLevelUpService` go away.
- `CombatService.DraftPartyAsync` starts a hero with the state's HP, at most the maximum.
- Export adds an optional `state` object to the file (`tempHp`, `usedSlots`, `usedPactSlots`, `spentHitDice`, `exhaustion`; current HP stays in the sheet); import checks the same limits
  as the table and refuses others with a plain message; a file without it: the sheet's current HP and nothing else spent. The file version stays readable both ways.
- Hero cards show the state's HP, at most the maximum.
- `CurrentHpGuardTests`: under `Features`, `CompanionUI` and `Domain`, `CurrentHitPoints` and `UsedSpellSlots` appear only in a listed set of files (the sheet itself, `HeroJson`,
  `HeroRepository`, `HeroCreationService`, and until task 3 `HeroDetail.razor`), in the style of `CampaignWriteGuardTests`.

- [ ] **Step 1:** Change the existing tests to the new behaviour (end of fight: state has the HP, no new version; level-up: state) and add: drafting from the state; saving
  a sheet with a new maximum (Review Focus line 5); JSON round trip, old file, bad values. See them fail.
- [ ] **Step 2:** Implement; tests pass; guard test. One commit per part (fight, saving and level-up, JSON, cards).

### Task 3: The "Now" panel

**Files:**

- Create: `CompanionUI/Components/HeroNowPanel.razor`
- Modify: `CompanionUI/Pages/Campaigns/IHeroPageSource.cs`, `HeroPageModel.cs`, `HeroDetail.razor`, `HeroEditor.cs` if it names the field, `wwwroot/app.css`,
  `Architecture/CurrentHpGuardTests`
- Test: `Components/HeroPageModelNowTests` (fake source), `Components/HeroNowPanelTests` (bUnit)

**Interfaces:** consumes `HeroNowRead`, `HeroStep`, `HeroStepResult`. `IHeroPageSource` gets `NowAsync(heroId, ct)` and `StepAsync(heroId, step, ct)`; the model gets
`HeroNowRead? Now`, `bool CanChangeNow`, `UiAction NowAction`, `Task StepAsync(HeroStep)`.

**Decisions:**

- The panel is the first thing on the Sheet tab, as sketched in the design, shown for the current version only (not for an old version, not while editing).
- `CanChangeNow`: the owner in a live campaign or with a practice hero; Owner and Co-DMs of a live campaign. It only hides buttons; the database decides.
- Dots are buttons with a label such as "Level 1 slot, 3 of 4 left: spend one". A full dot spends one, an empty dot gives one back; for a reader they are plain text.
- Damage, heal and temporary HP share one number field with three buttons "Damage", "Heal", "Temp HP"; the field empties after a save, never on a refusal.
- In a fight: HP is locked with the line "In a fight: hit points are changed on the Game table." and a link to it for those who can open it.
- Refusal texts: `NothingLeft` "None left.", `AlreadyFull` "Nothing to give back.", `InvalidAmount` "Enter a number from 1 to 9999.", `InFight` the line above, `NotAllowed` "You can't change this hero."
- A live `Party` change for this hero reads `Now` again and never touches the typed number. After every await the model checks that the same hero is open.
- "HP" in the read-only Combat section shows only the maximum ("Max HP"); "Current HP" leaves the editor; the "Lv 1: 3/4" lines in Spellcasting go away (the panel shows them), an old version keeps "Slots".
- Exhaustion shows the level with minus and plus. At 6 the text "dies at level 6" stands beside it.

- [ ] **Step 1:** Failing model tests: each step, each refusal text, double press, hero changed during the await, live reload while typing, look-only, roles.
- [ ] **Step 2:** Model and source; tests pass; commit.
- [ ] **Step 3:** Failing bUnit tests: dots and labels, reader without buttons, locked in a fight, old version without panel, editor without "Current HP".
- [ ] **Step 4:** Component, page, styles; tests pass; the guard list loses `HeroDetail.razor`; commit.

### Task 4: Finish (coordinator)

- [ ] Full suite, app rebuilt, browser check at 1280x800 and 390x844 with a temporary hero and campaign, both deleted after.
- [ ] CLAUDE.md (persistence, hero page), README if it names current HP, archive the change.
