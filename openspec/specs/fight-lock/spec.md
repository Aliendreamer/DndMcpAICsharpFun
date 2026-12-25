# fight-lock Specification

## Purpose
While a hero is in a running fight, nothing about it changes from outside that fight, so nobody can swap items, coins or rules in the middle of it.

## Requirements

### Requirement: A hero in a fight is locked

While a hero is a fighter in a running fight, nobody SHALL be able to save a new version of its sheet, change its coins, own counters or spell
loadouts, or delete it. This SHALL hold for the hero's player, the Owner and Co-DMs alike, and the database SHALL refuse it also from a page that
was open before the fight. The lock SHALL begin when the hero joins the fight and SHALL end when the fight ends or the hero is taken out of it.

#### Scenario: Swapping an item

- **WHEN** Aria is in a running fight and her player saves a sheet with another weapon
- **THEN** nothing is saved, and the page says that the hero is in a fight

#### Scenario: The DM

- **WHEN** a Co-DM or the Owner saves the sheet or changes the coins of a hero they may change, while that hero is in a running fight
- **THEN** it is refused in the same way

#### Scenario: A hero that is not in the fight

- **WHEN** the campaign has a running fight and Borin is not in it
- **THEN** Borin's sheet and coins can be changed

#### Scenario: After the fight

- **WHEN** the fight ends, or the DM takes Aria out of it
- **THEN** her sheet can be saved again

#### Scenario: Item from a Bastion

- **WHEN** a player gives an item from the Bastion's stores to a hero in a running fight
- **THEN** it is refused with the reason and the item is still in the stores

### Requirement: The pages show the lock

The hero page of a hero in a running fight SHALL offer no editing, level-up, repair, loadout change or deleting, and SHALL say why with a link to
the Game table. An editor that was open when the fight began SHALL keep what was typed, and saving it SHALL work after the fight.

#### Scenario: Opening the page during a fight

- **WHEN** a player opens the page of their hero that is in a running fight
- **THEN** the sheet is readable, there is no "Edit" button, and a line says that the hero can be changed after the fight

#### Scenario: Editor open when the fight begins

- **WHEN** a player is editing their hero, a fight with it begins, and they save
- **THEN** the reason is shown and every typed value is still in the editor

### Requirement: Campaign rules wait for the fight

While a campaign has a running fight, its edition and its Encumbrance switch SHALL NOT be changed, and the Settings tab SHALL say why.

#### Scenario: Encumbrance during a fight

- **WHEN** the Owner switches Encumbrance while a fight runs
- **THEN** the switch stays as it was and the page says that a fight is running
