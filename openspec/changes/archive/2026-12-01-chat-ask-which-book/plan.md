# Chat Ask Which Book Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** When the player's question names a thing printed in two or more books with different text, the app asks
which book's version they want (no model call), then steers the model to the chosen book.

**Architecture:** A check at the start of `DndChatService.RunTurnAsync` asks an `IBookVersions` service (backed by
`NamedEntityLookup`) for differing versions of the question's top named thing; pure helpers (`BookMentions`,
`BookChoice`) recognise book names, write the question and the follow-up note. The eval endpoint carries prior
messages and the asked books, and ModelEval answers the question from the case's evidence.

**Tech Stack:** .NET 10, Microsoft.Extensions.AI, xunit + FluentAssertions.

**Spec:** `openspec/changes/chat-ask-which-book/specs/chat-ask-which-book/spec.md` (+ `design.md` in the same folder)

## Global Constraints

- Question text exactly: `"<Name> is in <Book A> and <Book B>, and the versions differ. Which one do you want?"`;
  three or more books: `"A, B and C"`. `<Name>` is the entity's printed name.
- Texts differ when `TextMatch.TokenF1(a, b) < 0.9` (`Features/Ingestion/Programmatic/TextMatch.cs`).
- Name matching = the backstop's: `NamedEntityLookup.FindAsync(question, null, ct, oneWordHeadings: false)`, ids of
  kind `rule`/`lore` (second id segment) dropped, top rank tier only.
- Book names recognised: catalog key as a whole word, full name, alias table (spec list), case-insensitive, `’` = `'`.
- No model call when asking; the chat must never fail a turn because the check failed (log and continue).
- After an app book question, the app never asks again on the next turn (no question loop) — my call, not in the spec.
- Every `MapPost` contract change updates `DndMcpAICsharpFun.http` and `dnd-mcp-api.insomnia.json` in the same commit.
- Warnings are errors. Code edits with Serena tools. Commit to `main`; end messages with
  `Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>`. Never `git add -A` (git-crypt Config files).

## Review Focus

1. A key inside another word ("MM" in "summon", "PHB" in lower case "phb") — whole-word, case-insensitive (Task 1 test).
2. The player answers the question with no book ("either", "both") — no second question, normal turn (Task 4 test).
3. The version lookup throws — the turn runs normally (Task 4 test).
4. Entity `SourceBook` stored as a display name, not a key (EEPC: "Elemental Evil Player's Companion") — still
   resolves to its catalog entry (Task 3 test).
5. Three books share a name — "A, B and C" wording (Task 3 test).

---

### Task 1: BookMentions

**Files:**
- Create: `Features/Chat/BookMentions.cs`
- Test: `DndMcpAICsharpFun.Tests/Chat/BookMentionsTests.cs`

**Interfaces:**
- Produces: `public static class BookMentions` with
  `IReadOnlyList<BookInfo> Find(string text)` (catalog books the text names, catalog order, distinct),
  `BookInfo? Resolve(string sourceBook)` (catalog entry whose `Key` or `DisplayName` equals it, case-insensitive),
  `string Title(BookInfo book)` (human title: PHB → "Player's Handbook", MM → "Monster Manual",
  DMG → "Dungeon Master's Guide", XPHB → "Player's Handbook (2024)", XDMG → "Dungeon Master's Guide (2024)",
  XMM → "Monster Manual (2025)", otherwise `DisplayName`).

- [x] **Step 1: Failing tests** — `Find_recognises_keys_full_names_and_aliases`:
  `Find("the xanathars one")` → `[XGE]`; `Find("in Tome of Foes?")` → `[MTF]`; `Find("MPMM or PHB")` → `[PHB, MPMM]`
  (catalog order); `Find("Monsters of the Multiverse")` → `[MPMM]`; `Find("Tasha’s")` → `[TCE]`.
  `Find_ignores_keys_inside_words`: `Find("summon a mmm creature")` → empty; `Find("phb")` → `[PHB]`.
  `Resolve_accepts_key_or_display_name`: `Resolve("MTF")!.Key` = "MTF"; `Resolve("Elemental Evil Player's Companion")!.Key` = "EEPC".
  `Title_uses_the_human_name`: `Title(PHB)` = "Player's Handbook".
- [x] **Step 2: Run** `dotnet test DndMcpAICsharpFun.Tests --filter FullyQualifiedName~BookMentions` → FAIL (type missing).
- [x] **Step 3: Implement.** Aliases (normalised lower case, apostrophes stripped): "players handbook"→PHB,
  "monster manual"→MM, "dungeon masters guide"→DMG, "xanathars"→XGE, "tashas"→TCE, "tome of foes"→MTF,
  "monsters of the multiverse"→MPMM, "fizbans"→FTD, "van richtens"→VRGR, "wildemount"→EGW, "eberron"→ERLW,
  "ravnica"→GGR, "strixhaven"→SCC, "sword coast"→SCAG, "bigby"→BGG, "elemental evil"→EEPC. Match on word boundaries.
