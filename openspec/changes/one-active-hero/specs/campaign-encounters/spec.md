# campaign-encounters Specification

## MODIFIED Requirements

### Requirement: A fight starts from one encounter

With no fight running, the Fight area SHALL show the Owner and Co-DMs the campaign's encounters that are not defeated, each with "Start fight", and the
choice to hide the monsters from players. Starting SHALL put the encounter's monsters and the party into a new fight with the
encounter's name, all of it or nothing. The party SHALL be the active heroes in the open session; without an open session it SHALL be all active heroes of the campaign.
The Fight area SHALL name the heroes who will join.

#### Scenario: Start fight

- **WHEN** the DM presses "Start fight" on an encounter with 4 goblins and 1 ogre with 3 heroes in the session
- **THEN** one fight with 8 fighters is running

#### Scenario: Hidden monsters

- **WHEN** the DM starts an encounter with "Hidden" ticked
- **THEN** players see neither its monsters nor its name

#### Scenario: Another DM was faster

- **WHEN** a Co-DM started a fight a moment earlier
- **THEN** the second start adds nothing, and the page says that a fight is already running

#### Scenario: A large encounter

- **WHEN** the DM starts an encounter with 30 goblins
- **THEN** all 30 and the party are in the fight within the time limit

#### Scenario: A player is away

- **WHEN** 3 of the campaign's 4 heroes are in the session and the DM starts an encounter
- **THEN** those 3 are in the fight and the fourth is not

#### Scenario: Nobody joined yet

- **WHEN** a session is open and no hero is in it
- **THEN** the Fight area says that no hero has joined yet, and the DM can still start the fight

#### Scenario: No session

- **WHEN** no session is open and the DM starts an encounter
- **THEN** all active heroes of the campaign are in the fight, and no dead or former one
