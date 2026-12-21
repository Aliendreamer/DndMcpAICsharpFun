## Context

The owner pre-approved designs for this run ("designs ok", 2026-12-21). Every call below is the coordinator's and is
listed for the owner to check.

## Decisions

### Buffs (dice box)

| Buff | Applies to | Dice |
| --- | --- | --- |
| Bless | weapon attack, spell attack, save | +1d4 |
| Bane | weapon attack, spell attack, save | −1d4 |
| Hex | weapon damage | +1d6 (necrotic) |
| Hunter's Mark | weapon damage | +1d6 |

- Ticked by the roller at roll time; remembered per hero on the page only (not saved), like the Dueling box.
- Shown only for purposes it applies to; the server ignores a buff that does not apply (a crafted request).
- The server rolls the buff dice (`CryptoRandomSource`) in the same roll; advantage/disadvantage never doubles them.
  A reroll rerolls the buff dice too. The result names each one: "Bless 1d4: 3", "Bane 1d4: −2".
- Hex and Hunter's Mark together are allowed (two spells, two casters possible). Bless and Bane together are allowed
  (they cancel on average; both are real effects).
- Free rolls and DM rolls without a purpose get no buffs. Divine Smite and other slot-based riders are left out: the
  player adds those dice freely.

### Concentration (fight tracker)

- `Fighter.Concentration` (string?, trimmed, at most 100 characters, blank = none). Kept in the journal and in a new
  nullable `Combatants.Concentration` column (synced in `SyncFightAsync`). Old journal events without it read as null.
- Who sets it: the DM and co-DM for any fighter; a player for their own hero's fighter (same rule as initiative).
- Setting a spell while another is held replaces it; the page asks first ("Casting Y ends concentration on X").
- Ends by itself (in `FightRules`, same change): HP reaches 0, or the fighter gains Incapacitated, Paralyzed,
  Petrified, Stunned or Unconscious.
- Save DC after damage: `FightRules.ConcentrationSaveDc(damage, edition)` = max(10, damage / 2 rounded down); 2024
  caps it at 30. Shown on the tracker row after the DM applies damage to a concentrating fighter, until the next change
  to that fighter. Not stored.
- Players see concentration on player fighters only; a monster's concentration stays secret (`PlayerFightView`).

## Risks

- A journal written before this change must still replay: covered by a serializer test with an old event.
