# bastions

## MODIFIED Requirements

### Requirement: Bastion turns

When the Bastion's campaign has "This campaign uses Bastions" ticked, the system SHALL let the Bastion's owner, or the
campaign's Owner or a Co-DM, take a Bastion turn: an order and option per special facility of each contributor, or
Maintain for the whole Bastion, which rolls (or accepts a typed roll for) the d100 Bastion Events table. Each turn SHALL
be saved in a log with day, orders, rolls, results and gold in/out. Work longer than one turn SHALL keep the facility
busy until it finishes. No turn SHALL be taken in an archived campaign. A turn SHALL be due when the Bastion's turn length has
passed on the campaign's day since its last turn, one for each full length. The Bastion's owner SHALL take only turns that are
due; the campaign's Owner and Co-DMs SHALL be able to take one at any time. In a campaign only its Owner and Co-DMs SHALL change
the turn length, and a player's Bastion that joins a campaign SHALL start at 7 days.

#### Scenario: Maintain

- **WHEN** the user issues Maintain and types roll 47
- **THEN** the event for 47 from the table is shown and saved on the turn

#### Scenario: Three weeks away

- **WHEN** the campaign moves from day 10 to day 31 and the Bastion's last turn was on day 10
- **THEN** the campaign's Bastions tab and the Bastion's page say that 3 turns are due

#### Scenario: Not due yet

- **WHEN** a player opens the Turns tab 4 days after the last turn
- **THEN** the page says when the next turn is due, and the player can't take one

#### Scenario: A shorter turn length

- **WHEN** a player takes their Bastion out of the campaign, sets its turn length to 1 day and brings it back
- **THEN** its turn length in the campaign is 7 days
