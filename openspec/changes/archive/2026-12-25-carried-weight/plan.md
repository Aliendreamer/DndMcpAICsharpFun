# Carried weight: implementation plan

**Goal:** a hero's equipment has quantities, marks and weights, the hero has coins, and too much weight slows it.

**Architecture:** the sheet holds lines, `HeroStates` holds coins, one Postgres table holds every known weight (from the book entries and from the list `itemWeights`), and one pure
class works out the load. Pages and `RollService` ask that class; nothing it says is stored.

**Spec:** `proposal.md`, `design.md` and `specs/` in this folder. They decide where this plan is silent.

## Global constraints

- Work on `main`. Serena for every tracked file, literal mode, `git diff` before each commit. No sed or python on code, no `git stash`, no push, no subagents.
- No magic strings: enums, parsed once at the boundary. New `.cs` files end without a newline. Warnings are errors.
- Tests: only our logic, a table of values is one test with an `AssertionScope`, write the test first and see it fail. Run only the affected classes, never the whole suite.
- Applied migrations are never edited. A write announces after its commit through `CampaignWriter`.
- A weight is a `decimal` in pounds. Unknown is `null`, never 0. No item name and no weight in code.
- Strength 0 (an empty sheet) has no limit and is never slowed.

## Review focus

- A sheet saved as plain names, as objects, and mixed; equal names in other letter case; a line with quantity 0 or a null name must not make the sheet unreadable.
- Two devices adding coins at once: both count. Taking more than there is changes nothing.
- An unknown weight never slows a hero and is always named.
- The variant switched on, then the campaign's edition changed to 2024: no effect is left.
- A practice hero, a dead hero, an old version of the sheet, "View as".

## Task 1: equipment lines

**Files:** create `Domain/EquipmentLine.cs`, `Domain/EquipmentLinesConverter.cs`; change `Domain/CharacterSheet.cs`, every reader of `Equipment` (`DiceBox`, `EquipmentPicker`,
`HeroDetail`, `HeroEditor`, `BastionService`, `RollService`, `PartyService`, `LevelUpEngine.Items`, `CharacterResolutionService`), `Features/Campaigns/HeroJson.cs`.

**Produces:**

- `sealed record EquipmentLine(string Name, int Quantity = 1, bool Carried = true, decimal? Weight = null)` with an implicit conversion from `string`, `MaxQuantity = 9999`, `MaxWeight = 100000`.
- `CharacterSheet.Equipment` is `List<EquipmentLine>`; `CharacterSheet.EquipmentNames` (`[JsonIgnore]`, trimmed, non-blank, distinct ignoring case) for all who only need names.
- `static class EquipmentLines { static void Add(List<EquipmentLine> lines, string name, int quantity = 1); }`: raises the first carried line with that name and no own weight, else adds one.
- The converter reads strings and objects. Strings with the same name become one line. It writes a line with quantity 1, carried and without weight as a plain string, so an old
  file and an old version stay as they were. Out-of-range numbers are brought into range on read; blank names are dropped.
- `HeroJson.Read` refuses a file with a quantity or weight out of range, with one plain message (it checks the JSON, before the converter mends it).

**Tests:** converter table (names, objects, mixed, duplicates, broken values, round trip); import and export with quantities and with plain names; Bastion gives a second one: quantity 2.

## Task 2: the weights

**Files:** `Domain/Entities/CanonicalItemWeight.cs`, `CanonicalJsonFile`, `CanonicalJsonLoader` (check), `CanonicalJson` (leave out when empty), `ProgrammaticExtractionRunner` (keep the
list), `StructuredFactProjector`, `Domain/StructuredFacts.cs`, `AppDbContext`, a migration, `Features/Resolution/ItemWeightSource.cs`, the counts of "Rebuild rule tables".

**Produces:**

- `enum ItemWeightOrigin { Entry, BookText, FiveTools, Foundry, Confirmed }`, best first.
- `sealed record CanonicalItemWeight(string EntityId, decimal Pounds, ItemWeightOrigin Origin, string? Sentence = null, string? Note = null)`; the property `itemWeights` of a book file.
  The loader refuses an unknown entity, a second entry for one entity, a negative weight, `Origin.Entry`, and `BookText` without a sentence.
- Table `ItemWeights` (`Edition`, `SourceBook`, `Name`, `Pounds numeric` or null, `Origin` or null), unique on (`SourceBook`, `Name`), no row-level security, like `FeatureUses`. The projector
  writes one row for every Item, Weapon, Armor and MagicItem name of the book: its `fields.weight` (origin `Entry`), else the list's, else null. For one name in one book the best origin
  wins, and a twin without a weight doesn't hide the one with it.
- `interface IItemWeightSource { Task<WeightBook> GetAsync(CancellationToken ct); }`, cached like `FeatureUseSource`.
- `sealed class WeightBook { decimal? Of(string name, DndVersion edition); }`: the name in the edition (any of its books that knows it); only when the edition has no such item, the other
  edition; else the plain item of "Name +N" the same way. An item the edition has without a weight stays unknown: Demon Armor is plate in 2014 and any armour in 2024.

