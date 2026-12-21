# Buffs and Concentration Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: superpowers:subagent-driven-development. Steps use `- [ ]`.

**Goal:** Bless/Bane/Hex/Hunter's Mark dice in the dice box, and concentration tracking in the running fight.

**Architecture:** Pure rules (`Features/Dice/RollBuffs`, `FightRules`) feed the existing roll and fight actors; pages
only tick or set and never compute bonuses or dice.

**Tech Stack:** .NET 11, Akka.NET, EF Core/Postgres (RLS), Blazor Server, xunit.v3 + AwesomeAssertions + bUnit.

**Spec:** `openspec/changes/buffs-and-concentration/design.md` and `specs/*/spec.md`.

## Global Constraints

- Use Serena tools for C# reads and edits. Warnings are errors. No magic strings: enums parsed once at the boundary.
- Faces come only from the server (`CryptoRandomSource` via the rolls actor). Pages roll only through `RollService`
  and change a fight only through `FightService`, which checks the role on every call.
- A new fighter field is secret from players until added to `PlayerFightView` on purpose; a new column must go into
  `SyncFightAsync`. Never log a fight's state, commands or events, or a roll's purpose, names or faces.
- Database tests run as `dnd_app` (Testcontainers, Docker running). Stage files by name; commit on main with
  `Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>`. Never stage `Config/*`, `.vscode/settings.json`,
  `.claude/loop.md`, `.claude/output-styles`.
- Labels exactly: "Bless 1d4: N", "Bane 1d4: −N" (U+2212 minus), "Hex 1d6: N", "Hunter's Mark 1d6: N",
  "Casting {new} ends concentration on {old}", "Concentration save DC {n}". Concentration name max 100 chars.

## Review Focus

- An old fight journal (events without `Concentration`) must replay to null.
- A crafted roll request with a non-applicable buff, or duplicate buffs, must not add dice.
- A reroll must reroll the buff dice and keep the named parts.
- A player must not set concentration on a fighter that is not their own hero.
- A live reload of the tracker must not wipe a concentration name being typed (`EditNotice` rule).

---

### Task 1: Buff rules and roll pipeline

**Files:** Create `Features/Dice/RollBuff.cs` (enum + static `RollBuffs`). Modify `Features/Dice/RollService.cs`
(`RollRequest` gets trailing `IReadOnlySet<RollBuff>? Buffs = null`), `Features/Combat/Live/RollsActor.cs`,
`Features/Combat/Live/RollMessages.cs`, and the result/log-entry shape that holds named bonus parts. Tests under
`DndMcpAICsharpFun.Tests/Dice/`.

**Interfaces — Produces:** `enum RollBuff { Bless, Bane, Hex, HuntersMark }`;
`RollBuffs.AppliesTo(RollBuff, RollPurposeKind) : bool`; `RollBuffs.Die(RollBuff) : (int Size, int Sign)`;
`RollBuffs.Label(RollBuff) : string` ("Bless", "Bane", "Hex", "Hunter's Mark").

- [ ] Tests: AppliesTo table (Bless/Bane → WeaponAttack, SpellAttack, Save; Hex/HuntersMark → WeaponDamage; all
  false for Skill, Ability, Initiative, Free). A roll with Bless on a save rolls exactly one extra d4 and the total adds
  it; Bane subtracts; advantage + Bless rolls two d20 and one d4; Hex on a save adds nothing; a reroll of a Blessed roll
  rerolls the d4 and the entry still names "Bless 1d4: N". Use the existing fake random source in roll tests.
- [ ] Implement; filter to applicable buffs in `RollService` before the actor (server-side), and roll them in the
  actor with the pool. Store the buff dice so a reroll knows them.
- [ ] Run `dotnet test --filter "FullyQualifiedName~Dice|FullyQualifiedName~Roll"`; commit
  `feat(dice): Bless, Bane, Hex and Hunter's Mark dice (roadmap 41)`.

### Task 2: Dice box buff toggles

**Files:** `CompanionUI/Components/DiceBox.razor` (+ `CompanionUI/Live/DiceBoxRules.cs` if the rule of what to show
lives there); tests `DndMcpAICsharpFun.Tests/Components/DiceBoxTests.cs`.

**Interfaces — Consumes:** Task 1's `RollBuff`, `RollBuffs.AppliesTo`, `RollRequest.Buffs`.

- [ ] bUnit tests: toggles appear only for an applicable purpose (Bless on a save, not on a skill; Hex only on weapon
  damage); a ticked buff is sent in the request; the choice is remembered per hero when the purpose changes and back;
  a live reload keeps the ticks.
- [ ] Implement; compact row so the box still fits (no page scroll).
- [ ] Run the component tests; commit `feat(ui): buff tick boxes in the dice box (roadmap 41)`.

### Task 3: Concentration state

**Files:** `Features/Combat/Live/FightState.cs` (`Fighter` gets trailing `string? Concentration = null`),
`FightCommands.cs` (`SetConcentration(long FighterId, string? Spell)`), `FightRules.cs`, `FightService.cs`,
`PlayerFightView.cs`, `FightSerializer.cs` if needed, `Features/Combat/Combatant.cs` (+ `Concentration` nullable,
max length 100), a new EF migration `FighterConcentration`, the sync (`SyncFightAsync`). Tests under
`DndMcpAICsharpFun.Tests/Combat/`.

**Interfaces — Produces:** `FightService.SetConcentrationAsync(long campaignId, long userId, long fighterId, string? spell)`
returning the same refusal type the other setters return; `FightRules.ConcentrationSaveDc(int damage, DndVersion edition) : int`;
`PlayerFightView` gains `string? Concentration` (null for non-player fighters).

- [ ] Tests: set/clear/trim/blank→null/101 chars refused; DM and co-DM any fighter, player own hero only, viewer
  refused; HP to 0 clears it; gaining Incapacitated/Paralyzed/Petrified/Stunned/Unconscious clears it, Prone does not;
  DC: 5→10, 24→12, 70→35 (2014), 70→30 (2024); player view shows it for player fighters and null for monsters; an old
  journal event without the field replays to null; the synced row carries it.
- [ ] Implement; migration adds the nullable column only.
- [ ] Run `dotnet test --filter "FullyQualifiedName~Combat|FullyQualifiedName~Fight"`; commit
  `feat(combat): fighters hold concentration (roadmap 41)`.

### Task 4: Fight tracker concentration UI

**Files:** the DM fight tracker component and the player fight panel under `CompanionUI/Components/` (find them via
`FightService` callers); tests `DndMcpAICsharpFun.Tests/Components/FightPanelsTests.cs`.

**Interfaces — Consumes:** Task 3's `SetConcentrationAsync`, `ConcentrationSaveDc`, `PlayerFightView.Concentration`.

- [ ] bUnit tests: DM sets a spell; setting a second asks with the exact text and only sends on yes; after damage to a
  concentrating fighter the row shows "Concentration save DC 12" for 24 damage; a player sets their own hero's
  concentration and has no control on other fighters; a monster's concentration is not shown in the player panel.
- [ ] Implement; small inline field, no page scroll; a typed name survives a live reload.
- [ ] Run the component tests; commit `feat(ui): concentration in the fight tracker (roadmap 41)`.
