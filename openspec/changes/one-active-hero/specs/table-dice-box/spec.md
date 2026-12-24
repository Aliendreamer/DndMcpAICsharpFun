# table-dice-box Specification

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
