# <a id="DndMcpAICsharpFun_Features_Campaigns_State"></a> Namespace DndMcpAICsharpFun.Features.Campaigns.State

### Classes

 [HeroStep.AddCoins](DndMcpAICsharpFun.Features.Campaigns.State.HeroStep.AddCoins.md)

 [HeroStep.AddOwnCounter](DndMcpAICsharpFun.Features.Campaigns.State.HeroStep.AddOwnCounter.md)

 [CarriedLoad](DndMcpAICsharpFun.Features.Campaigns.State.CarriedLoad.md)

What a hero carries: the known weight, the limit, the items without a known weight and how heavy that is.
`Variant` says that the 2014 variant Encumbrance counted.

 [CarryingRules](DndMcpAICsharpFun.Features.Campaigns.State.CarryingRules.md)

The carrying rules of both editions, pure: at most Strength times 15 pounds, above that a speed of at most 5 feet, and
with the 2014 variant slower from Strength times 5 and hindered from Strength times 10. A trait that counts as one
size larger doubles all of them. An item without a known weight is named and never counted.

 [HeroStep.ChangeOwnCounter](DndMcpAICsharpFun.Features.Campaigns.State.HeroStep.ChangeOwnCounter.md)

 [ConditionRules](DndMcpAICsharpFun.Features.Campaigns.State.ConditionRules.md)

What conditions do, from their text in both editions. Worked out when asked, never stored. Exhaustion is
`ExhaustionRules`'. What depends on something the app does not know is a reminder and changes nothing.

<p>Every method takes the marked conditions and adds the included ones itself; a set already widened by
`With` gives the same effects. Only the marked set lets `ForRoll` name the condition a
player sees (Unconscious, not the Prone that it brings).</p>

 [ConditionsOnRoll](DndMcpAICsharpFun.Features.Campaigns.State.ConditionsOnRoll.md)

The conditions that change a roll, by name. Advantage and disadvantage together cancel; any entry in
<code class="paramref">Fails</code> means the save fails without dice.

 [HeroStep.Damage](DndMcpAICsharpFun.Features.Campaigns.State.HeroStep.Damage.md)

 [ExhaustionOnRoll](DndMcpAICsharpFun.Features.Campaigns.State.ExhaustionOnRoll.md)

What exhaustion does to a d20 roll: 2014 gives <code class="paramref">Disadvantage</code>, 2024 takes
<code class="paramref">Penalty</code> (a positive number) off the total.

 [ExhaustionRules](DndMcpAICsharpFun.Features.Campaigns.State.ExhaustionRules.md)

What a level of exhaustion does, from the condition's text in both editions. Worked out when asked, never stored:
the sheet keeps its own values. Level 6 is death, which is the DM's to play.

 [FeatureUseRules](DndMcpAICsharpFun.Features.Campaigns.State.FeatureUseRules.md)

The rules of a hero's counters, pure: which entries of the book list hold for a sheet, how many uses each gives, and
what a step does. Maximums are worked out from the sheet each time; a stored number above one counts as the maximum.

 [HeroStep.GainTempHp](DndMcpAICsharpFun.Features.Campaigns.State.HeroStep.GainTempHp.md)

 [HeroStep.Heal](DndMcpAICsharpFun.Features.Campaigns.State.HeroStep.Heal.md)

 [HeroBooks](DndMcpAICsharpFun.Features.Campaigns.State.HeroBooks.md)

What the books say about one hero's limits, asked before its row is locked.

 [HeroCounter](DndMcpAICsharpFun.Features.Campaigns.State.HeroCounter.md)

A counter as the page shows it. `Max` null is unlimited. The key of an own counter is its id.
`WaitRests` long rests or `WaitDays` days keep it empty; `CanWait` says that the
book gives a special use that starts such a wait.

 [HeroExhaustionReader](DndMcpAICsharpFun.Features.Campaigns.State.HeroExhaustionReader.md)

 [HeroFeatures](DndMcpAICsharpFun.Features.Campaigns.State.HeroFeatures.md)

`WithoutCount` names the limited features whose number the books do not give.

 [HeroNow](DndMcpAICsharpFun.Features.Campaigns.State.HeroNow.md)

A hero as it is now: the sheet's limits with what the state says is used.

 [HeroNowRead](DndMcpAICsharpFun.Features.Campaigns.State.HeroNowRead.md)

