# table-dice-box Specification

## Purpose
A shared dice box on the Game table: everyone at the table watches each roll land, the app adds the hero's bonus, a
result counts at once, and the DM may only allow a reroll.

## Requirements

### Requirement: Everyone at the table watches each roll in one dice box

The Game table SHALL show one dice box to every user who can see the campaign: the Owner, Co-DMs, Players and Viewers,
including viewers of a public campaign. When anyone rolls, every open Game table of that campaign SHALL show the roll
in the box within about a second: the dice tumble in, land on the server's faces, then the total shows. The box SHALL
show the newest roll only.

#### Scenario: A player rolls and the table sees it

- **WHEN** a player rolls 1d20 for Stealth while the DM and a viewer have the Game table open
- **THEN** within about a second all three pages show the d20 landing on the same face and the same total

#### Scenario: Many dice

- **WHEN** a player rolls 8d6 for Fireball
- **THEN** all eight dice appear in the box, none hidden behind another, and the total is the sum of the eight faces

#### Scenario: More dice than the box draws

- **WHEN** a player rolls 60d6
- **THEN** the box draws 40 dice and shows "+20 more", and the total and the history count all 60

#### Scenario: A page opened later

- **WHEN** a member opens the Game table after a roll was made
- **THEN** the box shows that roll's dice and total without replaying the animation

### Requirement: The picker composes a roll and says what it is for

The Owner, Co-DMs and Players SHALL have a picker with one button per die size d4, d6, d8, d10, d12, d20 and d100. Each press SHALL add one die of that
size, at most 100 dice in one roll, and the button SHALL show how many are picked. The picked dice SHALL be listed next to Roll, where a press takes one off,
and "Clear" SHALL take all off. The picker SHALL offer advantage or disadvantage when the roll has exactly one d20, a "For" choice and a Roll button that
names the picked dice and stays in view while the rest of the pane scrolls. Sizes MAY be mixed in one roll. Viewers SHALL NOT have a picker and SHALL NOT
be able to roll. A roll with no dice SHALL NOT be possible.

#### Scenario: Mixed dice

- **WHEN** a player presses d20 once, d6 twice and d8 once and presses Roll
- **THEN** one roll is made with those four dice and is shown as such in the box and the history

#### Scenario: One too many

- **WHEN** three d6 are picked and the d6 next to Roll is pressed
- **THEN** two d6 are picked

#### Scenario: Roll stays in view

- **WHEN** the history is long, at 1280 px and at 390 px
- **THEN** the Roll button is visible in the open Dice pane without scrolling it

#### Scenario: A viewer

- **WHEN** a viewer opens the Game table
- **THEN** they see the box and the history and no picker, and a roll they try to send is refused

### Requirement: The app adds the hero's bonus

"For" SHALL offer the hero's skills, saving throws, ability checks, initiative, spell attack, an attack and a damage
roll per weapon on the sheet, and "Free roll". The app SHALL add the bonus the hero sheet gives under the official
rules of the hero's edition and show it as its own part ("d20 12 + 5 = 17"). When it cannot work out a bonus it SHALL
roll without one and say "bonus unknown", never guess. The DM's "For" SHALL be free text, shown as "DM". For the damage
of a melee weapon that is not two-handed, a hero with the Dueling fighting style SHALL be asked "One weapon in hand"
(ticked by default, remembered per hero on the page); ticked SHALL add +2 shown as "Dueling", unticked SHALL add
nothing, and neither SHALL be "bonus unknown". Half the proficiency bonus (Jack of All Trades, or the 2014 Champion's
Remarkable Athlete) SHALL count once on a check that has no proficiency bonus; a hero with both gets the better one.

#### Scenario: A 2014 Champion's check

- **WHEN** a 2014 Champion of level 7 (proficiency bonus +3) without Athletics rolls Athletics
- **THEN** the bonus is Strength plus 2, shown as "Remarkable Athlete +2"

#### Scenario: Several heroes

- **WHEN** a player has an active and a former hero in the campaign
- **THEN** the picker offers the active hero's skills and weapons and does not ask which hero rolls

#### Scenario: Skill bonus

- **WHEN** a hero with Dexterity 16 who is proficient in Stealth at level 5 rolls Stealth with a d20 that shows 9
- **THEN** the total is 9 + 6 = 15 and the bonus is shown as +6

#### Scenario: Expertise

- **WHEN** the same hero has "Expertise: Stealth" on the sheet and rolls Stealth with a d20 that shows 9
- **THEN** the proficiency bonus counts twice and the total is 9 + 9 = 18

#### Scenario: Unknown weapon

- **WHEN** a hero's equipment lists a weapon the app has no data for and the player rolls its attack
- **THEN** the d20 is rolled with no bonus and the roll says "bonus unknown"

#### Scenario: Dueling with one weapon

- **WHEN** a hero with Strength 16 and Dueling rolls Longsword damage with "One weapon in hand" ticked
- **THEN** the damage adds +3 and +2 shown as "Dueling"

#### Scenario: Dueling not asked for a two-handed weapon

- **WHEN** the same hero picks Greatsword damage
- **THEN** the picker does not ask and the damage adds no Dueling bonus

### Requirement: A result counts at once and only the DM can allow a reroll

A roll's result SHALL count as soon as it is rolled; nobody approves it. The Owner and Co-DMs SHALL have one control,
**Allow reroll**, on each player's latest roll until that player rolls again. Each allowance SHALL give that player
exactly one reroll of the same dice, made in the open, whose result replaces the roll's result for everyone; the DM
MAY allow again. Nobody else SHALL reroll.

