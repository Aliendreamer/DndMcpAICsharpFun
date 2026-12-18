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

The Owner, Co-DMs and Players SHALL have a picker above the box with the die sizes d4, d6, d8, d10, d12, d20 and d100,
a count per size from 0 to 100, at most 100 dice in one roll, advantage or disadvantage when the roll has exactly one
d20, a "For" choice and a Roll button. Sizes MAY be mixed in one roll. Viewers SHALL NOT have a picker and SHALL NOT
be able to roll. A roll with no dice SHALL NOT be possible.

#### Scenario: Mixed dice

- **WHEN** a player picks one d20, two d6 and one d8 and presses Roll
- **THEN** one roll is made with those four dice and is shown as such in the box and the history

#### Scenario: A viewer

- **WHEN** a viewer opens the Game table
- **THEN** they see the box and the history and no picker, and a roll they try to send is refused

### Requirement: The app adds the hero's bonus

"For" SHALL offer the hero's skills, saving throws, ability checks, initiative, spell attack, an attack and a damage
roll per weapon on the sheet, and "Free roll". The app SHALL add the bonus the hero sheet gives under the official
rules of the hero's edition and show it as its own part ("d20 12 + 5 = 17"). When it cannot work out a bonus it SHALL
roll without one and say "bonus unknown", never guess. The DM's "For" SHALL be free text, shown as "DM".

#### Scenario: Several heroes

- **WHEN** a player has two heroes in the campaign
- **THEN** the picker asks which hero rolls and offers that hero's skills and weapons

#### Scenario: Skill bonus

- **WHEN** a hero with Dexterity 16 who is proficient in Stealth at level 5 rolls Stealth with a d20 that shows 9
- **THEN** the total is 9 + 6 = 15 and the bonus is shown as +6

#### Scenario: Expertise

- **WHEN** the same hero has "Expertise: Stealth" on the sheet and rolls Stealth with a d20 that shows 9
- **THEN** the proficiency bonus counts twice and the total is 9 + 9 = 18

#### Scenario: Unknown weapon

- **WHEN** a hero's equipment lists a weapon the app has no data for and the player rolls its attack
- **THEN** the d20 is rolled with no bonus and the roll says "bonus unknown"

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
