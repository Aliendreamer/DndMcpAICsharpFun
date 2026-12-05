# Proposal: small leftovers (2026-12-05)

## Why

Owner asked to clear the small technical leftovers. Recon:

- Stale `ManualCasesTests` OpportunityAttack test: already passing. No work.
- Proficiency bonus vs CR: all 555 printed PBs match their CR; 2014 blocks print none. No work.
- TCE summon stat blocks (16: Steel Defender, Homunculus Servant, Beasts of the Land/Sea/Sky, the Summon spirits…)
  print HP/AC formulas ("2 + your Intelligence modifier + five times your artificer level", "13 + PB"), but the fields
  keep only the leading number, and the served text is rendered from fields: the chat sees "AC 15, HP 2".
- Lore follow-ups deferred by `entity-related-lore`: the named-entity backstop never adds lore, and `search_dnd` entity hits carry no "Lore available" line.

## What Changes

- Monster HP and AC can carry a printed formula (`hp.special`, `ac[].special`, the 5etools shapes) and the renderer
  prints it; the 16 TCE summons get overrides with their printed formulas.
- The backstop asks for lore when the question is a lore question; `search_dnd` entity hits carry (`search_lore` returns prose blocks only)
  the offer line.

## Impact

`MonsterCanonicalTextRenderer`, `MonsterFields` if needed, `books/canonical/tce*.json`, `NamedEntityBackstopChatClient`,
`DndMcpTools` (`search_dnd`, `search_lore`).
