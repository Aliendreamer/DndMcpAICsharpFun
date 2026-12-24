## ADDED Requirements

### Requirement: The review list shows 50 at a time

The list of flagged entities SHALL show 50 entries and "Show more". After an approval or a decline the next entry SHALL open also when it was not shown yet.

#### Scenario: A long list

- **WHEN** 300 entries are flagged
- **THEN** 50 are drawn, and "Show more" draws the next 50
