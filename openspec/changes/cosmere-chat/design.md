# Design

## Context

Looked at on 2026-12-27.

- `DndChatService.RunTurnAsync` is the one place that builds a turn: persona, edition note, tools, router, the app's own lookups, the
  question "which book?", sources and cards. All of it is written for D&D.
- The persona is one file, `Config/personas/companion.md`. A long persona made the model call fewer tools (2026-11-26: 3 of 8 questions
  against 6 to 8 with a short one), so its length matters.
- Tools come from two places: the lookup tools over the app's own MCP client, and the companion tools (`ICompanionTool`).
- The Cosmere entries are files. `CosmereRecordStore` gives them with corrections and approvals laid over.
- The four books have 7,410 entries. Half of them are shorter than 400 characters, 1,858 are lines of an index or a glossary.
- The repository is public. The JSON reports of the D&D eval are committed in plain.

## Goals

- A Cosmere question is answered from the Cosmere books, with the book and the page.
- The app decides what can be called, not the model.
- D&D answers stay exactly as good as they are.

## Decisions

### 1. A tab per system

Chosen by the owner over guessing the system from the words, and over a choice beside the message box. "How does a long rest work?" is
in both games with different rules; the tab says which one is meant. The words of a message never change the system.

- The page opens on the tab of the player's newest message, D&D when there is none. A link can name the tab; links that bring a prompt
  from a D&D page (level-up, builds) open the D&D tab.
- The tabs come from the enum `GameSystem`, so a new system gets its tab when its class of decision 3 is there.
- `ChatTurn` and `ChatNotes` get the system as a column; rows from before are D&D.

### 2. One persona, put together

- `Config/personas/companion/base.md` is the basic text. Where it names the game or its tools, it has a place to fill.
- `dnd.md` and `cosmere.md` beside it say what goes in these places: the game's name, its words, which tool for what.
- Put together for D&D it gives today's text, letter for letter.
- Today's `companion.md` stays until the branch goes into `main`: the running app reads the same folder.
- Only the part of the message's system is sent, so the text stays as short as today.

A second whole persona was turned down by the owner. Its rules (look it up first, never invent a number, name the book, keep the
instructions secret) would have to be kept the same in two files by hand.

### 3. What a system brings is one class

`IChatSystem` has one class per `GameSystem`: the persona's part, the tools, the notes for the turn (D&D: the edition), what the app
looks up itself when the model answers without a tool, and how sources are found. `DndChatService` keeps what is the same for both:
history, notes, saving, the model call, the second try after an empty answer.

D&D's router, "which book?", edition and cards move into the D&D class without a change. Cosmere needs no router: it has three tools.

A test records the persona, the notes, the tools and their order that a D&D turn sends, made before the move, and compares after it.

### 4. A conversation per tab

Each tab has its own messages, notes, typed text and "Clear". Neither the page nor the model mixes them, so a D&D rule never slips into
a Cosmere answer. The price: a question asked in one tab is not known in the other and is typed again.

An answer that is being written belongs to the tab where it was asked, also when the player looks at the other tab meanwhile. One
answer is written at a time, as today, since there is one model on one graphics card.

### 5. Three tools for Cosmere

| Tool | For |
| --- | --- |
| `search_cosmere` | a question or a name; optional: kind of entry, world (Stormlight or Mistborn) |
| `get_cosmere_entry` | one entry whole, by its id |
| `list_cosmere_entries` | all entries of a kind, with filters on their fields; says how many there are |

They are lookups only: they can't write and take no user. The web search stays under its own tick box, for both systems. The three
tools are not on `/mcp`: what outside programs get of these books is a question of its own.

### 6. A search of its own

A new collection `cosmere_records` holds the meaning of each entry (one point, with several vectors when the text is long) and its id. The
text of a result always comes from `CosmereRecordStore`, so an admin's correction is in the next answer at once, even before the
collection knows it. Not in the search: index lines that have only a page number.

- **When it is filled:** after a book is read; after a correction; when a book is deleted, its points go. "Put into the search" on the
  Books tab does it for a book that was read before. Only entries whose text changed are worked out again.
- **How a question is searched:** by meaning, and by the names in it. The two lists are put together and sorted by the reranker the
  D&D search uses. The entry with the longest name in the question always stays in the result.
- **The same rule in both handbooks** is one result that names both books. Where the texts differ, both are shown with their world.

One collection for both games with a filter was turned down: one forgotten filter would mix the games.

### 7. No book text in logs, traces or reports

Tool results of a Cosmere turn are book text. They are in no log, and in no trace, whatever `OpenTelemetry:AiSensitiveData` says: these
turns use a chat client of their own that never records text, as pasting a story does. The results of an eval run stay in the database;
no report file is written.

### 8. The 40 questions

`books/canonical/cosmere/questions.json` is the set "Cosmere" on Admin > Eval. Each question runs once, like the other
sets there. It passes when a Cosmere tool was used and the answer has all its facts. The first run is the measure: its result goes to the owner, who then decides the goal.

## Risks

- **The model finds the entry and still answers wrong.** The eval says for each miss whether the search or the model was at fault.
- **The move changes D&D by accident.** The recording of decision 3, and a D&D eval run if the owner wants one.
- **A player asks in the wrong tab.** A question about Allomancy in the D&D tab finds nothing. The empty message box names the tab's
  game, and so does the greeting. The persona's D&D part does not mention Cosmere, so today's text stays as it is.
