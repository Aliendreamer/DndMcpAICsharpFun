# Design

## What the books give (checked 2026-12-29)

Both handbooks have the same rules for threat, turns and attacks. All books together have 209 stat blocks, and every one has the numbers a
fight needs. Of their 333 attacks 331 are read as numbers; one does no damage, one prints other dice for its graze than for its hit.
Seven name another defense than the physical one, some carry a star (the number holds only while something else in the block does).

## Decisions

### 1. The numbers stand in the rules list

`Config/cosmere/<slug>.hero-rules.json` gets a part `fight`, each entry with its sentence: the threat of a minion, a rival and a boss for
each step between the tiers, and what each difficulty comes to for each hero. Past the table's ends the book's own way to reckon goes on
(doubled or halved for each tier, to the quarter).

The book calls its difficulties benchmarks, so the app names the nearest one, and none for a fight far below the first or above the last.
The total and all benchmarks always stand beside it.

### 2. Reading a stat block

`Adversary.Of` (pure) reads a record; what isn't plain is not guessed. A deflect or an attack that holds only at times is marked, and the
page shows the book's words beside the number. Text is always read from the catalog as the person who looks, so an adversary of an
adventure can be picked, and its text read, by an admin only.

### 3. A prepared fight and a running one are two things

`CosmereEncounters` keeps what the DM prepared: a name and lines of an adversary's record id, name and count. It can be started again.
Starting copies the numbers into the fight, so a later correction of a book never changes a fight that runs. Only the Owner and the
Co-DMs read or write either; the database decides that.

### 4. No actor

A D&D fight runs in an actor because it takes many quick changes and holds the heroes' hit points itself. A Cosmere fight holds no value
of a hero: health and focus stay in `CosmereHeroStates`, where the dice, the rests and the injuries already change them. So the fight is
one row, `CosmereFights`, with its state as JSON, and a change locks that row, works out the next state from what is stored
(`FightTurns`, pure) and saves it together with the heroes it touches and the log. Nothing is lost in a restart, and there is one place
for a hero's health.

Weighed against it: a second kind of fight actor. It would be quicker by milliseconds and would need a journal, a restart, and two places
for a hero's health.

**Order of locks:** the fight, then the heroes' states by id. Every write that takes both takes them so.

### 5. Turns

A round has four phases: fast heroes, fast enemies, slow heroes, slow enemies. Nobody declares ahead: a hero takes a fast turn while that
phase is open, and whoever has not is asked in the slow one. The DM moves the phase on, and can go back or give someone another turn,
since the book lets the table decide in the moment. A boss has a turn in both enemy phases. Allies of the heroes who are run by the DM
act with the enemies.

A turn starts with its actions (two or three) and a new reaction. Everyone starts with one reaction, but a surprised one doesn't, and
surprise ends after the first turn. The app counts and shows; it refuses nothing, because talents give more.

### 6. An attack

The server rolls the test and the damage dice together, as the book says. The fight keeps both in its state (the last ten attacks), with
the defense each target had. Then:

- a hit does dice and modifier, a miss nothing, a graze the dice alone for 1 focus of the attacker;
- a critical hit, bought with an Opportunity, counts every die at its highest; a minion can't;
- impact, keen and energy damage is less by the target's deflect.

The damage reaches the target only when the DM or the attacker presses for it, so that a wrong roll or a reaction can still change it.
A player's attack on an adversary never shows them its defense or its health, only hit or miss. A player gives damage to
adversaries only; what hurts a hero is a DM's to give. The attack's name can be a secret item, so only its player and the DMs read it.

### 7. What players see

`PlayerFight.Of` (pure) makes the players' view from the fight in C#; they have no rights on the table. A field is secret until it is
added there on purpose. A hidden enemy is not in it, not even as a count.

### 8. Conversations and endeavors

One row per scene in `CosmereScenes`, for the DMs only: a conversation with its NPCs and their focus, an endeavor with its goal, the
successes and failures needed and counted. Changes are single steps, worked out from what is stored.
