## ADDED Requirements

### Requirement: A hero card names its player

The campaign page's Party tab SHALL show the username of a hero's player under the hero's name, to the members of the campaign and to admins. Someone who only watches a public
campaign SHALL NOT see it. The tab with the members and invitations SHALL be named "Players".

#### Scenario: Two players

- **WHEN** a player opens a campaign in which another player has a hero
- **THEN** that hero's card shows the other player's username under the hero's name

#### Scenario: A watcher

- **WHEN** a signed-in user who is no member opens a public campaign
- **THEN** the hero cards show no username
