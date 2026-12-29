# Design

## What the books give (checked 2026-12-29)

Both handbooks have the same rules, word for word but for a few terms: the test, the plot die, opportunities and complications, advantages,
the two rests, the injury roll with its table, and 14 or 15 conditions. All of them are records already.

## Decisions

### 1. The numbers stand in the rules list

`Config/cosmere/<slug>.hero-rules.json` gets a part `play`, each entry with its sentence: the faces of the plot die, the ranges of the d20,
what an Opportunity and a Complication can be spent on (with the change of focus where there is one), the skill that helps at a rest, the
rows of the injury table, the penalty per earlier injury, the suggested effects, and which condition is the one with a penalty. Code knows
only the kinds of things a row can do.

### 2. The roll

`CosmereDice` (pure over `IRandomSource`) rolls a `TestPool`: the d20, the plot die if the stakes are raised, and other dice. Each die can
have an advantage or a disadvantage, never both kinds of copies more than once, as the book says. A result has for each die its faces and
which one is kept.

The d20 is kept at once: the higher face with an advantage, the lower with a disadvantage. Nobody wants the other one, but it can be
changed. The plot die stays open while its two faces do different things, since a Complication with +4 can be worth more than an
Opportunity. An open roll shows no total. With an advantage the roller or a DM chooses, with a disadvantage only a DM.

The total is d20 + modifier + bonus + the bonus of a kept Complication − exhaustion, and never below 0.

### 3. No actor for these dice

The D&D dice go through `RollsActor` because a DM allows a reroll once and that allowance lives in memory. The Cosmere rules have no such
thing, so `CosmereRollService` writes the entry itself and a later choice locks the entry's row. It checks the role and the hero on every
call; faces come only from the server.

"The stakes are raised" for the table is kept in memory (`TableStakes`), like the D&D reroll allowances: a restart switches it off.

### 4. The log entry

The entry's kind stays `Roll`, so the log, the sessions and the journal work as they are. Its payload gets one new part `Test` for a
Cosmere roll. What was spent is kept there by the row's id in the rules list, so a second press finds it spent.

### 5. State of a hero

`CosmereHeroStates` gets one JSON column with a default, `Play` (`HeroPlay`): the conditions (record id, a number or a short note where
the condition has one), the injuries and the open short rest. One column, since they change together. Who may change them is who may change health today: the owner, the Owner and the Co-DMs.

An injury keeps the day it happened, its days, what ends it (a day, a long rest, nothing) and its effect. **Whether it has healed is
worked out from the campaign's day and never stored**, so a day set back brings it back. A hero in no campaign has no day: an injury then
stays until someone removes it.

The penalty of exhaustion is what the hero has gathered plus that of its injuries. A long rest lowers the gathered part by 1; an injury's
own part goes with the injury.

Weighed against it: one number for both. A long rest would then take away the effect of an injury that still has days to go.

### 6. Rests

`CosmereRestRules` (pure) says what a rest gives; the preview and the rest are the same call. A short rest rolls the die on the server and
keeps the result as `OpenRest`, so nobody rolls until the number is good; then the player splits it and finishes. Instead of a roll of
their own someone can help others: the others then add that hero's modifier to their roll. The open rest keeps who helped, so in either
order nobody helps and rolls while it is open. Once it is finished the app can't tell the same rest from the next one, and the table
judges. A long rest carries the state's stamp, so a
second press does not rest twice. A finished rest in a campaign is a `Rest` entry in its log. The app suggests "+1 day" after a party's
long rest, as in D&D.

### 7. Death

An injury roll of the lowest row says that the hero dies. The app shows it and says where a DM finds "Mark dead"; it never does it by itself,
since the book gives the player a last scene.
