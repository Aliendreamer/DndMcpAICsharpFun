# <a id="DndMcpAICsharpFun_Features_Encounters_Treasure"></a> Namespace DndMcpAICsharpFun.Features.Encounters.Treasure

### Classes

 [EncounterReward](DndMcpAICsharpFun.Features.Encounters.Treasure.EncounterReward.md)

An encounter's reward.

 [HeroShare](DndMcpAICsharpFun.Features.Encounters.Treasure.HeroShare.md)

What one hero gets: coins, and items by their position in the reward's items.

 [ItemNames](DndMcpAICsharpFun.Features.Encounters.Treasure.ItemNames.md)

What the items of an edition are called, which `Item` reads: the names "Give magic item" offers,
the kinds a +N goes on, the armours and the names the treasure tables print. All are compared without case.

 [OpenItem](DndMcpAICsharpFun.Features.Encounters.Treasure.OpenItem.md)

An item the books leave open, such as "+1 Weapon": the DM picks which one of <code class="paramref">Kind</code>.

 [RewardGiftRepository](DndMcpAICsharpFun.Features.Encounters.Treasure.RewardGiftRepository.md)

Gives a campaign encounter's reward to the party: in one transaction it is marked given, the coins and items arrive and
the log tells it, or nothing happens. The database lets only the Owner and Co-DMs of a live campaign do it. A look-only
session throws <code>LookOnlyException</code>.

 [RewardGiveResult](DndMcpAICsharpFun.Features.Encounters.Treasure.RewardGiveResult.md)

 [RewardHero](DndMcpAICsharpFun.Features.Encounters.Treasure.RewardHero.md)

A hero a reward can go to.

 [RewardItem](DndMcpAICsharpFun.Features.Encounters.Treasure.RewardItem.md)

 [RewardJson](DndMcpAICsharpFun.Features.Encounters.Treasure.RewardJson.md)

A reward as its jsonb column holds it. JSON that can't be read becomes `Unreadable`, and that
is written as something that can't be read either, so it never turns into "No reward". Nothing is logged: a reward is
the DM's secret.

 [RewardLog](DndMcpAICsharpFun.Features.Encounters.Treasure.RewardLog.md)

A given reward in words. Pure.

 [RewardLogHero](DndMcpAICsharpFun.Features.Encounters.Treasure.RewardLogHero.md)

What one hero got in coins.

 [RewardLogPayload](DndMcpAICsharpFun.Features.Encounters.Treasure.RewardLogPayload.md)

What a given reward leaves in the campaign's log; each item handed out is a gift entry of its own.

 [RewardOffer](DndMcpAICsharpFun.Features.Encounters.Treasure.RewardOffer.md)

A reward that waits to be given.

 [RewardRefusalText](DndMcpAICsharpFun.Features.Encounters.Treasure.RewardRefusalText.md)

The refusals in words.

 [RewardRoll](DndMcpAICsharpFun.Features.Encounters.Treasure.RewardRoll.md)

A rolled reward, or what the books lack to roll it.

 [RewardValuable](DndMcpAICsharpFun.Features.Encounters.Treasure.RewardValuable.md)

Gemstones or art objects of one name, each worth <code class="paramref">Worth</code> gold pieces.

 [TreasureBook](DndMcpAICsharpFun.Features.Encounters.Treasure.TreasureBook.md)

Every treasure table of the books on file.

 [TreasureRules](DndMcpAICsharpFun.Features.Encounters.Treasure.TreasureRules.md)

Rolls, splits and checks an encounter's reward. Pure.

 [TreasureSource](DndMcpAICsharpFun.Features.Encounters.Treasure.TreasureSource.md)

The projected tables. Kept in the "levelup" cache, which a book change and a projection empty.

### Interfaces

 [ITreasureSource](DndMcpAICsharpFun.Features.Encounters.Treasure.ITreasureSource.md)

### Enums

 [RewardAnswer](DndMcpAICsharpFun.Features.Encounters.Treasure.RewardAnswer.md)

How the database's reward functions answer.

 [RewardKind](DndMcpAICsharpFun.Features.Encounters.Treasure.RewardKind.md)

What an encounter gives: nothing, what each monster carries, or a hoard.

 [RewardRefusal](DndMcpAICsharpFun.Features.Encounters.Treasure.RewardRefusal.md)

Why a reward was not given.

