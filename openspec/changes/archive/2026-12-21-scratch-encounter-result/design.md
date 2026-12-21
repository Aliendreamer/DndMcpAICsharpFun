## Context

Owner wrote roadmap 6 ("brainstorm first"); on 2026-12-21 they went to bed with "designs ok" — these are my calls,
listed for the morning.

## Decisions

1. **Terrain comes from 5etools data, not a code table** (owner rule: canonical JSON is the base). Fill `environment`
   (string list) for programmatic Monsters; 2014 monsters without it (85 of 450) are only eligible when the
   environment is Any **and** no environment was picked automatically — i.e. they can appear only when the builder
   found no shared environment.
2. **Automatic environment:** when the user leaves Any, the generator groups its candidates by environment, ignores
   `underwater` and `planar*`, and picks at random (seeded by the request's random source) among environments with at
   least 3 candidates that fit the budget; it falls back to today's behaviour when none qualifies. The picked
   environment is part of the result (`Environment`), so the panel can say "Forest".
3. **Theme still works with environment** (both filters apply). "No monsters fit" note names both.
4. **Cards:** reuse `EntryCardBuilder` monster cards (chat) in a compact form: header line `2× Goblin · CR 1/4 · AC 15
   · HP 7`; expanding shows the full card. No new card type.
5. **Reroll** = build again with the same inputs; the generator is already randomised by its source order — add a
   shuffle of candidates (seeded per click) so two clicks differ. No per-monster swap (cost: a user who likes one
   monster rerolls the whole set).
6. **Scope:** chat `build_encounter` tool and session prep unchanged — shuffle and the automatic environment are opt-in (`variety`), set only by the panel (review ruling, `a1dac602`); no "take a scratch encounter to a campaign" (needs a campaign
   picker; Game table already adds to its fight).
