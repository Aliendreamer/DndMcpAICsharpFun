# <a id="DndMcpAICsharpFun_Features_Combat_Live_FightTurn"></a> Class FightTurn

Namespace: [DndMcpAICsharpFun.Features.Combat.Live](DndMcpAICsharpFun.Features.Combat.Live.md)  
Assembly: DndMcpAICsharpFun.dll  

The turn marker after a pass or a removal.

```csharp
public sealed record FightTurn : IEquatable<FightTurn>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[FightTurn](DndMcpAICsharpFun.Features.Combat.Live.FightTurn.md)

#### Implements

[IEquatable<FightTurn\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FightTurn__ctor_System_Int32_System_Nullable_System_Int64__System_Boolean_"></a> FightTurn\(int, long?, bool\)

The turn marker after a pass or a removal.

```csharp
public FightTurn(int Round, long? CurrentTurnId, bool FirstTurnPassed)
```

#### Parameters

`Round` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`CurrentTurnId` [long](https://learn.microsoft.com/dotnet/api/system.int64)?

`FirstTurnPassed` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

## Properties

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FightTurn_CurrentTurnId"></a> CurrentTurnId

```csharp
public long? CurrentTurnId { get; init; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)?

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FightTurn_FirstTurnPassed"></a> FirstTurnPassed

```csharp
public bool FirstTurnPassed { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FightTurn_Round"></a> Round

```csharp
public int Round { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

