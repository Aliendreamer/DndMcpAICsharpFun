# Chat Named-Entity Backstop Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** When the player's question names a D&D entry and the model's tool results miss it, the chat adds that entry to the request the model reads.

**Architecture:** A new `DelegatingChatClient` (`NamedEntityBackstopChatClient`) sits directly outside `AnswerFromResultsChatClient` in the chat pipeline. On each request ending in a tool result it asks an injected lookup for the id the last user message names; if no tool result after that message holds the id, it calls the `get_entity` tool from `ChatOptions.Tools` and appends an assistant call + tool result pair before passing the request on.

**Tech Stack:** .NET 10, Microsoft.Extensions.AI (`DelegatingChatClient`, `FunctionCallContent`, `FunctionResultContent`, `AIFunction`), xunit + FluentAssertions.

**Spec:** `openspec/changes/chat-named-entity-backstop/specs/chat-named-entity-backstop/spec.md` and `design.md` beside it.

## Global Constraints

- Work on `main`; commit per task; never `git add -A` (Config/appsettings files are git-crypt; add explicit paths).
- Warnings are errors; `dotnet format DndMcpAICsharpFun.slnx --verify-no-changes` must pass.
- Text cap default: 14000 characters (`Retrieval:EntityWholeMaxChars`); a cut text ends with "…".
- App-made call id: `app-backstop-get_entity`; tool name `get_entity`, argument `id`.
- The caller's message list is never mutated (same rule as `AnswerFromResultsChatClient`).
- A lookup or tool failure (not cancellation) leaves the request unchanged and logs a warning.

## Review Focus

- A request whose last message is a tool result but which has no user message → unchanged, no throw (test in Task 1).
- The named id appears only in an earlier turn's tool result (before the last user message) → still added (test in Task 1).
- `get_entity` returns "Entity not found: …" → nothing added (test in Task 1).
- Streaming path (`GetStreamingResponseAsync`) gets the same treatment as `GetResponseAsync` (test in Task 1).
- Pipeline order: the closing message stays the last message after the added pair (test in Task 2).

---

### Task 1: NamedEntityBackstopChatClient

**Files:**
- Create: `Features/Chat/NamedEntityBackstopChatClient.cs`
- Test: `DndMcpAICsharpFun.Tests/Chat/NamedEntityBackstopChatClientTests.cs`

**Interfaces:**
- Produces:
  ```csharp
  public sealed class NamedEntityBackstopChatClient(
      IChatClient inner,
      Func<string, CancellationToken, Task<string?>> namedEntityId,   // last user text → top named id, or null
      int maxChars = 14000,
      ILogger<NamedEntityBackstopChatClient>? logger = null) : DelegatingChatClient(inner)
  internal const string CallId = "app-backstop-get_entity";
  ```

- [ ] **Step 1: Write the failing tests** (reuse the `Recorder` inner client pattern from `AnswerFromResultsChatClientTests`; `get_entity` is an `AIFunctionFactory.Create((string id) => …, "get_entity")` that counts calls and returns `{"id":"<id>","name":"…","canonicalText":"…"}`)
  - `A_named_entry_missing_from_the_tool_results_is_added_as_an_app_lookup`: user "After a failed save against Devour Intellect, which dice are rolled?", tool result text without `mm14.monster.intellect-devourer`, lookup returns that id → inner sees 2 more messages: assistant `FunctionCallContent` (CallId, name `get_entity`, `id` arg = the id) then tool `FunctionResultContent` (CallId) whose result contains the id; last message is the tool result; caller's list count unchanged.
  - `A_named_entry_already_in_a_tool_result_adds_nothing`: tool result text contains `"id":"vrgr.plane.lamordia"`, lookup returns `vrgr.plane.lamordia` → inner sees the original messages; get_entity call count 0.
  - `An_entry_named_only_in_an_earlier_turn_is_still_added`: the id appears in a tool result before the last user message only → pair added.
  - `A_question_that_names_nothing_adds_nothing`: lookup returns null → unchanged.
  - `Without_a_tool_result_last_nothing_is_added`: last message is the user message → unchanged, lookup not called.
  - `A_request_without_a_user_message_passes_unchanged`.
  - `A_backstop_pair_already_in_the_request_is_not_added_twice`.
  - `A_second_round_with_the_same_question_reuses_the_fetch`: two `GetResponseAsync` calls with the same question → pair added both times, get_entity call count 1.
  - `A_long_entry_is_cut_at_the_cap`: maxChars 50, tool returns 200 chars → added result text length ≤ 51 and ends with "…".
  - `A_not_found_entry_adds_nothing`: tool returns "Entity not found: x" → unchanged.
  - `A_failing_lookup_or_tool_leaves_the_request_unchanged`: lookup throws `InvalidOperationException`, and separately get_entity throws → unchanged, no exception.
  - `Without_get_entity_offered_nothing_is_added`: options.Tools lacks it → unchanged.
  - `The_streaming_path_adds_the_entry_too`: same as the first test via `GetStreamingResponseAsync` (Recorder streaming records messages and yields one update).