#### Scenario: Reroll allowed

- **WHEN** a player rolls Stealth 4, the DM presses Allow reroll and the player rerolls a 14
- **THEN** every page shows 14 as the roll's result and the history shows "Stealth 14, rerolled"

#### Scenario: No allowance

- **WHEN** a player asks to reroll a roll the DM has not allowed
- **THEN** the reroll is refused and the result stays

#### Scenario: Double press

- **WHEN** the player presses Reroll twice quickly after one allowance
- **THEN** exactly one reroll is made

### Requirement: The Rolls history shows who rolled what and how it ended

Beside the box every user who can see the campaign SHALL see the Rolls history, newest first: who rolled (the hero's
name; the player's user name for a free roll without a hero; or "DM"), what it was for, the dice, the final result, and a "rerolled" mark when it was rerolled. Only the final
result SHALL be kept; earlier results of a rerolled roll SHALL NOT be stored. The history SHALL survive a restart of
the app. The history list SHALL scroll inside its column; the page itself SHALL NOT scroll.

#### Scenario: After a restart

- **WHEN** the app restarts after three rolls, one of them rerolled
- **THEN** the history shows the three rolls with their final results and the one "rerolled" mark

### Requirement: Dice are fair

Every die SHALL give each of its faces with the same chance, from a cryptographically strong random source, with no
bias from the way a number is mapped onto the faces. Dice SHALL be rolled only on the server; a browser SHALL never
choose a face. The project SHALL keep an automated test that rolls each die size many times and fails when the counts
per face are not consistent with a uniform distribution (chi-square test at a significance level of 0.001).

#### Scenario: Uniform faces

- **WHEN** the test rolls each of d4, d6, d8, d10, d12, d20 and d100 at least 1,000 times per face
- **THEN** the chi-square statistic of the face counts stays below the 0.001 critical value for that die

#### Scenario: The browser cannot pick a face

- **WHEN** a page sends a roll request with faces or a total in it
- **THEN** those values are ignored and the server rolls the dice itself

### Requirement: Aura of Protection counts from table state

The Game table SHALL show, for each hero whose sheet has Aura of Protection, an "Aura: on/off" state (default on), and
for every other hero an "In aura" switch (default off). The DM and co-DMs SHALL be able to change any hero's state and a
player only their own hero's; viewers SHALL NOT. The state SHALL be saved, reach every open page of the campaign live,
and stay until changed. A saving throw SHALL add the CHA modifier of the paladin whose aura is on and covers the hero
(the paladin themself, or a hero marked "In aura"), shown as "Aura (<paladin>)"; with several such paladins only the
highest modifier SHALL count.

#### Scenario: Ally in the aura

- **WHEN** a paladin with Charisma 16 has the aura on and a fighter marked "In aura" rolls a Wisdom save
- **THEN** the save adds +3 shown as "Aura (<paladin name>)"

#### Scenario: Ally outside the aura

- **WHEN** the same fighter is not marked "In aura"
- **THEN** the save adds no aura bonus and is not "bonus unknown"

#### Scenario: Paladin's own save

- **WHEN** the paladin with the aura on rolls a save
- **THEN** the save adds their own CHA modifier as the aura part; with the aura off it adds none, and neither is "bonus unknown"

#### Scenario: Two paladins

- **WHEN** a hero is in the aura and two paladins with CHA modifiers +2 and +4 have the aura on
- **THEN** the save adds +4 only

#### Scenario: A player changes someone else's hero

- **WHEN** a player tries to mark another player's hero "In aura"
- **THEN** the change is refused and nothing is saved

### Requirement: Spell buffs add their own dice

The dice box SHALL offer Bless and Bane on attack and save rolls and Hex and Hunter's Mark on weapon damage rolls, and the server SHALL roll each ticked buff's die with the roll and name it in the result.

#### Scenario: Bless on a save

- **WHEN** a player ticks Bless and rolls a Wisdom save
- **THEN** the result adds a d4 rolled by the server, shown as "Bless 1d4: N", and the total includes it

#### Scenario: Bane subtracts

- **WHEN** a hero under Bane rolls a weapon attack
- **THEN** the result subtracts a d4 rolled by the server, shown as "Bane 1d4: −N"

#### Scenario: A buff that does not apply is ignored

- **WHEN** a request carries Hex on a save
- **THEN** no d6 is rolled and the result names no Hex

#### Scenario: Advantage does not double buff dice

- **WHEN** a hero with Bless rolls an attack with advantage
- **THEN** two d20s are rolled and one d4

### Requirement: Exhaustion counts in rolls

A roll for a hero SHALL include the hero's exhaustion by the rules of the campaign's edition, and the result SHALL name it. Damage rolls SHALL NOT change.

#### Scenario: 2024 hero

- **WHEN** a 2024 hero with exhaustion 2 rolls a saving throw
- **THEN** the total is 4 lower and the result says "Exhaustion 2: -4"

#### Scenario: 2014 hero

- **WHEN** a 2014 hero with exhaustion 1 rolls a skill and then an attack
- **THEN** the skill has disadvantage and the attack does not

#### Scenario: Advantage

- **WHEN** a 2014 hero with exhaustion 3 rolls an attack with advantage
- **THEN** one d20 is rolled and the result says why

#### Scenario: Not a d20 roll

- **WHEN** a hero with exhaustion rolls damage, a free roll or a pool without exactly one d20
- **THEN** exhaustion changes nothing and is not named
