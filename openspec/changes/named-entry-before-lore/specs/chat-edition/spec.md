# Spec Delta

## ADDED Requirements

### Requirement: The named entry comes before its same-named lore

When an entity search's query is exactly an entry's name, the non-Lore entry with that name SHALL come before every
Lore result with the same name, and it SHALL carry its full entry text up to the named-result budget.

#### Scenario: Basilisk in a 2014 chat

- **WHEN** a 2014 chat searches entities for "basilisk" and the search ranks the 2014 Basilisk lore ahead of the 2014
  Basilisk stat block
- **THEN** the stat block comes first, its text includes the Petrifying Gaze save DC, and the lore follows

#### Scenario: Not an exact name

- **WHEN** the query is "basilisk eyes"
- **THEN** the order is unchanged
