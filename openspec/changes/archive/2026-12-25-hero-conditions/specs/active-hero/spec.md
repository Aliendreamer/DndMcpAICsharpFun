## MODIFIED Requirements

### Requirement: The DMs mark a hero dead or alive

The Owner and Co-DMs SHALL be able to mark every hero of the campaign dead or alive at any time outside a running fight, on the hero page and on
the Game table. Nobody else SHALL, also not the hero's player. A hero that reaches 0 hit points outside a fight SHALL NOT be marked dead by itself. A hero marked alive SHALL have at least 1 hit point and exhaustion of at
most 5. It SHALL be active when its player's place is free, and former otherwise.

#### Scenario: A hero dies outside a fight

- **WHEN** Aria has 2 hit points, fails a jump, takes 5 damage, and the DM marks her dead
- **THEN** Aria shows "Dead", takes part in nothing, and her player can add a new hero at once

#### Scenario: 0 hit points outside a fight

- **WHEN** Aria falls to 0 hit points outside a fight and the DM does nothing
- **THEN** she is still alive and active with 0 hit points

#### Scenario: While a fight runs

- **WHEN** a hero is in a running fight and the DM opens its page
- **THEN** "Mark dead" can't be pressed and the page says that a hero at 0 hit points is marked dead when the fight ends unless it is stable

#### Scenario: Raised

- **WHEN** Aria is dead with 0 hit points, her player has no other active hero, and the DM marks her alive
- **THEN** Aria is active with 1 hit point

#### Scenario: Raised after a new hero came

- **WHEN** Aria's player already plays Borin and the DM marks Aria alive
- **THEN** Aria is former, Borin stays active, and the player can ask to change back

#### Scenario: The player tries

- **WHEN** a player who is not a DM tries to mark their own hero alive
- **THEN** it is refused and there is no button for it
