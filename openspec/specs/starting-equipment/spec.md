# starting-equipment Specification

## Purpose
A new hero's equipment and coins: the package of the books or gold to spend, chosen on the New hero page and checked again by the server.

## Requirements

### Requirement: Package or gold

When class and background are picked, the New hero page SHALL offer the starting equipment of the hero's edition from the books: in 2014 the package of
class and background, or the class's gold in place of both; in 2024 one option of the class and one of the background. "Decide later" SHALL create the
hero without equipment and coins.

#### Scenario: 2014 package

- **WHEN** a 2014 Fighter with the Acolyte background takes the package and picks chain mail, a shield with a longsword, two handaxes and an explorer's pack
- **THEN** the hero has these items, the Acolyte's items and 15 gold

#### Scenario: 2024 gold for the class, package for the background

- **WHEN** a 2024 Fighter takes the 155 gp and the Soldier background's package with its 14 gp
- **THEN** the hero has the Soldier's items and 169 gp to spend

#### Scenario: A package with an open pick

- **WHEN** the package says "any martial weapon" and none is picked
- **THEN** the hero is not created and the page says what is still to be picked

#### Scenario: A background without a package

- **WHEN** the books have no starting equipment for the picked background
- **THEN** the page says so and the class's part can still be chosen

#### Scenario: Another class

- **WHEN** a package is chosen and the class is changed
- **THEN** what was chosen for the first class is gone and the new class's options are shown

### Requirement: The app rolls the gold

The gold of a 2014 class SHALL be rolled by the server with the dice of the book, and the page SHALL show the dice and the result. It SHALL NOT be typed, and
picking the same class again on the open page SHALL NOT roll again.

#### Scenario: Fighter's gold

- **WHEN** a 2014 Fighter takes the gold
- **THEN** the page shows 5d4 × 10 with a result between 50 and 200 gp

#### Scenario: Monk's gold

- **WHEN** a 2014 Monk takes the gold
- **THEN** the page shows 5d4 with a result between 5 and 20 gp

### Requirement: A shop that can't be overspent

With money to spend, the page SHALL offer the ordinary items of the edition's core book with their prices, found by name and kind, and SHALL show what is
left. A basket that costs more than the hero has SHALL be refused, by the server too. What
is left SHALL become the hero's coins.

#### Scenario: Buying

- **WHEN** a hero with 100 gp buys chain mail for 75 gp and a longsword for 15 gp
- **THEN** both are in its equipment and it has 10 gp

#### Scenario: Too expensive

- **WHEN** 10 gp are left
- **THEN** plate armour can't be added to the basket

#### Scenario: A changed request

- **WHEN** a request to create the hero holds a basket that costs more than its money
- **THEN** no hero is created

#### Scenario: Change from a coin

- **WHEN** a hero with 1 gp buys a torch for 1 copper
- **THEN** it has 9 silver and 9 copper left

### Requirement: What the shop sells

The shop SHALL sell weapons, armour, adventuring gear, ammunition, packs, tools, instruments, gaming sets and focuses. Food, lodging, mounts, vehicles, trade
goods, magic items and items without a price SHALL NOT be offered.

#### Scenario: Looking for a horse

- **WHEN** a player searches the shop for a riding horse
- **THEN** it isn't there

### Requirement: Armour is put on

Of the armour a new hero takes or buys, the one with the best armour class that the hero is trained with SHALL be worn, and a shield likewise,
unless the hero has a better armour class without it.

#### Scenario: Chain mail and shield

- **WHEN** a Fighter takes chain mail and a shield
- **THEN** both are worn and the armour class counts them

#### Scenario: Not trained

- **WHEN** a Wizard buys leather armour
- **THEN** it is in the equipment and not worn

#### Scenario: Better without armour

- **WHEN** a Barbarian buys leather armour and has a better armour class from Unarmored Defense
- **THEN** the armour is in the equipment and not worn

### Requirement: Packages come from the book files

The packages, gold and dice SHALL be kept in the book files and reach the database through "Rebuild rule tables". No package, amount or price SHALL be in
code, and a missing one SHALL be named on the page, never guessed.

#### Scenario: Correcting a package

- **WHEN** a package is corrected in the book file and the rule tables are rebuilt
- **THEN** the New hero page offers the corrected package
