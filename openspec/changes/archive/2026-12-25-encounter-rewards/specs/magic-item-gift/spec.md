## ADDED Requirements

### Requirement: A secret gift

When giving a magic item, in roleplay or from a reward, the Owner or a Co-DM SHALL be able to mark it "Only for the DM and this hero". Only the Owner, the Co-DMs, an
admin and the hero's owner SHALL then see the item: in the log, in the session journal, in the hero's equipment and attuned items, and in the names of the
hero's saved versions. Everyone else SHALL NOT be told that something is hidden. A gift SHALL be open unless it is marked.

#### Scenario: Another player looks

- **WHEN** the DM gives Aria a secret Ring of Mind Shielding and another player opens Aria's page, the log and the session journal
- **THEN** the ring is in none of them, and nothing says that an item is missing

#### Scenario: The hero's owner looks

- **WHEN** Aria's owner opens the same pages
- **THEN** the ring is there, marked as secret

#### Scenario: A viewer looks

- **WHEN** a viewer or a watcher of a public campaign opens Aria's page
- **THEN** the ring is not shown

#### Scenario: A secret weapon is used

- **WHEN** Aria's owner rolls an attack with a secret weapon at the Game table
- **THEN** the others see the roll as "Weapon attack", without the weapon's name

#### Scenario: Secret item in a reward

- **WHEN** the DM gives a reward with one open and one secret item
- **THEN** the party's log names the open one only

### Requirement: A secret can be revealed

The Owner, a Co-DM and the hero's owner SHALL be able to reveal a secret item. It SHALL then be shown like any other item, and its log entry SHALL be readable
by everyone who reads the log.

#### Scenario: Revealed in the story

- **WHEN** the DM reveals Aria's ring two sessions later
- **THEN** every player sees it on Aria's page, and the gift appears in the log at the time it was given

#### Scenario: Not theirs to reveal

- **WHEN** another player tries to reveal it
- **THEN** it is refused and nothing changes
