## ADDED Requirements

### Requirement: Armour class, speed and initiative count class features and feats

For a hero whose numbers the app works out, armour class SHALL count the Defense style and Draconic Resilience, speed the Monk's Unarmored Movement, and initiative the Alert
feat, each by the rules of the hero's edition. The explanation of each number SHALL name them.

#### Scenario: Defense needs armour

- **WHEN** a Fighter with the Defense style takes off the armour
- **THEN** the armour class loses the +1

#### Scenario: A Monk with a shield

- **WHEN** a Monk picks up a shield
- **THEN** the speed is the one without Unarmored Movement

### Requirement: Armour class, speed and initiative can be corrected by hand

The hero's owner SHALL be able to type another armour class, speed or initiative. The difference SHALL be kept and added again after a level-up or a change of armour, and SHALL be
shown as a hand edit.

#### Scenario: A correction survives a level-up

- **WHEN** a hero with initiative +2 is corrected to +4 and gains a level that changes nothing in Dexterity
- **THEN** the initiative is +4
