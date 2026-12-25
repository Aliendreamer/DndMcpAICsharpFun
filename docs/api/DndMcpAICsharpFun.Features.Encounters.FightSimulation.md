# <a id="DndMcpAICsharpFun_Features_Encounters_FightSimulation"></a> Class FightSimulation

Namespace: [DndMcpAICsharpFun.Features.Encounters](DndMcpAICsharpFun.Features.Encounters.md)  
Assembly: DndMcpAICsharpFun.dll  

A simulated fight: the rounds, the one-line result, whether the round cap ended it, who won (null: nobody yet, or
nothing could be played) and the heroes that went down.

```csharp
public sealed record FightSimulation : IEquatable<FightSimulation>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[FightSimulation](DndMcpAICsharpFun.Features.Encounters.FightSimulation.md)

#### Implements

[IEquatable<FightSimulation\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Encounters_FightSimulation__ctor_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Encounters_SimulatedRound__System_String_System_Boolean_System_Nullable_System_Boolean__System_Collections_Generic_IReadOnlyList_System_String__System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Encounters_SimulatedInitiative__"></a> FightSimulation\(IReadOnlyList<SimulatedRound\>, string, bool, bool?, IReadOnlyList<string\>?, IReadOnlyList<SimulatedInitiative\>?\)

A simulated fight: the rounds, the one-line result, whether the round cap ended it, who won (null: nobody yet, or
nothing could be played) and the heroes that went down.

```csharp
public FightSimulation(IReadOnlyList<SimulatedRound> Rounds, string Summary, bool Capped, bool? PartyWon = null, IReadOnlyList<string>? HeroesDown = null, IReadOnlyList<SimulatedInitiative>? Initiative = null)
```

#### Parameters

`Rounds` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[SimulatedRound](DndMcpAICsharpFun.Features.Encounters.SimulatedRound.md)\>

`Summary` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Capped` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`PartyWon` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)?

`HeroesDown` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>?

`Initiative` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[SimulatedInitiative](DndMcpAICsharpFun.Features.Encounters.SimulatedInitiative.md)\>?

## Properties

### <a id="DndMcpAICsharpFun_Features_Encounters_FightSimulation_Capped"></a> Capped

```csharp
public bool Capped { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Encounters_FightSimulation_HeroesDown"></a> HeroesDown

```csharp
public IReadOnlyList<string>? HeroesDown { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>?

### <a id="DndMcpAICsharpFun_Features_Encounters_FightSimulation_Initiative"></a> Initiative

```csharp
public IReadOnlyList<SimulatedInitiative>? Initiative { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[SimulatedInitiative](DndMcpAICsharpFun.Features.Encounters.SimulatedInitiative.md)\>?

### <a id="DndMcpAICsharpFun_Features_Encounters_FightSimulation_PartyWon"></a> PartyWon

```csharp
public bool? PartyWon { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)?

### <a id="DndMcpAICsharpFun_Features_Encounters_FightSimulation_Rounds"></a> Rounds

```csharp
public IReadOnlyList<SimulatedRound> Rounds { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[SimulatedRound](DndMcpAICsharpFun.Features.Encounters.SimulatedRound.md)\>

### <a id="DndMcpAICsharpFun_Features_Encounters_FightSimulation_Summary"></a> Summary

```csharp
public string Summary { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

