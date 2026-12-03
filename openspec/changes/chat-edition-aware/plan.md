# Chat Edition Awareness Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or
> superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** The chat answers from one D&D edition per turn (the one the player named, else 2014), tells the model which,
tags every result with its edition, ranks that edition first, and passes it to the rules and campaign tools.

**Architecture:** A pure `ChatEdition` resolver reads the conversation. `DndChatService` adds a system note, pins the
edition onto the search tools through a per-turn `AIFunction` wrapper, hands it to the backstop through `ChatOptions`,
filters the book question, and passes it to `ask_rules`, `rate_encounter`, `build_encounter` and `prep_session`. The
MCP tools tag results and, when given an edition, reorder with a shared pure helper.

**Tech Stack:** .NET 10, Microsoft.Extensions.AI, ModelContextProtocol server, xunit + FluentAssertions.

**Spec:** `openspec/changes/chat-edition-aware/` (proposal.md, design.md, specs/chat-edition/spec.md,
specs/chat-ask-which-book/spec.md).

## Global Constraints

- Editions are `DndVersion.Edition2014` / `DndVersion.Edition2024`; a book's edition comes from `BookCatalog`
  (`BookCatalog.ResolveKey` accepts a key or a display name).
- Default edition when nothing is named: 2014.
- Tag text is exactly `[2014] ` or `[2024] ` (bracket, year, bracket, one space) at the start of the result's text
  (or of `name` for `list_entities` rows). No tag when the book's edition is unknown.
- The model note text is exactly (with `{E}` = 2014 or 2024, `{O}` = the other):
  `Two editions of the D&D rules are loaded: 2014 and 2024. This chat uses the {E} rules. Every search result starts
  with its edition, [2014] or [2024]. Answer from the [{E}] results. If a [{O}] result shows that the {O} version of
  the rule you were asked about differs, add one short line saying how. Lore (places, gods, history) holds for both
  editions.`
- Lore = `EntityType.Lore` (entity hits) or an entity id whose second segment is `lore` (fused hits); it is never
  reordered. Prose passages count as rules content.
- Edition-preferring search fetches `topK + 6` candidates, then trims to `topK`.
- MCP callers that pass no edition get relevance order unchanged (tags only).
- Code edits with Serena tools (`initial_instructions` first). Tests: `DOTNET_USE_POLLING_FILE_WATCHER=1 dotnet test
  DndMcpAICsharpFun.Tests --filter "FullyQualifiedName~<Name>"` (run outside the sandbox; git-crypt config).
- Warnings are errors. Commit straight to main, `git add` named paths only, never `git stash`; commit messages end with
  `Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>`. No HTTP route changes (so no `.http` edits).

## Review Focus

1. "Player's Handbook 2024" also matches the 2014 alias "players handbook" → the message must resolve to 2024 (Task 1).
2. An assistant message (e.g. the app's book question listing both Player's Handbooks) must not set the edition; only
   player messages count (Task 1).
3. `topK` 1–3 with the preferred edition just outside the top: the extra `+6` candidates must surface it (Task 2).
4. A model-supplied `edition` of the other year must be overwritten, including on the thought-call rerun and the
   no-tool lookup path (Task 3).
5. A same-edition book question (shadar-kai, MTF vs MPMM) must still be asked in a 2024 chat only if both books are
   2024 — i.e. in a 2024 chat the 2014-only pair is filtered out and no question appears (Task 3).

---

### Task 1: Edition resolver and model note

**Files:**
- Create: `Features/Chat/ChatEdition.cs`
- Modify: `Features/Chat/DndChatService.cs` (`RunTurnAsync`)
- Test: `DndMcpAICsharpFun.Tests/Chat/ChatEditionTests.cs`, `DndMcpAICsharpFun.Tests/Chat/DndChatServiceTests.cs`

**Interfaces:**
- Produces: `public static class ChatEdition` with
  `public static DndVersion Resolve(IReadOnlyList<ChatMessage> conversation)`,
  `public static DndVersion? Named(string text)` (edition one message names, null when none),
  `public static string Note(DndVersion edition)`,
  `public static string Year(DndVersion edition)` ("2014"/"2024"),
  `public static DndVersion? Parse(string? value)` (accepts "2014", "2024", "Edition2014", "Edition2024", any case;
  else null).

