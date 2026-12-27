# Cosmere chat: implementation plan

> **For agentic workers:** work task by task, in order, on the branch `cosmere`. Steps use checkboxes.

**Goal:** the chat page gets a tab per system; a Cosmere question is answered from the four Cosmere books.

**Architecture:** `DndChatService` keeps what is the same for every system. Each system is one `IChatSystem` (persona part, tools, notes,
own lookups, sources). Cosmere entries come from an in-memory catalog over `ICosmereRecordStore`; Qdrant holds only their vectors.

**Tech stack:** .NET 11, Blazor Server, EF Core on PostgreSQL, Qdrant, Microsoft.Extensions.AI, xunit v3, bUnit.

**Spec:** `proposal.md`, `design.md` and `specs/` in this folder. Read them first.

## Global constraints

- The D&D turn (messages, tools, their order, options) stays the same, letter for letter. The recording of Task 1 holds it.
- No text, table, name or number of a Cosmere book in a test, a log, a trace, a report file, a tool description or a plain commit. Tests
  use invented entries (`CosmereSample` in the test project shows how).
- An unknown `GameSystem` throws; it is never taken for D&D. Production code passes the system explicitly, without a default value.
- Tracked files are edited through Serena, in literal mode; check `git diff` of each file before a commit. No `git stash`, no
  `git add -A`, no `dotnet format`, no push. Never stage `.claude/loop.md`, `.claude/output-styles`, `Config/appsettings.Production.json`.
- Don't touch `Config/personas/companion.md`, the running containers, the real Postgres, Qdrant or Ollama.
- Only the tests of what changed: `dotnet build DndMcpAICsharpFun.Tests`, then
  `dotnet test --project DndMcpAICsharpFun.Tests --no-build --filter-class "*Name*"`. Never the whole suite, never the browser tests.
- A test first, seen red. Test a rule once, at the lowest place that has it. No tests for wording, CSS, getters or registrations.
- Warnings are errors. New `.cs` files end without a newline.

## Review focus

1. A player changes the tab while an answer is written: the answer and its saved row belong to the tab of the question (Task 3, 4).
2. A correction made a second ago is in the next answer, although the vectors are old (Task 5, 6).
3. Ollama or Qdrant is down: a Cosmere question still finds entries by name, and a reading of a book is not lost (Task 6, 7).
4. A wrong or cut id from the model: `get_cosmere_entry` finds the entry by its name or says it was not found (Task 7).
5. A one-word name that is also an ordinary word ("Focus") does not push better results out (Task 5).

---

## Task 1: Record the D&D turn, and save the system of a message

**Files:** `DndMcpAICsharpFun.Tests/Chat/ChatTurnRecordingTests.cs` with `Snapshots/chat-turn.*.txt`; `Domain/ChatTurn.cs`,
`Domain/ChatNotes.cs`, `Infrastructure/Persistence/AppDbContext.cs`, a migration `ChatGameSystem`, `Features/Chat/ChatRepository.cs`,
`Features/LevelUp/Advice/LevelAdviceService.cs`; tests `ChatRepositoryTests`, `ChatNotesPersistenceTests`.

**Produces:**

- `ChatTurn.GameSystem`, `ChatNotes.GameSystem` (`GameSystem`), mapped as on `IngestionRecord` (string, 16, default `Dnd`). The unique
  index of the notes becomes `(UserId, GameSystem, CampaignId, HeroId)`, nulls not distinct.
- `ChatRepository`: `GetRecentHistoryAsync(long userId, GameSystem game, int take, ...)`, `GetHistoryAsync(userId, game, ...)`,
  `DeleteConversationAsync(userId, game, ...)`, `GetNotesAsync(userId, game, ...)`, `SaveNotesAsync(userId, game, notes, covered, ...)`,
  and `Task<GameSystem?> LastGameAsync(long userId)` (the system of the newest turn).

