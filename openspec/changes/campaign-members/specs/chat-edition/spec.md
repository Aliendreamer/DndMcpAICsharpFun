## MODIFIED Requirements

### Requirement: Campaign tools follow the campaign's edition

The chat's encounter-rating, encounter-building and session-prep tools SHALL use the stored edition of a campaign they
are given in which the caller may use the campaign in chat (Owner, Co-DM or Player; session prep Owner or Co-DM only),
and the chat's edition when no such campaign is given. A campaign in which the caller is only a Viewer SHALL NOT supply
an edition.

#### Scenario: A 2024 campaign's encounter

- **WHEN** the model builds an encounter for a campaign of the caller (Owner, Co-DM or Player) whose edition is 2024 in a chat whose edition is 2014
- **THEN** the encounter uses the 2024 encounter budget (Low, Moderate, High)

#### Scenario: No campaign

- **WHEN** the model rates an encounter from explicit party levels with no campaign in a chat whose edition is 2014
- **THEN** the 2014 encounter math is used
