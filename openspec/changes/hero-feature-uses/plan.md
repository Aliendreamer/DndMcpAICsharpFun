# Hero Feature Uses Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development to implement this plan
> task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** counters for limited features on the hero page, with numbers from our books, given back by rests.

**Architecture:** the use counts are a list `featureUses` in `phb14.json` and `phb24.json`, beside `tables`. "Rebuild rule tables" copies them to the Postgres
table `FeatureUses`; a cached source reads them. `FeatureUseRules` (pure) turns a sheet and that list into counters. What is used stands on the hero's
`HeroStates` row, so locks, rights, announcements and the long rest's stamp work as they do for slots.

**Tech Stack:** .NET 11, Blazor Server, EF Core + Npgsql, FusionCache, xunit v3, AwesomeAssertions, bUnit, Testcontainers.

**Spec:** `openspec/changes/hero-feature-uses/` (proposal.md, design.md, specs/)

## Global Constraints

- No number is guessed. Every entry names sentences that stand in our book; code never names a class or feature.
- `featureUses` never reaches Qdrant, the chat or an MCP tool. `CompanionToolRecordingTests` and `LevelPlanRecordingTests` must not change. No GPU.
- Keys are stored in heroes' states: never change one. A key is `<class|subclass|species|feat slug>.<feature slug>`.
- A maximum is worked out from the sheet each time and never stored. A stored used number above the maximum counts as the maximum.
- Whoever may change the hero's state may change counters (`app_hero_state_writable`). Writes through `CampaignWriter`, announced once as `Party` with the hero id;
  buttons through `UiAction`. Counters may change during a fight (only hit points are held by it); rests may not.
- Pages fit one screen at 1280x800 and 390x844; only inner lists scroll. No button under 32 px. Never log names, numbers or keys of a hero's counters.

## Changes to the design

- **A list beside `tables` instead of a field on each entry.** `get_entity` hands an entry's fields to the chat model, so a field would change the chat.
- **Two columns on `HeroStates` instead of the table `HeroFeatureUses`.** The row is locked, copied, exported and protected already.

## Rulings on what the design left open

- **Channel Divinity:** 2014 says a second class gives no more uses, so both classes share a pool and the higher number counts. 2024 says "this class's Channel
  Divinity", so each class has its own.
- **"Once per day"** (2014 Drow Magic, Infernal Legacy, Arcane Recovery) comes back on a long rest. **7 days** (2014 Divine Intervention) is a wait the player sets: the
  counter then says "7 days" and is given back by hand.
- **Unlimited** (2014 Rage at level 20) is shown as "unlimited" without buttons.
- **Extra ways back** (a spell slot, Sorcery Points, rolling Initiative) are not automatic: the "+" button is there for them.
- **Ward and pool sizes in hit points** (Arcane Ward) get one use; the ward's hit points are not tracked.
- **2024 Tireless** lowers exhaustion on a short rest: a rest effect like the extra die.
- Out of scope, as in the design: eldritch invocations, magic items, other books.

## Review Focus

- Two presses on the last use → one is spent, the other is told none is left (task 3).
- A hero loses a level or its Charisma drops → used stays within the new maximum, nothing negative (task 3).
- Arcane Recovery with more slots chosen than used, or level 6 → refused, nothing changes (task 4).
- The book lists are not loaded yet → the page works without counters and says nothing false; a rest still works (tasks 1, 4).
- A hero typed by hand with "wizard " or "Dwarf (Hill Dwarf)" → its counters are found (task 3).

---

### Task 1: The book list, from file to app

**Files:**

- Create: `Domain/Entities/CanonicalFeatureUse.cs`, `Features/Resolution/FeatureUseSource.cs`, a migration `FeatureUses`
- Modify: `CanonicalJsonFile.cs`, `CanonicalJsonLoader.cs`, `StructuredFactProjector.cs`, `BookMaintenanceOperations.cs` and `BookAdminService.cs` (count in the
  message), `ProgrammaticExtractionRunner.cs`, `Domain/StructuredFacts.cs`, `AppDbContext.cs`
- Test: `Entities/CanonicalJsonLoaderTests`, `Persistence/StructuredFactProjectorTests`, `Resolution/FeatureUseSourceTests`, the runner's tests

**Interfaces (produces):**

