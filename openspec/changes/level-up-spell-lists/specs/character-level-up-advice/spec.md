## ADDED Requirements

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
