# <a id="DndMcpAICsharpFun_Features_SessionPrep"></a> Namespace DndMcpAICsharpFun.Features.SessionPrep

### Classes

 [SessionPrepPacket](DndMcpAICsharpFun.Features.SessionPrep.SessionPrepPacket.md)

A cohesive, campaign-scoped prep packet: an encounter for the party, a fitting NPC, and
setting lore hooks — each a grounded sub-result the persona weaves into a session outline.

 [SessionPrepService](DndMcpAICsharpFun.Features.SessionPrep.SessionPrepService.md)

Composes the shipped encounter, NPC, and setting-lore surfaces into one campaign-scoped prep
packet. Adds no grounding of its own — each sub-service keeps its grounding and ownership check.
The encounter build runs FIRST so its ownership check gates the whole prep. No LLM call.

