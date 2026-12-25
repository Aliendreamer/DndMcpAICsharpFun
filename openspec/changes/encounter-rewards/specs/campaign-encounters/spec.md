## ADDED Requirements

### Requirement: A campaign encounter carries its reward

A campaign's encounter copy SHALL carry the reward it was added with, independent of the saved encounter it came from. Removing the campaign copy SHALL
remove its reward. The reward SHALL be visible and editable only to the Owner and Co-DMs, as the copy itself is.

#### Scenario: Reward on the copy

- **WHEN** an encounter with a reward is added to a campaign and the source saved encounter is later deleted
- **THEN** the campaign copy still has its reward

#### Scenario: Removing the copy

- **WHEN** a Co-DM removes a campaign encounter
- **THEN** its reward is removed with it
