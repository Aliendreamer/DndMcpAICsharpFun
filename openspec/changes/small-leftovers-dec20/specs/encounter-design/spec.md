# Spec Delta

## ADDED Requirements

### Requirement: Encounter theme matches name, creature type or tags

When a theme is given, the generator SHALL keep only candidate monsters in the CR range and edition whose name,
creature type or creature tags contain the theme (case-insensitive). The theme SHALL NOT be applied as a filter on the
entity keyword list. When no candidate matches, the generator SHALL return no monsters with a note naming the theme,
not monsters that ignore it.

#### Scenario: Goblin theme for a low-level party

- **WHEN** an encounter is built for a level 3 party with theme "goblin"
- **THEN** the monsters come from those whose name, type or tags contain "goblin" (Goblin, Goblin Boss, Hobgoblin,
  Bugbear by the goblinoid tag)

#### Scenario: Theme by creature type

- **WHEN** the theme is "undead"
- **THEN** the candidates are monsters of creature type undead within the CR range

#### Scenario: Nothing matches

- **WHEN** no monster within the CR range matches the theme
- **THEN** the result has no monsters and a note says no monsters match the theme at this level
