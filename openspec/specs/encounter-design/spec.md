# encounter-design Specification

## Purpose
TBD - created by archiving change encounter-design. Update Purpose after archive.

## Requirements

### Requirement: Deterministic encounter math for both editions

The system SHALL provide a pure, table-driven `EncounterMath` that computes encounter difficulty for
both the 2014 and 2024 rulesets, selected by an edition parameter, using a shared CR→XP table. For
2014 it SHALL sum per-character Easy/Medium/Hard/Deadly XP thresholds over the party and apply an
encounter multiplier determined by the number of monsters, then classify `sum(monsterXP) ×
multiplier` against the thresholds. For 2024 it SHALL sum per-character Low/Moderate/High XP budgets
over the party and rate the raw `sum(monsterXP)`, with NO multiplier, by the smallest budget that covers it: a budget is a
maximum. Above the High budget the rating SHALL stay High and SHALL say by how much XP it is over. The
math SHALL be a pure function of its inputs with no I/O.

#### Scenario: CR maps to the standard XP value

- **WHEN** a monster's challenge rating is looked up
- **THEN** it SHALL map to the standard D&D XP value for that CR (e.g. CR 1 → 200 XP, CR 5 → 1,800 XP)

#### Scenario: 2014 applies the count-based multiplier

- **WHEN** difficulty is computed for the 2014 edition with more than one monster
- **THEN** the summed monster XP SHALL be multiplied by the encounter multiplier for that monster count before it is compared to the party thresholds

#### Scenario: 2024 applies no multiplier

- **WHEN** difficulty is computed for the 2024 edition
- **THEN** the raw summed monster XP SHALL be compared to the party budgets with no multiplier applied

#### Scenario: Party-size multiplier shift (2014)

- **WHEN** the 2014 party has fewer than 3 or 6-or-more characters
- **THEN** the effective multiplier SHALL shift one step up (fewer than 3) or one step down (6 or more) from the by-count multiplier along 0.5, 1, 1.5, 2, 2.5, 3, 4, 5, so a large party against a single monster gets 0.5 and a small party against fifteen or more gets 5

#### Scenario: A 2024 budget is a maximum

- **WHEN** four level 3 characters (Low 600, Moderate 900, High 1,600 XP) face 601, 900, 901 or 1,700 XP
- **THEN** the ratings are Moderate, Moderate, High, and High with 100 XP over the budget

### Requirement: Assessor rates a given encounter

The system SHALL provide an `EncounterAssessor` that, given the party levels, a list of monsters
(each resolved to a CR/XP), and an edition, returns the total monster XP, the 2014-adjusted XP where
applicable, the resulting difficulty band, and the surrounding threshold/budget values for context.

#### Scenario: Correct band for a given encounter

- **WHEN** the assessor is given a party and a monster list
- **THEN** it SHALL return the difficulty band that the edition's math produces for that combination, along with the total (and 2014-adjusted) XP

#### Scenario: Context thresholds are reported

- **WHEN** the assessor returns a difficulty band
- **THEN** it SHALL also report the neighbouring band boundaries for that party (e.g. the XP at which the next-harder band begins)

### Requirement: Generator builds an encounter and rates it with the same math

The system SHALL provide an `EncounterGenerator` that, given the party, a target difficulty, an
edition, and optional theme/CR constraints, selects monsters from `dnd_entities` via the existing
entity search (`type=Monster`, `crNumeric` band, optional `keyword`, `srd`, edition) and returns the
proposed monsters together with the difficulty produced by running them through the `EncounterAssessor`.
The returned difficulty SHALL be the Assessor's verdict, so a built encounter is never rated
differently than the same monsters passed directly to the Assessor. For 2014 the generator SHALL
account for the count→multiplier feedback loop by targeting the assessed band rather than raw XP.

The generator SHALL support monster *quantity* (swarms) by selecting the same candidate monster more
than once. It SHALL build a boss-plus-minions shape: the first selection is the single
highest-adjusted-XP candidate that does not overshoot the target band (the anchor), after which the
generator SHALL fill toward the target band by re-selecting greedily from candidates whose per-monster
XP is strictly less than the anchor's (the minions). When no candidate is strictly cheaper than the
anchor, the generator SHALL re-select from the anchor tier itself rather than dead-ending. The result
SHALL be returned as a flat monster list in which quantity is expressed as repeated monster entries,
so each member is an individual combatant and the count-based math applies unchanged. The existing
`MaxMonsters` cap and the not-fully-matched fallback flag/note SHALL be preserved.

#### Scenario: Built encounter lands in the requested band

- **WHEN** the generator is asked to build an encounter of a given difficulty and monsters are available in range
- **THEN** the returned monsters SHALL assess (via the Assessor) to the requested difficulty band

#### Scenario: Build and rate never disagree

- **WHEN** the generator returns a built encounter with a difficulty
- **THEN** passing those exact monsters and party to the Assessor SHALL yield the same difficulty band

