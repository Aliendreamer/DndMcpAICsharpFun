# party-stash Specification

## Purpose
One stash per campaign for the party's coins and items: who reads it, who fills it, and how things are handed out.

## Requirements

### Requirement: A stash for the party

Each campaign SHALL have one stash with coins and items. Every member SHALL be able to read it. Someone who only watches a
public campaign SHALL NOT.

#### Scenario: A player looks

- **WHEN** a player opens the Party tab
- **THEN** they see the coins and items of the stash and no buttons to change it

### Requirement: Who changes the stash

Only the Owner and Co-DMs of a live campaign SHALL put things in, take them out or hand them out. The database SHALL decide
this.

#### Scenario: A player tries

- **WHEN** a player calls for coins to be taken out
- **THEN** it is refused and the stash is unchanged

### Requirement: Handing out

Handing out SHALL move an item or coins from the stash to one active hero exactly once, with a log entry. It SHALL be refused
while the hero is in a fight.

#### Scenario: Two DMs at once

- **WHEN** the Owner and a Co-DM hand out the same single item at the same time
- **THEN** one hero gets it and the other hand-out is refused

#### Scenario: More than there is

- **WHEN** 50 gp are handed out and the stash has 40
- **THEN** it is refused and nothing moves