**Tests:** projector (list, entry, twin, second run, removed entry); `WeightBook` table; loader refusals; one test over the real book files like `FeatureUseBookTests` (each entry's entity
exists and has no weight of its own, each `BookText` sentence stands in the text of the same book file; a printed table line with a dash is a weight of 0).

## Task 3: rules, coins, the switch

**Files:** `Features/Campaigns/State/CarryingRules.cs`, `Domain/HeroState.cs`, `Domain/Coins.cs`, `HeroStep`, `HeroStateRules`, `HeroStateAccess`, `HeroStateRepository`, `HeroJson`,
`HeroRepository.CopyToCampaignAsync`, `Domain/Campaign.cs`, `CampaignRepository`, `CampaignAccess`, a migration.

**Produces:**

- `enum Coin { Copper, Silver, Electrum, Gold, Platinum }`; `sealed record Coins(int Copper = 0, int Silver = 0, int Electrum = 0, int Gold = 0, int Platinum = 0)` with `Max = 1_000_000`, `Total`,
  `Pounds` (total / 50).
- Five integer columns on `HeroStates` with one check constraint (0 to 1,000,000); `HeroState.Coins` maps to them. `Copy`, `SaveAsync` and the hero file carry them.
- `HeroStep.AddCoins(Coin Coin, int Amount)`, `HeroStep.TakeCoins(Coin Coin, int Amount)`; `StepRefusal.NotEnough`; over the maximum is `InvalidAmount`. They don't wait for a fight.
- `Campaigns.UsesEncumbrance` (default false); `CampaignRepository.TrySetUsesEncumbranceAsync(long id, long userId, bool uses)` for the Owner's live 2014 campaign; a change of the edition to
  2024 clears it; on `CampaignAccessInfo` as `UsesEncumbrance`.
- `enum LoadBand { Free, Encumbered, HeavilyEncumbered, OverLimit, OverDrag }`.
- `sealed record CarriedLoad(decimal Pounds, int Limit, IReadOnlyList<string> Unknown, LoadBand Band, bool Variant)`.
- `CarryingRules.For(CharacterSheet sheet, Coins coins, WeightBook weights, DndVersion edition, bool variant) : CarriedLoad?` (null without a Strength; `variant` counts only in 2014).
- `CarryingRules.Speed(DndVersion edition, int sheetSpeed, int exhaustion, CarriedLoad? load) : (int Speed, bool Slowed)`: less 10 or 20, then exhaustion, then at most 5 over the limit.
- `CarryingRules.Hinders(CarriedLoad? load, Ability? ability) : bool`: variant, more than 10 times (20 times with a doubling trait), Strength, Dexterity or Constitution.
- The traits that double: found by name in `sheet.Features`; a test finds every species trait and subclass feature in the book files whose text says "one size larger" for carrying, or that the
  carrying capacity is doubled, and compares.
- `HeroNow.Coins`; `HeroNowRead.Load`.

**Tests:** `CarryingRules` tables on each border (exactly at a limit is not over it), both editions, trait, variant, unknown items; coin steps; who may change coins and the switch (owner, DM,
other player, viewer) against the database; copying keeps the coins of now.

## Task 4: rolls

**Files:** `RollBonuses`, `RollService`, the roll's log payload, `ConditionRules.RollText` or a caller of it, `DiceBoxRules`, `CampaignLogRepository`, `SimulateModel`.

**Produces:** `RollBonuses.AbilityUsed(CharacterSheet sheet, RollPurpose purpose, WeaponInfo? weapon) : Ability?` (initiative is Dexterity; a spell attack, a death save, damage and a free roll have
none). `RollService` reads the load only for a 2014 campaign with the variant and a roll with one d20; a heavy load is one more disadvantage in `ModeOf`, and the roll and the log name
"Heavily encumbered". Preview and Simulate do the same.

**Tests:** ability table; a heavily encumbered Dexterity save, a Wisdom save, together with advantage, the variant off.

## Task 5: pages

**Files:** `EquipmentPicker`, `HeroDetail`, `HeroPageModel`, `HeroEditor`, `HeroNowRows`, `HeroNowPanelRules`, `SimulatePanel`, `CampaignDetail` (switch beside the edition, 2014 only), `wwwroot/app.css`.

**Produces:** in edit mode one row per line: name, quantity, "Carried" tick box, weight (the known one as placeholder), attuned toggle, remove. In view mode the same as text. Under the list:
carried weight of limit, "without X, Y: weight unknown", and the reason when too heavy. Coins with an amount field, Add and Take in the shared rows, so the hero page and the Game table's Hero
tab have them. Speed names its reason. No page scrollbar; phone width works.

**Tests:** the model with the fake source: typed quantity is kept on a live reload, coins refused with the reason. A page test only for who sees the switch and the coin buttons.

## Task 6: finish (coordinator)

The weights in the book files and "Rebuild rule tables"; browser check with temporary heroes; README credit, CLAUDE.md; whole suite once; commit; archive.
