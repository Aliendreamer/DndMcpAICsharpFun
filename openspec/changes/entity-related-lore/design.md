# Design

## Context

- Canonical entities are `EntityEnvelope` records in `books/canonical/<slug>.json`. Admin corrections live in
  `<slug>.overrides.json` and are applied by `OverrideMerger`, through `apply-overrides` and after extraction. Today an
  override can target only `name`, `canonicalText` or `fields.*`.
- `OverrideMerger` already derives entities after overrides: trim rescues, and the lead-in lore disposition.
- Entities reach Qdrant `dnd_entities` as payload plus embedded text. `get_entity` / `GetByIdAsync` read the payload and
  serve rendered text.
- Lore exists as separate `Lore` entities. In the monster books about half of them share an entity's exact name (mm14
  232/461, mm24 391/701, mpmm 271/390). Family lore ("Chromatic Dragons", "Black Dragon") and lore sub-sections are not
  name matches.
- Owner decisions (2026-12-05): approach B (store the links in canonical and keep them reviewable); lore is returned only
  when asked; no UI work, because the existing source chips and page reader open lore pages.

## Goals / Non-Goals

**Goals:**

- A deterministic, reviewable link list for every non-Lore entity in all books.
- Lore available to chat and MCP on request.
- No re-embedding.

**Non-Goals:**

- Merging lore text into entity text.
- Links across books.
- UI changes.
- Linking Lore to Lore.

## Decisions

1. **`RelatedLore` is a top-level envelope property** (`IReadOnlyList<string>?`, omitted from JSON when null). It is not
   placed under `fields`, because `fields` is typed per entity type and every type's schema would need it.
   `OverrideMerger` gains a `relatedLore` override root, beside `name` and `canonicalText`, whose value is a JSON array
   of strings.
   - Alternative: `fields.relatedLore`. Rejected because it touches every Fields schema.
2. **Linking is a derived step at the end of `OverrideMerger.Apply`**, after rescues and dispositions. It sees final names
   and pages, and it re-runs on every apply-overrides, so links follow corrected names. A `relatedLore` override is
   applied after linking and replaces the computed list.
   - Alternative: link during extraction. Rejected because links would go stale after name overrides.
3. **The linker's evidence is book order plus normalised names** (the same normalisation the named-entity lookup uses),
   in three tiers:
   - **Exact:** the Lore name equals the entity name.
   - **Family:** the Lore name's words are a suffix or head of the entity name, or the entity's type/family word. For
     example "Black Dragon" ⊂ "Adult Black Dragon", and "Demons" for an entity whose type line says demon. A family
     match is taken only when the Lore entry comes before the entity in book order, within the same section, before the
     next family-level Lore entry.
   - **Follow-on:** the Lore entries directly after a linked Lore entry, on the same or next page, until the next
     non-Lore entity.

   A "page-only" link is one where the only reason is page proximity (a follow-on that crosses pages). It is kept and
   flagged with a new check `lore-link-by-page`, which is waivable by approval.
4. **Payload sync without re-embedding.** A new admin step writes `related_lore` into the Qdrant payload of existing
   points, using the Qdrant set-payload API by entity id. Book ingestion also writes it for new ingests.
   - Alternative: a full re-ingest. Rejected because it costs GPU time on 19 books.
   - If the step becomes an HTTP route (`POST /admin/books/{id}/sync-related-lore`), the `.http` file and the Insomnia
     collection are updated in the same commit.
5. **Serving.**
   - `get_entity(id, part?, section?, includeLore?)` adds the line `Lore available: <name> (p.N), …` when `relatedLore`
     is non-empty.
   - With `includeLore: true` it appends each Lore text under a `[Lore: <name>, p.N]` header, in book order. It uses the
     same 14000-character budget, and lore is cut before the entity.
   - Entity search results add the same short line.
   - The chat traces the lore fetch like any `get_entity`, so source chips carry the lore page.
6. **Persona.** Add one line to `Config/personas/companion.md`. The file is git-crypt: edit it on disk, and the owner
   commits it. The chat tool snapshot changes because `get_entity` gains an argument. Update the snapshot in the same
   commit, with the diff limited to that argument.

## Risks / Trade-offs

- **[Family matches over-link]** "Dragons" could attach to every dragon in the book. → A family match must precede the
  entity within its section, and stops at the next family-level Lore. Tests use the real mm14 dragon pages. A review
  sample covers 20 random links per monster book.
- **[Long lore blows the prompt]** → Lore comes only on request, is budget-capped, and is cut first.
- **[Persona line changes routing]** → Run the reference lore cases with `--manual` first. Run the full eval only with
  the owner's OK.
- **[Payload sync drift after a re-ingest]** → Ingestion writes `related_lore` too, so both paths agree.

## Migration Plan

1. Deploy the code.
2. Run apply-overrides per book; the canonical files gain `relatedLore`.
3. Commit the canonical files.
4. Run the payload sync per book.
5. Update the persona on disk.
6. Rebuild the container.

Rollback: the field is optional and ignored by older code.

## Open Questions

None that change what gets built. The exact family-word rules are left to the builder, but they must pass the dragon and
demon scenarios.
