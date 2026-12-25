# <a id="DndMcpAICsharpFun_Features_Campaigns_Rests"></a> Namespace DndMcpAICsharpFun.Features.Campaigns.Rests

### Classes

 [CounterBack](DndMcpAICsharpFun.Features.Campaigns.Rests.CounterBack.md)

Uses a rest gives back to one counter.

 [ExtraDieChoice](DndMcpAICsharpFun.Features.Campaigns.Rests.ExtraDieChoice.md)

A die another feature of the party adds to a short rest.

 [HeroRestRead](DndMcpAICsharpFun.Features.Campaigns.Rests.HeroRestRead.md)

What a hero's rest buttons and dialogs show. `StateStamp` is handed back to a long rest.

 [LongRestOptions](DndMcpAICsharpFun.Features.Campaigns.Rests.LongRestOptions.md)

What the player decides about a long rest. `HitDice` (size to number) replaces the largest
first; `AteAndDrank` counts in 2014 only.

 [PartyRestRead](DndMcpAICsharpFun.Features.Campaigns.Rests.PartyRestRead.md)

One hero as the party card lists it.

 [PartyRestResult](DndMcpAICsharpFun.Features.Campaigns.Rests.PartyRestResult.md)

Who of a party call rested (or has the rest open), and who did not and why.

 [PointChoice](DndMcpAICsharpFun.Features.Campaigns.Rests.PointChoice.md)

`Back` uses of the counter `Of` that can be taken.

 [RestGains](DndMcpAICsharpFun.Features.Campaigns.Rests.RestGains.md)

What a rest gives. `Slots` holds, per level, the slots given back (as
`Left`) of the total; `HitDice` the dice given back per size;
`ExtraHp` the hit points of the extra die, not part of `Hp`.

 [RestLine](DndMcpAICsharpFun.Features.Campaigns.Rests.RestLine.md)

What one hero got back, as counts.

 [RestLog](DndMcpAICsharpFun.Features.Campaigns.Rests.RestLog.md)

Reading, writing and the words of a rest's log entry.

 [RestLogHero](DndMcpAICsharpFun.Features.Campaigns.Rests.RestLogHero.md)

A hero of a rest's log entry; `Gains` is null until it finishes, and stays so when cancelled.

 [RestLogPayload](DndMcpAICsharpFun.Features.Campaigns.Rests.RestLogPayload.md)

The payload of a <code>Rest</code> log entry. The database's <code>app_rest_log_add</code> knows its property names.

 [RestOutcome](DndMcpAICsharpFun.Features.Campaigns.Rests.RestOutcome.md)

A refused rest has the state as it was and gains nothing.

 [RestRepository](DndMcpAICsharpFun.Features.Campaigns.Rests.RestRepository.md)

Short and long rests, for one hero or the party. Row-level security decides who may; each call is one transaction
that holds the heroes' state rows, so a second press, another rest or joining a fight waits and then sees the outcome.
A campaign's finished rest is written to its log in the same transaction. A look-only session throws
<code>LookOnlyException</code>.

 [RestResult](DndMcpAICsharpFun.Features.Campaigns.Rests.RestResult.md)

The outcome of one hero's rest step. `Now` is null only when the change is not allowed.

 [RestRules](DndMcpAICsharpFun.Features.Campaigns.Rests.RestRules.md)

The rules of short and long rests, pure. The page's preview and the rest itself are the same call.

 [ShortRestOptions](DndMcpAICsharpFun.Features.Campaigns.Rests.ShortRestOptions.md)

What the player decides at the end of a short rest. `Slots` is, per key of a recovery counter,
slot level to number; `Points` the keys of the counters that give points to another.

 [SlotChoice](DndMcpAICsharpFun.Features.Campaigns.Rests.SlotChoice.md)

Slots that can be chosen: together at most `Levels` levels, none above `UpTo`.

### Enums

 [RestKind](DndMcpAICsharpFun.Features.Campaigns.Rests.RestKind.md)

 [RestRefusal](DndMcpAICsharpFun.Features.Campaigns.Rests.RestRefusal.md)

