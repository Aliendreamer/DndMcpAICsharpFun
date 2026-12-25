# <a id="DndMcpAICsharpFun_Features_Combat_Live_SetDeathSaves"></a> Class SetDeathSaves

Namespace: [DndMcpAICsharpFun.Features.Combat.Live](DndMcpAICsharpFun.Features.Combat.Live.md)  
Assembly: DndMcpAICsharpFun.dll  

The DM corrects a hero's death saves; three successes are stable. A null count stays as the fight holds it.

```csharp
public sealed record SetDeathSaves : FightCommand, IEquatable<FightCommand>, IEquatable<SetDeathSaves>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[FightCommand](DndMcpAICsharpFun.Features.Combat.Live.FightCommand.md) ← 
[SetDeathSaves](DndMcpAICsharpFun.Features.Combat.Live.SetDeathSaves.md)

#### Implements

[IEquatable<FightCommand\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1), 
[IEquatable<SetDeathSaves\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Combat_Live_SetDeathSaves__ctor_System_Int64_System_Nullable_System_Int32__System_Nullable_System_Int32__"></a> SetDeathSaves\(long, int?, int?\)

The DM corrects a hero's death saves; three successes are stable. A null count stays as the fight holds it.

```csharp
public SetDeathSaves(long FighterId, int? Successes, int? Failures)
```

#### Parameters

`FighterId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`Successes` [int](https://learn.microsoft.com/dotnet/api/system.int32)?

`Failures` [int](https://learn.microsoft.com/dotnet/api/system.int32)?

## Properties

### <a id="DndMcpAICsharpFun_Features_Combat_Live_SetDeathSaves_Failures"></a> Failures

```csharp
public int? Failures { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)?

### <a id="DndMcpAICsharpFun_Features_Combat_Live_SetDeathSaves_FighterId"></a> FighterId

```csharp
public long FighterId { get; init; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="DndMcpAICsharpFun_Features_Combat_Live_SetDeathSaves_Successes"></a> Successes

```csharp
public int? Successes { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)?

