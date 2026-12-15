# popular-builds Specification

## Purpose
TBD - created by archiving change popular-builds. Update Purpose after archive.

## Requirements

### Requirement: Builds page lists popular builds with filters

The system SHALL provide an authorized `/builds` page, linked from the sidebar, listing popular builds by name with
edition, classes and tags, filterable by edition (`2014`/`2024`), class (a build matches every class it uses) and tag.
Choosing a build SHALL show its summary, source link (opening in a new tab), progression table (character level,
class and class level, gains or picks) and "how it works".

#### Scenario: Filtering by class finds multiclass builds

- **WHEN** the user filters by Warlock
- **THEN** both the Sorlock (Sorcerer + Warlock) and the Hexadin (Paladin + Warlock) are listed

#### Scenario: Every starting build reaches level 20

- **WHEN** any build from the starting list is shown
- **THEN** its progression table's last row is character level 20

#### Scenario: Filtering by tag

- **WHEN** the user filters by the tag `BG3`
- **THEN** only builds tagged `BG3` are listed

### Requirement: Admins manage builds

The system SHALL let users with the `dnd-admin` role add, edit and delete builds from the page, with every field
editable and progression rows added or removed; delete SHALL ask for confirmation. Other users SHALL NOT see these
controls, and the service SHALL refuse writes from non-admins. A build SHALL have a unique short name, an edition of
exactly `2014` or `2024`, at least one class, and a source URL that is an absolute `http` or `https` link. Each
progression row MAY list allowed subclasses and allowed ASI/feat choices, in order, the first being the default; every
value SHALL be an option the edition knows or a valid ability-increase entry, and a save with an unknown value SHALL be
refused naming that value. The edition of a build that heroes follow SHALL NOT be changed.

#### Scenario: A bad source link is refused

- **WHEN** an admin saves a build whose source URL is `javascript:alert(1)`
- **THEN** the build is not saved and the form shows why

#### Scenario: An unknown feat is refused

- **WHEN** an admin saves a row whose allowed feats include "Warcaster Supreme"
- **THEN** the build is not saved and the form names "Warcaster Supreme"

#### Scenario: Edition change while heroes follow the build

- **WHEN** an admin changes the edition of a build that three heroes follow
- **THEN** the build is not saved and the form says three heroes follow it

### Requirement: Starting list is seeded without overwriting

On startup the system SHALL add every build from `Data/popular-builds.json` whose short name it has never seeded
before, and SHALL record each seeded short name. It SHALL NOT change builds already present, and SHALL NOT re-add a
seeded build that an admin deleted or whose short name an admin changed. As the one exception, it SHALL fill the allowed
subclasses and ASI/feats of an existing seeded build once, only into rows whose lists are empty, and SHALL record that it
did so; it SHALL NOT fill them again.

#### Scenario: An admin edited a seeded build

- **WHEN** an admin has changed the Sorlock's summary and the app restarts
- **THEN** the Sorlock keeps the admin's summary

#### Scenario: An admin deleted a seeded build

- **WHEN** an admin has deleted the Polearm Sentinel and the app restarts
- **THEN** the Polearm Sentinel is not added again

#### Scenario: An admin cleared a filled list

- **WHEN** the seeder already filled the Sorlock's picks, an admin cleared the level-6 feats, and the app restarts
- **THEN** the level-6 feats stay empty

### Requirement: Make a hero from a build

The build detail view SHALL offer every signed-in user "Make a hero from this build", which opens hero creation with
that build chosen.

#### Scenario: Starting from the Builds page

- **WHEN** a player chooses "Make a hero from this build" on the Sorlock
- **THEN** hero creation opens with the Sorlock chosen
