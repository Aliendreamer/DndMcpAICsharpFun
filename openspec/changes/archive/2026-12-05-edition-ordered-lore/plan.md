# Edition-Ordered Lore Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: superpowers:subagent-driven-development. Steps use `- [ ]`.

**Goal:** Lore slots in edition-ranked search results put the chat's edition first.

**Architecture:** One change in `EditionOrder.Prefer`: Lore keeps the slots Lore held, filled in edition order (the
preferred edition, or no edition, first; stable relevance order within each edition).

**Tech Stack:** .NET 10, xUnit + FluentAssertions.

**Spec:** `openspec/changes/edition-ordered-lore/design.md` and `specs/chat-edition/spec.md`.

## Global Constraints

- Warnings are errors. Edit `.cs` with Serena only. Work on `main`.
- Non-Lore ordering (including the other-edition reservation, `OtherEditionSlots`) is unchanged; existing
  `EditionOrder` tests stay green unchanged, except the one that pins "Lore keeps relevance order across editions",
  which flips to the new rule.
- No reservation for other-edition Lore.

## Review Focus

- All Lore of one edition: output identical to today.
- Lore with a null edition counts as preferred.
- The result length and the Lore slot positions never change.

### Task 1: Edition-ordered Lore slots

**Files:** Modify `Features/Retrieval/EditionOrder.cs` (`Prefer`); test `DndMcpAICsharpFun.Tests/**/EditionOrderTests.cs`
(find it), plus one `search_entities` test in `DndMcpToolsTests` with the basilisk shape.

- [ ] **Step 1: Failing tests**
  - `Lore_slots_put_preferred_edition_first`: hits `[Lore 2024 "Basilisk", Lore 2014 "Basilisk", Monster 2014]`,
    preferred 2014 → `[Lore 2014, Lore 2024, Monster 2014]`.
  - `Lore_with_unknown_edition_counts_as_preferred`.
  - `Lore_of_one_edition_is_unchanged`.
  - `Search_entities_basilisk_in_2014_chat_leads_with_2014` (DndMcpToolsTests, edition "2014"): the first row is a
    2014 entry.
- [ ] **Step 2:** Run. Expect FAIL.
- [ ] **Step 3:** Implement in `Prefer`.
- [ ] **Step 4:** Full suite PASS, 0 warnings. **Commit** `fix(retrieval): order lore by the chat's edition`.
