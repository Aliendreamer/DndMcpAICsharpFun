## MODIFIED Requirements

### Requirement: Open campaign pages show other people's saves without a reload

When a user saves a change to a campaign, every other open page of that campaign SHALL show it within two seconds
without a reload. This covers members and roles, settings, the party, the History, notes (to their writer's other open
pages), the log, the fight tracker, Bastions and Bastion turns, on the campaign page, the Game table, the hero page and
the Bastion page. Saves made through MCP tools SHALL count the same as saves made on a page.

#### Scenario: A dice roll at the table

- **WHEN** a player and the DM have the Game table open and the player saves a roll
- **THEN** the roll appears in the DM's log without a reload

#### Scenario: End of a fight

- **WHEN** the DM ends a fight with 3 HP for a player's hero while the player has the hero page open and is not editing
- **THEN** the hero page shows 3 current hit points without a reload

#### Scenario: A new History entry

- **WHEN** the DM saves a History entry while a player has the campaign's History tab open
- **THEN** the entry appears on the player's page without a reload
