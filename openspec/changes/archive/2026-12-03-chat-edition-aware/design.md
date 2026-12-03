# Design

## Context

The catalog marks each book's edition (`BookCatalog`, `DndVersion.Edition2014/2024`); entity hits carry `Edition`,
prose hits only `SourceBook`. The chat (`DndChatService.RunTurnAsync`) sends persona + notes + turns, offers MCP tools
over loopback (`McpToolsProvider`, shared `AITool`s) plus in-process tools, and wraps the model client with the
named-entity backstop. Nothing tells the model about editions and nothing prefers one. `AskWhichBookAsync` asks
"which book?" across all differing books, including PHB vs XPHB. Campaigns store `Edition`
(`CampaignScopeResolver`), but the chat's encounter, encounter-design, NPC and session-prep tools pass
`DndVersion.Edition2014`. `EncounterMath` already supports 2024 budgets.

Eval after the 2024 books landed: reference 52/59 (was 55), cross-check 44/53 (was 47). Failures traced to 2024
entries ranking first (Flurry of Blows → 2024 Monk, Travel Pace → XPHB, Divine Smite → XPHB prose).

## Goals / Non-Goals

**Goals:** the chat answers from one edition per turn, the model knows which and sees each result's edition, the
chat's edition ranks first for rules content, the other edition stays visible so the model can note a difference,
campaign tools use the campaign's edition. Eval back to ≥55/59 (the original 59 reference cases) and ≥47/53.

**Non-goals:** an edition setting in the UI; scoping the chat to a campaign; filtering out the other edition; book
data changes; changing what non-chat MCP clients get beyond the edition tag.

## Approaches considered

1. **App-side edition: tell the model, rank, pass to tools (chosen).** Fixes the ranking that caused the drop and keeps
   both editions reachable.
2. Prompt only (note + tags, no ranking): rejected — the 8B model follows the top result, which is often 2024.
3. Hard filter to one edition: rejected — hides 2024 and makes "say how 2024 differs" impossible.

## Decisions

- **D1 Edition resolver.** A pure static `ChatEdition.Resolve(IReadOnlyList<ChatMessage>)` → `DndVersion`, scanning
  player messages newest first; the first that names an edition wins (rules in the spec). Markers reuse
  `BookMentions.Find` for core-book keys and names: a message naming a 2024 core book or "2024"/"2025"/"5.5e" is 2024,
  even if "Player's Handbook" also matched PHB; else "2014" or a 2014 core book is 2014. Uses the conversation the
  model pipeline reads (`BookChoice.WithQuestionRestored`), so a book pick's restored question counts.
- **D2 Model note.** One extra system message after persona/notes/choice note, built by `ChatEdition.Note(edition)`.
  Short and fixed; the exact text is in the plan.
- **D3 Tags.** In `DndMcpTools` serializers: entity and full-entry `text` and prose `text` start with `[2014] ` or
  `[2024] `; `list_entities` rows prefix `name`. Edition of a hit = its `Edition` field, else the catalog edition of
  its `SourceBook` (key or display name). Unknown → no tag. Tags apply for every MCP caller (they are just labels).
- **D4 Ranking.** `search_entities`, `search_lore` and `search_dnd` get an optional `edition` parameter ("2014"/
  "2024"). When set, the tool asks the store for `topK + 6` candidates, stably moves non-Lore hits of that edition
  ahead of non-Lore hits of the other edition, leaves Lore hits at their positions, and returns `topK`. Prose passages
  count as rules content. One shared pure helper (`EditionOrder.Prefer`) does the reorder, unit-tested.
- **D5 The app fills `edition`.** Per turn, the chat wraps those three tools in a `DelegatingAIFunction` that overwrites
  `edition` with the chat's edition before invoking (any model value is ignored). The wrapped list is used for the
  model's calls, the thought-call rerun, the no-tool lookup and replay. The parameter description says the app sets it.
- **D6 Backstop.** The chat's edition rides in `ChatOptions.AdditionalProperties["dnd.edition"]`; when several ids
  tie for the strongest match, the backstop orders them with the chat's edition first (entity id prefix → book →
  edition via the catalog).
- **D7 Book question.** `AskWhichBookAsync` drops versions whose book is of the other edition before `BookChoice.Books`;
  fewer than two left → no question.
- **D8 Campaign tools.** The chat's campaign tools resolve the edition from the caller's own campaign (the same
  ownership-checked load the services already do, or `CampaignRepository` get) and fall back to 2014 when no campaign
  is given or it is not the caller's.
- **D9 Eval.** New reference cases (≥4): plain 2014 question where 2024 differs; the same "in 2024"; a two-turn case
  is not supported by full mode, so "2024 named earlier" is covered by unit tests and one `multiturn`-style manual
  check; a lore question. `check_cases.py` must pass. Targets are measured on the original 59 cases; the new cases are
  reported separately and their run becomes the new pinned baseline only after a clean run.

## Risks / Trade-offs

- The 8B model may ignore the note → mitigated by ranking and tags, which do not depend on it obeying.
- Tags add ~3 tokens per result; negligible.
- The `edition` parameter is visible to the model → harmless, the app overwrites it.
- Changing result text could shift other eval cases → full reference + cross-check before and after (gates).
- Wrong edition guess when the player names nothing but plays 2024 → one mention fixes the rest of the conversation;
  the answer still mentions a 2024 difference.
