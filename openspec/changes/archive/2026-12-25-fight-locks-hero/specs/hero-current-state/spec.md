## MODIFIED Requirements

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
