# Entity Related Lore Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Every non-Lore entity carries a reviewable `relatedLore` list of its own book's Lore ids. Lore is offered as one
line on every lookup, and returned in full only when `get_entity` is called with `includeLore: true`.

**Architecture:**
- A pure linker computes the links at the end of `OverrideMerger.Apply`. A `relatedLore` override replaces the result.
- The list rides on `EntityEnvelope` into the Qdrant payload. A payload-only admin sync updates points that already
  exist.
- `DndMcpTools.get_entity` and the entity search results render the offer line and, on request, the lore.

**Tech Stack:** .NET 10, System.Text.Json, Qdrant.Client, xUnit + FluentAssertions, Testcontainers Qdrant/Postgres.

**Spec:** `openspec/changes/entity-related-lore/design.md` and `specs/entity-related-lore/spec.md`. Read them before each
task.

## Global Constraints

- Warnings are errors: build with 0 warnings. Edit `.cs` and `.razor` with Serena only. Work on `main` and commit per
  task.
- Links stay within one book. Lore is never linked to Lore. Declined Lore is never linked. An entity with no link has
  `relatedLore: []`, and a Lore entity has none (`null`, omitted from JSON).
- Entity `canonicalText` and embeddings never change. The sync must not re-embed.
- Evidence tiers, in this order: exact normalised name → family (the Lore entry comes before the entity in book order,
  within its section, and stops at the next family-level Lore) → follow-on (Lore directly after a linked Lore on the same
  or next page, up to the next non-Lore entity). A follow-on that crosses pages adds the check `lore-link-by-page`.
- Normalise names with the existing `NamedEntityLookup.Normal` (`Features/Retrieval/Entities/NamedEntityLookup.cs:261`).
- Offer line, exact format: `Lore available: <Name> (p.<page>), <Name> (p.<page>)`. Omit `(p.N)` when there is no page.
- Lore header, exact format: `[Lore: <Name>, p.<page>]`. Lore text goes in book order, inside the existing
  14000-character budget, and lore is cut before entity text.
- Payload key: `related_lore` (string list).
- Any new admin route updates `DndMcpAICsharpFun.http` and `dnd-mcp-api.insomnia.json` in the same commit.
- Markdown edits must pass `pnpm lint:md`.
- `dotnet` needs `dangerouslyDisableSandbox: true`, and the Qdrant/Postgres tests need Docker.

## Review Focus

- An entity whose name equals a Lore name in another book only: no link. Test in Task 2.
- "Dragons"-style family lore must not attach to dragons of a later family section; the black dragon lore must not link
  the blue dragons. Test in Task 2, on real mm14 pages.
- A declined Lore entity (lead-in or junk) is never linked. Test in Task 2.
- `includeLore: true` on a huge entity: the entity stays whole, the lore is cut, and the total stays under budget. Test in
  Task 4.
- An old canonical file, or an old Qdrant point, without `relatedLore`/`related_lore` loads as `null` and serves no offer
  line, with no error. Test in Tasks 1 and 3.

---

### Task 1: `RelatedLore` on the envelope, plus the override root

**Files:**
- Modify: `Domain/Entities/EntityEnvelope.cs`, `Features/Ingestion/Programmatic/OverrideMerger.cs` (`GetCurrent`,
  `TryGetValue`, `Set`)
- Regenerate: `Schemas/canonical/*.schema.json` (the build does it; delete `obj/canonical-schemas.stamp` if needed)
- Test: `DndMcpAICsharpFun.Tests/Programmatic/OverrideMergerTests.cs`

**Interfaces:**
- Produces: `EntityEnvelope.RelatedLore` (`IReadOnlyList<string>?`, the last positional parameter with default `null`,
  `[JsonIgnore(WhenWritingNull)]`). The `relatedLore` override field takes a JSON array of strings; anything else fails
  with `value must be an array of strings`.

