# Chat Conversation Notes Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Every 5 prompts the chat folds older turns into short persisted notes, written in the background, and sends the model persona + notes + the uncovered turns.

**Architecture:** A `ChatNotes` row per conversation scope (EF Core, Postgres) holds the notes and how many conversation messages they cover. A small `ConversationNotesWriter` makes one think-off, tool-less model call. `DndChatService` starts the writer after every 5th answered prompt without awaiting it, awaits it (bounded) at the start of the next turn, loads notes with the history, and drops them on Clear.

**Tech Stack:** .NET 10, Microsoft.Extensions.AI (`IChatClient`), OllamaSharp (`ChatRequest { Think = false }`), EF Core + Npgsql, xUnit + FluentAssertions + NSubstitute, Testcontainers Postgres.

**Spec:** `openspec/changes/chat-conversation-notes/` (proposal.md, design.md, specs/*/spec.md, tasks.md). Read design.md before starting.

## Global Constraints

- Work on `main`; commit each task; commit messages end with `Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>`; `git add` only the task's paths (never `Config/appsettings*`).
- Code edits through Serena tools (`find_symbol`, `replace_symbol_body`, `insert_after_symbol`, `replace_content`); call `initial_instructions` first.
- Warnings are errors. Check formatting with `dotnet format DndMcpAICsharpFun.slnx --verify-no-changes --include <changed files>` only (never a bare `dotnet format`).
- `dotnet` and `docker` need the sandbox disabled.
- Constants: `NotesEvery = 5` (user prompts), `NotesKeepExchanges = 2` (so the last 4 messages stay uncovered), `NotesWaitBound = TimeSpan.FromSeconds(30)`, notes `MaxOutputTokens = 400`, chat window `MaxModelHistoryMessages = 12` (unchanged).
- Notes message sent to the model, exactly: `"Notes on this conversation so far (from earlier messages the player sent):\n" + notes`, role System, placed right after the persona.
- Notes are never shown in the chat thread and never fail a turn.

## Review Focus

- A turn failed or was rate-limited, so `History` holds a prompt without a reply: coverage is counted in messages, so skipping the covered messages must not cut a pair the wrong way or throw (test in Task 3).
- A reloaded long conversation (more than 40 persisted turns): the covered count (over the whole conversation) minus the messages not loaded must never go negative or past `History.Count` (test in Task 4).
- Clear pressed while the notes call is running: its result must not be stored or used (test in Task 4).
- The notes call hangs: the next prompt waits at most 30 s, then answers without new notes (test in Task 3 with a never-completing writer and a short bound).
- Anonymous user (no id claim): no notes are written or loaded, and nothing throws (test in Task 3).

---

### Task 1: ChatNotes storage

**Files:**
- Create: `Domain/ChatNotes.cs`
- Modify: `Infrastructure/Persistence/AppDbContext.cs` (DbSet next to `ChatTurns`; entity config next to `ChatTurn`'s)
- Create: a migration `AddChatNotes` under `Migrations/` (`dotnet ef migrations add AddChatNotes`; if the ef tool is missing, `dotnet tool restore` / install `dotnet-ef` matching the EF version in `Directory.Packages.props`)
- Modify: `Features/Chat/ChatRepository.cs`
- Test: `DndMcpAICsharpFun.Tests/Chat/ChatRepositoryTests.cs` (Testcontainers, `[Collection("postgres")]` like the existing tests)

**Interfaces:**
- Produces: `public sealed class ChatNotes { long Id; long UserId; long? CampaignId; long? HeroId; string Notes = ""; int CoveredMessages; DateTime UpdatedAt = DateTime.UtcNow; }`
- Produces on `ChatRepository`:
  - `Task<ChatNotes?> GetNotesAsync(long userId, long? campaignId = null, long? heroId = null)`
  - `Task SaveNotesAsync(long userId, string notes, int coveredMessages, long? campaignId = null, long? heroId = null)` — insert or replace the scope's one row
  - `DeleteConversationAsync` (existing signature) also deletes the scope's `ChatNotes` row

- [ ] **Step 1: Write the failing tests** in `ChatRepositoryTests`:
  - `Saving_notes_twice_keeps_one_row_with_the_newest_text`: save ("a", 10) then ("b", 20) for user 1 → `GetNotesAsync(1)` has `Notes == "b"`, `CoveredMessages == 20`, and the table holds 1 row for user 1.
  - `Notes_are_scoped_to_the_conversation`: save for (1, campaign null) and (1, campaign 7) and (2, null) → each `GetNotesAsync` returns its own text; `GetNotesAsync(3)` is null.
  - `Deleting_a_conversation_deletes_its_notes_only`: save notes for (1, null) and (1, 7); `DeleteConversationAsync(1)` → `GetNotesAsync(1)` null, `GetNotesAsync(1, 7)` not null.
- [ ] **Step 2: Run** `dotnet test DndMcpAICsharpFun.Tests --filter FullyQualifiedName~ChatRepositoryTests` (Docker running). Expected: build errors / FAIL.
- [ ] **Step 3: Implement** the entity, `DbSet<ChatNotes> ChatNotes`, a unique index `HasIndex(n => new { n.UserId, n.CampaignId, n.HeroId }).IsUnique().AreNullsDistinct(false)`, `Notes` as `text`, the migration, and the repository methods (upsert: load the scope's row, update or add, `SaveChangesAsync`; one short-lived context per call like the existing methods).
- [ ] **Step 4: Run** the same filter. Expected: all `ChatRepositoryTests` PASS. Also check the migration file creates `ChatNotes` with the unique index `NULLS NOT DISTINCT`.
- [ ] **Step 5: Commit** `feat(chat): ChatNotes table and repository (one notes row per conversation scope)`

### Task 2: ConversationNotesWriter

**Files:**
- Create: `Features/Chat/ConversationNotesWriter.cs`
- Modify: `Extensions/ChatExtensions.cs` (register `services.AddScoped<Features.Chat.ConversationNotesWriter>();` next to `DndChatService`)
- Test: `DndMcpAICsharpFun.Tests/Chat/ConversationNotesWriterTests.cs`

**Interfaces:**
- Produces: `public sealed class ConversationNotesWriter(IChatClient chatClient)` with
  `public async Task<string> WriteAsync(string? previousNotes, IReadOnlyList<ChatMessage> newMessages, CancellationToken ct)` returning the trimmed reply text.
- Prompt constants (internal const, exact copy):
  - `NotesSystem = "You keep short notes for a D&D assistant about one player's conversation. Return the updated notes only."`
  - `NotesAsk = "Current notes:\n{0}\n\nNew conversation turns:\n{1}\n\nUpdate the notes. Keep every fact the player gave about themselves and their game: each character's name, class, level, race and ability scores, the campaign, the setting and where the party is, house rules, decisions made, and anything they asked you to remember. When a fact changed, keep only the newest value. Leave out the questions the player asked and the rules answers; they can be looked up again. At most 150 words, one fact per line."`
  - `{0}` = previous notes or `(none yet)`; `{1}` = each message as `Player: <text>` (User) or `Assistant: <text>` (Assistant), one per line.
- Request options: `new ChatOptions { MaxOutputTokens = 400, RawRepresentationFactory = _ => new OllamaSharp.Models.Chat.ChatRequest { Think = false } }`, no `Tools`.

- [ ] **Step 1: Write the failing tests** with `FakeChatClient` (`DndMcpAICsharpFun.Tests/TestDoubles/FakeChatClient.cs`, `Reply = "  Pip is level 7  "`):
  - `Writes_from_the_previous_notes_and_the_new_turns`: `WriteAsync("Pip is a rogue", [User "Pip reached level 7!", Assistant "Congratulations!"], ct)` returns `"Pip is level 7"`; `client.LastMessages` is `[System NotesSystem, User …]` and the user content contains `"Current notes:\nPip is a rogue"`, `"Player: Pip reached level 7!"`, `"Assistant: Congratulations!"`.
  - `First_notes_say_none_yet`: previous null → user content contains `"(none yet)"`.
  - `Asks_with_reasoning_off_and_no_tools`: `LastOptions.Tools` null or empty; `(LastOptions.RawRepresentationFactory!(client) as ChatRequest)!.Think!.ToBoolean().Should().BeFalse()` (see the `ThinkValue` note in `DndChatServiceTests.SendAsync_does_not_force_think_mode_off`); `LastOptions.MaxOutputTokens == 400`.
- [ ] **Step 2: Run** `dotnet test DndMcpAICsharpFun.Tests --filter FullyQualifiedName~ConversationNotesWriterTests`. Expected: FAIL (type missing).
- [ ] **Step 3: Implement** the class and the registration.
- [ ] **Step 4: Run** the filter. Expected: PASS.
- [ ] **Step 5: Commit** `feat(chat): ConversationNotesWriter (one think-off call folds new turns into the notes)`

### Task 3: Notes in the chat turn

**Files:**
- Modify: `Features/Chat/DndChatService.cs` (`RunTurnAsync`, `SendAsync`, new fields/constants, constructor)
- Test: `DndMcpAICsharpFun.Tests/Chat/DndChatServiceTests.cs` (extend `CreateService` with an optional `ConversationNotesWriter? notesWriter = null` and `IHttpContextAccessor` already exists — use `AuthenticatedAs(1)` for the user)

**Interfaces:**
- Consumes: `ConversationNotesWriter.WriteAsync` (Task 2), `ChatRepository.SaveNotesAsync` (Task 1).
- Produces:
  - constructor gains `ConversationNotesWriter? notesWriter = null` as the LAST parameter (after `logger`); null means notes are off (existing tests and callers unchanged).
  - `public Task<ChatTurnResult> RunTurnAsync(IReadOnlyList<ChatMessage> conversation, long? userId, bool allowWebSearch, CancellationToken ct, string? notes = null, int coveredMessages = 0)` — messages: persona; if `notes` is non-empty, the notes System message (Global Constraints); then `conversation.Skip(Math.Clamp(coveredMessages, 0, conversation.Count)).TakeLast(MaxModelHistoryMessages)`.
  - `internal string? Notes` (current notes text, for tests) and `internal TimeSpan NotesWaitBound { get; init; } = TimeSpan.FromSeconds(30)` (tests shorten it).
  - private state: `_notes` (text), `_notesCovered` (messages, over the whole persisted conversation), `_notLoadedMessages` (set by Task 4; 0 here), `_notesTask` (Task?), `_notesGeneration` (int).
- Behaviour of `SendAsync` (signature unchanged):
  1. Before running the turn: if `_notesTask` is set, `await _notesTask.WaitAsync(NotesWaitBound, ct)`, catching `TimeoutException` and any exception (log, continue); then clear `_notesTask`.
  2. Run the turn with `notes: _notes, coveredMessages: _notesCovered - _notLoadedMessages`.
  3. After the reply is added and persisted: if `notesWriter` is set, the user id is known and `(_notLoadedUserPrompts + History.Count(m => m.Role == ChatRole.User)) % NotesEvery == 0` (`_notLoadedUserPrompts` from Task 4; 0 here), start the notes task without awaiting it. It covers `History` from `max(0, _notesCovered - _notLoadedMessages)` up to `History.Count - 2 * NotesKeepExchanges` (skip if that range is empty), uses its own `CancellationTokenSource` with `NotesWaitBound`, captures `_notesGeneration`, and when it finishes with the same generation sets `_notes` and `_notesCovered = _notLoadedMessages + end` and then calls `SaveNotesAsync` (inside try/catch; persistence failure keeps the in-memory notes).

- [ ] **Step 1: Write the failing tests** (`FakeChatClient` for the chat; a second client for the writer):
  - `RunTurn_puts_the_notes_after_the_persona_and_skips_the_covered_messages`: conversation of 10 messages + current prompt, `notes: "Pip is level 7", coveredMessages: 6` → `LastMessages` = persona, System starting `"Notes on this conversation so far"` containing `"Pip is level 7"`, then exactly the last 5 conversation messages.
  - `RunTurn_without_notes_is_unchanged`: no notes → persona + last 12 (existing window behaviour).
  - `The_fifth_prompt_starts_notes_without_waiting_for_them`: writer client is a gated fake whose `GetResponseAsync` awaits a `TaskCompletionSource` → five `SendAsync` calls all return true while the gate is closed; then open the gate, send a 6th prompt → the 6th chat request contains the notes System message, and it covers messages 1–6 (the chat request holds the persona, the notes and the last 4 messages before prompt 6, then prompt 6).
  - `A_failing_notes_writer_does_not_fail_the_turn`: writer client `ShouldThrow = true` → prompts 1–6 all return true; the 6th chat request has no notes message.
  - `A_hanging_notes_writer_is_waited_for_only_up_to_the_bound`: never-opened gate, `NotesWaitBound = 200 ms` → the 6th `SendAsync` returns true within 5 s, without notes.
  - `Anonymous_users_get_no_notes`: `NullHttpContextAccessor` → after 5 prompts the writer client received no request.
  - `A_prompt_without_a_reply_does_not_misalign_the_window`: chat client throws on prompt 3 only (use `Responses`/a counting fake), then succeeds; after prompt 6 the notes request content lists every persisted message before the last 4 in order, and no exception escapes.
- [ ] **Step 2: Run** `dotnet test DndMcpAICsharpFun.Tests --filter FullyQualifiedName~DndChatServiceTests`. Expected: the new tests FAIL; existing ones still PASS.
- [ ] **Step 3: Implement** per the Interfaces block.
- [ ] **Step 4: Run** the filter, then the non-persistence suite `dotnet test DndMcpAICsharpFun.Tests --filter "FullyQualifiedName!~Persistence"`. Expected: all PASS.
- [ ] **Step 5: Commit** `feat(chat): every 5th prompt writes conversation notes in the background; the model sees persona, notes and the uncovered turns`

### Task 4: Load and clear

**Files:**
- Modify: `Features/Chat/DndChatService.cs` (`LoadHistoryAsync`, `ClearAsync`)
- Test: `DndMcpAICsharpFun.Tests/Chat/DndChatServiceTests.cs`; a persistence-backed test in a `[Collection("postgres")]` class (new `DndMcpAICsharpFun.Tests/Chat/ChatNotesPersistenceTests.cs`, using `TestDb(pg)` like `ChatRepositoryTests`)

**Interfaces:**
- Consumes: `ChatRepository.GetHistoryAsync`, `GetNotesAsync`, `DeleteConversationAsync` (Task 1); Task 3's fields.
- Produces:
  - `LoadHistoryAsync(int maxTurns = 40)` (signature unchanged) also sets `_notLoadedMessages = turns.Count - loaded`, `_notLoadedUserPrompts` = user turns among the not-loaded ones, and loads `_notes`/`_notesCovered` from `GetNotesAsync(userId)`; a failing notes read leaves notes empty.
  - `ClearAsync` also increments `_notesGeneration` and resets `_notes`, `_notesCovered`, `_notLoadedMessages`, `_notLoadedUserPrompts`, `_notesTask`.

- [ ] **Step 1: Write the failing tests:**
  - `ChatNotesPersistenceTests.Notes_survive_a_reload`: persist 12 turns and notes ("Sera has Charisma 16", covered 8) for user 1; a new service (authenticated as 1, real repository) `LoadHistoryAsync()` then `SendAsync("aura bonus?")` → the chat request holds the notes message and the last 4 persisted messages + the prompt, and the writer was not called.
  - `ChatNotesPersistenceTests.A_reload_past_the_load_cap_keeps_the_window_in_range`: persist 60 turns and notes covered 50; `LoadHistoryAsync(maxTurns: 40)` then `SendAsync` → the request holds persona, notes and the last 10 persisted messages + the prompt (60 − 50 = 10 uncovered), never more than 12 history messages, no exception.
  - `ChatNotesPersistenceTests.Clear_deletes_the_notes`: after `ClearAsync()` `GetNotesAsync(1)` is null and the next `SendAsync` request has no notes message.
  - `DndChatServiceTests.Clear_while_notes_are_written_discards_them`: gated writer, 5 prompts, `ClearAsync()`, open the gate, send a prompt → no notes message, `svc.Notes` null.
- [ ] **Step 2: Run** `dotnet test DndMcpAICsharpFun.Tests --filter "FullyQualifiedName~ChatNotesPersistenceTests|FullyQualifiedName~DndChatServiceTests"` (Docker). Expected: new tests FAIL.
- [ ] **Step 3: Implement.**
- [ ] **Step 4: Run** the full suite `dotnet test DndMcpAICsharpFun.Tests` (Docker) and `dotnet build` (0 warnings). Expected: all PASS.
- [ ] **Step 5: Commit** `feat(chat): conversation notes load with the history and Clear deletes them`

### Task 5: Measure and smoke

**Files:**
- Modify: `Tools/ModelEval/multiturn/multiturn.py` (`NOTES_SYSTEM`, `NOTES_ASK` copied exactly from `ConversationNotesWriter`; the `{0}`/`{1}` placeholders become `{notes}`/`{dialog}`; `num_predict` 400 for the notes call)
- Create: `Tools/ModelEval/multiturn/result-<yyyymmdd>-production-prompt.json`

- [ ] **Step 1:** Rebuild the app: `docker compose -f docker-compose.yml up -d --build app`; wait for `/health`.
- [ ] **Step 2:** Run `REPLAY_DIR=<scratch>/w sh Tools/ModelEval/multiturn/multiturn.sh Config/personas/companion.md --closing Tools/ModelEval/replay/variants/closing-message.txt --label mt2` (delete `<scratch>/w/notes-multiturn.json` first so the notes are rewritten). Expected: `summary` ≥ 6/9, and no notes line starting "Player asked"/"Asked about".
- [ ] **Step 3:** Live smoke in the UI (Playwright or by hand): sign in as `test`, send "I play Pip, a level 6 halfling rogue." then 5 short questions, reload, ask "How many Sneak Attack dice does Pip roll?" → answer says 3d6; check `SELECT "Notes","CoveredMessages" FROM "ChatNotes"` has one row; press Clear and confirm → the row is gone.
- [ ] **Step 4: Commit** the harness change and result: `eval: multi-turn test with the production notes prompt (<window>/9 vs <summary>/9)`
