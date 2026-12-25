# <a id="DndMcpAICsharpFun_Features_Encounters_FightSimulator"></a> Class FightSimulator

Namespace: [DndMcpAICsharpFun.Features.Encounters](DndMcpAICsharpFun.Features.Encounters.md)  
Assembly: DndMcpAICsharpFun.dll  

Plays ONE fight round by round with real dice from an `IRandomSource` (a fixed source in tests). Nothing is
saved or logged; no fight actor is involved. Same per-attacker numbers as `FightEstimate`:
initiative is d20 + the modifier (a hero's Dexterity modifier from the sheet, else 0; a monster's from its data), then each
combatant in order makes its attacks: d20 (+1d4 for a Blessed hero) against the target's AC; a natural 1 misses and a natural 20
hits and doubles the damage dice. Damage is rolled from the dice text when it is known, else the average rounded.
Monsters focus the hero with the lowest current HP, heroes the monster with the lowest current HP (everyone is in reach).
A hero whose weapon attack, HP or AC cannot be read is left out and named in the summary. It stops when a side has no one
standing or after `MaxRounds` rounds.

```csharp
public static class FightSimulator
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[FightSimulator](DndMcpAICsharpFun.Features.Encounters.FightSimulator.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Fields

### <a id="DndMcpAICsharpFun_Features_Encounters_FightSimulator_MaxRounds"></a> MaxRounds

```csharp
public const int MaxRounds = 20
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Methods

### <a id="DndMcpAICsharpFun_Features_Encounters_FightSimulator_Run_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Encounters_PartyEntry__System_Collections_Generic_IReadOnlyList_System_Int32__System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Encounters_EncounterMonster__System_Collections_Generic_IReadOnlyDictionary_System_String_DndMcpAICsharpFun_Features_Encounters_MonsterOffence__DndMcpAICsharpFun_Features_Dice_IRandomSource_"></a> Run\(IReadOnlyList<PartyEntry\>?, IReadOnlyList<int\>, IReadOnlyList<EncounterMonster\>, IReadOnlyDictionary<string, MonsterOffence\>, IRandomSource\)

The simulated fight, or null when there is nothing to play (no monsters or no party).

```csharp
public static FightSimulation? Run(IReadOnlyList<PartyEntry>? entries, IReadOnlyList<int> levels, IReadOnlyList<EncounterMonster> lines, IReadOnlyDictionary<string, MonsterOffence> offences, IRandomSource rng)
```

#### Parameters

`entries` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[PartyEntry](DndMcpAICsharpFun.Features.Encounters.PartyEntry.md)\>?

`levels` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[int](https://learn.microsoft.com/dotnet/api/system.int32)\>

`lines` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[EncounterMonster](DndMcpAICsharpFun.Features.Encounters.EncounterMonster.md)\>

`offences` [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary\-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [MonsterOffence](DndMcpAICsharpFun.Features.Encounters.MonsterOffence.md)\>

`rng` [IRandomSource](DndMcpAICsharpFun.Features.Dice.IRandomSource.md)

#### Returns

 [FightSimulation](DndMcpAICsharpFun.Features.Encounters.FightSimulation.md)?

### <a id="DndMcpAICsharpFun_Features_Encounters_FightSimulator_RunMany_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Encounters_PartyEntry__System_Collections_Generic_IReadOnlyList_System_Int32__System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Encounters_EncounterMonster__System_Collections_Generic_IReadOnlyDictionary_System_String_DndMcpAICsharpFun_Features_Encounters_MonsterOffence__DndMcpAICsharpFun_Features_Dice_IRandomSource_System_Int32_"></a> RunMany\(IReadOnlyList<PartyEntry\>?, IReadOnlyList<int\>, IReadOnlyList<EncounterMonster\>, IReadOnlyDictionary<string, MonsterOffence\>, IRandomSource, int\)

Plays the same encounter <code class="paramref">runs</code> times; null when nothing can be played.

```csharp
public static FightOdds? RunMany(IReadOnlyList<PartyEntry>? entries, IReadOnlyList<int> levels, IReadOnlyList<EncounterMonster> lines, IReadOnlyDictionary<string, MonsterOffence> offences, IRandomSource rng, int runs)
```

#### Parameters

`entries` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[PartyEntry](DndMcpAICsharpFun.Features.Encounters.PartyEntry.md)\>?

`levels` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[int](https://learn.microsoft.com/dotnet/api/system.int32)\>

`lines` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[EncounterMonster](DndMcpAICsharpFun.Features.Encounters.EncounterMonster.md)\>

`offences` [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary\-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [MonsterOffence](DndMcpAICsharpFun.Features.Encounters.MonsterOffence.md)\>

`rng` [IRandomSource](DndMcpAICsharpFun.Features.Dice.IRandomSource.md)

`runs` [int](https://learn.microsoft.com/dotnet/api/system.int32)

#### Returns

 [FightOdds](DndMcpAICsharpFun.Features.Encounters.FightOdds.md)?