- [ ] **Step 1: Write failing tests** in `ChatEditionTests`:
  - `Resolve_NothingNamed_Is2014` — `[User "What does Fireball do?"]` → 2014.
  - `Resolve_QuestionNames2024` — "How does Flurry of Blows work in the 2024 rules?" → 2024.
  - `Resolve_EarlierMessageNamed2024` — `[User "we play with the 2024 Player's Handbook", Assistant "ok", User "How
    does Flurry of Blows work?"]` → 2024.
  - `Resolve_LaterMessageSwitchesBack` — earlier "2024 rules", latest "what about in the 2014 PHB?" → 2014.
  - `Resolve_SupplementDoesNotSetEdition` — "What does Xanathar's say about downtime?" → 2014 and `Named(...)` is null.
  - `Named_PlayersHandbook2024_Is2024` — "Player's Handbook 2024" → 2024 (Review Focus 1); also "XPHB", "XMM",
    "Monster Manual 2025", "5.5e" → 2024; "PHB", "Monster Manual", "2014" → 2014.
  - `Resolve_IgnoresAssistantMessages` — `[User "hi", Assistant "Fireball is in Player's Handbook and Player's
    Handbook (2024), and the versions differ. Which one do you want?", User "what does it do"]` → 2014
    (Review Focus 2).
  - `Note_NamesTheEdition` — `Note(Edition2024)` equals the Global Constraints text with `{E}`=2024, `{O}`=2014.
  - `Parse_AcceptsYearsAndEnumNames`.
- [ ] **Step 2: Run** `--filter "FullyQualifiedName~ChatEditionTests"` → fails (type missing).
- [ ] **Step 3: Implement `ChatEdition`.** `Named`: whole-word "2024", "2025" or "5.5e", or `BookMentions.Find` returns
  a 2024 core book → 2024; else whole-word "2014", or a 2014 core book (PHB, MM, DMG) → 2014; else null. `Resolve`:
  newest-first over `Role == User` messages, first non-null `Named`, default 2014.
- [ ] **Step 4: Wire the note.** In `RunTurnAsync`, after the book-choice note and before the turns, add
  `new ChatMessage(ChatRole.System, ChatEdition.Note(edition))` with `edition = ChatEdition.Resolve(effective)`
  (`effective` = `BookChoice.WithQuestionRestored(conversation)`; compute it before building `messages`). Keep the
  resolved edition in a local for Task 3. Test in `DndChatServiceTests`:
  `RunTurn_AddsEditionNote_2014ByDefault` and `RunTurn_AddsEditionNote_2024WhenNamed` (capture the model request's
  system messages with an existing capturing client in that file).
- [ ] **Step 5: Run** both test classes → pass.
- [ ] **Step 6: Commit** `feat(chat): resolve the chat's edition and tell the model`.

### Task 2: Edition tags and edition-preferring search

**Files:**
- Create: `Features/Retrieval/EditionOrder.cs`
- Modify: `Features/Retrieval/BookCatalog.cs`, `Features/Mcp/DndMcpTools.cs`
- Test: `DndMcpAICsharpFun.Tests/Retrieval/EditionOrderTests.cs`, `DndMcpAICsharpFun.Tests/Entities/Mcp/DndMcpToolsTests.cs`

**Interfaces:**
- Consumes: `ChatEdition.Parse`, `ChatEdition.Year` (Task 1) — or move those two to `EditionOrder` if a Retrieval →
  Chat reference is unwanted; then Task 1's `ChatEdition` calls them. Pick one home and say so in the report.
- Produces:
  - `public static DndVersion? BookCatalog.EditionOf(string? sourceBook)` (key or display name; null if unknown).
  - `public static class EditionOrder` with
    `public static IReadOnlyList<T> Prefer<T>(IReadOnlyList<T> hits, DndVersion preferred, Func<T, DndVersion?> edition, Func<T, bool> isLore)`
    and `public static string Tag(DndVersion? edition, string? text)` (returns `"[2014] " + text`, or text unchanged
    when edition is null).
  - New optional last-but-ct parameter on `search_entities`, `search_lore`, `search_dnd`:
    `[Description("Set by the app; leave empty.")] string? edition = null`.

- [ ] **Step 1: Failing tests** `EditionOrderTests`:
  - `Prefer_MovesPreferredRulesHitsFirst_Stable` — hits `[Monk24, Monk14, Fighter24, Fighter14]` preferred 2014 →
    `[Monk14, Fighter14, Monk24, Fighter24]`.
  - `Prefer_KeepsLorePositions` — `[Lore24, Spell24, Lore14, Spell14]` preferred 2014 → `[Lore24, Spell14, Lore14,
    Spell24]` (Lore slots fixed, rules hits refilled preferred-first).
  - `Prefer_UnknownEditionCountsAsPreferred` (keeps relevance among them).
  - `Tag_PrefixesYear` / `Tag_NullEditionLeavesText`.
