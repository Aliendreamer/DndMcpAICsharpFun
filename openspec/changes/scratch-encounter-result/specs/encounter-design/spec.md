## ADDED Requirements

### Requirement: Encounters keep to one environment

The encounter generator SHALL accept an optional environment. When one is given, every monster in the result SHALL
list that environment. When none is given, the generator SHALL pick one environment shared by at least three fitting
candidates (never `underwater` or a planar one unless asked) and keep every monster to it, falling back to any
monster when no environment qualifies. The result SHALL report the environment used.

#### Scenario: No mixed terrain

- **WHEN** an encounter is built with no environment and enough forest monsters fit
- **THEN** every monster SHALL list one shared environment and the result SHALL name it

#### Scenario: Asked environment

- **WHEN** an encounter is built with environment `underwater`
- **THEN** every monster SHALL list `underwater`
