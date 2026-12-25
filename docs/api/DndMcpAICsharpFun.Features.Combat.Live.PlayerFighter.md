# <a id="DndMcpAICsharpFun_Features_Combat_Live_PlayerFighter"></a> Class PlayerFighter

Namespace: [DndMcpAICsharpFun.Features.Combat.Live](DndMcpAICsharpFun.Features.Combat.Live.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed record PlayerFighter : IEquatable<PlayerFighter>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[PlayerFighter](DndMcpAICsharpFun.Features.Combat.Live.PlayerFighter.md)

#### Implements

[IEquatable<PlayerFighter\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Combat_Live_PlayerFighter__ctor_System_Int64_System_String_System_Boolean_System_Boolean_System_Boolean_System_Nullable_System_Int32__System_Nullable_System_Int32__System_Nullable_System_Int32__System_Nullable_System_Int32__System_Nullable_DndMcpAICsharpFun_Features_Combat_Live_HealthState__System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Combat_ConditionTimer__System_Boolean_System_Boolean_System_Boolean_System_String_System_Int32_System_Int32_System_Nullable_System_Int32__System_Nullable_System_Int32__System_Boolean_"></a> PlayerFighter\(long, string, bool, bool, bool, int?, int?, int?, int?, HealthState?, IReadOnlyList<ConditionTimer\>, bool, bool, bool, string?, int, int, int?, int?, bool\)

```csharp
public PlayerFighter(long Id, string Name, bool IsMine, bool IsPlayer, bool IsCurrent, int? Initiative, int? CurrentHp, int? MaxHp, int? Ac, HealthState? State, IReadOnlyList<ConditionTimer> Conditions, bool CanSetInitiative, bool CanChangeHp, bool CanEndTurn, string? Concentration = null, int TempHp = 0, int Exhaustion = 0, int? DeathSuccesses = null, int? DeathFailures = null, bool CanRollDeathSave = false)
```

#### Parameters

`Id` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`Name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`IsMine` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`IsPlayer` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`IsCurrent` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`Initiative` [int](https://learn.microsoft.com/dotnet/api/system.int32)?

`CurrentHp` [int](https://learn.microsoft.com/dotnet/api/system.int32)?

`MaxHp` [int](https://learn.microsoft.com/dotnet/api/system.int32)?

`Ac` [int](https://learn.microsoft.com/dotnet/api/system.int32)?

`State` [HealthState](DndMcpAICsharpFun.Features.Combat.Live.HealthState.md)?

`Conditions` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[ConditionTimer](DndMcpAICsharpFun.Features.Combat.ConditionTimer.md)\>

`CanSetInitiative` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`CanChangeHp` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`CanEndTurn` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`Concentration` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`TempHp` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Exhaustion` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`DeathSuccesses` [int](https://learn.microsoft.com/dotnet/api/system.int32)?

`DeathFailures` [int](https://learn.microsoft.com/dotnet/api/system.int32)?

`CanRollDeathSave` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

## Properties

### <a id="DndMcpAICsharpFun_Features_Combat_Live_PlayerFighter_Ac"></a> Ac

```csharp
public int? Ac { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)?

### <a id="DndMcpAICsharpFun_Features_Combat_Live_PlayerFighter_CanChangeHp"></a> CanChangeHp

```csharp
public bool CanChangeHp { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Combat_Live_PlayerFighter_CanEndTurn"></a> CanEndTurn

```csharp
public bool CanEndTurn { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Combat_Live_PlayerFighter_CanRollDeathSave"></a> CanRollDeathSave

```csharp
public bool CanRollDeathSave { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Combat_Live_PlayerFighter_CanSetInitiative"></a> CanSetInitiative

```csharp
public bool CanSetInitiative { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Combat_Live_PlayerFighter_Concentration"></a> Concentration

```csharp
public string? Concentration { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_Combat_Live_PlayerFighter_Conditions"></a> Conditions

```csharp
public IReadOnlyList<ConditionTimer> Conditions { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[ConditionTimer](DndMcpAICsharpFun.Features.Combat.ConditionTimer.md)\>

### <a id="DndMcpAICsharpFun_Features_Combat_Live_PlayerFighter_CurrentHp"></a> CurrentHp

```csharp
public int? CurrentHp { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)?

### <a id="DndMcpAICsharpFun_Features_Combat_Live_PlayerFighter_DeathFailures"></a> DeathFailures

```csharp
public int? DeathFailures { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)?

### <a id="DndMcpAICsharpFun_Features_Combat_Live_PlayerFighter_DeathSuccesses"></a> DeathSuccesses

```csharp
public int? DeathSuccesses { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)?

### <a id="DndMcpAICsharpFun_Features_Combat_Live_PlayerFighter_Exhaustion"></a> Exhaustion

```csharp
public int Exhaustion { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Combat_Live_PlayerFighter_Id"></a> Id

```csharp
public long Id { get; init; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="DndMcpAICsharpFun_Features_Combat_Live_PlayerFighter_Initiative"></a> Initiative

```csharp
public int? Initiative { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)?

### <a id="DndMcpAICsharpFun_Features_Combat_Live_PlayerFighter_IsCurrent"></a> IsCurrent

```csharp
public bool IsCurrent { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Combat_Live_PlayerFighter_IsMine"></a> IsMine

```csharp
public bool IsMine { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Combat_Live_PlayerFighter_IsPlayer"></a> IsPlayer

```csharp
public bool IsPlayer { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Combat_Live_PlayerFighter_MaxHp"></a> MaxHp

```csharp
public int? MaxHp { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)?

### <a id="DndMcpAICsharpFun_Features_Combat_Live_PlayerFighter_Name"></a> Name

```csharp
public string Name { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Combat_Live_PlayerFighter_State"></a> State

```csharp
public HealthState? State { get; init; }
```

#### Property Value

 [HealthState](DndMcpAICsharpFun.Features.Combat.Live.HealthState.md)?

### <a id="DndMcpAICsharpFun_Features_Combat_Live_PlayerFighter_TempHp"></a> TempHp

```csharp
public int TempHp { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

