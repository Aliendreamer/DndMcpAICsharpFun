# Named Entry Before Lore Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: superpowers:subagent-driven-development.

**Goal:** In `search_entities`, an exact-named non-Lore entry precedes same-named Lore and carries full text.

**Spec:** `openspec/changes/named-entry-before-lore/design.md`, `specs/chat-edition/spec.md`.

## Global Constraints

- Warnings are errors. `.cs` edits with Serena only. Work on `main`.
- Name equality uses `NamedEntityLookup.Normal` on both sides (whole query == whole name).
- Named budget: the same 3000-character cut the retrieval service gives a named hit (reuse its constant or behaviour;
  do not invent a new number). Fetch the text by id (`EntryText`/`GetByIdAsync`), counted once.
- Runs after the edition ordering, feature sections and counterparts; touches nothing else.

## Review Focus

- Query equals a Lore name only (no non-Lore of that name): unchanged.
- The named entry already before the lore: unchanged order, but still full text if it had a snippet.
- Two same-named non-Lore entries (2014 monster, other book's monster): both keep their relative order.

### Task 1

- [ ] Tests in `DndMcpToolsTests`: `Named_entry_moves_before_same_named_lore_with_full_text` (basilisk shape: Lore 2014
  first with wide text, Monster 2014 third with a 240-char snippet → Monster first, its text holds a phrase only
  present past char 240), `Not_exact_name_keeps_order`, `Lore_only_name_unchanged`.
- [ ] RED, implement, full suite 0 warnings, commit `fix(mcp): named entry before its same-named lore`.
