# Design

## Context

- See proposal.md for the why. The owner decided the behavior in conversation on 2026-12-18 and picked the look from
  browser mockups (skin B: dark leather box, purple felt, faceted bone d20 and sapphire dice; picker and buttons in the
  same leather-and-gold style; one box; a Rolls history column).
- Today the Game table's Dice tab holds `DiceRollerPanel`: the user's own roller, rolls with `DiceRoller` over
  `IRandomSource` (`Random.Shared`), and writes each roll to the campaign log (`CampaignLogRepository.AddRollAsync`,
  `RollLogPayload`). Nobody else sees a roll until they read the log. `DiceExpression` holds one die size only.
- Part 2 (`live-fight-view`) gave each campaign a `TableActor` under `TablesActor`, reached only through `FightService`,
  which checks the role on every call. Pages follow changes through `ILiveAnnouncer` → `LiveWorker` → SignalR →
  `LiveUpdates.razor`, and messages carry ids and a kind, never content.
- The hero sheet (`CharacterSheet`) holds ability scores, level, proficiency bonus, skill and weapon proficiencies,
  spell attack bonus, equipment names and features. Weapon properties and damage dice live in the entity store, not on
  the sheet. Expertise is recorded by level-up as a feature named "Expertise: <skill>".

## Goals / Non-Goals

**Goals:** the behavior in specs/table-dice-box; the same role checks and live rules as the fight; no new SQL functions.

**Non-Goals:** rolls that need the DM's approval (dropped by the owner); a "set result" for the DM (dropped);
spending spell slots or applying damage to HP from a roll; 3D physics; sounds; rolls outside the Game table; a
roll the DM hides from players.

## Decisions

1. **Rolls go through the campaign's table actor.** `TableActor` gets the rolls: it keeps, per campaign, the newest
   roll and, per player, their latest roll and whether a reroll is allowed. One message at a time makes "one reroll
   per allowance" hold under double clicks and simultaneous presses without database locks. A `RollService` (beside
   `FightService`, same pattern: role check per call through `CampaignAccess`, archived campaigns refused, one deadline
   per request) is the only way in. Alternative: rows plus a permission column, which needs database-level guarding
   the owner does not want.
2. **Only final results reach the database.** The actor writes a roll once when it is made (a `Roll` log entry) and
   updates that entry's result and rerolled mark on a reroll. The allowance itself is not stored: after a restart no
   reroll is allowed, which the owner accepted ("it does not matter"). No Akka journal for rolls; the log row is the
   record. The newest roll shown in the box after a restart is the newest `Roll` entry.
3. **A pool of mixed dice.** A new `DicePool` (list of size and count, plus advantage or disadvantage for one d20, plus a
   bonus) is rolled by `DiceRoller` into a result with every face, the bonus and the total. Limits: 0–100 per size, at
   most 100 dice (the owner: extreme rolls happen). The box draws at most 40 dice and shows the rest as "+N more". `DiceExpression` stays for the Scratchpad roller.
4. **Fair dice.** `IRandomSource` gets a `CryptoRandomSource` using `RandomNumberGenerator.GetInt32(min, max)`, which
   is unbiased (rejection sampling) and cryptographically strong; it replaces `SystemRandomSource` everywhere. A
   chi-square test per die size runs in the normal suite (fixed sample, threshold at p = 0.001, so it fails by chance
   about once in a thousand runs per die: seven sizes give roughly one false failure in 140 runs, so the test rolls
   twice and fails only when both runs fail). Tests that need set faces keep using a scripted `IRandomSource`.
5. **Bonuses from the sheet, in one pure class.** `RollBonuses.For(sheet, edition, purpose, weaponData?)` returns the
   bonus and its parts or "unknown". Skills map to abilities by a fixed table in the rules; proficiency from
   `SkillProficiencies`; Expertise doubles the proficiency bonus for a skill named in an "Expertise: <skill>" feature
   (how level-up records it); Jack of All Trades adds half the proficiency bonus, rounded down, to ability checks
   without proficiency; saving throws from the existing `SavingThrowProficiencies`; initiative from the sheet;
   spell attack from `SpellAttackBonus`. Weapons: the weapon is looked up by name and edition in the entity store
   (the same lookup `get_entity` uses); finesse uses the better of Strength and Dexterity, ranged uses Dexterity;
   proficiency from `WeaponProficiencies` (name or category); damage dice from the weapon data. Anything missing →
   "bonus unknown", never a guess. The purposes offered are built from the same class, so the picker never offers a
   purpose whose bonus it cannot explain. Purpose kinds are an enum parsed once, not strings in logic.
6. **The browser only draws.** The page sends dice counts, mode, hero and purpose; the server rolls. A roll message
   announces `CampaignPart.Rolls` with the roll id; each page reads the roll again as its own user and animates it if
   it is newer than the one shown. SVG dice per size (d4 triangle, d6 square, d8 and d10 diamonds, d12 pentagon, d20
   faceted hexagon, d100 as two d10) with CSS keyframes, staggered starts, landing at spread positions so 40 dice do
   not cover each other; `prefers-reduced-motion` shows the result without motion. The animation lasts about 1.2 s.
7. **Layout.** The box, picker and history live in the Game table's Dice tab on the side (desktop) and in the Dice
   tab on a phone. When a roll arrives while another tab is open, the Dice tab shows the newest total as a small badge,
   so nobody misses it; the fight stays the main area as today. (Claude's call; the owner saw the box and history
   side by side in the mockup.)
8. **Who sees and does what.** Everyone who can read the campaign sees box and history (viewers of a public campaign
   too). Owner and Co-DMs roll as "DM" with a free-text purpose and can Allow reroll. Players roll for their own heroes
   in this campaign; a player without a hero there can make free rolls only.

## Risks / Trade-offs

- [A hand-made hero lacks the "Expertise: <skill>" line] → the bonus counts proficiency once; the owner or player adds
  the feature line on the hero page.
- [Weapon names in equipment do not match the entity store] → "bonus unknown" plus the plain d20; tests over the real
  canonical data list how many weapons resolve.
- [One copy of the app] → same as the fight: the actor and live groups are in memory.
- [Statistical test can fail by chance] → the two-run rule in decision 4; the test seeds nothing, so a real bias fails
  every time.
- [Animation cost with 40 dice on a phone] → CSS transforms only, no layout work per frame.

## Migration Plan

No schema change: `Roll` log entries already exist; the payload gains optional fields (hero, purpose, dice per size,
rerolled), so old entries still read. Deploy with the app; rollback is the previous image.