- [ ] **Step 2: Failing tests** in `DndMcpToolsTests` (use the file's existing fakes):
  - `SearchEntities_TagsText` — a 2014 hit's `text` starts with `[2014] `.
  - `SearchLore_TagsPassageFromDisplayName` — `SourceBook` "Player's Handbook 2024" → `[2024] `.
  - `SearchDnd_TagsEntityAndProse`, `GetEntity_TagsCanonicalText` (both shapes, with and without `part`),
    `ListEntities_TagsName`.
  - `SearchEntities_EditionPrefersAndFetchesExtra` — topK 3, store returns 2024 hits first and the 2014 Monk at rank 5
    of 9; with `edition: "2014"` the store is asked for 9 (`3 + 6`) and the 2014 Monk is in the 3 returned, first
    (Review Focus 3).
  - `SearchEntities_NoEdition_OrderUnchanged`.
- [ ] **Step 3: Run** → fail.
- [ ] **Step 4: Implement.** `EditionOf` via `ResolveKey` → catalog entry's `Version`. Entity hits: edition from
  `Edition` (`ChatEdition.Parse`/equivalent), falling back to `EditionOf(SourceBook)`. Lore test: entity `Type ==
  EntityType.Lore`; fused hit: `Source == "entity"` and id's second dot segment is `lore`. When `edition` parses,
  request `topK + 6`, apply `Prefer`, `Take(topK)`; the `MinEntityResults` floor and the existing guessed-filter
  fallback in `search_entities` stay as they are.
- [ ] **Step 5: Run** both classes → pass; run `DndMcpToolsTests` fully (existing assertions on exact text may need the
  tag added — update them, do not drop them).
- [ ] **Step 6: Commit** `feat(mcp): tag results with their edition and prefer one on request`.

### Task 3: The chat supplies its edition (tools, backstop, book question)

**Files:**
- Create: `Features/Chat/EditionPinnedTools.cs`
- Modify: `Features/Chat/DndChatService.cs`, `Features/Chat/NamedEntityBackstopChatClient.cs`
- Test: `DndMcpAICsharpFun.Tests/Chat/EditionPinnedToolsTests.cs`, `NamedEntityBackstopChatClientTests.cs`,
  `DndChatServiceTests.cs`

**Interfaces:**
- Consumes: `ChatEdition.Resolve/Year` (Task 1), `BookCatalog.EditionOf` (Task 2).
- Produces: `public static IReadOnlyList<AITool> EditionPinnedTools.Pin(IReadOnlyList<AITool> tools, DndVersion edition)`
  — wraps `search_entities`, `search_lore`, `search_dnd` so every invocation's `edition` argument is set to
  `ChatEdition.Year(edition)`, replacing any model value; other tools pass through untouched (same instances).
  `public const string NamedEntityBackstopChatClient.EditionKey = "dnd.edition"` (value: `DndVersion`).

- [ ] **Step 1: Failing tests:**
  - `Pin_OverwritesModelEdition` — invoke the pinned `search_entities` with `{query, edition:"2024"}` under 2014 → the
    inner function receives `edition:"2014"` (Review Focus 4).
  - `Pin_AddsEditionWhenMissing`, `Pin_LeavesOtherToolsUntouched` (reference-equal).
  - Backstop: `TiedMatches_PreferChatEdition` — ties `phb24.spell.x` and `phb14.spell.x`, options carry 2014 → the
    2014 id is added. Map an id's slug to a book through the existing slug table (`EntityIdSlug`, e.g. `phb24` →
    XPHB) and then `BookCatalog.EditionOf`. No edition in options → order unchanged.
  - `DndChatServiceTests`: `AskWhichBook_SkipsWhenOnlyEditionsDiffer` — versions in PHB and XPHB, nothing named → no
    question, model called; `AskWhichBook_StillAsksSameEditionBooks` — MTF + MPMM in a 2014 chat → question (existing
    scenario); `AskWhichBook_2024Chat_FiltersOut2014Pair` — MTF + MPMM in a chat that named 2024 → no question
    (Review Focus 5); `RunTurn_PinsEditionOnLookupPath` — the no-tool lookup path calls `search_*` with the chat's
    edition.
- [ ] **Step 2: Run** → fail.
- [ ] **Step 3: Implement.** Wrapper: a `DelegatingAIFunction` (Microsoft.Extensions.AI) overriding `InvokeCoreAsync`
  to copy the arguments and set `edition`; if that type is absent in the pinned package version, subclass `AIFunction`
  forwarding `Name`, `Description`, `JsonSchema`, `ReturnJsonSchema`, `JsonSerializerOptions`. In `RunTurnAsync`, pin
  `toolList` right after `BuildToolsAsync` (so the router, reruns and lookups all see pinned tools) and put
  `EditionKey` into the options `AskModelAsync` builds. `AskWhichBookAsync` gets the turn's edition and drops versions
  whose `BookCatalog.EditionOf(v.SourceBook)` is the other edition before `BookChoice.Books`. `RunToolAsync` gains
  `DndVersion edition = DndVersion.Edition2014` and pins too.
