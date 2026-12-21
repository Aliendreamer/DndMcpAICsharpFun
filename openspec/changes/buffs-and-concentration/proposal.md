## Why

Roadmap 41 (Arcane Forge ideas), lead pick (1)+(2). At the table the most common bonus that is not on the sheet is a
spell on the hero: Bless, Bane, Hex, Hunter's Mark. Today the player adds the die by hand as a free die, so the
history shows a number without saying why. In fights, nobody tracks who is concentrating, so a second concentration
spell or a hit silently breaks one and the DM forgets the save.

## What Changes

- **Buffs in the dice box.** Tick boxes for Bless, Bane, Hex and Hunter's Mark next to the roll purpose, shown only
  when the buff applies to that roll. The server rolls the buff dice with the pool and names them in the result
  ("Bless 1d4: 3"). Remembered per hero on the page, like the Dueling box.
- **Concentration in the fight tracker.** A fighter can hold one concentration spell (a name). Setting a second one
  asks first ("Casting Y ends concentration on X"). After damage to a concentrating fighter the tracker shows the
  save DC. Concentration ends by itself at 0 HP or when the fighter becomes incapacitated.

## Capabilities

### Modified Capabilities

- `table-dice-box`: buff dice on attack, save and damage rolls.
- `live-fight-view`: concentration per fighter.

## Impact

- `Features/Dice` (RollBuffs, RollRequest, RollsActor, RollService), `DiceBox.razor`.
- `Features/Combat/Live` (Fighter, FightRules, FightCommands, FightService, PlayerFightView, FightSerializer),
  `Combatant` + one migration (`Concentration` text column), the fight tracker and player panel.
- No new HTTP endpoints, no new tables, no RLS change (the column lives on `Combatants`).