- [ ] **Step 2: Run tests to verify they fail**
  Run: `dotnet test DndMcpAICsharpFun.Tests --filter NamedEntityBackstopChatClientTests`
  Expected: build error, `NamedEntityBackstopChatClient` not defined.

- [ ] **Step 3: Implement `NamedEntityBackstopChatClient`** in `Features/Chat/NamedEntityBackstopChatClient.cs`.
  Override both `GetResponseAsync` and `GetStreamingResponseAsync` through one `Task<IReadOnlyList<ChatMessage>> WithNamedEntryAsync(messages, options, ct)`. "Already present" = any `FunctionResultContent.Result?.ToString()` after the last user message contains the id, or any `FunctionCallContent` with `CallId` exists. Cache the last `(question, id, text)` in fields so a turn fetches once. Log the added id at Information. Doc comment states why (ministral rewrote "Devour Intellect" into a spell question).

- [ ] **Step 4: Run tests to verify they pass** (same command) → all pass.

- [ ] **Step 5: Commit**
  ```bash
  git add Features/Chat/NamedEntityBackstopChatClient.cs DndMcpAICsharpFun.Tests/Chat/NamedEntityBackstopChatClientTests.cs
  git commit -m "feat(chat): backstop adds the entry the player's question names when the tool results miss it"
  ```

### Task 2: Wire it into the chat pipeline

**Files:**
- Modify: `Extensions/ChatExtensions.cs` (`AddDndChat` IChatClient factory; `BuildChatClient`)
- Test: `DndMcpAICsharpFun.Tests/Chat/ChatContextSizeTests.cs` (pipeline test beside the existing ones)

**Interfaces:**
- Consumes: `NamedEntityBackstopChatClient` (Task 1); `NamedEntityLookup.FindAsync(string query, string? sourceBook, CancellationToken)` → `IReadOnlyList<(string Id, int NameLength)>` (singleton in DI); `IOptions<RetrievalOptions>.Value.EntityWholeMaxChars`.
- Produces: `BuildChatClient(HttpClient http, string model, int contextTokens, ChatSampling? sampling = null, ILoggerFactory? loggerFactory = null, Func<string, CancellationToken, Task<string?>>? namedEntityId = null, int entityMaxChars = 14000)`.

- [ ] **Step 1: Write the failing test** `A_tool_round_missing_the_named_entry_reaches_the_model_with_it_and_the_closing_message_last`: build the client with a `namedEntityId` returning `"mm14.monster.intellect-devourer"`, a handler that answers the first request with a `search_entities` tool call and records every request body; offer `search_entities` (returns text without the id) and `get_entity` (returns `{"id":"mm14.monster.intellect-devourer",…}`). Assert the second request body contains `mm14.monster.intellect-devourer` and its last message is the user closing message ("Using only the tool results above").
- [ ] **Step 2: Run** `dotnet test DndMcpAICsharpFun.Tests --filter ChatContextSizeTests` → fails (parameter missing).
- [ ] **Step 3: Implement**: in `BuildChatClient` add `.Use(c => namedEntityId is null ? c : new NamedEntityBackstopChatClient(c, namedEntityId, entityMaxChars, loggerFactory?.CreateLogger<NamedEntityBackstopChatClient>()))` immediately before the existing `AnswerFromResultsChatClient` `.Use`. In `AddDndChat` pass `namedEntityId: async (q, t) => (await lookup.FindAsync(q, null, t)).FirstOrDefault().Id` with `lookup = sp.GetService<NamedEntityLookup>()` (null → no backstop) and `entityMaxChars: sp.GetService<IOptions<RetrievalOptions>>()?.Value.EntityWholeMaxChars ?? 14000`.
- [ ] **Step 4: Verify**: `dotnet test DndMcpAICsharpFun.slnx` all pass; `dotnet format DndMcpAICsharpFun.slnx --verify-no-changes` exit 0.
- [ ] **Step 5: Commit**
  ```bash
  git add Extensions/ChatExtensions.cs DndMcpAICsharpFun.Tests/Chat/ChatContextSizeTests.cs
  git commit -m "feat(chat): wire the named-entity backstop before the closing message"
  ```

### Task 3: Eval (controller runs this, not a subagent; GPU)

- [ ] **Step 1:** `docker compose -f docker-compose.yml up -d --build app`; then `Tools/ModelEval/run-full.sh --set reference` (ministral, ~10 min). Expected: ≥ 52/59; app log (`docker logs dndmcpaicsharpfun-app-1 | grep -i backstop`) shows lines for intellect-devourer, lamordia and the hexblade.
- [ ] **Step 2:** `Tools/ModelEval/run-full.sh --set crosscheck` (~8 min), scores only; compare to 46/53.
- [ ] **Step 3:** Commit both reports; tick tasks.md 3.1/3.2.
