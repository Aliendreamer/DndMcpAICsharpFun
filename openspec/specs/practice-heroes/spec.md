# practice-heroes Specification

## Purpose
Heroes without a campaign: creating, levelling, exporting and importing them.

## Requirements

### Requirement: Heroes without a campaign

The system SHALL let a signed-in user create a hero that belongs to no campaign (a practice hero), list it in a
"Practice" group on the Heroes page, and move it into a campaign of the same edition in which the user is the Owner, a
Co-DM or a Player and has a free place for a hero (see `active-hero`). The hero SHALL stay owned by the user after the move. A practice hero SHALL be visible only to its
owner. A hero in an archived campaign SHALL NOT be moved out or deleted.

#### Scenario: Create and list a practice hero

- **WHEN** a user creates a hero without choosing a campaign
- **THEN** the hero is saved with no campaign and appears under "Practice" on the Heroes page, visible only to its owner

#### Scenario: Delete a hero

- **WHEN** the user deletes a practice or campaign hero they own and confirms
- **THEN** the hero and its snapshots are removed, its campaign is unchanged, and another user's hero can never be
  deleted

#### Scenario: Move to a campaign

- **WHEN** the user moves a 2014 practice hero to a campaign
- **THEN** only the 2014 campaigns where the user is Owner, Co-DM or Player and has a free place are offered, and after the move the hero
  appears under that campaign and is still owned by the user

### Requirement: Level-1 creation

The system SHALL create a level-1 hero from name, edition ("2014" or "2024"), species, background, first class and
ability scores entered by standard array, point buy (27 points, scores 8–15) or manual entry, applying species (2014,
or Tasha's +2/+1 option) or background (2024) increases, and storing base scores separately from totals. The chosen
starting equipment and coins SHALL be saved together with the hero, or nothing is saved.

#### Scenario: Point buy over budget is refused

- **WHEN** the user's point-buy scores cost more than 27 points
- **THEN** the hero is not created and the form says how many points are over

#### Scenario: 2024 background increases

- **WHEN** a 2024 hero picks a background and a +2/+1 split among that background's three abilities
- **THEN** the totals include the increases and the base scores are unchanged

#### Scenario: Equipment that is refused

- **WHEN** the chosen equipment can't be saved
- **THEN** no hero is created and the page says why, with everything typed still there

### Requirement: Deterministic level-up engine

The system SHALL compute each level step without a language model: the choices due at that class level (subclass,
ability increase or feat, fighting style, expertise, invocations, metamagic, learned spells and cantrips, Epic Boon),
each offering only options found in the corpus for the hero's edition with their source, and SHALL derive HP (class
hit die, average after level 1, Constitution changes recomputed), proficiency bonus, spell slots (multiclass table
for two or more casters), features at each class's own level, multiclass proficiencies, ability totals and spell
save DC/attack. It SHALL NOT change current HP, used slots, equipment, worn armour or notes.

#### Scenario: Fighter 4 offers an ability increase or feat

- **WHEN** a Fighter 3 takes level 4 in Fighter
- **THEN** the step offers +2 to one score, +1 to two scores, or a feat from the corpus, each feat with its source

#### Scenario: Nothing to choose

- **WHEN** a step has no due choices
- **THEN** it is applied without asking and the derived fields update

#### Scenario: Same input, same sheet

- **WHEN** the same base and level history are replayed twice
- **THEN** both sheets are identical

### Requirement: Step-by-step level-up to a target level

The system SHALL let the user set a target level (up to 20) and walk one level at a time, asking only where choices are
due, saving each finished level as a snapshot; campaign heroes without a level history SHALL start from a frozen
baseline of their current sheet, and the tool SHALL only append levels to it.

#### Scenario: Campaign hero baseline

- **WHEN** an existing campaign hero at Fighter 5 opens the level-up
- **THEN** the next step is level 6 and the levels 1–5 cannot be edited by the tool

### Requirement: Multiclass levels and class-mix edits

The system SHALL ask which class gets each new level (default: the class levelled last), offer a new class only when
its multiclass ability prerequisites are met, base each step's choices on that class's level, and let the user change
the class of any tool-added level, add a class, or remove a class (its levels go to a class the user picks); after an
edit it SHALL replay the history, keep every choice that still fits, list each dropped choice, and save a new snapshot.

#### Scenario: Prerequisite not met

- **WHEN** a hero with Charisma 12 levels up
- **THEN** Sorcerer is not offered, with the reason "needs Charisma 13"

#### Scenario: Remove a class

- **WHEN** the user removes Sorcerer from a Paladin 6 / Sorcerer 2 and gives its levels to Paladin
- **THEN** the hero is Paladin 8, Sorcerer spell choices are listed as dropped, and the Paladin choices are kept

