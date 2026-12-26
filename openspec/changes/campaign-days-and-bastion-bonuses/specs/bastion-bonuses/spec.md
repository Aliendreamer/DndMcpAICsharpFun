# bastion-bonuses

## ADDED Requirements

### Requirement: Bonuses come from the book

What a facility gives a hero SHALL come from the book's data, each entry with the sentences it is taken from. The system SHALL
name no facility in its code and guess no number. A facility without a clear bonus SHALL show its text only.

#### Scenario: Nothing clear

- **WHEN** a facility has no entry in the data
- **THEN** its text is shown and no hero gets anything from it

### Requirement: A rest in the Bastion

When a hero linked to a Bastion of its campaign finishes a rest there, as ticked on the rest, the hero SHALL get what the
Bastion's facilities give for that rest. The tick SHALL be off at first and shown only when the rest can give something. A hero
SHALL NOT get a Charm it still has.

#### Scenario: A Charm

- **WHEN** a hero finishes a long rest on day 12 with "Rested in the Bastion" ticked and the Bastion has a Sanctuary
- **THEN** the hero has the Sanctuary Charm for Healing Word, once, until day 19

#### Scenario: Somewhere else

- **WHEN** the same hero rests without the tick
- **THEN** the hero gets nothing from the Bastion

### Requirement: An order for a hero

When an order gives a benefit to a character, the turn SHALL ask which hero gets it and save both together. A benefit for
everyone who took part SHALL go to each hero the turn names. One the hero still has from an earlier turn SHALL start anew.

#### Scenario: Training

- **WHEN** a turn orders training with the Skills Expert, and Mira and Stealth are picked
- **THEN** Mira's Stealth rolls count as proficient for 7 days

### Requirement: Using and ending

The hero page and the Game table's Hero tab SHALL list a hero's bonuses with their source, uses and days left. A bonus SHALL
end when it is used up or its days have passed on the campaign's day. The hero's owner, the Owner and Co-DMs SHALL be able to
use one; the Owner and Co-DMs SHALL be able to take one away.

#### Scenario: The week is over

- **WHEN** the DM moves the campaign from day 18 to day 20
- **THEN** the Charm that lasted until day 19 is gone from the hero page

#### Scenario: The DM corrects the day

- **WHEN** the DM sets the day back from 20 to 18
- **THEN** the unused Charm is there again

#### Scenario: A saving throw

- **WHEN** a hero whose Meditation Chamber gave Wisdom and Dexterity rolls a Wisdom saving throw
- **THEN** the roll has advantage and says why
