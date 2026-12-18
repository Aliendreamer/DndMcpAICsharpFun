# Spec Delta

## MODIFIED Requirements

### Requirement: Every dice roll is auto-logged with its label

Every roll made in the Game table's dice box SHALL be persisted as one `Roll` log entry of that campaign, saved
revealed, recording who rolled, what it was for (its label), the dice, the bonus and the final result. A reroll SHALL
replace the entry's result and mark it rerolled; it SHALL NOT add an entry, and earlier results SHALL NOT be kept. No
roll SHALL be silently dropped from the log.

#### Scenario: Rolling persists a labelled roll entry

- **WHEN** a player rolls Deception in the dice box
- **THEN** a `Roll` entry SHALL be persisted for that campaign with the label "Deception" and the roll's result, and
  SHALL be visible in the campaign log

#### Scenario: Rolls are logged even without a label

- **WHEN** a player makes a free roll with no purpose
- **THEN** a `Roll` entry SHALL still be persisted, labelled as a free roll

#### Scenario: A reroll keeps one entry

- **WHEN** a roll is rerolled twice
- **THEN** the log holds one entry for it with the last result and the rerolled mark