```csharp
namespace DndMcpAICsharpFun.Domain.Entities;

public enum FeatureUseKind { Counter, Change, ShortRestDie, ShortRestExhaustion, Unknown }

/// Sum of the parts that are set, at least Least. Column = a column of the class's level table. ByLevel: level reached -> number.
public sealed record UseCount(int Number = 0, string? Ability = null, int Proficiency = 0, int PerLevel = 0,
    IReadOnlyDictionary<int, int>? ByLevel = null, string? Column = null, int Least = 1);

/// What a rest gives back: all, or a number.
public sealed record UsesBack(bool All = false, int Number = 0);

public sealed record CanonicalFeatureUse(
    string Key, string EntityId, string Feature, int Level, FeatureUseKind Kind, IReadOnlyList<string> Sentences,
    UseCount? Count = null, UsesBack? ShortRest = null, UsesBack? LongRest = null,
    string? Changes = null,               // Change: the key it changes
    string? Pool = null,                  // counters of one pool are one counter, the highest maximum counts
    int? RecoversSlotsUpTo = null,        // may be used at the end of a short rest to regain slots up to this level, half the class level rounded up
    string? RecoversHalfLevelOf = null,   // same moment: gives back half the class level rounded down to this key
    string? WaitDice = null,              // "2d4": after a special use it waits that many long rests
    int? WaitDays = null,                 // 7: after a special use it waits that many days
    IReadOnlyDictionary<int, int>? Die = null); // ShortRestDie: level reached -> die size
```

`CanonicalJsonFile` gets `IReadOnlyList<CanonicalFeatureUse> FeatureUses`, not written when empty (so the other books' files do not change). JSON names camelCase, enum as
string, null parts left out.

```csharp
namespace DndMcpAICsharpFun.Domain;
public sealed class FeatureUseRow { long Id; string Key; string Edition; string EntityType; string EntityName; string SourceBook; string UseJson; }

namespace DndMcpAICsharpFun.Features.Resolution;
/// A use with its entity resolved and Column already turned into ByLevel. Unlimited = -1 in ByLevel.
public sealed record FeatureUse(CanonicalFeatureUse Use, EntityType EntityType, string EntityName, string? ClassName);
public interface IFeatureUseSource { Task<IReadOnlyList<FeatureUse>> ListAsync(DndVersion edition, CancellationToken ct); }
```

`ClassName` is the subclass's class. Unique index on (Edition, Key). The table is book data like `StructuredTables`: same grants, no RLS.

- [ ] **Step 1: Failing tests.** Loader: a duplicate key, an unknown `entityId`, a `Change` without a known `Changes`, a `Counter` without `Count`, an entry without a sentence, an
  unknown ability and a `Column` the class's table lacks are each refused with the key in the message. A file without the list loads, and writing it again adds
  nothing. Projector: twice gives the same rows; a dropped entry goes; phb24 leaves phb14's rows; the column "Rages" becomes ByLevel {1:2, 3:3, 6:4, 12:5, 17:6,
  20:-1} for a cell "Unlimited". Source: cached per edition, an empty list kept 30 seconds only, new after a projection. Runner: re-extracting keeps `featureUses` whose
  entity still exists and warns with the ids of the others.
- [ ] **Step 2: See them fail, build it, see them pass.** Rows of a level table are read by level; a "-" or "—" cell means the feature isn't there yet.
- [ ] **Step 3: Commit** `feat(features): book files say how often a feature can be used`

### Task 2: The entries of both Player's Handbooks (coordinator)

**Files:** `books/canonical/phb14.json`, `phb24.json` (through the app container); Test: `Entities/FeatureUseBookTests`,
`DndMcpAICsharpFun.Tests/Entities/Recordings/feature-uses.txt`

- [ ] **Step 1: Test.** Every sentence stands in its entity's book text (letters and digits compared, case ignored). Each class and subclass feature whose text says that it, or its uses, come
  back on a rest either has an entry or stands in the test's list of exceptions with a reason (per creature, a duration, a choice that is changed, a spell slot rule).
- [ ] **Step 2: Recorded list:** every counter by class or subclass and level 1 to 20 with the maximum at ability +3, and what each rest gives back; recorded again
  only with `UPDATE_RECORDING=1`.
