## ADDED Requirements

### Requirement: Built encounters show cards and can be rerolled

The encounter panel SHALL offer an environment choice (Any by default), SHALL show the environment used, SHALL show
one card per distinct monster with its count, CR, AC and HP (expandable to the full monster card), and SHALL offer a
Reroll that builds again with the same inputs. The card list SHALL scroll inside the panel, not the page.

#### Scenario: Cards after a build

- **WHEN** a party of 4 at level 5 builds a Medium 2024 encounter
- **THEN** each distinct monster SHALL show as a card with count, CR, AC and HP, and the environment SHALL be named

#### Scenario: Reroll

- **WHEN** the user presses Reroll
- **THEN** a new encounter SHALL be built with the same party, difficulty, rules, theme and environment
