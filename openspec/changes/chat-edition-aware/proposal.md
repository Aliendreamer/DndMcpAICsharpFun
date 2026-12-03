# Proposal

## Why

The 2024 Player's Handbook, Monster Manual 2025 and 2024 Dungeon Master's Guide now sit next to the 2014 books, and the
chat cannot tell them apart: search often ranks the 2024 text first, the model is never told two editions exist, and it
answers 2014-phrased questions with 2024 rules (Flurry of Blows, Travel Pace, Divine Smite). The chat eval dropped from
55/59 to 52/59 (reference) and 47/53 to 44/53 (cross-check) when the 2024 books landed.

## What Changes

- The chat works out its **edition** each turn: the last edition the player named in the conversation (a year, a 2024
  book key or a 2024 book name), else 2014.
- A system note tells the model both editions are loaded, which one this chat uses, that every result is tagged with its
  edition, to answer from the chat's edition and add one line when the other edition's version of the asked rule
  differs, and that lore holds for both.
- Every search result the model reads (`search_entities`, `search_lore`, `search_dnd`, `list_entities`, `get_entity`)
  carries its edition as `[2014]`/`[2024]`.
- Rules content (everything but lore-type entries) from the chat's edition ranks ahead of the other edition's; the
  other edition stays visible. The app supplies the edition, not the model.
- The named-entity backstop adds the chat-edition copy when a name matches entries in both editions.
- **Behavior change:** the app's "which book?" question is no longer asked when the differing versions are only the
  two editions' copies; the chat's edition is used. It is still asked between differing books of one edition.
- The encounter-rating, encounter-building and session-prep chat tools use the campaign's stored edition (else the chat's edition) instead of a hard-coded 2014.
- New reference eval cases for edition handling.

## Capabilities

### New Capabilities

- `chat-edition`: how the chat picks its rules edition and makes the model, search ranking, result tags, the named
  entry backstop and campaign tools follow it.

### Modified Capabilities

- `chat-ask-which-book`: the book question is skipped when the differing versions are only the 2014 and 2024 copies.

## Impact

- `Features/Chat` (DndChatService, BookChoice/BookMentions, NamedEntityBackstopChatClient, a new edition resolver and
  per-turn tool wrapper), `Features/Mcp/DndMcpTools.cs` (edition tag and an optional preferred-edition parameter),
  `Features/Retrieval` (edition-preferring reorder), `Tools/ModelEval/cases` (new reference cases).
- `DndMcpAICsharpFun.http` / insomnia unchanged unless an HTTP route's contract changes (none planned).
- No book data, schema or database changes.
