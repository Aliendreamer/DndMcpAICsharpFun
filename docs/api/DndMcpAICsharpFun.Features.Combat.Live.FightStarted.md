# <a id="DndMcpAICsharpFun_Features_Combat_Live_FightStarted"></a> Class FightStarted

Namespace: [DndMcpAICsharpFun.Features.Combat.Live](DndMcpAICsharpFun.Features.Combat.Live.md)  
Assembly: DndMcpAICsharpFun.dll  

The first event of a fight's journal: the fight as it was loaded from its rows, the base the later changes build on.

```csharp
public sealed record FightStarted : IEquatable<FightStarted>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[FightStarted](DndMcpAICsharpFun.Features.Combat.Live.FightStarted.md)

#### Implements

[IEquatable<FightStarted\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FightStarted__ctor_DndMcpAICsharpFun_Features_Combat_Live_FightState_"></a> FightStarted\(FightState\)

The first event of a fight's journal: the fight as it was loaded from its rows, the base the later changes build on.

```csharp
public FightStarted(FightState State)
```

#### Parameters

`State` [FightState](DndMcpAICsharpFun.Features.Combat.Live.FightState.md)

## Properties

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FightStarted_State"></a> State

```csharp
public FightState State { get; init; }
```

#### Property Value

 [FightState](DndMcpAICsharpFun.Features.Combat.Live.FightState.md)

