## 1. Rules (pure)

- [ ] 1.1 `WeaponInfo.TwoHanded` from 5etools property `2H`
- [ ] 1.2 `RollBonuses`: Dueling bonus from a one-weapon flag; aura bonus from an aura input (paladins covering the hero); no more Unknown for either

## 2. Aura state

- [ ] 2.1 Table + migration + RLS (DM/co-DM any hero of the campaign, player own hero, members read; frozen campaigns refuse)
- [ ] 2.2 Repository read/write + live announce after commit; tests run as `dnd_app`

## 3. Rolls

- [ ] 3.1 `RollRequest.OneWeaponInHand`; `RollService` passes it and the campaign's aura state to `RollBonuses`

## 4. Pages

- [ ] 4.1 Game table party list: "Aura: on/off" for paladins, "In aura" switches, hidden where the user may not change them
- [ ] 4.2 Dice box: "One weapon in hand" tick box for Dueling melee damage, default ticked, remembered per hero

## 5. Check

- [ ] 5.1 Full suite; browser check of the switches and a save + Dueling roll
