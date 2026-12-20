## ADDED Requirements

### Requirement: An override can change an entry's type

An override with field `type` SHALL set the entry's type to the named entity type. The value MUST name a known entity
type; any other value SHALL be refused with a reason, and the entry SHALL be left unchanged. The entry's id SHALL NOT
change.

#### Scenario: Optional feature stored as a subclass

- **WHEN** `tce.overrides.json` sets `type` to `Rule` for `tce.subclass.beast-master-companions` and the overrides
  are applied
- **THEN** the entry is a Rule with the same id and text

#### Scenario: Unknown type

- **WHEN** an override sets `type` to `Wizardry`
- **THEN** the override is refused with a reason, and the entry keeps its type