### Requirement: Hero summary

The system SHALL show, for a hero's current sheet, headline facts (attacks per turn, highest slots, aura bonus and range,
Sneak Attack dice and similar), strengths and weak spots derived by fixed rules from the sheet, the matching popular
build's "how it works" with a link when the hero's classes and subclasses match one, and an "Ask the companion" action
that sends the sheet to the chat for a play guide.

#### Scenario: Matching popular build

- **WHEN** a 2014 hero is Paladin with a Hexblade Warlock dip
- **THEN** the summary shows the Hexadin build's "how it works" and links to it on the builds page

### Requirement: Heroes can be exported and imported as JSON

The heroes page SHALL let a user download any hero they own as a versioned JSON file and import such a file as a new practice hero of their own, rejecting invalid files with a plain message.
The file SHALL carry the hero's current state with its coins, and each piece of equipment with its quantity, "not carried" mark and typed weight. A file without a current state, or with
equipment as plain names, SHALL be accepted.

#### Scenario: Export then import round-trips the sheet

- **WHEN** a user exports a hero and imports the file
- **THEN** a new practice hero with the same name, edition, sheet and current state appears in their list, labelled "Imported"

#### Scenario: A file from before

- **WHEN** a file without a current state is imported
- **THEN** the hero has the file's current hit points and nothing else spent

#### Scenario: A bad file is refused

- **WHEN** the file has edition "2016" or a Strength of 45
- **THEN** no hero is created and the page names the problem

#### Scenario: The file cannot choose the owner

- **WHEN** the file carries a userId, heroId or campaignId
- **THEN** they are ignored and the hero is the importer's practice hero

#### Scenario: A file with plain names

- **WHEN** a file whose equipment is a list of names is imported
- **THEN** the hero has each item with its number, carried, and no coins

### Requirement: Copy a hero into a campaign

The system SHALL let the owner of a hero copy a saved version of it, under a name of 1 to 100 characters, into a live campaign of the same edition
where they are Owner, Co-DM or Player and their place for a hero is free (see `active-hero`). The copy SHALL be a new hero of the same owner with that version's sheet, full hit points, nothing used up and the coins the
original has now.
The original hero SHALL NOT change.

#### Scenario: Copy the newest version

- **WHEN** the owner of a wounded campaign hero copies it to another campaign and changes only the campaign
- **THEN** a hero of the same name appears in that campaign with full hit points, all slots and no exhaustion, the page opens it, and the original keeps
  its campaign, hit points and history

#### Scenario: Copy an older version

- **WHEN** the owner picks a version saved at level 3 of a level 5 hero
- **THEN** the copy is level 3 and its history has one version, "Copied"

#### Scenario: Only suitable campaigns

- **WHEN** the owner opens the form
- **THEN** only live campaigns of the hero's edition where they may bring a hero are offered, without the one the hero is in; those where
  the owner already has an active hero are shown with that reason and can't be chosen

#### Scenario: Not the owner

- **WHEN** a DM or another member opens the hero page
- **THEN** there is no copy button, and a copy asked for anyway makes no hero

#### Scenario: The campaign changed meanwhile

- **WHEN** the chosen campaign was archived, or the owner became a Viewer there, before they press Copy
- **THEN** nothing is copied and the page says why

### Requirement: Armour class, speed and initiative count class features and feats

For a hero whose numbers the app works out, armour class SHALL count the Defense style and Draconic Resilience, speed the Monk's Unarmored Movement, and initiative the Alert
feat and the 2014 features Jack of All Trades and Remarkable Athlete, each by the rules of the hero's edition. The explanation of each number SHALL name them.

#### Scenario: A 2014 Bard's initiative

- **WHEN** a 2014 Bard reaches level 2 with proficiency bonus +2
- **THEN** the initiative is one higher and the explanation names Jack of All Trades

#### Scenario: Defense needs armour

- **WHEN** a Fighter with the Defense style takes off the armour
- **THEN** the armour class loses the +1

#### Scenario: A Monk with a shield

- **WHEN** a Monk picks up a shield
- **THEN** the speed is the one without Unarmored Movement

### Requirement: Armour class, speed and initiative can be corrected by hand

The hero's owner SHALL be able to type another armour class, speed or initiative. The difference SHALL be kept and added again after a level-up or a change of armour, and SHALL be
shown as a hand edit.

#### Scenario: A correction survives a level-up

- **WHEN** a hero with initiative +2 is corrected to +4 and gains a level that changes nothing in Dexterity
- **THEN** the initiative is +4
