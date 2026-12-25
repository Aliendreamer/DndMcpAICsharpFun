# <a id="DndMcpAICsharpFun_Features_Combat_Live_SetConditionRounds"></a> Class SetConditionRounds

Namespace: [DndMcpAICsharpFun.Features.Combat.Live](DndMcpAICsharpFun.Features.Combat.Live.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed record SetConditionRounds : FightCommand, IEquatable<FightCommand>, IEquatable<SetConditionRounds>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[FightCommand](DndMcpAICsharpFun.Features.Combat.Live.FightCommand.md) ← 
[SetConditionRounds](DndMcpAICsharpFun.Features.Combat.Live.SetConditionRounds.md)

#### Implements

[IEquatable<FightCommand\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1), 
[IEquatable<SetConditionRounds\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Combat_Live_SetConditionRounds__ctor_System_Int64_DndMcpAICsharpFun_Features_Combat_Condition_System_Nullable_System_Int32__"></a> SetConditionRounds\(long, Condition, int?\)

```csharp
public SetConditionRounds(long FighterId, Condition Condition, int? Rounds)
```

#### Parameters

`FighterId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`Condition` [Condition](DndMcpAICsharpFun.Features.Combat.Condition.md)

`Rounds` [int](https://learn.microsoft.com/dotnet/api/system.int32)?

## Properties

### <a id="DndMcpAICsharpFun_Features_Combat_Live_SetConditionRounds_Condition"></a> Condition

```csharp
public Condition Condition { get; init; }
```

#### Property Value

 [Condition](DndMcpAICsharpFun.Features.Combat.Condition.md)

### <a id="DndMcpAICsharpFun_Features_Combat_Live_SetConditionRounds_FighterId"></a> FighterId

```csharp
public long FighterId { get; init; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="DndMcpAICsharpFun_Features_Combat_Live_SetConditionRounds_Rounds"></a> Rounds

```csharp
public int? Rounds { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)?

