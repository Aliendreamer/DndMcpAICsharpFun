# character-level-up-advice Specification

## Purpose
TBD - created by archiving change character-level-up-advice. Update Purpose after archive.

## Requirements

### Requirement: Rule-grounded level-up delta for an owned hero

The system SHALL compute, for a hero snapshot the calling user owns and a chosen class advancement, a
deterministic level-up delta describing what the character gains at the next level: the new level, the
hit-point gain (hit-die average, with a rolled option available), the proficiency-bonus change, the
spell-slot change, the features gained (each carrying its cited source), and which open choices the level
unlocks (ability-score-or-feat, subclass when due, and newly-available spells for casters). The delta
SHALL be derived from the class entity's rule data (hit dice, the proficiency-bonus formula, the shared
spell-slot logic, and the parsed per-level class/subclass features), NOT from model free-text.

#### Scenario: Advancing a class produces a grounded delta

- **WHEN** the owner requests a level-up plan for a class their hero already has
- **THEN** the delta SHALL report the HP gain, the proficiency bonus before and after, the spell-slot change, and the features gained at the new level, each feature carrying a cited source

#### Scenario: A level with no new slots reports no slot change

- **WHEN** the advanced class grants no additional spell slots at the new level
- **THEN** the delta's spell-slot change SHALL be empty rather than fabricated

### Requirement: Option menus are real cited entities, never invented

For each open choice a level unlocks, the system SHALL offer a menu of options drawn from the typed entity
store (`dnd_entities`): subclasses for the class, feats for the edition, and the newly-available spells for
the class. Every option SHALL carry its entity id, name, and source. The system SHALL NOT present an option
that is not a real entity record.

#### Scenario: Subclass-selection level lists real subclasses

- **WHEN** the delta's open choices include a subclass selection for the advanced class
- **THEN** the option menu SHALL list subclasses that belong to that class, each with its id, name, and source

#### Scenario: An ability-score-improvement level offers real feats

- **WHEN** the delta's open choices include ability-score-or-feat
- **THEN** the option menu SHALL include feats that exist in the entity store for the character's edition, each cited

### Requirement: Recommend a pick with reasons, constrained to the cited options

The system SHALL expose a per-user chat tool `plan_level_up(heroSnapshotId, targetClass?, considerDip?)`
that returns the level-up advice for the signed-in user's hero. The assistant SHALL be able to recommend a
specific choice with reasons that reference the character's own sheet, and its recommendation SHALL be
constrained to the cited options the tool returned — it SHALL NOT recommend an option not present in that
menu. When `targetClass` is omitted, advice SHALL be returned for every class the hero already has.

#### Scenario: The assistant recommends from the returned menu

- **WHEN** the assistant recommends a feat, subclass, or spell for a level-up
- **THEN** the recommended option SHALL be one of the cited options the tool returned for that choice

#### Scenario: Unauthenticated caller gets no tool

- **WHEN** the request has no authenticated user identity
- **THEN** the `plan_level_up` tool SHALL NOT be offered

### Requirement: Advance an existing class or recommend a new-class dip

The system SHALL support planning the advancement of a class the hero already has (single-class, or a chosen
class of a multiclass hero) and, when a dip is considered, SHALL evaluate taking the first level in a new
class. For a new-class dip candidate the system SHALL fold in the existing multiclass-validity check so an
illegal dip is reported as not allowed (with the failed prerequisite) rather than recommended.

#### Scenario: A legal dip is offered as a candidate

- **WHEN** a dip into a new class is considered and the hero meets that class's multiclass prerequisites
- **THEN** the advice SHALL include the dip as a candidate advancement with its own grounded delta and option menus

#### Scenario: An illegal dip is reported, not recommended

- **WHEN** a dip into a new class is considered and the hero fails that class's ability-score prerequisite
- **THEN** the advice SHALL mark the dip not allowed and identify the failed prerequisite, and the assistant SHALL NOT recommend it

### Requirement: Level-up planning is authorized by the calling user's identity

The level-up advice service SHALL authorize by the calling user's identity: it SHALL only plan for a hero
snapshot the caller may use — their own hero, or any hero in a campaign where they are the Owner or a Co-DM — resolved
from the trusted session, and SHALL reject a request for any other snapshot rather than leak or act on it.

#### Scenario: Planning another user's hero is rejected

- **WHEN** the service is asked to plan a hero snapshot owned by a different user that is not in a campaign where the caller is Owner or Co-DM
- **THEN** it SHALL throw rather than return that hero's plan

### Requirement: HeroDetail shows the grounded delta and hands off to chat for the recommendation

The HeroDetail page SHALL offer a "Plan level-up" action that renders the deterministic level-up delta as an
inline grounded card (the rule-grounded facts, with no language-model call), and SHALL provide a way to ask
the assistant for an opinionated recommendation that continues in the chat surface.

#### Scenario: The grounded card renders without a model call