- [ ] **Step 4: Run** the three classes, then the whole `Chat` folder → pass.
- [ ] **Step 5: Commit** `feat(chat): pin the chat's edition on search, backstop and book question`.

### Task 4: Rules and campaign tools follow the edition

**Files:**
- Modify: `Features/Rules/RuleSources.cs`, `Features/Rules/RulesAdjudicationService.cs`, `Features/Lore/SettingLoreResult.cs`
  (only if tagging lives in `CitedPassage`), `Features/Chat/DndChatService.cs` (`BuildToolsAsync` + ctor)
- Test: `DndMcpAICsharpFun.Tests/Rules/RulesAdjudicationServiceTests.cs` (or the existing rules test file),
  `DndChatServiceTests.cs`

**Interfaces:**
- Consumes: `ChatEdition` (Task 1), `EditionOrder.Tag`, `BookCatalog.EditionOf` (Task 2).
- Produces: `public static IReadOnlyCollection<string> RuleSources.KeysFor(DndVersion edition)` — 2014 → `["PHB",
  "DMG"]`, 2024 → `["XPHB", "XDMG"]`; `RuleSources.Keys` stays as the 2014 list for existing callers.
  `BuildToolsAsync(long? userId, bool allowWebSearch, DndVersion edition, CancellationToken ct)`.
  New optional ctor parameter `CampaignRepository? campaignRepository = null` (last).

- [ ] **Step 1: Failing tests:**
  - `Ask_2024_SearchesXphbAndXdmg` — `AskAsync(question, null, Edition2024, ct)` queries with `SourceKeys` XPHB/XDMG;
    returned passage texts start with `[2024] `. `Ask_2014_Unchanged` — PHB/DMG, `[2014] `.
  - `DndChatServiceTests`: `AskRules_UsesChatEdition` (chat named 2024 → service called with Edition2024);
    `BuildEncounter_UsesCampaignEdition` (caller's campaign has Edition2024, chat 2014 → `BuildForUserAsync` gets
    Edition2024); `RateEncounter_NoCampaign_UsesChatEdition`; `PrepSession_UsesCampaignEdition`; a campaign id not
    owned by the caller → chat edition.
- [ ] **Step 2: Run** → fail.
- [ ] **Step 3: Implement.** `RulesAdjudicationService` uses `RuleSources.KeysFor(edition ?? Edition2014)` in
  `RetrieveAsync` and `BestEntityAsync`, and tags passage text by the passage book's edition. Chat: `ask_rules` passes
  the turn's edition; the three campaign tools call `ToolEditionAsync(uid, campaignId, edition)` =
  `campaignRepository?.GetByIdAsync(id, uid)` → its `Edition`, else the chat's edition. Register nothing new in DI
  unless `CampaignRepository` is not already resolvable there (check `Extensions/ChatExtensions.cs`).
- [ ] **Step 4: Run** rules + chat tests, then the full suite → pass.
- [ ] **Step 5: Commit** `feat(chat): rules and campaign tools use the edition in play`.

### Task 5: Edition eval cases

**Files:**
- Modify: `Tools/ModelEval/cases/reference.json`

- [ ] **Step 1: Add 4 cases** in the existing schema (`id`, `category`, `prompt`, `expectedTools`, `toolDataFacts`,
  `answerFacts`, `evidence`), ids prefixed `ref.edition.`:
  - `ref.edition.flurry-2014`: a 2014-phrased Flurry of Blows cost question; answer facts from `phb14.class.monk`
    (1 ki point); evidence `phb14.class.monk`.
  - `ref.edition.flurry-2024`: the same asked "in the 2024 rules"; answer facts from `phb24.class.monk` (1 Focus Point);
    evidence `phb24.class.monk`.
  - `ref.edition.<rule>-2024`: one more 2024-named rules question whose 2024 answer differs from 2014 (pick from the
    XPHB rules glossary, e.g. a condition or Exhaustion), evidence its `phb24.*` id.
  - `ref.edition.lore`: a lore question answered the same in both (e.g. a deity or plane from either PHB), evidence
    one id.
  Read each evidence entity in `books/canonical/<slug>.json` (`git cat-file --filters HEAD:books/canonical/<slug>.json`)
  and copy fact wording from its text.
- [ ] **Step 2: Run** `python3 Tools/ModelEval/cases/check_cases.py` → every fact found.
- [ ] **Step 3: Commit** `test(eval): reference cases for edition handling`.

### Task 6 (controller): live check

- [ ] Rebuild the app container (`docker compose -f docker-compose.yml up -d --build app`), wait healthy.
- [ ] `Tools/ModelEval/run-full.sh --set reference` and `--set crosscheck` (owner already approved the GPU runs for
  this change). Gates: original 59 reference cases ≥55, cross-check ≥47; report the 4 new cases separately.
- [ ] Pin new baselines only after clean runs; tick tasks.md; commit.
