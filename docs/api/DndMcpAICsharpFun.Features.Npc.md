# <a id="DndMcpAICsharpFun_Features_Npc"></a> Namespace DndMcpAICsharpFun.Features.Npc

### Classes

 [GeneratedNpc](DndMcpAICsharpFun.Features.Npc.GeneratedNpc.md)

The generation result: the grounded stat block when the archetype resolved, or the
not-in-corpus flag + the available-archetypes menu for the caller to re-pick.

 [GeneratedNpcParty](DndMcpAICsharpFun.Features.Npc.GeneratedNpcParty.md)

A themed ensemble of grounded NPCs (leader first) resolved from a party template.

 [NpcArchetypes](DndMcpAICsharpFun.Features.Npc.NpcArchetypes.md)

Curated common NPC stat-block names (the MM NPC appendix roster) used as the suggestion
list when the caller's chosen archetype isn't in the corpus. The service can fetch ANY monster by
name; this is only the fallback menu. `Common` is the 2014 Monster Manual roster;
`For` returns the roster for an edition (2024 renames/replaces a few names).

 [NpcGenerationService](DndMcpAICsharpFun.Features.Npc.NpcGenerationService.md)

Grounds an NPC to a real corpus stat block: the caller (chat LLM) picks the archetype fitting a
concept, this validates it exists as a Monster entity by exact name and returns its real stats;
a miss (or a CR over maxCr) yields the not-in-corpus flag + the archetype menu. Not ownership-gated;
does NOT call an LLM — the persona invents the flavour around the returned numbers.

 [NpcPartyMember](DndMcpAICsharpFun.Features.Npc.NpcPartyMember.md)

One member of a generated NPC ensemble: its role plus the grounded NPC.

 [NpcPartyTemplates](DndMcpAICsharpFun.Features.Npc.NpcPartyTemplates.md)

Deterministic theme→ensemble templates. The theme selects a template by keyword substring
(first match wins) and is otherwise handed to the LLM for flavor — it is NEVER used as a monster
search filter. Every archetype is a member of the edition's grounded roster in `NpcArchetypes` (per-edition: the 2014 and 2024 rosters differ).

 [NpcStatBlock](DndMcpAICsharpFun.Features.Npc.NpcStatBlock.md)

A grounded NPC stat block resolved from a real corpus Monster entity.

 [NpcPartyTemplates.Template](DndMcpAICsharpFun.Features.Npc.NpcPartyTemplates.Template.md)

