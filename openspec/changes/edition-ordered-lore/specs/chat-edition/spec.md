# Spec Delta

## MODIFIED Requirements

### Requirement: The chat's edition ranks first for rules content

When the chat calls a search tool, results of the chat's edition SHALL rank ahead of results of the other edition for
every entry type, and for prose passages, while keeping relevance order within each edition. Lore entries SHALL keep
the positions Lore held and be ordered by edition among themselves. Results of the other edition SHALL stay in the
results, below. The chat's edition SHALL be supplied by the app, whatever edition value the model passes.

#### Scenario: Flurry of Blows in a 2014 chat

- **WHEN** the chat's edition is 2014 and a search for "Flurry of Blows" finds the 2024 Monk first and the 2014 Monk
  second
- **THEN** the 2014 Monk is the first result and the 2024 Monk follows it

#### Scenario: The same question in a 2024 chat

- **WHEN** the chat's edition is 2024 and the same search runs
- **THEN** the 2024 Monk is first

#### Scenario: Lore is not reordered

- **WHEN** an entity search returns Lore entries among other results
- **THEN** Lore entries stay in the positions Lore held; only their order among themselves follows the edition

#### Scenario: Lore of the chat's edition comes first

- **WHEN** the chat's edition is 2014 and an entity search for "basilisk" finds the 2024 Basilisk lore first, then the
  2014 Basilisk lore and the 2014 Basilisk stat block
- **THEN** the 2014 Basilisk lore comes before the 2024 Basilisk lore, and the Lore entries keep the positions Lore held

#### Scenario: Direct API callers are unaffected

- **WHEN** an MCP client other than the chat calls a search tool without an edition
- **THEN** results come back in relevance order, tagged with their editions