- [ ] **Step 1: Failing tests**
  - `Override_relatedLore_replaces_list`: an envelope with `RelatedLore = ["a"]` and an override value `["b","c"]` gives
    `["b","c"]`.
  - `Override_relatedLore_rejects_non_array`: a string value is unapplied with that reason.
  - `Envelope_without_relatedLore_roundtrips_null`: JSON without the key deserialises to `null` and serialises with no
    key.
- [ ] **Step 2:** Run `--filter "FullyQualifiedName~OverrideMerger"`. Expect FAIL.
- [ ] **Step 3:** Implement. Drift and unapplied detection work for `relatedLore` the same way as for `name`.
- [ ] **Step 4:** Run the tests (PASS), then the full suite, and check the schemas regenerated. **Commit**
  `feat(canonical): relatedLore on entities, overridable`.

### Task 2: The lore linker

**Files:**
- Create: `Features/Ingestion/Programmatic/LoreLinker.cs`
- Modify: `OverrideMerger.Apply` (call the linker last, then re-apply `relatedLore` overrides)
- Test: `DndMcpAICsharpFun.Tests/Programmatic/LoreLinkerTests.cs`. Fixtures are small JSON excerpts copied from real
  `books/canonical/mm14.json` / `mm24.json` / `phb14.json` (pages 83, 86–89, the demon pages and one god) into
  `DndMcpAICsharpFun.Tests/Programmatic/Fixtures/lore/`.

**Interfaces:**
- Produces: `public static class LoreLinker { public static IReadOnlyList<EntityEnvelope> Link(IReadOnlyList<EntityEnvelope> bookInFileOrder); public const string ByPageCheck = "lore-link-by-page"; }`
  - It returns every entity, with `RelatedLore` set on non-Lore entities.
  - A page-crossing follow-on adds an `EntityCheck` named `ByPageCheck` to the entity.
  - Book order is the file order.

- [ ] **Step 1: Failing tests**, using the real excerpts:
  - `Doppelganger_links_its_lore` → contains `mm14.lore.doppelganger`.
  - `Black_dragon_family_links_all_ages`: wyrmling, young, adult and ancient black all list the black-dragon lore.
    `Blue_dragons_do_not_get_black_lore`.
  - `Demon_family_links`: a demon stat block lists the demon family lore of its section.
  - `Follow_on_subsections_link_on_same_page`, and `Follow_on_crossing_page_flags_check`.
  - `Declined_lore_never_linked`. `Other_book_lore_never_linked` (two books passed separately). `Lore_entities_get_null`.
  - `Unlinked_entity_gets_empty_list` (a phb14 feat). A race and a god example each link their same-name lore when
    present.
- [ ] **Step 2:** Run. Expect FAIL.
- [ ] **Step 3:** Implement the tiers exactly as in Global Constraints. Choose the family-word rule yourself, but it must
  pass the dragon and demon tests.
- [ ] **Step 4:** Wire it into `OverrideMerger.Apply`. Test
  `Apply_links_then_relatedLore_override_wins`: the linker finds X, an override sets `[]`, and the result is `[]`.
- [ ] **Step 5:** Run (PASS), then the full suite. **Commit** `feat(canonical): link entities to their book's lore`.

### Task 3: Payload and sync

**Files:**
- Modify: `Infrastructure/Qdrant/EntityPayloadFields.cs` (`RelatedLore = "related_lore"`)
- Modify: `Features/VectorStore/Entities/QdrantEntityVectorStore.cs` (write ~:258, read ~:352)
- Modify: `IEntityVectorStore` (+ `SetRelatedLoreAsync`)
- Modify: `Features/Admin/BooksAdminEndpoints.cs` (new route `POST /books/{id:int}/sync-related-lore`)
- Modify: `DndMcpAICsharpFun.http`, `dnd-mcp-api.insomnia.json` (targeted insert, never re-serialised; check it still
  parses)
- Test: the existing Qdrant integration fixture (`VectorStore/Entities/QdrantFixture.cs`), and an endpoint test next to
  `ExtractProgrammaticEndpointTests`