- [x] **Step 4: Run** the filter → PASS.
- [x] **Step 5: Commit** `feat(chat): BookMentions recognises book keys, names and aliases`.

### Task 2: Differing versions from the lookup

**Files:**
- Modify: `Features/Retrieval/Entities/NamedEntityLookup.cs` (snapshot `Entry` gains `Name`; new method)
- Create: `Features/Chat/IBookVersions.cs`
- Test: `DndMcpAICsharpFun.Tests/Entities/Retrieval/NamedEntityLookupTests.cs`

**Interfaces:**
- Produces: `public sealed record EntityVersion(string Id, string Name, string SourceBook);`
  `public interface IBookVersions { Task<IReadOnlyList<EntityVersion>> FindAsync(string question, CancellationToken ct); }`
  (both in `IBookVersions.cs`); `NamedEntityLookup` implements it explicitly or via a public
  `Task<IReadOnlyList<EntityVersion>> VersionsAsync(string question, CancellationToken ct)` that `FindAsync` forwards to.
  Returns one entry per source book (first by rank) for the first name group in the top tier with 2+ books where some
  pair of texts has `TokenF1 < 0.9`; otherwise empty.
- Registration: `services.AddSingleton<IBookVersions>(sp => sp.GetRequiredService<NamedEntityLookup>())` next to the
  existing `NamedEntityLookup` registration.

- [x] **Step 1: Failing tests** (follow the file's existing snapshot fixtures):
  `Versions_of_a_name_in_two_books_with_different_text` → two versions, books MTF and MPMM, same `Name`;
  `Reprint_with_the_same_text_has_no_versions` → empty; `Rule_and_lore_matches_have_no_versions` → empty;
  `A_name_in_one_book_has_no_versions` → empty.
- [x] **Step 2: Run** `--filter FullyQualifiedName~NamedEntityLookup` → FAIL.
- [x] **Step 3: Implement** with `FindAsync(question, null, ct, oneWordHeadings: false)`, top tier, group by
  normalised `Name`, compare `Raw` texts with `TextMatch.TokenF1`.
- [x] **Step 4: Run** → PASS.
- [x] **Step 5: Commit** `feat(retrieval): named lookup reports differing versions across books`.

### Task 3: BookChoice — question text and follow-up note

**Files:**
- Create: `Features/Chat/BookChoice.cs`
- Test: `DndMcpAICsharpFun.Tests/Chat/BookChoiceTests.cs`

**Interfaces:**
- Consumes: `BookMentions` (Task 1), `EntityVersion` (Task 2).
- Produces: `public sealed record AskedBook(string Key, string Title, string EntityId);` and `public static class BookChoice`:
  `IReadOnlyList<AskedBook> Books(IReadOnlyList<EntityVersion> versions)` (resolves each `SourceBook` via
  `BookMentions.Resolve`, unresolvable ones dropped, catalog order);
  `string Question(string name, IReadOnlyList<AskedBook> books)` (exact Global Constraints text);
  `bool IsQuestion(string? assistantText)` (ends with "and the versions differ. Which one do you want?");
  `string? ChoiceNote(IReadOnlyList<ChatMessage> conversation)` — when the last message is a user message, the one
  before it an assistant `IsQuestion` text, and the user message names one of that question's books (books read back
  from the question by `BookMentions.Find`), returns
  `"The player chose the <Title> version of <Name>; use it (sourceBook <Key>)."` (`<Name>` = question text before
  " is in "); otherwise null.

- [x] **Step 1: Failing tests**: `Question_for_two_books` →
  "Shadar-kai is in Mordenkainen's Tome of Foes and Mordenkainen Presents: Monsters of the Multiverse, and the versions differ. Which one do you want?";
  `Question_for_three_books` → "X is in A, B and C, and the versions differ. Which one do you want?";
  `Books_resolve_display_name_sources` (EEPC by display name → Key "EEPC");
  `ChoiceNote_after_question_and_book_reply` → "The player chose the Mordenkainen's Tome of Foes version of Shadar-kai; use it (sourceBook MTF).";
  `ChoiceNote_null_when_reply_names_no_book` ("either") and `ChoiceNote_null_without_a_prior_question`.
- [x] **Step 2: Run** `--filter FullyQualifiedName~BookChoice` → FAIL.
- [x] **Step 3: Implement.**
- [x] **Step 4: Run** → PASS.
- [x] **Step 5: Commit** `feat(chat): BookChoice writes the book question and the choice note`.

### Task 4: Wire into the chat turn

**Files:**
- Modify: `Features/Chat/DndChatService.cs` (ctor + `RunTurnAsync`), `Features/Chat/ChatTurnTrace.cs`
- Test: `DndMcpAICsharpFun.Tests/Chat/DndChatServiceTests.cs`

**Interfaces:**
- Consumes: `IBookVersions`, `BookChoice`, `BookMentions`, `AskedBook`.
- Produces: `ChatTurnResult` gains a last positional parameter `IReadOnlyList<AskedBook>? AskedBooks = null`;
  `DndChatService` gains a last optional ctor parameter `IBookVersions? bookVersions = null`.

