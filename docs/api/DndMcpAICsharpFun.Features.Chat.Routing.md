# <a id="DndMcpAICsharpFun_Features_Chat_Routing"></a> Namespace DndMcpAICsharpFun.Features.Chat.Routing

### Classes

 [ExemplarIndex](DndMcpAICsharpFun.Features.Chat.Routing.ExemplarIndex.md)

The embedding backstop for the query router: per-group exemplar centroids (mean of the group's
seed-phrase vectors, L2-normalized), computed once on first use and cached. Classify returns the
argmax-cosine group and that cosine as confidence. Registered as a singleton so the exemplars are
embedded exactly once for the process.

 [QueryRouter](DndMcpAICsharpFun.Features.Chat.Routing.QueryRouter.md)

Pre-LLM query router (chat-query-router). Classifies a chat query to a tool group and returns the
narrowed tool set (that group's tools ∪ the always-safe core) when confident, else the full set
(the pre-router behavior). It only ever shapes the offered tool list — the LLM turn is unchanged.
A wrong/uncertain classification degrades safely: the always-safe core is always present, so the
model is never stranded.

 [QueryRouterOptions](DndMcpAICsharpFun.Features.Chat.Routing.QueryRouterOptions.md)

Options for the chat query router (bound from the "ChatQueryRouter" config section; appsettings
are git-crypt-masked, so live overrides come via <code>ChatQueryRouter__*</code> env). Code defaults
are the source of truth.

 [QuerySignals](DndMcpAICsharpFun.Features.Chat.Routing.QuerySignals.md)

High-precision deterministic signal pass for the query router. Returns a tool group ONLY when
exactly one signal family matches — an ambiguous query (0 or ≥2 matches) returns null and defers
to the embedding backstop. This keeps the fast path precise: it fires on clear intent and stays
silent when unsure, rather than guessing.

 [ToolGroups](DndMcpAICsharpFun.Features.Chat.Routing.ToolGroups.md)

Static tool-name → group map for the chat query router (chat-query-router). The classifier tags
a query to one group; the router then offers only that group's tools plus the always-safe core.
A tool name NOT in `Map` is treated as always-offered, so a newly-added chat tool is
never silently hidden by an out-of-date map.

### Interfaces

 [IExemplarIndex](DndMcpAICsharpFun.Features.Chat.Routing.IExemplarIndex.md)

The embedding backstop: argmax-cosine group for a query vector, with the cosine as confidence.

