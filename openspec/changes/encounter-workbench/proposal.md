## Why

The Scratchpad page (`/scratch`) confuses the owner: its dice panel is a second, different dice box that "does not work fine", and
its encounter panel builds an encounter and forgets it. DMs want to keep their encounters, use them in campaigns, rate them
against their real heroes and their gear, and try variations. Part of roadmap 18 (owner, 2026-12-21: "just build the real
thing", shown slice by slice).

## What Changes

1. Scratchpad dice: the Game table's `DiceBox` replaces `DiceRollerPanel`; rolls are shown, not saved (no campaign).
2. Encounter library: each user saves named encounters (like heroes); using one in a campaign stores a snapshot; links both
   ways ("Used in …" / "from encounter …").
3. Party from real heroes (the user's own, or a campaign's) or the quick party; the book's XP rating from real levels.
4. Fight estimate from hero sheets and monster stat blocks: rounds to win, damage taken, who is at risk.
5. Variations (±1 monster, swaps by theme/environment, target difficulty) with both ratings; the chat model picks which
   variations to try from a request and summarises the best; all numbers come from code.

## Impact

New table(s) with RLS for saved encounters and campaign snapshots (announced live), `Scratch.razor`, `EncounterPanel`,
`Features/Encounters`, `DiceBox` (campaign-less mode). The owner reviews each slice in the browser.
