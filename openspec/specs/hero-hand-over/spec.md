# hero-hand-over Specification

## Purpose
Items and coins move from one hero to another of the same campaign exactly once, with a log entry and with secret items kept secret.

## Requirements

### Requirement: Who may give to whom

A Player SHALL be able to give an item or coins from their own active hero to any other active hero of the same campaign.
The Owner and Co-DMs SHALL be able to give from any living hero of the campaign to any active hero of it. The receiving
hero's owner SHALL NOT be asked. Viewers, watchers and everyone in an archived campaign SHALL NOT be able to give. The
database SHALL decide this, not only the page.

#### Scenario: A player gives from their own hero

- **WHEN** a player gives a potion from their active hero to another player's active hero
- **THEN** the potion is on the other hero and no longer on theirs

#### Scenario: Someone else's hero

- **WHEN** a player calls for a gift from a hero that is not theirs
- **THEN** it is refused and both heroes stay as they were

#### Scenario: The DM moves an item

- **WHEN** a Co-DM gives a sword from one player's hero to another player's active hero
- **THEN** the sword changes hands

#### Scenario: Another campaign

- **WHEN** the two heroes are not in the same campaign, or the receiver is not active
- **THEN** it is refused

### Requirement: A dead hero's things

While a hero is dead, only the Owner and Co-DMs SHALL be able to give from it. A raised hero SHALL follow the rules of a
living one, and what was given away before SHALL stay with the others.

#### Scenario: The DM hands them out

- **WHEN** the Owner gives an item from a dead hero to an active one
- **THEN** the item changes hands, while the dead hero's own player can't give it

#### Scenario: Raised again

- **WHEN** a dead hero's sword was handed out and the hero is raised afterwards
- **THEN** the sword stays with its new hero, and the raised hero's player can give from it again once it is active

### Requirement: An item changes hands exactly once

Giving an item SHALL take the chosen number of pieces off the giver and add them to the receiver in one step, or change
nothing. A line that reaches zero SHALL disappear. The pieces SHALL keep their typed weight and arrive as carried, and
SHALL join a matching line of the receiver. When the giving hero was saved since the page was shown, nothing SHALL be
given and the page SHALL say so.

#### Scenario: Some of many

- **WHEN** a hero with 20 arrows gives 5 to a hero who carries 10
- **THEN** the giver has 15 arrows and the receiver one line of 15

#### Scenario: More than there are

- **WHEN** someone gives 0 pieces, or more than the line holds
- **THEN** it is refused and nothing changes

#### Scenario: The same line twice

- **WHEN** two pages give the same single item at the same time
- **THEN** one succeeds, the other is told that the hero was changed, and the item exists once

#### Scenario: Two heroes give to each other at once

- **WHEN** two heroes give each other something at the same moment
- **THEN** both gifts arrive or one is refused, and nothing is lost or doubled

### Requirement: Coins change hands exactly once

Giving coins SHALL take one amount of one kind of coin from the giver and add it to the receiver, or change nothing. More
than the giver has, zero or a negative amount SHALL be refused. Coins SHALL NOT be changed into another kind.

#### Scenario: Ten gold

- **WHEN** a hero with 25 gp gives 10 gp
- **THEN** the giver has 15 gp and the receiver 10 gp more

#### Scenario: Not enough

- **WHEN** a hero with 5 gp and 100 sp gives 10 gp
- **THEN** it is refused and no coin moves

### Requirement: Worn and attuned items stay until taken off

The last piece of the armour a hero wears, of the shield it uses, or of an item it is attuned to SHALL NOT be given,
nor a shield whose bonus counts in its armour class. The page SHALL say that it must be taken off, or its attunement ended, first.

#### Scenario: Worn armour

- **WHEN** a hero gives the only chain mail it owns while wearing it
- **THEN** it is refused with the reason, and armour class stays right

#### Scenario: A spare one

- **WHEN** the hero owns two of them and gives one
- **THEN** it changes hands

### Requirement: Nothing is given in a fight

While the giving or the receiving hero is in a running fight, nothing SHALL be given between them, by anyone.

#### Scenario: The receiver fights

- **WHEN** the receiver is a fighter of a running fight and the giver is not
- **THEN** it is refused and the page says that a hero is in a fight

### Requirement: A secret item stays secret

A secret item SHALL keep its mark when it is given. Afterwards the receiving hero's owner, the campaign's Owner and
Co-DMs and admins SHALL see it; the giver's player SHALL NOT see it on the receiving hero. It SHALL NOT join an open line. No page, log line,
version name or refusal SHALL let anyone else notice it.

#### Scenario: Passed on

- **WHEN** a player gives a secret ring to another player's hero
- **THEN** the new owner and the DMs see it marked secret, and a third player sees no trace of it

#### Scenario: Revealed later

- **WHEN** the new owner reveals the ring
- **THEN** the ring and the log entry of this gift become visible to the campaign

### Requirement: Refusals keep other heroes' secrets

A refusal SHALL NOT tell a player what another player's hero owns: not its coins, nor whether its purse is full.

#### Scenario: A full purse

- **WHEN** a player gives coins to a hero whose purse can't hold them
- **THEN** the page says only that this hero can't take that now
