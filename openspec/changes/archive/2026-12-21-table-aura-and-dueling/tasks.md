## 1. Rules (pure)

- [x] 1.1 `WeaponInfo.TwoHanded` from 5etools property `2H`
- [x] 1.2 `RollBonuses`: Dueling bonus from a one-weapon flag; aura bonus from an aura input (paladins covering the hero); no more Unknown for either

## 2. Aura state

- [x] 2.1 Table + migration + RLS (DM/co-DM any hero of the campaign, player own hero, members read; frozen campaigns refuse)
- [x] 2.2 Repository read/write + live announce after commit; tests run as `dnd_app`

## 3. Rolls

- [x] 3.1 `RollRequest.OneWeaponInHand`; `RollService` passes it and the campaign's aura state to `RollBonuses`

## 4. Pages

- [x] 4.1 Game table party list: "Aura: on/off" for paladins, "In aura" switches, hidden where the user may not change them
- [x] 4.2 Dice box: "One weapon in hand" tick box for Dueling melee damage, default ticked, remembered per hero

## 5. Check

- [x] 5.1 Full suite (6615) and bUnit component tests of the switches and the Dueling tick box (roadmap 44); hands-on browser check left to the owner
