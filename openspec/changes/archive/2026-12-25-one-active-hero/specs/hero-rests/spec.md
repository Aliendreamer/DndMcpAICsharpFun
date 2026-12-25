# hero-rests Specification

## MODIFIED Requirements

### Requirement: The DM can call a rest for the party

The Owner and Co-DMs SHALL be able to call a rest for the active heroes they tick. Dead and former heroes SHALL NOT be offered. While a session is open, the heroes in it SHALL be ticked
at first and the others not; without one, all SHALL be ticked. A long rest SHALL be done at once. A short rest SHALL open for each hero, so that
each player rolls their own Hit Dice; the DM SHALL be able to finish it for everyone.

#### Scenario: Long rest with a hero at 0 hit points

- **WHEN** the DM calls a long rest for four heroes and one has 0 hit points
- **THEN** three are rested and the page names the fourth with the reason

#### Scenario: Short rest

- **WHEN** the DM calls a short rest
- **THEN** each player sees it open on their hero without a reload

#### Scenario: A player

- **WHEN** a Player tries to call a party rest
- **THEN** it is refused

#### Scenario: A player is away

- **WHEN** the DM opens "Party rest" and one of four heroes is not in the session
- **THEN** three are ticked, and the DM can tick the fourth
