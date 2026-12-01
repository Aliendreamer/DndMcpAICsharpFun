# Proposal

## Why

565 of about 4,700 named things in the corpus are printed in two or more books (284 monsters, 121 gods, 92 spells), and
many versions differ (Monsters of the Multiverse rewrote Monster Manual and Tome of Foes stat blocks and races). The
chat silently answers from whichever version the search returns first, so some answers come from the wrong book (the
shadar-kai reference case got the Monsters of the Multiverse version, the expected answer is Tome of Foes).

## What Changes

- Before the model runs, the app checks the player's question for a named thing printed in two or more books with
  different text. If the question (or an earlier one in the conversation) names none of those books, the app answers
  itself, instantly and without a model call: "<Name> is in <Book A> and <Book B>, and the versions differ. Which one
  do you want?"
- Word-for-word reprints (text overlap 90% or more) are answered normally.
- When the player's next message names one of those books, the app tells the model to use that book's version.
- The eval answers the app's book question with the book of the case's evidence, then grades the final answer.

## Capabilities

### New Capabilities

- `chat-ask-which-book`: the chat asks which book's version the player means when versions differ.

### Modified Capabilities

(none)

## Impact

- `Features/Chat/DndChatService.cs` (`RunTurnAsync`), a new `Features/Chat/BookChoice.cs`,
  `Features/Retrieval/Entities/NamedEntityLookup.cs` (names, books and text of matches),
  `Features/Chat/ChatTurnTrace.cs` (`ChatTurnResult` carries the books asked about).
- `Features/Admin/EvalAdminEndpoints.cs` (`/admin/eval/turn` takes prior messages and returns the books asked about),
  `DndMcpAICsharpFun.http`, `dnd-mcp-api.insomnia.json`.
- `Tools/ModelEval` full mode (second turn naming the evidence book).
- Non-goals: using a campaign's allowed books to settle the choice; clickable book buttons.
