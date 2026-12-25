# hero-rests Specification

## Purpose

A hero takes a short or long rest by the 2014 or 2024 rules, alone or with the party. The page lists what comes back before
anything changes, and every finished rest is an entry in the campaign's journal.

## Requirements

### Requirement: Short rest

A hero's owner, or the Owner or a Co-DM of its live campaign, SHALL be able to start a short rest, spend Hit Dice one at a time and finish it. Each die
SHALL be rolled by the server and add the Constitution modifier. Warlock slots SHALL come back when the rest is finished.

#### Scenario: One Hit Die

- **WHEN** a hero with 21 of 44 hit points and Constitution +2 rolls 7 on a d10
- **THEN** it has 30 hit points and one Hit Die less

#### Scenario: Low roll with a negative modifier

- **WHEN** a hero with Constitution -2 rolls 1
- **THEN** a 2024 hero gains 1 hit point and a 2014 hero gains none

#### Scenario: Browser closed in the middle

- **WHEN** the player rolls one die, closes the browser and opens the hero again
- **THEN** the short rest is still open and the rolled hit points are there

#### Scenario: Cancelled

- **WHEN** a warlock rolls one die and cancels the rest
- **THEN** the rolled hit points stay and the warlock slots don't come back

### Requirement: Long rest

A long rest SHALL give back all hit points, spell slots and warlock slots, remove temporary hit points and lower exhaustion by one level. A 2014 hero
SHALL get back spent Hit Dice up to half of its total, at least one; a 2024 hero SHALL get back all. A hero with 0 hit points SHALL NOT take one.

#### Scenario: 2014 Hit Dice

- **WHEN** a level 8 hero of a 2014 campaign has spent six Hit Dice and takes a long rest
- **THEN** two are still spent

#### Scenario: 2024 Hit Dice

- **WHEN** a level 8 hero of a 2024 campaign has spent six Hit Dice and takes a long rest
- **THEN** none is spent

#### Scenario: Without food

- **WHEN** an exhausted 2014 hero takes a long rest and "ate and drank" is not ticked
- **THEN** the exhaustion stays

#### Scenario: At 0 hit points

- **WHEN** a hero with 0 hit points starts a long rest
- **THEN** it is refused with the reason

### Requirement: The page shows what a rest gives before it is taken

Before a rest is finished the page SHALL list what will come back. The rest SHALL give exactly that.

#### Scenario: Preview

- **WHEN** a hero misses 10 hit points and two level 1 slots and opens the long rest
- **THEN** the page lists both, and nothing has changed yet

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

### Requirement: No rest during a fight

A hero in a running fight SHALL NOT start a rest. A hero with an open short rest that joins a fight SHALL have that rest closed as if cancelled. While the
campaign has a running fight, starting a short rest or taking a long rest for the party SHALL be refused for every hero, also for those not in the fight.
Short rests that were open before it MAY still be finished by the heroes not in the fight.

#### Scenario: Ambush

- **WHEN** the DM adds a hero with an open short rest to a fight
- **THEN** the rest is closed, and hit points already rolled stay

#### Scenario: Party rest while a fight runs

- **WHEN** a DM confirms a long rest for the party after another DM started a fight without any hero in it
- **THEN** no hero rested, no log entry is written, and the page says that a fight is running
