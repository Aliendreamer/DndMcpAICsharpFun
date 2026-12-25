# Canonical Data Gap Audit Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: superpowers:subagent-driven-development, task by task. Steps use checkbox (`- [ ]`) syntax.

**Goal:** One command writes a report of what four other projects hold that our book files lack or hold differently. Nothing is filled.

**Architecture:** Console `Tools/GapAudit`: book files -> `OurEntity`; a reader per source -> `SourceEntry`; `Matcher` pairs; `FieldComparer` classifies; `ReportWriter` writes markdown.

**Spec:** `design.md` and `specs/` beside this file. No owner stop between the readers.

## Global Constraints

- Serena for tracked code. Warnings are errors, new `.cs` files end without a newline, versions only in `Directory.Packages.props` (`dotnet add package`, never a guessed version). `dotnet` runs with the sandbox off.
- The console only reads `books/canonical` and the source folders, and writes one file, `--out`. It never downloads or runs a source file. The operator downloads into `scratch/gap-sources/<source>/` (`/scratch/` in `.gitignore`).
- Aurora and MPMB: facts only. The repository is public: a sample is an entity name plus a scalar or short array of at most 40 characters; no prose from any source.
- Reuse `CanonicalJsonLoader` and `EntityNameKey.Normalize`.
- Never `git stash` or `git add -A`; never read `Config/appsettings.Production.json` or `.env`. Commits on `main`, ending `Co-Authored-By: Claude Opus 5.6 <noreply@anthropic.com>`.

## Review Focus

- A value in a file list (`itemWeights`: 160 of them already came from Foundry) is not a gap (Tasks 1, 2).
- A field a review removed (`"value": null`, 36 today) is not offered again; declined entities (1,352) are neither matched nor counted (Task 1).
- A reprint in several books is never paired by chance (Task 1).
- A wrong folder fails loudly, never an empty "no gaps" report (Task 3).
- No JavaScript is executed (Task 5).

---

### Task 1: Project, our corpus, matching

**Files:** create `Tools/GapAudit/{GapAudit.csproj,Program.cs,Model.cs,OurCorpus.cs,Matcher.cs}` (csproj like `Tools/ProjectTables`, `RootNamespace` `DndMcpAICsharpFun.Tools.GapAudit`, `Program` inside that namespace);
modify `DndMcpAICsharpFun.slnx` (folder `/Tools/`), the test csproj (ProjectReference, like ModelEval). Test: `DndMcpAICsharpFun.Tests/GapAudit/MatcherTests.cs`.

**Produces:**

- `enum SourceId { Foundry, Aurora, MpmbImports, MpmbSheet }`
- `sealed record SourceEntry(SourceId Source, DndVersion Edition, EntityType Type, string Name, string? RaceName, string? BookSlug, IReadOnlyDictionary<string, JsonElement> Fields, IReadOnlyList<string> NotCompared)`
- `sealed record OurEntity(EntityEnvelope Envelope, string Slug, DndVersion Edition, IReadOnlySet<string> Removed, IReadOnlyDictionary<string, JsonElement> FileListValues)`
- `static Task<IReadOnlyList<OurEntity>> OurCorpus.LoadAsync(string canonicalDir, CancellationToken ct)`
- `sealed record MatchResult(IReadOnlyList<(OurEntity Ours, SourceEntry Theirs)> Pairs, IReadOnlyList<SourceEntry> Unmatched, IReadOnlyList<SourceEntry> Ambiguous)`
- `static MatchResult Matcher.Match(IReadOnlyList<OurEntity>, IReadOnlyList<SourceEntry>)`

Rules: corpus = `*.json` without `.overrides/.report/.errors/.warnings/.progress`, minus `dragonborn-slice` and `system-reference-document` (both named in the report). `FileListValues`: `weight` = `pounds` from `itemWeights`, `startingEquipment` from that list.
Match on edition + normalised name + type, where Item, MagicItem, Weapon and Armor are one group (+ race name for Subrace). One candidate = pair. Several: the one whose `Slug` equals `BookSlug`, else ambiguous.