A hero's state as read; `CampaignId` is null for a practice hero. In a fight the stored hit points are those
from before it; `HpFromFight` says that the ones here are the fight's own, and
`FightMaxHalved` that exhaustion halved the fight's maximum.

 [HeroStateRepository](DndMcpAICsharpFun.Features.Campaigns.State.HeroStateRepository.md)

Reads and changes a hero's state. Row-level security decides who may do either; a step holds the hero's row while the
rule checks the limit, so two presses at once both count and neither overwrites the other.

 [HeroStateRules](DndMcpAICsharpFun.Features.Campaigns.State.HeroStateRules.md)

The rules of a hero's state, pure. Maximums come from the sheet and are never stored; a stored value above its
maximum counts as the maximum.

 [HeroStep](DndMcpAICsharpFun.Features.Campaigns.State.HeroStep.md)

One change of a hero's state, such as "spend one level 3 slot". Closed: a new one does not build until
`HeroStateRules` takes it.

 [HeroStepResult](DndMcpAICsharpFun.Features.Campaigns.State.HeroStepResult.md)

The outcome of a step. `Now` is null only when the change is not allowed.

 [HitDiceLeft](DndMcpAICsharpFun.Features.Campaigns.State.HitDiceLeft.md)

Hit Dice of one size: how many are left of how many.

 [HeroStep.LowerExhaustion](DndMcpAICsharpFun.Features.Campaigns.State.HeroStep.LowerExhaustion.md)

 [HeroStep.RaiseExhaustion](DndMcpAICsharpFun.Features.Campaigns.State.HeroStep.RaiseExhaustion.md)

 [HeroStep.RemoveOwnCounter](DndMcpAICsharpFun.Features.Campaigns.State.HeroStep.RemoveOwnCounter.md)

 [HeroStep.RestoreHitDie](DndMcpAICsharpFun.Features.Campaigns.State.HeroStep.RestoreHitDie.md)

 [HeroStep.RestorePactSlot](DndMcpAICsharpFun.Features.Campaigns.State.HeroStep.RestorePactSlot.md)

 [HeroStep.RestoreSlot](DndMcpAICsharpFun.Features.Campaigns.State.HeroStep.RestoreSlot.md)

 [HeroStep.RestoreUse](DndMcpAICsharpFun.Features.Campaigns.State.HeroStep.RestoreUse.md)

 [HeroStep.SetCondition](DndMcpAICsharpFun.Features.Campaigns.State.HeroStep.SetCondition.md)

One condition on or off; only the campaign's Owner and Co-DMs may (the database refuses anyone else).
Exhaustion is not one of them.

 [HeroStep.SetExhaustion](DndMcpAICsharpFun.Features.Campaigns.State.HeroStep.SetExhaustion.md)

A level from 0 to 6, picked directly.

 [SlotsLeft](DndMcpAICsharpFun.Features.Campaigns.State.SlotsLeft.md)

Slots of one level (1 to 9): how many are left of how many.

 [HeroStep.SpendHitDie](DndMcpAICsharpFun.Features.Campaigns.State.HeroStep.SpendHitDie.md)

 [HeroStep.SpendPactSlot](DndMcpAICsharpFun.Features.Campaigns.State.HeroStep.SpendPactSlot.md)

 [HeroStep.SpendSlot](DndMcpAICsharpFun.Features.Campaigns.State.HeroStep.SpendSlot.md)

 [HeroStep.SpendUse](DndMcpAICsharpFun.Features.Campaigns.State.HeroStep.SpendUse.md)

<code class="paramref">Key</code> is a counter's key; of an own counter its id.

 [HeroStep.StartWait](DndMcpAICsharpFun.Features.Campaigns.State.HeroStep.StartWait.md)

The special use that empties the counter for a while. <code class="paramref">Rests</code> is what the server rolled
for a wait in long rests; what a caller puts there is replaced.

 [HeroStep.TakeCoins](DndMcpAICsharpFun.Features.Campaigns.State.HeroStep.TakeCoins.md)

### Interfaces

 [IHeroExhaustion](DndMcpAICsharpFun.Features.Campaigns.State.IHeroExhaustion.md)

The heroes' exhaustion for the fight panels. The level lives on the hero's state alone, never in the fight.

### Enums

 [LoadBand](DndMcpAICsharpFun.Features.Campaigns.State.LoadBand.md)

 [StepRefusal](DndMcpAICsharpFun.Features.Campaigns.State.StepRefusal.md)

Why a step was not taken; `None` when it was.

