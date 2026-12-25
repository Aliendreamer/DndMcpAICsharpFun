## ADDED Requirements

### Requirement: Reward coins are logged

Coins given to a hero from an encounter reward SHALL be recorded as a campaign log entry (a `Reward` kind) naming the encounter, the hero and the amount.
The encounter is named as its newest ended fight was named, so a fight started hidden ("New fight") keeps the encounter's name out of the log and the journal;
the same holds for the magic-item gift entries of a reward.
Gemstones and art objects divided by the DM MAY be noted on the same entry. The entry SHALL file into the open session and show in the session journal.

#### Scenario: Coins logged

- **WHEN** 100 gp is given to Aria from "Goblin Ambush"
- **THEN** a Reward log entry records Aria, 100 gp and "Goblin Ambush", and it appears in the open session's journal

#### Scenario: A hidden encounter

- **WHEN** the reward of an encounter whose fight was started hidden is given
- **THEN** neither the Reward entry nor the gift entries hold the encounter's name

#### Scenario: Coins were never logged before

- **WHEN** a reward give adds coins to the party
- **THEN** each hero's coins are in the campaign log, where before this change coin changes left no log entry

### Requirement: A magic-item gift records its source

A magic-item gift entry SHALL record which encounter it came from when it is given as a reward, and no encounter when it is given in roleplay. The existing
gift log and its session-journal entry SHALL otherwise be unchanged.

#### Scenario: Reward gift

- **WHEN** a Cloak of Protection is given to Aria from "Goblin Ambush"
- **THEN** the gift entry names Aria, the Cloak and "Goblin Ambush"

#### Scenario: Roleplay gift

- **WHEN** a Cloak of Protection is given to Aria with no reward
- **THEN** the gift entry names Aria and the Cloak with no encounter