- [x] Before any change: record the whole request of a D&D turn (every message with role and text, tool names in order, option keys) with
  the real `Config/personas/companion.md`, for four conversations: a plain question; a follow-up with notes; "which book?" answered; an
  answer without a tool, so the app looks it up. Same style and update switch as `ChatToolSnapshotTests`. Commit it alone.
- [x] Tests: turns and notes of one system are not read, counted or deleted with the other's; `LastGameAsync` gives the newest turn's
  system, null without turns.
- [x] Mapping, migration (rows from before get `Dnd`), repository. `LevelAdviceService` reads `GameSystem.Dnd` only; a test there: a
  Cosmere turn that names a pick is not read.
- [x] Run `*ChatRepository*`, `*ChatNotesPersistence*`, `*LevelAdvice*`, `*ChatTurnRecording*`, `*UserPurgeService*`. Commit.

## Task 2: One class per system, one persona with parts

**Files:** `Features/Chat/Systems/IChatSystem.cs`, `ChatTurnPlan.cs`, `DndChatSystem.cs`; `Features/Chat/PersonaProvider.cs`;
`Config/personas/companion/{base,dnd,cosmere}.md`; `Features/Chat/DndChatService.cs`; `Extensions/ChatExtensions.cs`.

**Produces:**

```csharp
public interface IChatSystem
{
    GameSystem Game { get; }
    string Greeting { get; }
    string Placeholder { get; }              // of the empty message box
    IChatClient Client { get; }
    bool TextMayBeTraced { get; }            // false: nothing of a turn is in a trace, whatever AiSensitiveData says
    Task<ChatTurnPlan> PrepareAsync(
        IReadOnlyList<ChatMessage> conversation, long? userId, bool allowWebSearch, CancellationToken ct);
}

public sealed record ChatTurnPlan
{
    public string? Reply { get; init; }                               // answered without the model ("which book?")
    public IReadOnlyList<AskedBook>? AskedBooks { get; init; }
    public required IReadOnlyList<ChatMessage> Conversation { get; init; }
    public required IReadOnlyList<string> Notes { get; init; }        // system messages after the conversation notes
    public required IReadOnlyList<AITool> Tools { get; init; }        // all of them
    public required IReadOnlyList<AITool> Offered { get; init; }      // what the first request offers
    public required IReadOnlyList<AITool> Callable { get; init; }     // what the app itself may run
    public required IReadOnlyDictionary<string, object?> Properties { get; init; }  // of the request's options
    public required Func<string, IReadOnlyList<(string Name, Dictionary<string, object?> Arguments)>> Lookups { get; init; }
    public required Func<string, IReadOnlyList<ToolCallTrace>, (IReadOnlyList<ChatSource> Sources, IReadOnlyList<string> Cards)> Cite { get; init; }
}
```

- `ChatSystems` (scoped): `IChatSystem For(GameSystem game)`; throws for one that is not registered. `IReadOnlyList<GameSystem> All`, in
  the order of the enum.
- `PersonaProvider.GetPersonaText(GameSystem game)`.
- `DndChatService.RunTurnAsync(GameSystem game, ...)` and `RunToolAsync(GameSystem game, ...)`; the rest of their parameters stay.

- [x] Persona test, red: put together for `Dnd` from the real files, the text equals the real `companion.md` (trimmed). Put together for
  `Cosmere`, no `{{` is left and no word "D&D", "Dungeon Master" or a D&D tool name is in it. A place without a part throws.
- [x] The files. `base.md` is today's text with these places: `{{game}}`, `{{people}}`, `{{short}}`, `{{subjects}}`, `{{which-tool}}`,
  `{{example}}`. A part file has one `## place` heading per place, followed by its text. The texts themselves stand only in `Config/`,
  which is encrypted: no plain file, test or recording repeats them.