- [ ] **Step 3:** Write the entries, compare them with the downloaded sources, read every difference in the book. Commit
  `feat(books): use counts of both Player's Handbooks`

### Task 3: Counters and own counters

**Files:**

- Create: `Features/Campaigns/State/FeatureUseRules.cs`, `Domain/OwnCounter.cs`, a migration `HeroFeatureUses`
- Modify: `Domain/HeroState.cs`, `HeroStateRules.cs`, `HeroStep.cs`, `HeroStateAccess.cs`, `HeroStateRepository.cs`, `RestRules.cs`, `RestReads.cs`, `RestRepository.cs`
  (signatures only), `HeroJson.cs`, `HeroRepository` (import)
- Test: `Campaign/FeatureUseRulesTests`, `HeroStateRulesTests`, `HeroStateRepositoryTests`, `HeroTransfer` tests

**Interfaces (consumes):** `FeatureUse`, `IFeatureUseSource`. **Produces:**

```csharp
// Domain, on HeroState: jsonb columns, default {} and [].
public sealed record FeatureSpent(int Used, int WaitRests = 0, bool WaitDays = false);
public sealed record OwnCounter(string Id, string Name, int Max, UsesBack ShortRest, UsesBack LongRest, int Used);
Dictionary<string, FeatureSpent> UsedFeatures; List<OwnCounter> OwnCounters;

// Features/Campaigns/State
public sealed record HeroBooks(IReadOnlyDictionary<string, int?> HitDice, IReadOnlyList<FeatureUse> Uses); // replaces the hitDieByClass parameter everywhere

/// Max null = unlimited. Key of an own counter: its Id. Special is null unless the book gives a wait.
public sealed record HeroCounter(string Key, string Name, string Source, int Left, int? Max, UsesBack ShortRest, UsesBack LongRest,
    bool Own, int WaitRests = 0, int? WaitDays = null, bool CanWait = false);
public sealed record HeroFeatures(IReadOnlyList<HeroCounter> Counters, IReadOnlyList<string> WithoutCount);

public static class FeatureUseRules {
    public const int MaxOwnCounters = 20, MaxOwnName = 60, MaxOwnUses = 99;
    public static HeroFeatures Read(CharacterSheet sheet, HeroState state, IReadOnlyList<FeatureUse> uses);
}
// HeroNow gets: HeroFeatures Features
// HeroStep: SpendUse(string Key, int Amount = 1), RestoreUse(string Key, int Amount = 1), StartWait(string Key, int Rests = 0),
//           AddOwnCounter(string Name, int Max, UsesBack ShortRest, UsesBack LongRest), ChangeOwnCounter(string Id, ...same), RemoveOwnCounter(string Id)
// StepRefusal: TooMany, BadName
```

Level of a use: Class and Subclass by the class's level, Race, Subrace and Feat by the hero's level. A feat is found by name in `sheet.Features` and `Origin.OriginFeat`; the
species as `LevelUpEngine.ExtraHitPointsAsync` reads it, or from `sheet.Race`. Share that parsing, don't copy it. Names are compared trimmed and ignoring case.

- [ ] **Step 1: Failing rule tests**, one for each kind of count (number, ability with the minimum of 1, proficiency, per level, by level, 1 + ability), and:
  Rage 2 → 3 at level 3 with used kept; unlimited; Dread Ambusher with Wisdom -1 has one; the shared 2014 pool of cleric 6 / paladin 4 has two, a 2024 hero has two
  counters; a `Change` below its level does nothing; a `Kind.Unknown` entry stands in `WithoutCount`; a missing feature has no counter; Lay on Hands spends 7 of 25 in one step.
- [ ] **Step 2: Failing step and repository tests:** spend, give back, both refusals, `StartWait` (2d4 rolled by the repository through `IRandomSource`: the counter is empty until that many
  long rests), own counters (add, change, remove, name 1 to 60, uses 1 to 99, the 21st refused, `Id` made by the server), who may (owner, Owner, Co-DM; not a viewer, not another
  player), allowed in a fight, one announcement, two at once on the last use (gate). Export and import carry both columns and refuse values out of range; a copied hero starts
  with full counters and keeps the definitions of its own counters.
- [ ] **Step 3: Build, see them pass, commit** `feat(heroes): limited features have counters`

