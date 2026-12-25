# <a id="DndMcpAICsharpFun_Features_Downtime"></a> Namespace DndMcpAICsharpFun.Features.Downtime

### Classes

 [DowntimePlanResult](DndMcpAICsharpFun.Features.Downtime.DowntimePlanResult.md)

 [DowntimeService](DndMcpAICsharpFun.Features.Downtime.DowntimeService.md)

Retrieves downtime/crafting rule prose for a universal (non-campaign, non-user) activity, scoped to
the downtime source books so unrelated prose is excluded, and returns cited passages for the chat
persona to compose into a plan. Not ownership-gated. Does NOT call an LLM.

 [DowntimeSources](DndMcpAICsharpFun.Features.Downtime.DowntimeSources.md)

The source books downtime/crafting retrieval is scoped to. VALUES are the stable
`dnd_blocks.source_key` payloads (see <code>BookCatalog</code>), not display names — a mismatch scopes to
nothing. XGE holds the detailed downtime/crafting rules; the DMG holds the basics. Scoping to these
excludes unrelated prose a naive semantic query surfaces for a downtime question.

