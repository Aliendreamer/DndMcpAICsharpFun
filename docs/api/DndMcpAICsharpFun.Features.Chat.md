# <a id="DndMcpAICsharpFun_Features_Chat"></a> Namespace DndMcpAICsharpFun.Features.Chat

### Namespaces

 [DndMcpAICsharpFun.Features.Chat.Routing](DndMcpAICsharpFun.Features.Chat.Routing.md)

 [DndMcpAICsharpFun.Features.Chat.Tools](DndMcpAICsharpFun.Features.Chat.Tools.md)

### Classes

 [AnswerFromResultsChatClient](DndMcpAICsharpFun.Features.Chat.AnswerFromResultsChatClient.md)

After tool results, asks the user's question once more with a reminder to answer from the results as printed.
qwen3 read long results loosely (a house's other mark, a dropped rule); in replays of saved eval turns this
closing message beat the persona alone (12/14 vs 10/14). Only the request sent to the model changes.

 [AskedBook](DndMcpAICsharpFun.Features.Chat.AskedBook.md)

A book offered to the player, with the id of that book's copy of the named thing.

 [BookChoice](DndMcpAICsharpFun.Features.Chat.BookChoice.md)

Writes the app's "which book?" question and, once the player answers, the note for the model.

 [BookMentions](DndMcpAICsharpFun.Features.Chat.BookMentions.md)

Recognises which catalog books a piece of text names: a book key as a whole word, a full display
name, or a common alias ("xanathars", "tome of foes"). Case-insensitive; apostrophes are ignored.

 [CardAbility](DndMcpAICsharpFun.Features.Chat.CardAbility.md)

A monster's ability score and its modifier ("STR", 8, "-1").

 [CardBlock](DndMcpAICsharpFun.Features.Chat.CardBlock.md)

A paragraph of an entry, optionally under its own name.

 [CardFact](DndMcpAICsharpFun.Features.Chat.CardFact.md)

A label and its value on a card ("AC", "11 (natural armor)").

 [CardSection](DndMcpAICsharpFun.Features.Chat.CardSection.md)

A titled (or untitled) run of paragraphs on the open card.

 [ChatCardLoader](DndMcpAICsharpFun.Features.Chat.ChatCardLoader.md)

Loads the cards for the entries an answer shows. A slow or failing lookup costs the cards, never the answer:
it gives an empty result and a warning. Only the caller cancelling throws.

 [ChatCards](DndMcpAICsharpFun.Features.Chat.ChatCards.md)

Picks the looked-up entries an answer shows as cards: the ones it names, three at most.

 [ChatEdition](DndMcpAICsharpFun.Features.Chat.ChatEdition.md)

Works out which edition of the rules a conversation uses (the newest player message that names
one wins, 2014 when none does) and writes the system note that tells the model.

 [ChatMarkdown](DndMcpAICsharpFun.Features.Chat.ChatMarkdown.md)

Turns an AI answer into safe HTML. The answer may quote web pages, so raw HTML is shown as text, images are
never loaded and only http(s) and in-app links stay active.

 [ChatPersonaOptions](DndMcpAICsharpFun.Features.Chat.ChatPersonaOptions.md)

 [ChatRateLimiter](DndMcpAICsharpFun.Features.Chat.ChatRateLimiter.md)

Counts chat messages per user, so people who share a network address don't share a limit.

 [ChatRepository](DndMcpAICsharpFun.Features.Chat.ChatRepository.md)

Persists and replays chat conversation turns.

 [ChatSource](DndMcpAICsharpFun.Features.Chat.ChatSource.md)

A book page behind an answer: the catalog key and the page printed in the book.

 [ChatSources](DndMcpAICsharpFun.Features.Chat.ChatSources.md)

Picks the book pages to link under a chat answer from the turn's tool results.

 [ChatTraceLink](DndMcpAICsharpFun.Features.Chat.ChatTraceLink.md)

Key of the Langfuse trace id on a live assistant `ChatMessage`.

 [ChatTurnResult](DndMcpAICsharpFun.Features.Chat.ChatTurnResult.md)

 [ChatTurnTraceBuilder](DndMcpAICsharpFun.Features.Chat.ChatTurnTraceBuilder.md)

 [BookChoice.Choice](DndMcpAICsharpFun.Features.Chat.BookChoice.Choice.md)

The book the player picked, with the note for the model.

 [CompanionToolset](DndMcpAICsharpFun.Features.Chat.CompanionToolset.md)

The per-user companion tools (character resolution, encounters, build advice, lore, rules, downtime,
NPCs, session prep, crafting), one class each in <code>Tools/</code>, offered to the chat and the MCP server alike.
Scoped: several of the services the tools use are scoped.

 [ConversationNotesWriter](DndMcpAICsharpFun.Features.Chat.ConversationNotesWriter.md)

Folds new conversation turns into a short running set of notes with one think-off model call.

 [DndChatService](DndMcpAICsharpFun.Features.Chat.DndChatService.md)

 [EditionPinnedTools](DndMcpAICsharpFun.Features.Chat.EditionPinnedTools.md)

Wraps the three search tools so every call carries the chat's edition, whatever the model passed: the chat
decides the edition, not the model.

 [EditionPinningChatClient](DndMcpAICsharpFun.Features.Chat.EditionPinningChatClient.md)

Pins the edition on the search tools of every request: reads the chat's `DndVersion` from
`AdditionalProperties` and swaps `Tools` for
`Pin`'s wrappers. It must sit outside function invocation: that client takes the
functions it runs from the options it receives, so the wrapped functions are what both the model sees and gets invoked.

 [EntityVersion](DndMcpAICsharpFun.Features.Chat.EntityVersion.md)

One book's copy of a named thing.

 [EntryCard](DndMcpAICsharpFun.Features.Chat.EntryCard.md)

What a chat card shows for one stored entry; built only from the entry's own stored values.

 [EntryCardBuilder](DndMcpAICsharpFun.Features.Chat.EntryCardBuilder.md)

Turns a stored entry into the values a chat card shows. Every value comes from the stored fields; a missing,
empty or unexpectedly shaped one is left out, never guessed. The type-specific parts are in the partial files.

 [LoreQuestions](DndMcpAICsharpFun.Features.Chat.LoreQuestions.md)

Reads whether a player's message asks about a creature's or place's lore (behaviour, history, ecology, society)
rather than its numbers. The one list of phrases; the named-entity backstop asks get_entity for the lore on a match.

 [McpClientOptions](DndMcpAICsharpFun.Features.Chat.McpClientOptions.md)

 [McpToolsProvider](DndMcpAICsharpFun.Features.Chat.McpToolsProvider.md)

Lazily creates the MCP client and lists its tools on first use. In the merged
single-process host the MCP server and client share a process, so creating the
client eagerly at startup would self-deadlock (the server is not yet listening).
A failed init is NOT cached forever — it self-heals: a failure returns an empty tool set and the next
call tries the connection again. The "mcp-loopback" client's circuit breaker is what stops a dead
endpoint from being hammered: while it is open the connect fails at once and the turn goes on without tools.

 [NamedEntityBackstopChatClient](DndMcpAICsharpFun.Features.Chat.NamedEntityBackstopChatClient.md)

When a request ends in tool results and none of them holds the entry the player's last message names, adds that
entry as an app-made <code>get_entity</code> call and result. ministral rewrote "Devour Intellect" into a spell question
and never saw the Intellect Devourer entry; the player's own words name it. The function-invocation loop keeps its
own message list, so the pair is re-added to every request while the model's results still miss the entry; the
fetch is cached so a turn fetches once. Only the request sent to the model changes.

 [PersonaProvider](DndMcpAICsharpFun.Features.Chat.PersonaProvider.md)

Resolves and caches the active persona text from the configured personas directory.
Falls back to a built-in default when the configured persona file is absent or empty,
so chat never runs without a system prompt.

 [RecentHistory](DndMcpAICsharpFun.Features.Chat.RecentHistory.md)

The end of a conversation; <code class="paramref">OlderUserTurns</code> are the user's own among the older ones.

 [ToolCallTrace](DndMcpAICsharpFun.Features.Chat.ToolCallTrace.md)

### Interfaces

 [IBookVersions](DndMcpAICsharpFun.Features.Chat.IBookVersions.md)

The books that hold a named thing in versions that differ.

 [IMcpToolsProvider](DndMcpAICsharpFun.Features.Chat.IMcpToolsProvider.md)

Supplies the MCP tool set to the chat service.