### Task 4: Rests

**Files:** Modify `RestRules.cs`, `RestReads.cs`, `RestRepository.cs`, `RestLog.cs`; Test: `RestRulesTests`, `RestRepositoryTests`, `RestLogTextTests`

**Interfaces (produces):**

```csharp
public sealed record CounterBack(string Key, string Name, int Back);
// RestGains gets: IReadOnlyList<CounterBack> Uses, IReadOnlyList<SlotsLeft> stays for slots, int ExtraHp
/// What the player decides at the end of a short rest. Slots: per use key, slot level -> number. Points: keys of RecoversHalfLevelOf uses.
public sealed record ShortRestOptions(IReadOnlyDictionary<string, IReadOnlyDictionary<int, int>>? Slots = null,
    IReadOnlyList<string>? Points = null, bool ExtraDie = false);
public sealed record SlotChoice(string Key, string Name, int Levels, int UpTo);        // offered while the use is left and a slot is used
public sealed record PointChoice(string Key, string Name, string Of, int Back);
public sealed record ExtraDieChoice(string Name, int Size);                             // the largest die among the campaign's heroes and the hero itself
// HeroRestRead gets: IReadOnlyList<SlotChoice> SlotChoices, IReadOnlyList<PointChoice> PointChoices, ExtraDieChoice? ExtraDie
RestRules.FinishShort(sheet, state, books, edition, ShortRestOptions options, int extraDieSize, int extraFace)
RestRepository.FinishShortAsync(long heroId, ShortRestOptions options, CancellationToken ct)
// RestRefusal: WrongSlots
```

- [ ] **Step 1: Failing tests:** 2024 Second Wind 0 → 1 on a short rest, full on a long one; 2014 Rage nothing on a short rest; Font of Inspiration at bard 5 and not at 4;
  Sorcerous Restoration 2014 gives 4 points, 2024 half the level when chosen and is then used; Arcane Recovery of a level 6 wizard: three levels together, none of level 6, never more
  than used, nothing else changes when refused; the extra die only when at least one Hit Die was rolled in this rest and never above the maximum; Tireless lowers exhaustion by one;
  a waiting counter counts one long rest down and is full at zero; `WaitDays` isn't given back by a rest; own counters by their own rule; a party rest gives each hero's
  counters back and "Finish for everyone" leaves the choices unused; the journal line says "3 feature uses", and an old entry without the number still reads.
- [ ] **Step 2: Build, see them pass, commit** `feat(rests): rests give feature uses back`

### Task 5: Pages

**Files:** Modify `HeroPageModel.cs`, `IHeroPageSource.cs`, `HeroNowPanel.razor`, `RestPanel.razor`, `PartyRestCard.razor`, the rules' text classes, `wwwroot/app.css`; Create
`CompanionUI/Components/HeroCounters.razor`; Test: `HeroPageModelNowTests`, `HeroNowPanelTests`, rest panel and party card tests

- [ ] **Step 1: Failing tests**, then build. "Features" in the Now panel: one line a counter: name, "2 of 3", "−" and "+"; a maximum above 10 also gets an amount field; what a rest gives back
  as a short muted text ("short rest: 1, long rest: all"); own counters marked "own" with Edit and Remove (Remove asks once); "+ Own counter" opens a small form. `WithoutCount`: "Name: count
  not in the books" with "Add a counter", which fills in the name. "Used its strongest form" (`CanWait`) starts the wait and then says "back after 5 long rests" or "back after 7
  days". Whoever may not change the state sees numbers without buttons. More than about eight lines scroll inside the list.
- [ ] **Step 2: Rest dialog:** the uses that come back in the list of gains; at the end of a short rest one row a choice (slots with "−" and "+", levels left to pick, a tick for points and
  for the extra die, which names its feature). A live reload never resets a choice being made or a form being typed.
- [ ] **Step 3: Commit** `feat(heroes): counters on the hero page and in the rests`

### Task 6: Finish (coordinator)

- [ ] Final review by a fresh agent, full suite, rule tables rebuilt for both books, app rebuilt, browser at 1280 and 390 px with temporary heroes of both editions, README credit, CLAUDE.md,
  `book-ingestion` skill, design.md and tasks.md brought in line, archive.