- [x] **Step 1: Failing tests** (fake `IBookVersions`, the file's fake chat client counts model calls):
  `Asks_which_book_without_calling_the_model` — versions MTF+MPMM, question "What traits do shadar-kai have?" → text =
  the question, 0 model calls, `AskedBooks` keys [MTF, MPMM], no tool calls;
  `Answers_normally_when_the_question_names_a_book` ("…in Tome of Foes?") → model called, `AskedBooks` null/empty;
  `Answers_normally_when_an_earlier_user_message_named_a_book`;
  `Does_not_ask_twice_in_a_row` — previous assistant message is a book question, user says "either" → model called;
  `Adds_the_choice_note_for_the_model` — previous assistant book question, user "Tome of Foes" → model request holds a
  system message equal to the note, placed after the persona/notes system messages;
  `A_failing_version_lookup_does_not_break_the_turn` (fake throws) → model called, reply returned.
- [x] **Step 2: Run** `--filter FullyQualifiedName~DndChatService` → FAIL.
- [x] **Step 3: Implement** at the top of `RunTurnAsync`, before `BuildToolsAsync`: skip when `bookVersions` is null,
  the previous assistant message `IsQuestion`, or any user message in `conversation` names a book of the versions;
  catch non-cancellation exceptions (log warning, continue). The note is added to `messages` after persona/notes.
- [x] **Step 4: Run** the filter, then the full suite `dotnet test DndMcpAICsharpFun.Tests` → PASS.
- [x] **Step 5: Commit** `feat(chat): ask which book when a named thing's versions differ`.

### Task 5: Eval endpoint carries history and asked books

**Files:**
- Modify: `Features/Admin/EvalAdminEndpoints.cs`, `DndMcpAICsharpFun.http`, `dnd-mcp-api.insomnia.json`
- Test: `DndMcpAICsharpFun.Tests/Admin/EvalAdminEndpointsTests.cs`

**Interfaces:**
- Produces: `public sealed record EvalMessage(string Role, string Text);` `EvalTurnRequest` gains
  `IReadOnlyList<EvalMessage>? Messages = null` (prior turns, roles "user"/"assistant"); `EvalTurnResponse` gains a last
  parameter `IReadOnlyList<AskedBook>? AskedBooks`; `IEvalTurnRunner.RunAsync` gains
  `IReadOnlyList<EvalMessage>? history = null` and `DndChatEvalTurnRunner` passes `[..history, user prompt]`.

- [x] **Step 1: Failing tests**: `Turn_passes_prior_messages_to_the_runner`; `Turn_returns_asked_books`.
- [x] **Step 2: Run** `--filter FullyQualifiedName~EvalAdminEndpoints` → FAIL.
- [x] **Step 3: Implement**; add a `.http` example with `messages` and mirror it in the Insomnia file.
- [x] **Step 4: Run** → PASS.
- [x] **Step 5: Commit** `feat(eval): eval turn takes prior messages and returns asked books`.

### Task 6: ModelEval answers the book question

**Files:**
- Modify: `Tools/ModelEval/Full/EvalTurnClient.cs`, `Tools/ModelEval/Full/FullChainRunner.cs`
- Test: `DndMcpAICsharpFun.Tests/ModelEval/FullChainRunnerTests.cs`

**Interfaces:**
- Consumes: response `askedBooks` (Task 5) as `internal sealed record AskedBookDto(string Key, string Title, string EntityId)`;
  `TurnDto` gains `List<AskedBookDto>? AskedBooks = null`; `IEvalTurnClient.RunAsync(string prompt, CancellationToken ct,
  IReadOnlyList<(string Role, string Text)>? history = null)`.
- Rule: pick the first asked book whose `EntityId` prefix (text before the first '.') equals the prefix of one of the
  case's `evidence` ids; send its `Title` as the prompt with history [user: case prompt, assistant: first reply]; score
  the second turn with `LatencyMs` = sum. No match → score the first turn. Applies to the preflight turn too.

- [x] **Step 1: Failing tests** (fake `IEvalTurnClient`): `Book_question_is_answered_from_the_evidence_book` (second
  prompt = "Mordenkainen's Tome of Foes", history has both messages, score uses the second reply);
  `Book_question_without_matching_evidence_scores_the_first_reply`.
- [x] **Step 2: Run** `--filter FullyQualifiedName~FullChainRunner` → FAIL.
- [x] **Step 3: Implement** one private helper used for every case turn (preflight included).
- [x] **Step 4: Run** the filter, then the full suite → PASS.
- [x] **Step 5: Commit** `feat(eval): full mode answers the app's book question from the case evidence`.

### Task 7: Measure (controller, not a subagent)

- [x] Rebuild the app (`docker compose -f docker-compose.yml up -d --build app`), run `Tools/ModelEval/run-full.sh --set reference`
  then `--set crosscheck` (scores only); count app book questions in the app log; commit both reports.
