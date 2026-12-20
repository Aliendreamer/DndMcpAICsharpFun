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

## MODIFIED Requirements

### Requirement: Lead-in-only Lore is declined

A programmatic `Lore` entity whose entries are only an introduction sentence or a back-cover blurb SHALL get disposition
`Declined` and `needsReview: false`, regardless of its checks, unless the overrides file records an approval for it that waives the lead-in rule
(`waivedChecks` contains `lead-in`). Such an approval SHALL outrank this rule, and the entity's disposition is then
derived from its checks and the approval as usual. An approval without that waiver SHALL NOT outrank it. A recorded
decline still outranks every approval. A declined entity MUST NOT be ingested into `dnd_entities` and
MUST NOT be listed as flagged on the review page.

#### Scenario: Introduction sentence

- **WHEN** a Lore entity's only entry is "This section presents one new subclass option: the Path of the Giant for the barbarian."
- **THEN** its disposition is `Declined`

#### Scenario: Back-cover blurb

- **WHEN** a Lore entity's only entry ends "for the world's greatest roleplaying game"
- **THEN** its disposition is `Declined`

#### Scenario: One-sentence rule is kept

- **WHEN** a Lore entity's only entry is "You gain one 9th-level spell slot, provided that you already have one."
- **THEN** its disposition is derived from its checks as before

#### Scenario: Longer text is kept

- **WHEN** a Lore entity's entries hold more than one sentence
- **THEN** its disposition is derived from its checks as before

#### Scenario: Approved rule that reads like a lead-in

- **WHEN** Tasha's Transmuted Spell ("…from the following list, you can spend 1 sorcery point…") has an approval waiving `lead-in`
- **THEN** its disposition is derived from its checks and the approval, and it is not declined

#### Scenario: Old approval without the waiver

- **WHEN** a lead-in Lore entity has an approval whose `waivedChecks` do not contain `lead-in`
- **THEN** its disposition is `Declined`
