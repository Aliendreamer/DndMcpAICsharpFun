# Spec Delta

## ADDED Requirements

### Requirement: Fighters stand on the table's map

While a Cosmere fight runs, the table's map SHALL show its fighters as tokens, each with its name.

#### Scenario: No fight

- **WHEN** no fight runs
- **THEN** the map has no tokens

### Requirement: Only the allowed move a token

A player MUST move only their own hero's token. The Owner and Co-DMs move every token. Viewers and a look-only view move none.

#### Scenario: A player drags another hero

- **WHEN** a player asks to move another player's hero
- **THEN** nothing moves

### Requirement: A hidden fighter stays unknown

A player MUST NOT get a hidden fighter's token, name, place or picture, and shown tokens SHALL NOT tell that one is hidden.

#### Scenario: Unmoved tokens with a hidden enemy

- **WHEN** an enemy is hidden and nobody has moved
- **THEN** the player and the DM see every shown token in the same place

### Requirement: Places are kept

Places and the token size SHALL survive a restart for as long as the fight runs.

#### Scenario: A restart

- **WHEN** the app restarts during a fight
- **THEN** the tokens stand where they stood

### Requirement: A token stays where it is put

A dragged token SHALL stay under the pointer and stay where it is let go, and the map's "Full size" SHALL NOT change the size of
a token's picture against the map.

#### Scenario: Two drags

- **WHEN** a token is dragged twice without moving the pointer sideways or down
- **THEN** it does not move down

### Requirement: A failure shows and breaks nothing

A move or a size that can't be saved SHALL put the token or the slider back and say so, and the page SHALL keep working.

#### Scenario: The database is away

- **WHEN** a move can't be saved
- **THEN** the token goes back and the page says the move wasn't saved
