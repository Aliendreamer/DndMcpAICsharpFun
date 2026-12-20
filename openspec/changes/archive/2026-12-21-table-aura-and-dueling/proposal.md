# Proposal: Aura of Protection and Dueling in the dice box

## Why

Roadmap 14. The dice box never guesses a bonus, so two common features still roll badly:

- **Aura of Protection** makes the paladin's own saves "bonus unknown", and allies' saves ignore the aura entirely
  (a silently missing +CHA). The app has no positions, so it cannot tell who stands within 10 ft (30 ft from level 18).
- **Dueling** makes every melee damage roll of a Dueling hero "bonus unknown", because the sheet does not say what
  each hand holds.

## What Changes

- **Aura (table state):** the Game table shows each paladin with the aura as "Aura: on/off" and gives every other
  hero an "In aura" switch. The DM sets any hero, a player sets their own. Saved, live for everyone, kept until
  changed. A save of a hero in an active aura (or of the paladin while their aura is on) adds the highest such
  paladin's CHA modifier, named "Aura (<paladin>)".
- **Dueling (at roll time):** when a Dueling hero picks damage for a melee weapon that is not two-handed, the picker
  shows "One weapon in hand" (ticked by default, remembered per hero for the session). Ticked adds +2 Dueling,
  unticked adds nothing; the bonus is known either way.
- Weapon data gains "two-handed" (5etools property `2H`).

## Impact

- New table for the aura state + migration, RLS (members read; DM/co-DM any row of the campaign, a player only their
  own hero), live announce of `CampaignPart.Party` after a change.
- `RollBonuses`, `RollService`, `RollRequest` (Dueling flag), `WeaponInfo`/`WeaponLookup`, `DiceBox.razor`,
  `CampaignTable.razor`.
- No HTTP endpoints, no MCP tool change, no language model.