- **WHEN** the owner triggers "Plan level-up" for their hero on HeroDetail
- **THEN** the page SHALL render the level-up delta (HP, proficiency bonus, slot change, features gained, and the open choices) as a display-only card, and SHALL offer an action that continues the recommendation in chat

### Requirement: Level-up advice without a saved hero

`plan_level_up` SHALL plan from a class name and a current level when no hero snapshot is given, using the same
grounded data as a hero plan. The HP gain SHALL be shown without a Constitution modifier and SHALL say so. Multiclass
dips SHALL NOT be offered without a hero, and the result SHALL say why.

#### Scenario: Level 4 fighter without a hero

- **WHEN** `plan_level_up` is called with `className` "Fighter" and `currentLevel` 4 in a 2014 chat
- **THEN** it returns the level 5 fighter plan (Extra Attack, proficiency bonus +3) with a note that the HP gain
  excludes the Constitution modifier

#### Scenario: Missing class or level

- **WHEN** `plan_level_up` is called with neither a hero nor both `className` and `currentLevel`
- **THEN** it returns a message naming the missing arguments

#### Scenario: Dips without a hero

- **WHEN** `considerDip` is true without a hero
- **THEN** no dip candidates are returned and a note says multiclass options need the hero's ability scores

### Requirement: Spell options are spells the class can learn

The system SHALL offer, for a level-up that opens a new spell level, every stored spell of that level and edition on
the advanced class's spell list, each name once. Eldritch Knights and Arcane Tricksters SHALL use the Wizard list.

#### Scenario: Bard gets Bard spells only

- **WHEN** a 2014 Bard reaches level 3
- **THEN** the options are the level-2 Bard spells, without spells of other classes and without the Bard class itself

#### Scenario: Eldritch Knight

- **WHEN** an Eldritch Knight Fighter reaches level 7
- **THEN** the options are level-2 Wizard spells

### Requirement: New spell levels follow the advanced class

The system SHALL decide whether a new spell level opens from the advanced class's own level, with Warlocks by their
pact slot level, and not from the hero's combined slots.

#### Scenario: Warlock

- **WHEN** a Warlock reaches level 3
- **THEN** a choice of level-2 Warlock spells is offered

#### Scenario: Multiclass hero

- **WHEN** a Cleric 3 / Wizard 1 advances Wizard to level 2, and the combined slots reach spell level 3
- **THEN** no new spell level is offered, because a level-2 Wizard learns only level-1 spells

### Requirement: The subclass is asked for once, from the full list

The system SHALL offer a subclass choice only to a hero without a subclass in the advanced class, and SHALL list every
stored subclass of that class and edition, each name once.

#### Scenario: Subclass already chosen

- **WHEN** an Eldritch Knight Fighter reaches level 7
- **THEN** no subclass choice is offered

#### Scenario: First choice

- **WHEN** a 2014 Fighter without a subclass reaches level 3
- **THEN** every stored 2014 Fighter subclass is offered, Eldritch Knight included

### Requirement: Option menus hold only their own kind

The system SHALL offer only feats as feat options and only subclasses as subclass options.

#### Scenario: Search returns another kind of entry

- **WHEN** the search for feats also returns a rule or a class
- **THEN** that entry is not offered

### Requirement: Mystic Arcanum asks for its spell

When a Warlock reaches class level 11, 13, 15 or 17 (2014 and 2024), the level-up SHALL offer one choice of a warlock
spell of level 6, 7, 8 or 9 respectively, from the warlock spell list of that edition, excluding spells the hero already
knows. The pick SHALL be stored with the hero's known spells. The chat/MCP level-up plan SHALL list the same choice.

#### Scenario: Warlock 10 to 11

- **WHEN** a Warlock levels from 10 to 11
- **THEN** the level-up asks for one 6th-level warlock spell for Mystic Arcanum, and the picked spell is saved with the
  hero's known spells

#### Scenario: Plan without a hero

- **WHEN** the level-up plan is asked for a Warlock at level 14 going to 15
- **THEN** the plan lists a Mystic Arcanum choice with 8th-level warlock spells as options

### Requirement: Only real subclasses are offered

The subclass choice SHALL list only entries stored as subclasses. Optional features that a book prints as variants of
an existing subclass SHALL NOT be offered as subclasses.

#### Scenario: Ranger archetype

- **WHEN** a 2014 Ranger plans level 3
- **THEN** the archetype choice does not include "Beast Master Companions"

### Requirement: Planning needs no embedding model for exact lookups

The level-up plan SHALL find the advanced class and the hero's current subclass by exact name and edition without an
embedding search. Its option listings SHALL be cached for at most one hour, and the cache SHALL be cleared when a
book is registered, deleted or finishes a job.

#### Scenario: Cold embedding model

- **WHEN** the embedding model is not loaded and a level-up plan is asked for
- **THEN** finding the class and subclass does not call the embedding model

#### Scenario: Book changes

- **WHEN** a book is registered after options were cached
- **THEN** the next plan reads the listings again
