## ADDED Requirements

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

## MODIFIED Requirements

### Requirement: The app adds the hero's bonus

"For" SHALL offer the hero's skills, saving throws, ability checks, initiative, spell attack, an attack and a damage
roll per weapon on the sheet, and "Free roll". The app SHALL add the bonus the hero sheet gives under the official
rules of the hero's edition and show it as its own part ("d20 12 + 5 = 17"). When it cannot work out a bonus it SHALL
roll without one and say "bonus unknown", never guess. The DM's "For" SHALL be free text, shown as "DM". For the damage
of a melee weapon that is not two-handed, a hero with the Dueling fighting style SHALL be asked "One weapon in hand"
(ticked by default, remembered per hero on the page); ticked SHALL add +2 shown as "Dueling", unticked SHALL add
nothing, and neither SHALL be "bonus unknown".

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

#### Scenario: Dueling with one weapon

- **WHEN** a hero with Strength 16 and Dueling rolls Longsword damage with "One weapon in hand" ticked
- **THEN** the damage adds +3 and +2 shown as "Dueling"

#### Scenario: Dueling not asked for a two-handed weapon

- **WHEN** the same hero picks Greatsword damage
- **THEN** the picker does not ask and the damage adds no Dueling bonus
