# Class Feature Lookup Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development. Steps use checkbox
> (`- [ ]`) syntax for tracking.

**Goal:** When a question names a class or subclass feature, the model reads that feature's section: from search, from
`get_entity(section)`, and from the backstop.

**Architecture:** A pure `FeatureSections` helper finds headed sections in entry text. `NamedEntityLookup` uses it for
its heading bonus and reports the heading it matched; the backstop asks `get_entity` for that section;
`search_entities` swaps in the section for Class/Subclass hits that head a query phrase and drops a bad `type` guess.

**Tech Stack:** .NET 10, Microsoft.Extensions.AI, ModelContextProtocol server, xunit + FluentAssertions.

**Spec:** `openspec/changes/class-feature-lookup/` (proposal.md, design.md, specs/class-feature-lookup/spec.md).

## Global Constraints

- Heading forms (spec): name starts a line (optionally after `Level <n>:`), then `\n` + capital word, or `. `/`: ` +
  capital word, or (lost line break) a space + capitalised word; mid-sentence mentions never count. Case-insensitive;
  runs of space/line-break/punctuation inside the name match as one.
- Section = heading through the text before the next heading of any feature, at most 1,500 characters.
- `get_entity` `section` param: when the entry does not head it, return the whole entry as without it; `section` wins
  over `part`. Section results carry the edition tag `[2014] `/`[2024] ` like other results.
- Search changes apply to Class and Subclass results only.
- Keep `NamedEntityLookup.FindAsync`'s signature (other callers); add `FindMatchesAsync` returning
  `record NamedMatch(string Id, int Rank, string? Heading)`.
- Code edits with Serena tools (`initial_instructions` first); never edit C# with python/sed. Tests:
  `DOTNET_USE_POLLING_FILE_WATCHER=1 dotnet test DndMcpAICsharpFun.Tests --filter "FullyQualifiedName~<Name>"` (sandbox
  off). Warnings are errors. Commit on main, named paths, no stash; messages end with
  `Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>`. No HTTP route changes.

## Review Focus

1. A 2014 wrapped prose line that starts with capitalised words ("Patient Defense, and Step of the Wind. You…") must
   not end a section early or count as a heading (Task 1).
2. The class level table ("6th +3 Aura of Protection") must not count as the heading (Task 1).
3. Two entries that both head the name (2014 and 2024 Monk): chat edition decides (Task 2, existing PreferEdition).
4. `search_entities` with no Class/Subclass hits must make no extra lookups (Task 3).
5. A `type` guess that is right (Spell "Fireball") must keep its results (Task 3).

---

### Task 1: Feature sections and lookup ranking

**Files:** Create `Features/Entities/CanonicalText/FeatureSections.cs`; modify
`Features/Retrieval/Entities/NamedEntityLookup.cs`. Tests: `DndMcpAICsharpFun.Tests/Entities/FeatureSectionsTests.cs`,
existing NamedEntityLookup tests file.

**Interfaces — Produces:** `public static class FeatureSections { bool Heads(string text, string name); string?
Section(string text, string name, int maxChars = 1500); }`; `public sealed record NamedMatch(string Id, int Rank,
string? Heading)`; `Task<IReadOnlyList<NamedMatch>> NamedEntityLookup.FindMatchesAsync(string query, string?
sourceBook, CancellationToken ct, bool oneWordHeadings = true)`; `Phrases(query)` made public if Task 3 needs it.

- [ ] Tests first, with excerpts copied from the committed canonical files (`git cat-file --filters
  HEAD:books/canonical/phb14.json` / `phb24.json`, ids `phb14.class.monk`, `phb14.class.paladin`, `phb24.class.monk`,
  `phb24.class.paladin`, `phb14.subclass.way-of-the-open-hand`, `phb24.subclass.warrior-of-mercy`):
  `Heads_2014Form`, `Heads_2024Inline`, `Heads_2024LevelForm`, `Heads_MentionIsNot` (Open Hand / Warrior of Mercy),
  `Heads_LevelTableIsNot` (Review Focus 2), `Section_FlurryOfBlows2014_StopsBeforePatientDefense` (holds "spend 1 ki
  point to make two unarmed strikes", not "take the Dodge action"), `Section_WrappedProseDoesNotEndIt` (Review Focus 1),
  `Section_CappedAt1500`, `Section_NotHeaded_ReturnsNull`.
- [ ] Lookup tests: `FindMatches_MonkHeadsFlurry_OutranksOpenHand` (2014 excerpts) with `Heading == "flurry of blows"`;
  a name match has `Heading == null`.
- [ ] Implement; `NamedEntityLookup` replaces its private `Heading` regex with `FeatureSections.Heads`; `FindAsync`
  delegates to `FindMatchesAsync`.
- [ ] Focused tests, then full project; commit `feat(retrieval): recognise class feature headings in every printed form`.

### Task 2: `get_entity` section and the backstop

**Files:** modify `Features/Mcp/DndMcpTools.cs` (`get_entity`), `Features/Chat/NamedEntityBackstopChatClient.cs`,
`Extensions/ChatExtensions.cs` (delegate wiring). Tests: `DndMcpToolsTests`, `NamedEntityBackstopChatClientTests`.

**Interfaces — Consumes:** Task 1. **Produces:** `get_entity(string id, int? part = null, string? section = null)`;
backstop delegate type `Func<string, CancellationToken, Task<IReadOnlyList<NamedMatch>>>`.

- [ ] Tests: `GetEntity_Section_ReturnsOnlyTheFeature` (tagged, holds id/name/book/page/edition/section),
  `GetEntity_UnknownSection_ReturnsWholeEntry`, `GetEntity_SectionWinsOverPart`;
  `Backstop_HeadingMatch_AddsSection` (call args `{id, section}`), `Backstop_NameMatch_AddsWholeEntry`,
  `Backstop_TwoEditionsHeadIt_ChatEditionWins` (Review Focus 3).
- [ ] Implement; keep the existing cache, size cap and trace behavior.
- [ ] Focused tests, full project; commit `feat(chat): the backstop adds the named feature's section`.

### Task 3: Search shows the named feature

**Files:** modify `Features/Mcp/DndMcpTools.cs` (`search_entities`). Tests: `DndMcpToolsTests`.

**Interfaces — Consumes:** `FeatureSections`, `NamedEntityLookup.Phrases`, `entityService.GetByIdAsync`.

- [ ] Tests: `SearchEntities_ClassHeadsQueryFeature_SectionFirst` (Monk second in store order → first, text = tagged
  section), `SearchEntities_WrongTypeGuess_SearchesWithoutType` (type Spell, "Aura of Protection" → Paladin first),
  `SearchEntities_RightTypeGuess_Kept` (Review Focus 5), `SearchEntities_NoClassHits_NoExtraLookups` (Review Focus 4),
  `SearchEntities_EditionPreferenceStillApplies` (two Monks head it, `edition: "2014"` → 2014 first).
- [ ] Implement per design D5 (after the edition preference; stable; chat edition first among heading hits).
- [ ] Focused tests, full project; commit `feat(mcp): entity search shows the class feature the query names`.

### Task 4 (controller): live check

- [ ] Rebuild the app; run reference cases `ref.class.flurry-of-blows`, `ref.class.aura-of-protection`,
  `ref.class.smite-undead`, `ref.edition.flurry-2014` with `--manual`; then full reference and cross-check; record and
  tick tasks.md.