- [ ] Step 1: `MatcherTests`: same name in two editions pairs with its own; subrace under two races pairs by race; two reprints pair by book slug and are ambiguous without one; an Item entry pairs with our MagicItem;
  `OurCorpus` over a temp folder leaves out a `Declined` entity, puts an override `{field:"fields.trait", value:null}` into `Removed`, and an `itemWeights` entry into `FileListValues`.
- [ ] Step 2: `dotnet test --project DndMcpAICsharpFun.Tests --filter-class "*MatcherTests*"` fails to build; implement; it passes. Commit.

### Task 2: Comparer

**Files:** create `Tools/GapAudit/{FieldComparer.cs}`. Test: `GapAudit/FieldComparerTests.cs`.

**Produces:** `enum FieldState { Agree, Added, Disagree, HeldElsewhere, RemovedByReview }`; `static IReadOnlyList<(string Field, FieldState State)> FieldComparer.Compare(OurEntity, SourceEntry)`.

1. Only the keys of `SourceEntry.Fields` (already our names). Empty (`null`, `""`, `[]`, `{}`) is not held; theirs empty = no row.
2. Ours empty: in `Removed` -> `RemovedByReview`; in `FileListValues` -> compare with that value (`weight`: `Agree`/`Disagree`; `startingEquipment`: `HeldElsewhere`); else `Added`.
3. Both held: numbers compare as numbers (`"7"` = 7, `1.0` = 1), strings ignore case, string arrays ignore order; unequal = `Disagree`. Readers deliver values already in our shape.

- [ ] Step 3: one table test in an `AssertionScope`, a row per rule. Implement, `--filter-class "*FieldComparerTests*"` passes, commit.

### Task 3: Report and the Foundry reader (first usable report)

**Files:** create `Tools/GapAudit/{AuditArgs.cs,ReportWriter.cs,Sources/FoundrySource.cs}` (+ `YamlDotNet`), finish `Program.cs`; create `docs/audits/canonical-data-gaps.md` (generated). Tests: `GapAudit/{FoundrySourceTests,AuditRunTests}.cs` with fixtures we write.

Args: `--canonical` (default `books/canonical`), `--out` (required), `--foundry`, `--aurora`, `--mpmb-imports`, `--mpmb-sheet <dir>`, `--types a,b`, `--fields x,y`. No source, an unknown type, or a folder giving no entry: exit 1 with the reason, no report.
Report: licences (Foundry "content CC-BY-4.0, credit required; code MIT"; Aurora and safety-orange "no licence stated"; record sheet "GPL-3.0, facts only"); per source and type matched/unmatched/ambiguous; a table `field | added | disagree | held elsewhere | removed | 3 samples`, sorted by added;
keys read but not compared with counts; unmatched and ambiguous names; "feature use counts and prose are not compared". Stable order, no timestamp.

Foundry shapes (verified 2026-12-25): folders under `packs/_source`: `items equipment24 tradegoods spells spells24 monsters actors24 feats24 races origins24 classes classes24 backgrounds`; each file one entry with `name`, `type`, `system`. Edition = `system.source.rules`. Read only `system.source.license: CC-BY-4.0`.

- items: `system.weight.value` (`units: lb`) -> `weight`; `price.value` + `denomination` -> `value` in copper; `rarity`; `attunement: required` -> `reqAttune` true (compared as held/not held); `uses.max` -> `charges`; `uses.recovery[].period` -> `recharge`.
- spells: `system.level` -> `level`; `system.school` (`evo`) -> our letter (`V`).
- monsters (`type: npc`): `attributes.hp.max` + `formula` -> `hp {average, formula}`; `attributes.ac.flat` -> `ac [n]` (only when set); `details.cr` 0.25 -> `"1/4"`; `abilities.<str..cha>.value` -> `str`..`cha`.
- classes: `system.hd.denomination` (`d12`, 2024) or `system.hitDice` (2014, read the value in the first file) -> `hd`.