**Interfaces:**
- Produces: `Task<int> SetRelatedLoreAsync(IReadOnlyDictionary<string, IReadOnlyList<string>> byEntityId, CancellationToken ct)`.
  It sets the payload only, by point id, and returns the number of points updated.
- The route reads `books/canonical/<slug>.json` and calls it for every non-Lore entity. It returns `{"updated": N}`.
  It returns 404 for an unknown book and 409 when there is no canonical file.

- [ ] **Step 1: Failing tests**
  - Upsert an envelope with `RelatedLore`, `GetByIdAsync` returns it.
  - A point upserted without the key reads back as `null`.
  - `SetRelatedLoreAsync` changes the payload, and the stored vector is unchanged: compare the vector before and after
    with `WithVectors`.
  - The endpoint returns `updated` equal to the number of non-Lore entities.
- [ ] **Step 2:** Run. Expect FAIL.
- [ ] **Step 3:** Implement. The point id maps to the entity id the same way upsert does.
- [ ] **Step 4:** Run (PASS), then the full suite. Update `.http` and Insomnia. **Commit**
  `feat(entities): related_lore payload and sync route`.

### Task 4: Serving lore on request

**Files:**
- Modify: `Features/Mcp/DndMcpTools.cs` (`get_entity` ~:401, `search_entities` ~:70 result rendering)
- Modify: `Features/Retrieval/Entities/EntityRetrievalService.cs` (only if the offer line or lore fetch belongs there)
- Update: the chat tool snapshot (`DndMcpAICsharpFun.Tests/Chat/Snapshots/*`). The diff must be limited to the new
  `includeLore` property; regenerate it with `UPDATE_CHAT_TOOL_SNAPSHOT=1`.
- Test: `DndMcpAICsharpFun.Tests/Entities/Mcp/DndMcpToolsTests.cs`

**Interfaces:**
- Consumes: `EntityEnvelope.RelatedLore` (Task 1); `entityService.GetByIdAsync` for each lore id.
- Produces: `get_entity(string id, int? part = null, string? section = null, bool includeLore = false, CancellationToken ct = default)`.
  The parameter description is: `Also return this entry's lore (behaviour, history, ecology, society) from its book`.

- [ ] **Step 1: Failing tests**
  - `Get_entity_offers_lore_line`: the exact line `Lore available: Doppelganger (p.83)`, and no lore text.
  - `Get_entity_includeLore_appends_lore_with_header`: `[Lore: Doppelganger, p.83]` followed by its text.
  - `IncludeLore_with_no_links_is_plain`.
  - `IncludeLore_respects_budget_entity_first`: a 13,500-character entity plus a 5,000-character lore gives the whole
    entity and cut lore, with total ≤ 14000.
  - `Search_entities_rows_carry_offer_line`.
  - `Missing_lore_id_is_skipped`: an id that is not in the index is left out silently.
- [ ] **Step 2:** Run. Expect FAIL.
- [ ] **Step 3:** Implement. Regenerate the snapshot, then check that `git diff` on the snapshot shows only `includeLore`.
- [ ] **Step 4:** Run the full suite (PASS). **Commit** `feat(mcp): get_entity offers lore and returns it on request`.

### Task 5: Persona, data, live check (controller-led)

**Files:**
- Modify on disk: `Config/personas/companion.md` (git-crypt; NOT committed by the agent). Add one line: for questions
  about a creature's or thing's behaviour, history, ecology, society or what it is like, call `get_entity` with
  `includeLore: true`.
- Data: `books/canonical/*.json` after `apply-overrides` for every registered book; commit them.

- [ ] **Step 1:** Rebuild the app. Run apply-overrides for every book inside the container, so the admin key never
  leaves it. Commit the canonical files, and spot-check 20 random links in each monster book.
- [ ] **Step 2:** Run `sync-related-lore` for every book. Live `get_entity` for the doppelganger, with and without
  `includeLore`.
- [ ] **Step 3:** Run the reference lore cases with `--manual` (minutes). Ask the owner before a full eval.
