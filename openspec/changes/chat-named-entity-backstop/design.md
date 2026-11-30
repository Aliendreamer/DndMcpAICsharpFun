# Design

## Context

The chat's tool rounds run inside the chat client pipeline (`UseFunctionInvocation`); the app only sees the final
response. The innermost step, `AnswerFromResultsChatClient`, already rewrites every request that ends in tool results
(it appends the closing message), so a request-level step there sees each tool round as it happens. The tools the model
can call travel in `ChatOptions.Tools`, `get_entity` among them. `NamedEntityLookup` (singleton) maps a text to the
entity ids it names: whole names first, then phrase holders and stat-block heading words (it finds Intellect Devourer
from "Devour Intellect"). Entity search with the player's own question ranks the missing entries first
(Intellect Devourer, Lamordia, The Hexblade).

## Goals / Non-Goals

**Goals:**

- One named entry per turn reaches the model when its own searches missed it.
- No change to turns that name nothing or already hold the entry; no extra model call.

**Non-Goals:**

- Fixing misreadings of data the model already has (a persona sentence is tested separately).
- Questions that name no entry ("do I get death saves?").
- Changing tool choice, the router, or the no-tool fallback in `DndChatService`.

## Decisions

- **A new `DelegatingChatClient`, `NamedEntityBackstopChatClient`, placed directly outside `AnswerFromResultsChatClient`.**
  It acts only when the request's last message is a tool result, so it runs once per tool round, before the closing
  message is added (the closing message must stay last). Alternative: a pre-fetch before the first model call (rejected
  by the owner: adds text to every naming question even when the model finds the entry itself).
- **"Named" = the top id from `NamedEntityLookup.FindAsync(lastUserText, sourceBook: null)`.** The lookup is injected as a
  delegate (`Func<string, CancellationToken, Task<string?>>`) so the client is unit-testable without a vector store.
  Alternative: top hit of a full entity search — rejected, it returns something for every question, named or not.
- **"Already present" = the id appears in any tool result text after the last user message** (results carry
  `"id":"…"`), or an app-made backstop pair (call id `app-backstop-get_entity`) is already in the request.
- **Re-added per request, fetched once per turn.** The function-invocation loop keeps its own message list, so a pair
  added to one inner request is gone from the next round's request; the client re-adds it each round while the model's
  own results still miss it, and caches the last (question, id) → text so a turn fetches once.
- **Fetch with the `get_entity` tool from `ChatOptions.Tools`**, appended as an assistant `FunctionCallContent` +
  tool `FunctionResultContent` pair (call id `app-backstop-get_entity`), the same shape `DndChatService` uses for its
  app-made lookups. If `get_entity` is not offered, do nothing. The result text is cut at
  `Retrieval:EntityWholeMaxChars` (default 14000) with a trailing "…", matching how search results mark a cut text.
- **Failures are swallowed and logged** (lookup or tool throws → request goes on unchanged); cancellation still flows.
- **Wiring:** `BuildChatClient` gets an optional lookup delegate and cap; `AddChat` resolves the singleton
  `NamedEntityLookup` and `RetrievalOptions` from the service provider.

- **Rule and Lore ids are dropped from the named ids** (id type segment `rule` / `lore`, as in `phb14.rule.long-rest`).
  First eval: the step fired in ~30 of 59 questions, mostly on rule/lore pages a question merely mentions ("long rest",
  "hit points", "The Streets of Sharn"), adding text and time; the rules and lore tools already cover those.
- **Trace visibility through a per-turn collector.** `DndChatService` puts a `List<ChatMessage>` in
  `ChatOptions.AdditionalProperties["dnd.backstop.added"]` for each model call; the step appends its call + result pair
  there (the options clone in `ConfigureOptions` is shallow, so the list is shared) once per turn; the service adds
  those messages to the turn trace as app-made (`ByApp`) calls. Without it the eval graded two right answers (Lamordia,
  Devour Intellect) as wrong-tool-data because the added entry never reached the trace.

## Risks / Trade-offs

- [The lookup names something the player didn't mean, e.g. a capitalised word that is also an entry name] → only one
  entry is added and the model still reads its own results; the eval shows whether it hurts.
- [Added text slows the turn] → only when the entry was missing, at most 14,000 characters per request, fetched once per turn.
- [The eval trace does not show the added call, since it happens inside the pipeline] → log it at Information with
  the id, so a run can be traced from the app log.
