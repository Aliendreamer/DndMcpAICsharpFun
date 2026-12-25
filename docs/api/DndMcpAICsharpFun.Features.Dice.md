# <a id="DndMcpAICsharpFun_Features_Dice"></a> Namespace DndMcpAICsharpFun.Features.Dice

### Classes

 [AuraMember](DndMcpAICsharpFun.Features.Dice.AuraMember.md)

A hero of the party as the aura rules see it; <code class="paramref">Sheet</code> is null when it cannot be read.
An <code class="paramref">Incapacitated</code> paladin (also one at 0 hit points) gives no aura.

 [AuraRules](DndMcpAICsharpFun.Features.Dice.AuraRules.md)

Pure rules for the Aura of Protection.

 [AuraSource](DndMcpAICsharpFun.Features.Dice.AuraSource.md)

A paladin whose Aura of Protection covers a hero: the paladin's name and Charisma modifier. A null
<code class="paramref">ChaMod</code> means the paladin's sheet could not be read.

 [AuraState](DndMcpAICsharpFun.Features.Dice.AuraState.md)

A hero's aura state on the table: standing in a paladin's aura, and (for a paladin) the aura switched on.

 [BuffRoll](DndMcpAICsharpFun.Features.Dice.BuffRoll.md)

One buff's die as rolled: the buff and its face.

 [CryptoRandomSource](DndMcpAICsharpFun.Features.Dice.CryptoRandomSource.md)

 [DicePool](DndMcpAICsharpFun.Features.Dice.DicePool.md)

Several die sizes rolled together (1d20 + 2d6 + 1d8), plus a bonus. Built only through `TryCreate`,
so a pool that exists has passed every check and cannot change afterwards.

 [DiceRoller](DndMcpAICsharpFun.Features.Dice.DiceRoller.md)

 [ItemBonus](DndMcpAICsharpFun.Features.Dice.ItemBonus.md)

A magic item of the hero's that adds to rolls: <code class="paramref">Save</code> to every saving throw (Cloak of Protection: 1),
<code class="paramref">Check</code> to every ability check, skills included (Luckstone: 1 and 1).

 [PoolResult](DndMcpAICsharpFun.Features.Dice.PoolResult.md)

A pool roll: every die rolled (d20 first, then sizes ascending) and the total of the kept ones plus the bonus.

 [RollBonus](DndMcpAICsharpFun.Features.Dice.RollBonus.md)

A bonus with the parts it is made of; <code class="paramref">Value</code> null means "bonus unknown".

 [RollBonuses](DndMcpAICsharpFun.Features.Dice.RollBonuses.md)

Works out the bonus a hero adds to a roll from the sheet. Pure: no I/O.

 [RollBuffs](DndMcpAICsharpFun.Features.Dice.RollBuffs.md)

Which rolls a buff touches, its die and its names. Pure.

 [RollOutcome](DndMcpAICsharpFun.Features.Dice.RollOutcome.md)

 [RollPreview](DndMcpAICsharpFun.Features.Dice.RollPreview.md)

What a roll would be, without rolling it: the hero's bonus (null = unknown; exhaustion's penalty is not in
it), the mode, what the conditions, exhaustion and a heavy load do, and the rules the app cannot apply itself.

 [RollPurpose](DndMcpAICsharpFun.Features.Dice.RollPurpose.md)

What a roll is for. <code class="paramref">Name</code> is the skill, ability, weapon or DM text.

 [RollRequest](DndMcpAICsharpFun.Features.Dice.RollRequest.md)

What a page asks for. It holds no faces and no total: only the server rolls.

 [RollResult](DndMcpAICsharpFun.Features.Dice.RollResult.md)

 [RollService](DndMcpAICsharpFun.Features.Dice.RollService.md)

The only way pages reach the table's rolls, and so the only place that decides who may roll: every call asks
`CampaignAccess` first (no cache). The log writes the actor makes skip the database's role checks, so this
class is their guard: a user without a rolling role, an archived campaign, a hero that is not the caller's own in this
campaign, or a reroll by someone who is no longer a Player all end here, before any actor is asked. Never logs a
purpose, a name or a face.

 [RolledDie](DndMcpAICsharpFun.Features.Dice.RolledDie.md)

One die of a pool roll. <code>Kept</code> is false for the d20 that advantage or disadvantage dropped.

 [SimulatedHero](DndMcpAICsharpFun.Features.Dice.SimulatedHero.md)

What the Simulate tab rolls with in place of the hero's own conditions and exhaustion.

 [TableRolls](DndMcpAICsharpFun.Features.Dice.TableRolls.md)

The table's rolls as the reader may see them; <code class="paramref">RerollAllowedFor</code> holds the entries with an unused allowance.

 [UnsavedRollOutcome](DndMcpAICsharpFun.Features.Dice.UnsavedRollOutcome.md)

A roll made off the table: kept nowhere, so it has no id.

 [WeaponInfo](DndMcpAICsharpFun.Features.Dice.WeaponInfo.md)

<code class="paramref">Ranged</code> means a ranged weapon (bows, crossbows, slings, darts…), not a thrown melee
weapon: a Handaxe or Javelin is Ranged = false and uses Strength. <code class="paramref">MagicBonus</code> is the +1 to +3 of a
magic variant, whose <code class="paramref">Name</code> then reads "Longsword +1".

 [WeaponLookup](DndMcpAICsharpFun.Features.Dice.WeaponLookup.md)

Finds the weapon data (category, damage dice, finesse, ranged) of the weapons in a hero's equipment, in the
entity store. An equipment text matches every weapon name it contains as whole words, ignoring case, singular or
plural, the longest name first ("Light crossbow and 20 bolts" is a Light Crossbow); both orders of "Crossbow, light"
match, and a magic bonus beside the name ("Longsword +1", "+1 Longsword") gives a magic variant. The edition's weapon
list is cached for an hour; an empty list only briefly.

 [WeaponProficiency](DndMcpAICsharpFun.Features.Dice.WeaponProficiency.md)

Reads the weapon proficiency strings a sheet stores ("Simple weapons", "Rapiers", "Martial weapons that
have the light property"…) against one weapon.

### Structs

 [DiceExpression](DndMcpAICsharpFun.Features.Dice.DiceExpression.md)

### Interfaces

 [IRandomSource](DndMcpAICsharpFun.Features.Dice.IRandomSource.md)

### Enums

 [Ability](DndMcpAICsharpFun.Features.Dice.Ability.md)

 [DicePoolError](DndMcpAICsharpFun.Features.Dice.DicePoolError.md)

 [ProficiencyMatch](DndMcpAICsharpFun.Features.Dice.ProficiencyMatch.md)

 [RollBuff](DndMcpAICsharpFun.Features.Dice.RollBuff.md)

A spell effect whose die the roller ticks at roll time; the server rolls the die in the same roll.

 [RollMode](DndMcpAICsharpFun.Features.Dice.RollMode.md)

 [RollPurposeKind](DndMcpAICsharpFun.Features.Dice.RollPurposeKind.md)

<code>DeathSave</code> is a saving throw without an ability; only `RollDeathSaveAsync` makes one.

 [RollRefusal](DndMcpAICsharpFun.Features.Dice.RollRefusal.md)

<code>NotCounted</code>: a death save was rolled and logged, but the fight did not take it. <code>SaveLost</code>: the
fight took the turn's death save, but the roll did not come through.

