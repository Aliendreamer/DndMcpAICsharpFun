## MODIFIED Requirements

### Requirement: Campaign timeline shows entries with hidden/reveal

The campaign **play (table) page** SHALL show the campaign log newest-first, rendering roll entries
(label, breakdown, total), encounter entries (label, difficulty, monsters), and combat entries
(label, combat name, round count). It SHALL show the newest 50 entries the reader may see, with "Show older" for the next 50. Hidden entries SHALL be shown to the Owner and Co-DMs with a hidden indicator
and a reveal action that clears the hidden flag. The Owner and Co-DMs SHALL be able to delete an entry after confirming; Players and
Viewers SHALL see no reveal or delete actions.

#### Scenario: Revealing a hidden entry clears its hidden flag

- **WHEN** the Owner or a Co-DM clicks reveal on a hidden entry
- **THEN** the entry's `Hidden` flag SHALL become false and it SHALL render as a normal (non-hidden) entry

#### Scenario: Deleting an entry removes it from the log

- **WHEN** the Owner or a Co-DM deletes an entry and confirms
- **THEN** it SHALL no longer appear in the campaign log

#### Scenario: Older entries on request

- **WHEN** a campaign has 120 entries and the reader presses "Show older" once
- **THEN** the 100 newest are shown, and a live update keeps showing that many
