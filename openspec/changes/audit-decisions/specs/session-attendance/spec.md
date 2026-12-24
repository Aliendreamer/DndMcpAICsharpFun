## MODIFIED Requirements

### Requirement: The DM decides who is not in the session

The Owner and Co-DMs SHALL be able to take a player or one hero out of the session and to put them in. Nobody else SHALL be able to do so for another
person. A player taken out SHALL NOT be able to join again until the DM puts them in.
The Owner or a Co-DM who was taken out SHALL be offered "Join", because they may put anybody in.

#### Scenario: A player without a device

- **WHEN** the DM puts in a player who never opened the app
- **THEN** the player's heroes are in the session and the player is shown as offline

#### Scenario: Taken out

- **WHEN** the DM takes a player out and the player opens the campaign
- **THEN** the page says that the DM marked them as not in this session, and offers no "Join"

#### Scenario: Another player tries

- **WHEN** a Player asks the server to take someone else out
- **THEN** it is refused and nothing changes

#### Scenario: The DM was taken out

- **WHEN** the Owner took themselves out of the session and opens the campaign
- **THEN** the page offers "Join", and pressing it puts them in the session

### Requirement: The DM joins by running the session

The Owner or Co-DM who presses "Start session" SHALL be in the session together with their own heroes of that campaign.

#### Scenario: A DM with a hero

- **WHEN** the Owner has one hero in the campaign and runs a session
- **THEN** the Owner and that hero are in the session
