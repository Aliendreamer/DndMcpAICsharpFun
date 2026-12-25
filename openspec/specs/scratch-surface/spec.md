# scratch-surface Specification

## Purpose
The Scratchpad: dice and encounters outside a campaign.

## Requirements

### Requirement: Global scratch page for off-campaign dice and encounters

The system SHALL provide an authorized page "Encounter builder" at `/encounter-builder` (also `/scratch`), reached from the sidebar, that lets the signed-in
user build encounters without opening a campaign. It SHALL NOT host dice, the initiative tracker or any combat or campaign-log surface. Dice off the table are on
the hero page's Simulate tab.

#### Scenario: The scratch page is reachable and campaign-free

- **WHEN** a signed-in user navigates to `/encounter-builder`
- **THEN** the page SHALL render the encounter builder without dice, and SHALL NOT require or reference any campaign

### Requirement: Scratch encounters build against a typed party

Because there is no campaign, the scratch encounter builder SHALL take the party as a size and a
level (N characters at level L), build the party levels as `[L]` repeated `N` times, and assess the
encounter against that explicit party using the shared encounter service. It SHALL show the built
encounter's difficulty and monsters, and SHALL NOT offer to save the result (there is no campaign
log).

#### Scenario: Building from size and level

- **WHEN** the user enters a party size and level and builds an encounter
- **THEN** the encounter SHALL be assessed against a party of that size all at that level, and its difficulty and monsters SHALL be shown

#### Scenario: No save affordance off-campaign

- **WHEN** an encounter is built on the scratch page
- **THEN** there SHALL be no "save to log" action (nothing is persisted)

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

### Requirement: A built or saved encounter carries a reward

Building an encounter on the Scratchpad SHALL roll and show its reward for its monsters and edition, and saving the encounter SHALL keep
that reward. The reward SHALL be editable and rerollable on the Scratchpad before it is saved.

#### Scenario: Reward shown while building

- **WHEN** a built scratch encounter is shown
- **THEN** its rolled reward is shown beside the monster cards, with edit and reroll

#### Scenario: Saved with its reward

- **WHEN** the encounter is saved to the library
- **THEN** the saved encounter keeps the shown reward
