## Decisions (owner 2026-12-21 unless marked "my call")

- One dice box: Scratchpad uses `DiceBox` in a campaign-less mode — server dice, no log entry, no rerolls kept (my call).
- Saved encounters belong to a user (`OwnerUserId`), RLS like heroes. A campaign keeps a snapshot (monsters, counts, rating,
  party used) plus the source encounter id; editing the encounter later does not change the snapshot. Deleting an
  encounter keeps campaign snapshots (link becomes "deleted encounter") (my call).
- Rating: the book's XP budget (2014 DMG / 2024 rules by the encounter's edition) from real levels, plus a fight estimate
  from sheets and stat blocks shown under it as a second opinion (my call 3, owner "seems ok").
- Variations: ±1 of a monster, swap for a stronger/weaker monster of the same theme/environment, other target
  difficulty; each row shows both ratings. The model chooses which variations to try from a free-text request and
  summarises the best 2–3; it never does the math.
- Built in five slices, each shown to the owner before the next; the layout may change after each.
- Pages fit one screen; only inner lists scroll. Every write announces after commit (CLAUDE.md live-update rule).

## Slices

1. Scratchpad dice → `DiceBox` (campaign-less), tidy layout (no full-width one-digit fields).
2. Encounter library + campaign snapshot + links.
3. Real-hero party + book rating from real levels.
4. Fight estimate.
5. Variations + model.
