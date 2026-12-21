## ADDED Requirements

### Requirement: The fight tracks concentration

A fighter SHALL hold at most one concentration spell, set by the DM or co-DM, or by a player for their own hero's fighter; it SHALL end at 0 HP or when the fighter becomes incapacitated, and the tracker SHALL show the save DC after damage.

#### Scenario: A second spell replaces the first after asking

- **WHEN** the DM sets "Haste" on a fighter concentrating on "Bless"
- **THEN** the page asks "Casting Haste ends concentration on Bless" and, on yes, the fighter holds only Haste

#### Scenario: Damage shows the save DC

- **WHEN** the DM applies 24 damage to a concentrating fighter
- **THEN** the row shows "Concentration save DC 12"

#### Scenario: Concentration ends at 0 HP

- **WHEN** a concentrating fighter drops to 0 HP or gains Stunned
- **THEN** the fighter holds no concentration

#### Scenario: A monster's concentration stays secret

- **WHEN** a player views a fight where a monster concentrates
- **THEN** the player's view shows no concentration for that monster
