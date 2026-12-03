## ADDED Requirements

### Requirement: The backstop does not cross editions past a skipped entry

The named-entity backstop SHALL NOT add an entry of the other edition when the chat's edition has an entry (of any
type, including Rule and Lore) whose name the question names.

#### Scenario: Two-weapon fighting in a 2014 chat

- **WHEN** the chat's edition is 2014 and the player asks about two-weapon fighting, which the 2014 Player's Handbook
  holds as a rule section and the 2024 one as a feat
- **THEN** the backstop adds nothing

#### Scenario: Only the other edition has it

- **WHEN** the chat's edition is 2014 and the question names Weapon Mastery, which only 2024 books hold
- **THEN** the backstop may add the 2024 entry as before
