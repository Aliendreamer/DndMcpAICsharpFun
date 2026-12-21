## ADDED Requirements

### Requirement: Encounters keep to one environment

The encounter generator SHALL accept an optional environment and an opt-in variety flag (set only by the encounter
panel; the chat `build_encounter` tool and session prep leave it off and behave as before). When an environment is
given, every monster in the result SHALL list it, and the filter SHALL apply before the candidate list is cut. With
variety on and no environment, the generator SHALL shuffle the candidates and pick one environment shared by at least
three fitting candidates (never `underwater` or a planar one), keeping every monster to it, falling back to any
monster when no environment qualifies. The result SHALL report the environment used.

#### Scenario: No mixed terrain

- **WHEN** the panel builds an encounter (variety on) with no environment and enough forest monsters fit
- **THEN** every monster SHALL list one shared environment and the result SHALL name it

#### Scenario: Asked environment

- **WHEN** an encounter is built with environment `underwater`
- **THEN** every monster SHALL list `underwater`

#### Scenario: Chat builds are unchanged

- **WHEN** the chat `build_encounter` tool builds an encounter
- **THEN** candidates SHALL keep their search order and no environment SHALL be imposed
