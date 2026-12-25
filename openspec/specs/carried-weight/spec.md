# carried-weight Specification

## Purpose
What a hero carries: items with a quantity and a weight, coins, the carrying limit of both editions, what being over it does, and who sees it.

## Requirements

### Requirement: Equipment has quantities and a "not carried" mark

Each line of a hero's equipment SHALL have a name, a quantity from 1 to 9,999 and a mark whether it is carried. The hero's owner changes them while editing the sheet. A new item
SHALL be carried. Adding an item the hero already has SHALL raise its quantity.

#### Scenario: Two daggers

- **WHEN** the owner adds a Dagger to a hero that has one
- **THEN** the equipment shows one line, Dagger, with quantity 2

#### Scenario: A hero saved before

- **WHEN** a hero saved with the names Dagger, Dagger and Rope is opened
- **THEN** it shows Dagger with quantity 2 and Rope with quantity 1, both carried

#### Scenario: Left in the camp

- **WHEN** the owner marks the tent as not carried
- **THEN** the tent stays in the equipment and doesn't count in the carried weight

### Requirement: A weight is known or named as unknown

The system SHALL take an item's weight from the hero's own line when one is typed there, else from the books, else from the list of weights in the book files. An item without a weight
there SHALL be shown as "weight unknown", and SHALL NOT be counted as if it weighed nothing. The hero's owner SHALL be able to type a weight for a line and to clear it again.

#### Scenario: A magic item with a source

- **WHEN** a hero carries a Cloak of Protection
- **THEN** it counts with the weight of the list, and the list names where the number is from

#### Scenario: Nobody knows

- **WHEN** a hero carries Baba Yaga's Dancing Broom and no weight is typed
- **THEN** the total is followed by "without Baba Yaga's Dancing Broom, weight unknown"

#### Scenario: Typed by hand

- **WHEN** the owner types 3 pounds for that line
- **THEN** the total counts 3 pounds and the item is no longer named as unknown

### Requirement: A hero has coins

A hero SHALL have a number of copper, silver, electrum, gold and platinum pieces, each from 0 to 1,000,000. The hero's owner and, in a campaign, its Owner and Co-DMs SHALL be able to add
and take coins without making a new version of the hero. Fifty coins of any kind SHALL weigh one pound.

#### Scenario: Paying

- **WHEN** a hero with 12 gold pieces pays 5
- **THEN** it has 7, and its history has no new version

#### Scenario: Not enough

- **WHEN** a hero with 3 gold pieces should pay 5
- **THEN** nothing changes and the page says that there are not enough

#### Scenario: A viewer

- **WHEN** a player looks at another player's hero
- **THEN** they can't change its coins, and the database refuses it too

### Requirement: Another player does not see a hero's coins

The hero's owner, the campaign's Owner and Co-DMs and its viewers SHALL see a hero's coins. Another player SHALL see neither the coins nor the carried total, which would give them away.
The hero's speed and the reason for it SHALL stay visible to everyone who can open the hero.

#### Scenario: Another player

- **WHEN** a player opens another player's hero
- **THEN** the page shows no coins and no carried total, and the speed as it is

#### Scenario: A viewer reads the coins

- **WHEN** a viewer opens a hero of the campaign
- **THEN** the page shows its coins and its carried total, with nothing to change

### Requirement: The hero page shows the carried weight and the limit

The Equipment section SHALL show each line's weight, the carried total with the coins, and the limit. The limit SHALL be the hero's Strength times 15 pounds, doubled when a trait of the
hero says that it counts as one size larger for carrying or doubles the carrying capacity.

#### Scenario: Strength 10

- **WHEN** a hero with Strength 10 carries 84 pounds
- **THEN** the page shows 84 of 150 pounds

#### Scenario: A Goliath

- **WHEN** a Goliath has Strength 16
- **THEN** the limit is 480 pounds

### Requirement: Too much weight slows the hero

While the carried weight is over the limit, the hero's speed SHALL be at most 5 feet, and the page SHALL say why. Above twice the limit it SHALL also say that the hero can't move this
much. The sheet's own speed SHALL NOT change, and nothing SHALL be refused because of weight. An unknown weight alone SHALL never slow a hero.

#### Scenario: Over the limit

- **WHEN** a hero with speed 30 and a limit of 150 pounds carries 160
- **THEN** the page shows a speed of 5 feet with the reason, and 30 again once enough is marked as not carried

#### Scenario: Together with exhaustion

- **WHEN** a 2024 hero with speed 30 and exhaustion 2 is under the limit
- **THEN** the speed is 20 because of the exhaustion only

### Requirement: A 2014 campaign can use the variant Encumbrance

The Owner of a 2014 campaign SHALL be able to switch the variant on and off; it is off at first. In a 2024 campaign and for a practice hero the variant SHALL NOT exist.

#### Scenario: Switched on

- **WHEN** the Owner of a 2014 campaign switches the variant on
- **THEN** every hero of the campaign follows it, and open pages show it without a reload

#### Scenario: Not the Owner

- **WHEN** a player opens the campaign
- **THEN** they can't change the switch, and the database refuses it too

#### Scenario: A 2024 campaign

- **WHEN** the Owner of a 2024 campaign opens its page
- **THEN** there is no such switch

### Requirement: An encumbered hero is slower and rolls worse

With the variant on, a hero carrying more than 5 times its Strength SHALL be 10 feet slower. One carrying more than 10 times its Strength SHALL be 20 feet slower instead, with disadvantage
on ability checks, attack rolls and saving throws that use Strength, Dexterity or Constitution. A trait that doubles the limit SHALL double these steps too. A roll SHALL name the reason.

#### Scenario: Encumbered

- **WHEN** the variant is on and a hero with Strength 10 and speed 30 carries 60 pounds
- **THEN** the speed is 20 feet and its rolls are as before

#### Scenario: Heavily encumbered

- **WHEN** the same hero carries 110 pounds and rolls a Dexterity save on the Game table
- **THEN** the speed is 10 feet, the save has disadvantage and the result names "Heavily encumbered"

#### Scenario: Another ability

- **WHEN** that hero rolls a Wisdom save
- **THEN** the weight changes nothing

#### Scenario: Simulate

- **WHEN** the hero's owner tries a Strength check on the Simulate tab
- **THEN** the weight counts as it does at the table
