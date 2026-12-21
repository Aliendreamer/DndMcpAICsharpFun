## ADDED Requirements

### Requirement: Spell buffs add their own dice

The dice box SHALL offer Bless and Bane on attack and save rolls and Hex and Hunter's Mark on weapon damage rolls, and the server SHALL roll each ticked buff's die with the roll and name it in the result.

#### Scenario: Bless on a save

- **WHEN** a player ticks Bless and rolls a Wisdom save
- **THEN** the result adds a d4 rolled by the server, shown as "Bless 1d4: N", and the total includes it

#### Scenario: Bane subtracts

- **WHEN** a hero under Bane rolls a weapon attack
- **THEN** the result subtracts a d4 rolled by the server, shown as "Bane 1d4: −N"

#### Scenario: A buff that does not apply is ignored

- **WHEN** a request carries Hex on a save
- **THEN** no d6 is rolled and the result names no Hex

#### Scenario: Advantage does not double buff dice

- **WHEN** a hero with Bless rolls an attack with advantage
- **THEN** two d20s are rolled and one d4