- [ ] Step 4: tests: one item, one spell and one monster fixture map as above, a non-CC-BY entry is left out; `AuditRunTests`: report has the added field and licence, inputs' bytes unchanged, `--types Spell` leaves Monster out, an empty source folder fails. Implement, pass, commit.
- [ ] Step 5: `gh repo clone foundryvtt/dnd5e scratch/gap-sources/foundry -- --depth 1`; `dotnet run --project Tools/GapAudit -- --foundry scratch/gap-sources/foundry/packs/_source --out docs/audits/canonical-data-gaps.md`; `pnpm lint:md` -> `0 error(s)`.
  Check: Wand of Fireballs agrees on weight 1; magic-item `weight` added is small (the Foundry weights are already in `itemWeights`). Read ten added and ten disagreeing rows against the source files; fix mapping errors. Commit.

### Task 4: Aurora reader

**Files:** `Sources/AuroraSource.cs`, `GapAudit/AuroraSourceTests.cs` (XML fixture). Clone `AuroraLegacy/elements` into scratch. Read `core/` and `supplements/`, not `unearthed-arcana/`.

Shape (verified): root `elements`, `element[@name @type @source @id]`, values in `setters/set[@name]`. `source` is a book title (`Player’s Handbook (2024)`, curly apostrophe); ending `(2024)` or `(2025)` = 2024. A table maps the core titles to our slugs.

- `Magic Item`, `Item`: `weight/@lb` -> `weight`; `cost` + `@currency` -> `value` in copper; `rarity` (lower case); `attunement` -> `reqAttune`; `charges`.
- `Spell`: `level`; `school` (full word -> our letter); `isRitual` -> `ritual`; `isConcentration` -> `concentration`.
- `Companion` (the creatures of `monster-manual*/creatures.xml`): `hp` `"3 (1d6)"` -> `{average, formula}`; `ac`; `challenge` -> `cr` (read the value form first); `strength`..`charisma` -> `str`..`cha`.
- `Class`: `hd` (`d12`; fit to our `hd` shape). Every other setter is counted as not compared. `description` and `sheet` are never read.

- [ ] Step 6: fixture test (one 2014, one 2024, one unmapped setter); implement; run with `--aurora`; spot-check ten rows; commit.

### Task 5: MPMB reader (both sources) and finish

**Files:** `Sources/MpmbSource.cs` (+ `Acornima`), `GapAudit/MpmbSourceTests.cs` (JS fixture). **Parse to a syntax tree; never execute** (no `node`, no eval). Take only literal values.

Shapes (verified): record sheet `_variables/Lists{Spells,MagicItems,Gear,Creatures,Classes}.js`, objects `var Base_<X>List = { "key": {...} }` (Gear file: `Base_GearList`, `Base_WeaponsList`, `Base_ArmourList`, `Base_AmmoList`, `Base_PacksList`).
Imports: only `WotC 5e/pub_*.js` and `WotC 2024/pub_*.js` (not `legacy/`, not `all_*`), entries `<X>List["key"] = {...}` for Spells, MagicItems, Gear, Weapons, Ammo, Creature, Class.
`source: [["SRD", 210], ["D", 153]]`: tags `P`, `D`, `M` = phb14, dmg14, mm14; `PHB24`, `DMG24`, `MM24` likewise; any tag ending `24` = 2024.

- `name`, `weight` (lb), `rarity`; spells `level`, `school` (`Evoc` -> `V`); creatures `ac`, `hp`, `challengeRating` -> `cr`, `scores` [6] -> `str`..`cha`; classes `die` 12 -> `hd`.

- [ ] Step 7: test: a function value and a regex are skipped and counted, a literal weight and two editions are read. Implement; clone both into scratch; run all four; spot-check Bag of Holding weight 15; commit the report.
- [ ] Step 8: `CLAUDE.md` one line for the console; `pnpm lint:md`; one review of the whole change; whole suite once; commit; archive.
