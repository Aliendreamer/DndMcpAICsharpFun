# campaign-days

## ADDED Requirements

### Requirement: The campaign's day

Each campaign SHALL have a day, a whole number from 1. Everyone who can open the campaign SHALL see it. Only the Owner and
Co-DMs of a live campaign SHALL move it, forward or back, never below 1. Each move SHALL be one entry in the campaign's log.
Nothing else in the system SHALL move it.

#### Scenario: The DM moves the day

- **WHEN** a Co-DM adds 3 days on day 12
- **THEN** the campaign is on day 15 and the log says who moved it from 12 to 15

#### Scenario: Two presses

- **WHEN** two DMs with day 12 on their page both add 1 day
- **THEN** the campaign is on day 13, and the second one is told that the day has changed

#### Scenario: A player

- **WHEN** a Player or a Viewer opens the campaign
- **THEN** they see the day and nothing to change it with

### Requirement: Suggestions only

The system SHALL suggest days when a session ends and after a long rest of the party, to the Owner and Co-DMs only. A
suggestion SHALL change nothing until it is confirmed.

#### Scenario: End session

- **WHEN** the DM ends a session with 4 in "Days that passed"
- **THEN** the session ends and the day moves by 4, or neither happens

#### Scenario: A long rest is not a day

- **WHEN** the party finishes a long rest and the DM does not press "+1 day"
- **THEN** the day stays

### Requirement: The days of a session

A session SHALL keep the campaign's day at its start and at its end, and the journal SHALL show them. Sessions without days
SHALL show none.

#### Scenario: Read back

- **WHEN** a session began on day 12 and ended on day 15
- **THEN** the journal says "Days 12 to 15"