- [x] Without the files, each system has a short built-in text (D&D: today's `DefaultPersonaText`).
- [x] Move into `DndChatSystem` without a change: edition, book choice and its question, tool building and pinning, router, the two own
  lookups, sources, cards. `DndChatService` keeps history, notes, limits, saving, the model call and its second tries, and asks the plan.
- [x] The recordings of Task 1 and `ChatToolSnapshotTests` pass unchanged. Tests that call the service get the system from extension
  methods in the test project (`DndChatServiceTestCalls`), so their bodies stay.
- [x] Run `*Chat*`, `*Persona*`, `*Eval*Turn*`. Commit.

## Task 3: A conversation per system

**Files:** `Features/Chat/ChatConversation.cs` (new), `Features/Chat/DndChatService.cs`, `Features/Chat/ConversationNotesWriter.cs`,
`Extensions/ChatExtensions.cs`; tests `DndChatServiceTests` or a new `ChatConversationTests`.

**Produces:**

- `ChatConversation`: the messages, notes, counters and notes lock that `DndChatService` holds today, for one system.
- `DndChatService`: `HistoryOf(GameSystem)`, `LoadHistoryAsync(GameSystem, int maxTurns = 40)`, `AddGreeting(GameSystem)`,
  `SendAsync(GameSystem, string, bool, CancellationToken)`, `ClearAsync(GameSystem)`, `Task<GameSystem> OpeningGameAsync()` (the newest
  turn's system, D&D without one).
- `ConversationNotesWriter.WriteAsync(IChatSystem system, ...)`: the system's client; its prompt says the system's `Title()` where it says
  "D&D" today, so D&D's text stays.
- A second model client for systems whose text may not be traced: a keyed `IChatClient` (`ChatExtensions.QuietChatKey`) with the chat's
  model, sampling, tool rounds, time limit and `GpuTurnHandler`, on an HTTP client of its own without `ErrorBodyLoggingHandler`, built
  with no logger factory, `aiSensitiveData: false` and no name lookups.

- [x] Tests, red first: a message sent in one system is not in the other's history nor in its request; the answer goes to the
  conversation it was asked in, also when the other one is loaded meanwhile; clearing one leaves the other's rows and notes.
- [x] Test: with `AiSensitiveData` on, a turn of a system with `TextMayBeTraced` false leaves neither its question nor a tool result in
  any span (use the test listener of `ChatTurnTraceTests`), but the tool's name is there.
- [x] Implement; the turn's span text and the notes span ask `TextMayBeTraced` too. Run `*Chat*`. Commit.

## Task 4: The tabs

**Files:** `CompanionUI/Pages/Chat.razor`, `CompanionUI/Components/GameTabs.razor` (new), `wwwroot/app.css`; test
`DndMcpAICsharpFun.Tests/Components/` beside the page's present tests.

- [x] `GameTabs`: a `tablist` with a button per `ChatSystems.All`, text `Title()`, keys and focus as in `ScratchTabs` (arrows go to the
  neighbour, Home and End to the ends), styled with the classes of `ScratchTabs`; 44px on touch.
- [x] The page opens on `?game=<wire name>`; else, when the link brings `prompt` or `levelup`, on D&D; else on `OpeningGameAsync()`.
  A game it does not know is ignored. Changing the tab loads that conversation, adds its greeting when empty and scrolls to its end.
- [x] Per tab: messages, typed text, "Clear" with its question (it names the tab), an open book page, the error line. The line "Back to
  level-up" is in the D&D tab only.
- [x] While an answer is written, "Thinking..." is in the tab that asked. The other tab can be read and typed in; its "Send" is off, with
  the line "An answer is being written in the Cosmere tab." (with that tab's name).
- [x] Page tests: the typed text of a tab is there again after going to the other and back; an answer that arrives after a change of the
  tab is shown only where it was asked; a level-up link opens D&D although the newest message is a Cosmere one.
- [x] Until Task 7 registers Cosmere there is one tab; the tests register a fake second system. Run `*Chat*`. Commit.

## Task 5: The entries in memory, and finding them by name

**Files:** `Features/Cosmere/Search/CosmereEntry.cs`, `CosmereText.cs`, `CosmereCatalog.cs`, `CosmereNames.cs`; tests in
`DndMcpAICsharpFun.Tests/Cosmere/Search/`.

**Produces:**

```csharp
/// <param name="World">"Stormlight" or "Mistborn", from the book's slug; null for another book.</param>
public sealed record CosmereEntry(
    string Slug, string Book, string? World, int? Era, CosmereRecord Record, string Text, string Hash);

public static class CosmereText   // pure
{
    public static bool IsSearchable(CosmereRecord record);   // some text, or a field other than "pages" and "see"
    public static string Of(CosmereRecord record);           // name, kind, place, fields as "Purchase price: ...", text
    public static string FieldText(JsonElement value);       // lists and objects in words, for a filter and for Of
}

public interface ICosmereCatalog { Task<IReadOnlyList<CosmereEntry>> AllAsync(CancellationToken ct); }

public static class CosmereNames  // pure
{
    public static IReadOnlyList<CosmereEntry> Find(string question, IReadOnlyList<CosmereEntry> entries, int take);
    public static IReadOnlyList<CosmereEntry> Exactly(string name, IReadOnlyList<CosmereEntry> entries);
}
```

- `Hash` is SHA-256 of `Text`. `Text` never leaves a field out silently: a shape it does not know is written as its JSON.
- `CosmereCatalog` is a singleton that opens a scope for `ICosmereRecordStore` and the book list. It keeps a book until the write time of
  its records or overrides file changes, and asks the book list each time, so a deleted book is gone at once. A book whose file can't be
  read is left out with a warning that names the slug and the exception's type only.
- `Find`: a name counts when all its words stand in the question one after another (case, punctuation and a plural "s" don't matter).
  Longer names first. A one-word name comes after every longer one, and only when it is the only word of the question besides asking words
  or is written with a capital in the middle of a sentence. A name that lies inside a longer found name is left out.

- [x] Tests, red first, one per rule: what is searchable; a table, a nested object and an unknown shape in `Of`; the rules of `Find` as
  one table of rows; the catalog gives a correction at once and drops a deleted book.
- [x] Implement. Run `*Cosmere*`. Commit.

## Task 6: The vectors

**Files:** `Features/Cosmere/Search/ICosmereVectors.cs`, `QdrantCosmereVectors.cs`, `CosmereIndex.cs`;
`Infrastructure/Qdrant/QdrantOptions.cs` (`CosmereCollectionName = "cosmere_records"`), `QdrantCollectionInitializer.cs`;
`Domain/BookActions.cs`, `CompanionUI/Pages/Admin/BooksTabModel.cs`, `Features/Ingestion/IngestionQueueWorker.cs`,
`Features/Ingestion/Programmatic/ProgrammaticExtractionRunner.cs`, `Features/Ingestion/BookDeletionService.cs`,
`Features/Cosmere/CosmereBooks.cs`, `CosmereRecordStore.cs`.

**Produces:**

```csharp
public interface ICosmereVectors
{
    Task<IReadOnlyDictionary<string, string>> HashesAsync(string slug, CancellationToken ct);      // record id -> hash
    Task UpsertAsync(string slug, IReadOnlyList<(CosmereEntry Entry, IReadOnlyList<float[]> Vectors)> points, CancellationToken ct);
    Task DeleteAsync(string slug, IReadOnlyCollection<string>? recordIds, CancellationToken ct);   // null = the whole book
    Task<IReadOnlyList<string>> SearchAsync(float[] query, string? kind, string? world, int take, CancellationToken ct);
}

public sealed record CosmereFill(int Entries, int Embedded, int Removed);

public sealed class CosmereIndex { public Task<CosmereFill> FillAsync(string slug, IProgress<BookJobProgress>? progress, CancellationToken ct); }
```

- One point per entry, several vectors (`QdrantEntityVectorStore.VectorParams`), the point's id made from the record's id. Payload: record
  id, slug, kind, world, hash; **no text and no name**. Vectors from `EntityTextPieces.ForEmbedding`, with the bulk embedding service, in
  batches; each batch is saved before the next.
- `FillAsync` works out only entries whose hash is new or changed, and removes points whose entry is gone or no longer searchable.
- `BookAction.ReembedEntities` is allowed for Cosmere and is called "Put into the search" there. The queue worker's `IngestEntities` step
  asks the book's game: D&D as today, Cosmere `CosmereIndex.FillAsync`. The entity orchestrator never gets a Cosmere book.
- After a reading: `FillAsync` in the same job, after the files are written and outside the book's lock. When it fails, the reading
  stays done and its summary says "The search was not updated: use Put into the search."
- After `CorrectAsync` and `RemoveCorrectionAsync`: the book goes into the ingestion queue. A full queue or a book already in it is fine:
  the text of an answer is right anyway. An approval does not.
- Deleting a book deletes its points; when Qdrant is down the deletion goes on, as for a D&D book.

- [x] Tests, red first, with a fake `ICosmereVectors` and a fake embedder: a second fill embeds nothing; one correction embeds one entry;
  an entry that is gone is removed; a failure after the first batch keeps that batch, and the next fill does the rest; a reading whose
  fill fails is still "done" and its files are there; the worker sends each game to its own service; a correction queues, an approval not.
- [x] Implement. Run `*Cosmere*`, `*IngestionQueue*`, `*BookAdmin*`, `*BooksTab*`, `*BookDeletion*`, `*BookActions*`. Commit.

## Task 7: The search, the tools and the page links

**Files:** `Features/Cosmere/Search/CosmereSearch.cs`, `Features/Chat/Systems/CosmereChatSystem.cs`, `Features/Cosmere/Search/CosmereTools.cs`;
`Features/Chat/ChatSources.cs`, `CompanionUI/Components/BookPagePanel.razor`, `Features/BookPages/BookPagesEndpoints.cs`;
`DndMcpAICsharpFun.http`, `dnd-mcp-api.insomnia.json`.

**Produces:**

- `CosmereSearch.SearchAsync(string question, string? kind, string? world, CancellationToken ct)` gives at most 6 `CosmereHit`s
  (`CosmereEntry Entry`, `IReadOnlyList<string> AlsoIn`, `string Shown`):
  1. names (`CosmereNames.Find`, 12) and meaning (query embedding, 40), put together without doubles; ids the catalog doesn't know are
     dropped;
  2. entries with the same kind, name and text in several books become one, `AlsoIn` names the other books;
  3. `RerankingService.RerankByPieceAsync`; the entry with the longest found name of two or more words is always kept;
  4. for the first three, when no world was asked: the entry of the same kind and name in the other world with another text is added
     beside it (so at most 9);
  5. `Shown` is the text, or a window of 2,500 characters around the best piece.

  When the embedding or Qdrant fails, it goes on with the names and logs a warning without the question.
- `CosmereTools.Create()` gives three `AIFunction`s:

| Tool | Parameters | Answer |
| --- | --- | --- |
| `search_cosmere` | `query`, `kind?`, `world?` | JSON list: `id`, `name`, `kind`, `place`, `world`, `era`, `sourceBook` (title), `page`, `alsoIn`, `text`, `cut` |
| `get_cosmere_entry` | `id` (an id or a name) | the same for one entry, up to 14,000 characters; several of that name: all of them |
| `list_cosmere_entries` | `kind`, `world?`, `field?`, `value?` | `total`, `shown` and up to 80 lines: `name`, `id`, `world`, `page`, the field's text; doubles count once |

  `kind` accepts a plural. An unknown kind or field is answered with the ones there are. A field without a value lists the entries that
  have it filled. Descriptions name kinds and fields, nothing from a book.
- `CosmereChatSystem`: `TextMayBeTraced` false, the quiet client, no router (all tools offered), the web search only when ticked, own
  lookup `search_cosmere` with the question, no cards, no "which book?". Registered, so the second tab appears.
- `ChatSource(string Book, int Page, string? Title = null)`: for Cosmere `Book` is the slug and `Title` the title; `ChatSources.Label` and the
  page panel show the title when there is one. `ChatSources.Pick` gets a function that turns a result's `sourceBook` into a key and title.
- `GET /books/{key}/pages/{page}/image` also takes a Cosmere slug: the printed page plus the book's offset (`IBookLibrary.FindAsync`), as
  a JPEG. The panel's "Read in book" opens the Library.

- [x] Tests, red first: the five steps of the search, each with invented entries and fakes; Qdrant down; `get` by a cut id with a
  right name, and by an unknown one; `list` counts, filters and the unknown kind; a Cosmere turn offers exactly the three tools (four with
  the web search) and the app's own lookup is `search_cosmere`; sources of a Cosmere answer; the page route for a Cosmere slug and for an
  unknown one.
- [x] Implement, with `.http` and Insomnia in the same commit. Run `*Cosmere*`, `*Chat*`, `*BookPages*`, `*GuardTests*`. Commit.

## Task 8: The Cosmere set of the evaluation

**Files:** `Features/Eval/EvalEnums.cs`, `EvalSetInfo.cs`, `EvalRunService.cs`, `EvalRunWorker.cs`, `QualityChartModel.cs`,
`Features/Eval/Runner/{CosmereCases,EvalCase,Attribution,EvalTurnContract}.cs`, `Features/Eval/InProcessEvalTurnClient.cs`, the eval turn
runner in `Features/Admin`, `CompanionUI/Components/EvalHistoryPanel.razor`.

**Produces:**

- `EvalSet.Cosmere` (last), label "Cosmere", no report folder, `EvalSetInfo.Game(EvalSet)`, a marker of its own in the chart. Its cases file
  is `<CanonicalDirectory>/cosmere/questions.json`.
- `CosmereCases.Load(path)`: `id`, `category`, `prompt`, `answerFacts`; `ExpectedTools` are the three tools of Task 7; `ExplainMiss` true.
- `EvalCase.ExplainMiss` (default false): a wrong answer gets the reason `facts-found` when the tools' results hold all its facts, else
  `facts-not-found`. The page says them as "The search found it, the answer is wrong" and "The search did not find it".
- The turn runs with the set's system. For Cosmere nothing goes to Langfuse but the trace without text and the scores: no dataset items,
  no expected answer.

- [x] Tests, red first: the loader refuses a question without facts; both reasons; a Cosmere run asks the chat with Cosmere and sends
  Langfuse no question and no fact; the D&D sets give the same reasons as before.
- [x] Implement. Run `*Eval*`, `*Attribution*`, `*QualityChart*`, `*Langfuse*`. Commit.

## Task 9: Texts

- [x] `HelpAssistant.razor`: the two tabs, what each knows, that they don't share messages. `HelpAdmin.razor`: "Put into the search".
- [x] `CLAUDE.md`: in "A book's game" the rule "never in the search or the chat" becomes: a Cosmere book is found only by the Cosmere
  search and the Cosmere tab; nothing of it enters `dnd_blocks`, `dnd_entities`, `BookCatalog`, `/mcp`, a log, a trace or a report. A
  short part "Chat systems": a new system is a new `IChatSystem` with a persona part. The eval part names the Cosmere set.
- [x] Skills `book-ingestion` and `model-eval`; the comment in `BookFileLocator`. `pnpm lint:md` with 0 errors. Commit.

## Task 10: Check and hand over (coordinator)

- [x] `dotnet format` on the touched files, the affected tests once more, one fresh review of the whole difference, fixes.
- [x] A separate copy of the app (closed network, its own database and search, no map bucket): both tabs, a change of the tab during an
  answer, level-up link, clearing, page links, a phone screen; headless only.
- [x] Ask the owner before the graphics card is used: fill the search with the four books, then the 40 questions. The result and the
  misses by reason go to the owner, who decides the goal.
- [ ] When `cosmere` goes into `main`: delete `Config/personas/companion.md`, and "Put into the search" once for each book.