#### Scenario: Theme and CR constraints are honoured

- **WHEN** a theme keyword or CR constraint is supplied
- **THEN** the retrieved candidate monsters SHALL be filtered by those constraints via the existing entity search

#### Scenario: Graceful fallback when nothing fits

- **WHEN** no monster set can be assembled that lands in the requested band (e.g. the theme/CR corpus is too sparse)
- **THEN** the generator SHALL return the closest set it could assemble, explicitly flagged as not fully matching the target, rather than a silent under-budget encounter presented as on-target

#### Scenario: Swarm is built as an anchor plus cheaper multiples

- **WHEN** the generator builds toward a band that a single anchor cannot fill and cheaper candidates exist
- **THEN** the result SHALL contain one anchor monster (the single most expensive selection) and multiple copies of one or more strictly-cheaper monsters, expressed as repeated entries in the flat list

#### Scenario: Anchor alone suffices

- **WHEN** the single highest-XP-under-target candidate already reaches the target band
- **THEN** the generator SHALL return that solo anchor with no minions

#### Scenario: Uniform swarm when no cheaper candidate exists

- **WHEN** every candidate shares the anchor's per-monster XP (no strictly-cheaper minion tier)
- **THEN** the generator SHALL fill the band with multiple copies of that tier rather than returning only the anchor

#### Scenario: Swarm build and rate never disagree

- **WHEN** the generator returns a swarm containing repeated monster entries
- **THEN** rating those exact repeated monsters and party via the Assessor SHALL yield the same difficulty band

### Requirement: Per-user encounter tools with campaign-scoped party resolution

The system SHALL expose two per-user chat tools, `rate_encounter` and `build_encounter`, that close
over the authenticated session user id and never accept a user or campaign id as a trusted argument
across the shared-key boundary. When a `campaignId` is given, the party SHALL be resolved from that
campaign's heroes' levels only after `CampaignAccess` confirms the caller is the campaign's Owner, a Co-DM or a
Player; a campaign in which the caller is only a Viewer (including a public watcher) or not a member SHALL be
rejected. An explicit `partyLevels` argument SHALL override the campaign
party for hypothetical parties. When neither `campaignId` nor `partyLevels` is supplied, the tool
SHALL return a clear error rather than guess.

The `rate_encounter` tool SHALL accept its monsters as structured `{name, quantity}` pairs. Each pair
SHALL be resolved once and contribute `quantity` copies of the resolved monster to the rated set; a
quantity that is absent or not positive SHALL be treated as one, and the per-pair copy count SHALL be
clamped to a fixed safety maximum so a single pair cannot balloon the rated set. The `build_encounter`
tool SHALL echo its result grouped by monster with counts (e.g. "8× Goblin") rather than listing each
repeated monster separately.

#### Scenario: Party resolved from the caller's own campaign

- **WHEN** `build_encounter` is called with a `campaignId` of a campaign in which the caller is Owner, Co-DM or Player
- **THEN** the party SHALL be the levels of that campaign's heroes

#### Scenario: Another user's campaign is rejected

- **WHEN** a tool is called with a `campaignId` of a campaign in which the caller is not a member, or is only a Viewer
- **THEN** the call SHALL be rejected (unauthorized) and SHALL NOT reveal that campaign's party

#### Scenario: Explicit party overrides the campaign

- **WHEN** `partyLevels` is supplied
- **THEN** the encounter SHALL be computed for that explicit party regardless of any campaign

#### Scenario: Missing party is an explicit error

- **WHEN** neither `campaignId` nor `partyLevels` is supplied
- **THEN** the tool SHALL return a clear error asking for a party, not a guessed default

#### Scenario: Rate accepts monster quantities

- **WHEN** `rate_encounter` is called with a `{name, quantity}` pair such as `{ "goblin", 8 }`
- **THEN** the rated set SHALL contain eight copies of the resolved goblin and be assessed with the count-based math

#### Scenario: Non-positive quantity defaults to one

- **WHEN** a `{name, quantity}` pair has a zero or negative quantity
- **THEN** the pair SHALL contribute exactly one copy of the resolved monster

#### Scenario: Excessive quantity is clamped

- **WHEN** a `{name, quantity}` pair requests more copies than the safety maximum
- **THEN** the contributed copies SHALL be clamped to that maximum rather than expanding without bound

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

### Requirement: The builder spends a 2024 budget without going over

For 2024 the builder SHALL add monsters as long as the total stays within the target budget, and SHALL NOT go over it. A saved 2024 encounter SHALL be listed with the rating the
builder gives it now.

#### Scenario: Build toward High

- **WHEN** the builder is asked for a High encounter and fitting monsters exist
- **THEN** the total is above the Moderate budget and not above the High budget

#### Scenario: An encounter saved before

- **WHEN** a 2024 encounter saved with the old rating is listed
- **THEN** its rating is the one the builder shows for the same party and monsters
