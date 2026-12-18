# Tasks

## 1. Fair dice and mixed pools

- [x] 1.1 `CryptoRandomSource` replaces `SystemRandomSource` in DI; chi-square test per die size (d4–d100) passes and a
  deliberately biased source fails it
- [x] 1.2 `DicePool` with mixed sizes, limits (0–100 per size, 100 dice, no empty pool) and advantage/disadvantage on a
  single d20, rolled by `DiceRoller` into faces, bonus and total; unit tests per rule

## 2. Bonuses from the hero sheet

- [x] 2.1 `RollBonuses` for skills, saves, ability checks, initiative and spell attack under both editions, with Expertise
  and Jack of All Trades; tests with real numbers, including "bonus unknown"
- [x] 2.2 Weapon attack and damage from the entity store (finesse, ranged, proficiency by name or category); tests,
  plus a count over the real canonical weapons of how many equipment names resolve

## 3. Rolls in the table actor

- [x] 3.1 `RollService` and the table actor's rolls: role check per call, archived refused, viewers refused, a page's
  faces ignored; tests per role
- [x] 3.2 Allow reroll: one reroll per allowance, ends when the player rolls again, double press and simultaneous press
  give exactly one reroll; tests through the actor
- [x] 3.3 Final result in the log: one `Roll` entry per roll, updated on reroll with the rerolled mark; newest roll and
  history read back after a restart; database tests as `dnd_app`
- [x] 3.4 Live: `CampaignPart.Rolls` announced after each write; pages re-read as their own user; a live test

## 4. The dice box on the Game table

- [x] 4.1 SVG dice for every size in skin B, landing animation with reduced-motion fallback; script tests for the
  layout of up to 40 dice without overlap and "+N more" above 40
- [x] 4.2 Picker (sizes, counts, adv/dis, For with hero choice, Roll), box, Allow reroll for DMs, Reroll for the player
  when allowed, Rolls history scrolling in its column, badge on the Dice tab; the old roller removed from the Game table
  only; rules in plain tested classes
- [x] 4.3 Docs: README and CLAUDE.md updated and linted with 0 errors

## 5. Check

- [x] 5.1 Full suite green with zero warnings, script tests green, app rebuilt
- [x] 5.2 Live check: DM, two players and a viewer in separate browsers; a roll seen by all within a second; reroll
  allowed and used once; 390 px with no sideways scroll; accounts removed afterwards
