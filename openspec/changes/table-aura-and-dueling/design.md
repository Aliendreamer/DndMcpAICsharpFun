# Design: Aura of Protection and Dueling in the dice box

## Context

`RollBonuses.For` (pure) works out a hero's bonus from the sheet; `RollService.PreparePlayerAsync` calls it through
`BonusAsync`. `SaveBonus` returns Unknown for any hero with a feature starting "Aura of Protection";
`WeaponDamage` returns Unknown for a melee weapon when the hero has "Dueling". The app tracks no positions or hands.

## Approaches

1. **Player ticks both at roll time.** Simple, always current; the player's word and easy to forget for the aura,
   which other people's rolls depend on.
2. **Both are table state.** Less clicking; hands go stale between attacks.
3. **Chosen (owner, 2026-12-20): Dueling at roll time, aura as table state.** The player knows their hands; the DM
   knows where people stand.

## Decisions

- **Aura state:** one row per hero in a campaign, `HeroAuraStates(CampaignId, HeroId, InAura bool, AuraOn bool)`
  (exact shape is the builder's). `AuraOn` matters only for a hero whose sheet has Aura of Protection (default on);
  `InAura` for everyone else (default off). Missing row = defaults.
- **Who changes it:** the DM and co-DMs any hero of the campaign; a player only a hero they own. Viewers never.
  Enforced by RLS (and `CampaignAccess` for hiding the switches). Archived/frozen campaigns: no changes. Look-only
  viewing: the write fails like every other write.
- **Live:** after commit, announce `CampaignPart.Party` (or the part the party list already reloads on); pages read the
  state again as their own user.
- **Bonus:** a save of hero H gets `+max(CHA mod)` over the paladins P in the campaign with AuraOn whose aura covers
  H: P itself, or H with InAura. Named `Aura (<P name>)`. Two auras never add up. A paladin with the aura off rolls
  saves normally (no longer Unknown). CHA mod comes from P's latest sheet; P's sheet unreadable → H's save is Unknown
  only if H is InAura (or is P).
- **Which heroes have the aura:** a feature whose name starts "Aura of Protection" (as today). Range label: "10 ft",
  "30 ft" at paladin level 18+. Labels only.
- **Dueling:** `RollRequest` gains `OneWeaponInHand bool?` (null = not asked). The picker shows the tick box only for a
  Dueling hero with a melee, non-two-handed weapon's damage. Ticked → `+2 Dueling` part; unticked → no Dueling part.
  Both known. Default ticked; the last choice is remembered per hero in the picker state (in memory, per page).
  Rules check per edition: 2014 "wielding a melee weapon in one hand and no other weapons"; 2024 "holding a Melee
  weapon in one hand and no other weapons". A shield is fine in both.
- **Two-handed:** `WeaponInfo` gains `TwoHanded` from 5etools property `2H`. Versatile (`V`) weapons count as
  one-handed when the box is ticked (the player says so).

## Non-goals

- No positions, map or distances; no conditions (unconscious/incapacitated) tracking — the DM turns the aura off.
- No other auras (Aura of Courage etc. add no number).
- The chat/MCP tools are unchanged.

## Risks

- Aura state is campaign-wide and stale if nobody updates it — visible on the Game table, so the DM can fix it.
