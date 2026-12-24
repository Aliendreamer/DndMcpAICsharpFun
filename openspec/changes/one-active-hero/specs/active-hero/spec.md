# active-hero Specification

## ADDED Requirements

### Requirement: One active hero per person

A hero in a campaign SHALL be active, former or dead. Each person, the Owner and Co-DMs included, SHALL have at most one active hero in a campaign. Only active
heroes SHALL join sessions, fights and party rests, roll at the table and count as the party.

#### Scenario: Two at once

- **WHEN** a player brings two heroes into a campaign at the same moment from two tabs
- **THEN** one is in the campaign and the other stays a practice hero, with the reason shown

#### Scenario: Several campaigns

- **WHEN** a player has an active hero in one campaign and brings another hero into a second campaign
- **THEN** both are active, each in its campaign

#### Scenario: A former hero stays out

- **WHEN** a player has an active and a former hero and the DM starts a fight without a session
- **THEN** only the active hero is in the fight

### Requirement: A hero is added when the place is free

"+ Add hero" SHALL show only to a person whose place is free: they never had a hero in the campaign, or their last active hero died. Adding then SHALL need
nobody's permission. While the campaign has a running fight, a new hero in place of a dead one SHALL have to wait until the fight is over. Taking the active hero out or deleting it SHALL NOT free the place.

#### Scenario: First hero

- **WHEN** a player who just joined the campaign opens the Party tab
- **THEN** they can add a hero without asking

#### Scenario: The place is taken

- **WHEN** a player with an active hero opens the Party tab
- **THEN** there is "Change hero" and no "+ Add hero"

#### Scenario: Taken out, then another

- **WHEN** a player takes their living hero out and picks another one
- **THEN** the DM is asked before the other one is in the campaign

### Requirement: The DM allows a change of hero

A player SHALL be able to ask for a change to one of their practice heroes of the campaign's edition, to a new hero, or to one of their living former heroes in
the campaign. The Owner and Co-DMs SHALL see the request with the hero's name, class and level and SHALL allow or refuse it. Until then the active hero SHALL stay
active. A person SHALL have at most one request in a campaign and SHALL be able to cancel it. The Owner and Co-DMs SHALL change their own hero without a request.

#### Scenario: Allowed

- **WHEN** a player asks to change from Aria to Borin and a Co-DM allows it
- **THEN** Borin is active, Aria is former, and both pages show it without a reload

#### Scenario: Refused

- **WHEN** the DM refuses the request
- **THEN** Aria stays active, Borin stays a practice hero, and the player sees that the DM refused

#### Scenario: During a session

- **WHEN** the change is allowed while Aria is in the open session
- **THEN** Borin is in the session in Aria's place

#### Scenario: During a fight

- **WHEN** a DM allows a request while the campaign has a running fight
- **THEN** nothing changes, the request stays, and the page says that it works after the fight

#### Scenario: Someone else

- **WHEN** a Player or Viewer tries to allow a request, or to change another person's hero
- **THEN** it is refused

### Requirement: The DMs mark a hero dead or alive

The Owner and Co-DMs SHALL be able to mark every hero of the campaign dead or alive at any time, on the hero page and on the Game table, and nobody else SHALL, also not
the hero's player. A hero that reaches 0 hit points outside a fight SHALL NOT be marked dead by itself. A hero marked alive SHALL have at least 1 hit point and exhaustion of at most 5. It SHALL be active when its player's place is free, and
former otherwise.

#### Scenario: A hero dies outside a fight

- **WHEN** Aria has 2 hit points, fails a jump, takes 5 damage, and the DM marks her dead
- **THEN** Aria shows "Dead", takes part in nothing, and her player can add a new hero at once

#### Scenario: 0 hit points outside a fight

- **WHEN** Aria falls to 0 hit points outside a fight and the DM does nothing
- **THEN** she is still alive and active with 0 hit points

#### Scenario: Raised

- **WHEN** Aria is dead with 0 hit points, her player has no other active hero, and the DM marks her alive
- **THEN** Aria is active with 1 hit point

#### Scenario: Raised after a new hero came

- **WHEN** Aria's player already plays Borin and the DM marks Aria alive
- **THEN** Aria is former, Borin stays active, and the player can ask to change back

#### Scenario: The player tries

- **WHEN** a player who is not a DM tries to mark their own hero alive
- **THEN** it is refused and there is no button for it

### Requirement: Dead and alive during a fight

In a running fight, marking a hero dead SHALL set its fighter to 0 hit points at once, and the fighter SHALL NOT be healed until the DM marks the hero alive, which
SHALL give the fighter 1 hit point. The fight SHALL go on.

#### Scenario: A hero dies in the middle of a fight

- **WHEN** the DM marks Aria dead during a fight
- **THEN** she is dead at once, her fighter has 0 hit points, and the fight goes on

#### Scenario: Raised in the same fight

- **WHEN** the DM marks Aria alive before that fight ends
- **THEN** her fighter has 1 hit point and can be healed, and she is active again

### Requirement: A dead hero is not changed by play

While a hero is dead, its hit points, slots, Hit Dice, exhaustion and counters SHALL NOT change and it SHALL NOT rest. Its sheet and versions SHALL stay readable to those who could
read them. A dead hero SHALL NOT be taken out of the campaign by its player; when the player leaves the campaign it SHALL go back to them as a living practice hero.

#### Scenario: Healing a dead hero

- **WHEN** a player tries to heal their dead hero on the hero page
- **THEN** it is refused and the page says that the DM can mark it alive

### Requirement: Former heroes are listed

The Party tab SHALL show the active heroes first and, when there are any, the former and dead ones under "Former heroes", each marked "Former" or "Dead". Everyone who may open a
hero's page today SHALL be able to open it there. The Owner and Co-DMs SHALL be able to make a former hero active again while its player's place has no active hero.

#### Scenario: A dead hero's page

- **WHEN** a member opens a dead hero from "Former heroes"
- **THEN** they see its sheet and versions as before, with "Dead" beside the name
