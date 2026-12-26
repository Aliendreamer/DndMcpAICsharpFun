# hero-current-state Specification

## Purpose
What a hero has used up: hit points, slots, Hit Dice and exhaustion, apart from the sheet.

## Requirements

### Requirement: A hero has a current state apart from the sheet

Each hero SHALL have current hit points, temporary hit points, used spell slots, used warlock slots, spent Hit Dice per die size and an exhaustion level
from 0 to 6. Changing them SHALL NOT add a version of the hero. No value SHALL go below zero or above what the sheet allows.

#### Scenario: Spending a slot

- **WHEN** a Wizard with three level 1 slots spends one
- **THEN** the page shows two left, and the hero's history has no new version

#### Scenario: Two presses at once

- **WHEN** two people spend the last level 3 slot at the same moment
- **THEN** one succeeds and the other is told that none is left

#### Scenario: Heroes from before

- **WHEN** a hero saved before this change with 12 of 30 hit points is opened
- **THEN** it has 12 hit points and nothing else spent

### Requirement: Warlock slots are counted on their own

A hero with Warlock levels SHALL show the slots of Pact Magic apart from the slots of other classes.

#### Scenario: Warlock and Sorcerer

- **WHEN** a hero is Warlock 3 and Sorcerer 3
- **THEN** the panel shows two level 2 warlock slots, and four level 1 and two level 2 normal slots

### Requirement: Temporary hit points take damage first

Damage SHALL reduce temporary hit points before hit points. New temporary hit points SHALL replace the old only when they are higher. Healing SHALL NOT
change temporary hit points.

#### Scenario: Damage with temporary hit points

- **WHEN** a hero with 20 hit points and 5 temporary takes 8 damage
- **THEN** it has 17 hit points and none temporary

#### Scenario: A smaller amount is offered

- **WHEN** a hero with 8 temporary hit points gets 5
- **THEN** it still has 8

### Requirement: Hit Dice come from the hero's classes

A hero SHALL have one Hit Die per level, of the size its class gives. A class whose die is not in the books SHALL show "Hit Die unknown" and SHALL NOT be
given a guessed size.

#### Scenario: Two classes

- **WHEN** a hero is Fighter 3 and Wizard 2
- **THEN** the panel shows three d10 and two d6

### Requirement: Only the owner and the DMs change a hero's state

The hero's owner, and the Owner and Co-DMs of its live campaign, SHALL be able to change the state. Everyone who can read the sheet SHALL be able to read
it. The database SHALL enforce both.

#### Scenario: Another player

- **WHEN** a Player tries to change another member's hero
- **THEN** it is refused and nothing changes

#### Scenario: Seen at once

- **WHEN** the DM heals a hero while its owner has the page open
- **THEN** the owner sees the new hit points without a reload

#### Scenario: Looking as another user

- **WHEN** an admin viewing as a user presses a slot
- **THEN** nothing changes and the look-only notice is shown

### Requirement: A running fight holds the hit points

While a hero is in a running fight, its state SHALL be changed only on the Game table. The panel and the hero cards SHALL show the fight's hit points
as they are now, and the panel SHALL say so, link to the Game table and offer no buttons. When the fight's numbers can't be had, the panel SHALL say
that the hit points are from before it.

#### Scenario: Hero in a fight

- **WHEN** the owner opens the hero page during the fight
- **THEN** nothing of the hero's state can be changed there, with a link to the Game table, where slots and uses can still be spent

#### Scenario: The hero is hit while its page is open

- **WHEN** a hero with 40 hit points takes 15 damage in the fight
- **THEN** its open page and its card on the Party tab show 25 without a reload

#### Scenario: The DM hid the hero in the fight

- **WHEN** a player opens the page of a hero the DM hid in the fight
- **THEN** the panel shows the hit points from before the fight and says so

### Requirement: A level raises the current hit points

When a saved version of the sheet has a higher level than the one before, the current hit points SHALL rise by as much as
the maximum did, also for a hurt hero. A hero at 0 hit points SHALL stay at 0. A new maximum without a new level SHALL NOT
raise a campaign hero's current hit points.

#### Scenario: A hurt hero gains a level

- **WHEN** a campaign hero with 9 of 12 hit points gains a level that raises its maximum to 20
- **THEN** it has 17 of 20 hit points

#### Scenario: A hero at 0

- **WHEN** a hero with 0 of 12 hit points gains a level
- **THEN** it still has 0 hit points

### Requirement: Exhaustion changes speed and maximum

The hero page SHALL show the speed, and for a 2014 hero the hit point maximum, that the exhaustion leaves. The sheet's own values SHALL NOT change.

#### Scenario: 2014 hero at level 4

- **WHEN** a 2014 hero with 44 hit points and speed 30 reaches exhaustion 4
- **THEN** the page shows a maximum of 22, at most 22 current hit points and speed 15, and says it is exhaustion

#### Scenario: 2024 hero

- **WHEN** a 2024 hero with speed 30 has exhaustion 2
- **THEN** the page shows speed 20 and an unchanged maximum

#### Scenario: During a fight

- **WHEN** a 2014 hero with 44 hit points gets exhaustion 4 while in a running fight
- **THEN** its fighter has a maximum of 22 and at most 22 current hit points

#### Scenario: The fight does not answer

- **WHEN** a hero in a running fight gets another level of exhaustion and the fight does not answer
- **THEN** the level is saved, and the page says that the fight may still show the old maximum

#### Scenario: Long rest at level 4

- **WHEN** a 2014 hero with exhaustion 4 takes a long rest with food and drink
- **THEN** it has exhaustion 3 and all 44 hit points

### Requirement: A hero's exhaustion shows in the fight

A hero's fighter SHALL show the hero's exhaustion level in the fight, and the Owner and Co-DMs SHALL be able to set a level from 0 to 6 there.

#### Scenario: Set in the fight

- **WHEN** the DM picks "Exhaustion" for a hero's fighter and chooses 2
- **THEN** the fight and the hero page both show exhaustion 2
