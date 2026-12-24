## MODIFIED Requirements

### Requirement: Running a session

The Sessions tab SHALL offer the Owner and Co-DMs "Start session" beside "+ Add a past session"; while a session is open it SHALL read "Continue session". It SHALL
start a new session, or continue the open one, and open the Game table. Everyone else SHALL have a link to the Game table at the top of the campaign page. A campaign SHALL have at most one open session. The Owner
and Co-DMs SHALL be able to end it on the Game table. In an archived campaign no session SHALL be started or changed.

#### Scenario: Two DMs at once

- **WHEN** the Owner and a Co-DM press "Start session" at the same moment
- **THEN** both are in the same new session

#### Scenario: A player opens the table

- **WHEN** a player presses "Open the Game table" and no session is open
- **THEN** the Game table opens and no session is started

#### Scenario: Forgotten session

- **WHEN** a session was not ended and nothing changed on its Game table for 12 hours, and the DM presses "Start session"
- **THEN** the old session ends at its last entry and a new one starts
