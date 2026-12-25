# <a id="DndMcpAICsharpFun_Features_Combat_Live_Fighter"></a> Class Fighter

Namespace: [DndMcpAICsharpFun.Features.Combat.Live](DndMcpAICsharpFun.Features.Combat.Live.md)  
Assembly: DndMcpAICsharpFun.dll  

One participant of the running fight, as the fight holds it (the real values, before any masking for players).

```csharp
public sealed record Fighter : IEquatable<Fighter>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[Fighter](DndMcpAICsharpFun.Features.Combat.Live.Fighter.md)

#### Implements

[IEquatable<Fighter\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Combat_Live_Fighter__ctor_System_Int64_System_Nullable_System_Int64__System_Nullable_System_Int64__System_String_System_String_System_Boolean_System_Boolean_System_Nullable_System_Int32__System_Int32_System_Int32_System_Int32_System_Nullable_System_Int32__System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Combat_ConditionTimer__System_Int32_System_String_System_Int32_System_Nullable_System_Int32__System_Int32_System_Int32_System_Nullable_System_Int32__System_Boolean_"></a> Fighter\(long, long?, long?, string, string?, bool, bool, int?, int, int, int, int?, IReadOnlyList<ConditionTimer\>, int, string?, int, int?, int, int, int?, bool\)

One participant of the running fight, as the fight holds it (the real values, before any masking for players).

```csharp
public Fighter(long Id, long? HeroId, long? HeroOwnerId, string Name, string? PlayerName, bool Hidden, bool IsPlayer, int? InitiativeRoll, int InitiativeModifier, int MaxHp, int CurrentHp, int? Ac, IReadOnlyList<ConditionTimer> Conditions, int AddedOrder, string? Concentration = null, int TempHp = 0, int? HeroMaxHp = null, int DeathSuccesses = 0, int DeathFailures = 0, int? DeathSaveRound = null, bool DeathSavePending = false)
```

#### Parameters

`Id` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`HeroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)?

`HeroOwnerId` [long](https://learn.microsoft.com/dotnet/api/system.int64)?

`Name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`PlayerName` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`Hidden` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`IsPlayer` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`InitiativeRoll` [int](https://learn.microsoft.com/dotnet/api/system.int32)?

`InitiativeModifier` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`MaxHp` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`CurrentHp` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Ac` [int](https://learn.microsoft.com/dotnet/api/system.int32)?

`Conditions` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[ConditionTimer](DndMcpAICsharpFun.Features.Combat.ConditionTimer.md)\>

`AddedOrder` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Concentration` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`TempHp` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`HeroMaxHp` [int](https://learn.microsoft.com/dotnet/api/system.int32)?

`DeathSuccesses` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`DeathFailures` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`DeathSaveRound` [int](https://learn.microsoft.com/dotnet/api/system.int32)?

`DeathSavePending` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

## Properties

### <a id="DndMcpAICsharpFun_Features_Combat_Live_Fighter_Ac"></a> Ac

```csharp
public int? Ac { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)?

### <a id="DndMcpAICsharpFun_Features_Combat_Live_Fighter_AddedOrder"></a> AddedOrder

```csharp
public int AddedOrder { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Combat_Live_Fighter_Concentration"></a> Concentration

```csharp
public string? Concentration { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_Combat_Live_Fighter_Conditions"></a> Conditions

```csharp
public IReadOnlyList<ConditionTimer> Conditions { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[ConditionTimer](DndMcpAICsharpFun.Features.Combat.ConditionTimer.md)\>

### <a id="DndMcpAICsharpFun_Features_Combat_Live_Fighter_CurrentHp"></a> CurrentHp

```csharp
public int CurrentHp { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Combat_Live_Fighter_DeathFailures"></a> DeathFailures

```csharp
public int DeathFailures { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Combat_Live_Fighter_DeathSavePending"></a> DeathSavePending

```csharp
public bool DeathSavePending { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Combat_Live_Fighter_DeathSaveRound"></a> DeathSaveRound

```csharp
public int? DeathSaveRound { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)?

### <a id="DndMcpAICsharpFun_Features_Combat_Live_Fighter_DeathSuccesses"></a> DeathSuccesses

```csharp
public int DeathSuccesses { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Combat_Live_Fighter_HeroId"></a> HeroId

```csharp
public long? HeroId { get; init; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)?

### <a id="DndMcpAICsharpFun_Features_Combat_Live_Fighter_HeroMaxHp"></a> HeroMaxHp

```csharp
public int? HeroMaxHp { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)?

### <a id="DndMcpAICsharpFun_Features_Combat_Live_Fighter_HeroOwnerId"></a> HeroOwnerId

```csharp
public long? HeroOwnerId { get; init; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)?

### <a id="DndMcpAICsharpFun_Features_Combat_Live_Fighter_Hidden"></a> Hidden

```csharp
public bool Hidden { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Combat_Live_Fighter_Id"></a> Id

```csharp
public long Id { get; init; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="DndMcpAICsharpFun_Features_Combat_Live_Fighter_InitiativeModifier"></a> InitiativeModifier

```csharp
public int InitiativeModifier { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Combat_Live_Fighter_InitiativeRoll"></a> InitiativeRoll

```csharp
public int? InitiativeRoll { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)?

### <a id="DndMcpAICsharpFun_Features_Combat_Live_Fighter_IsPlayer"></a> IsPlayer

```csharp
public bool IsPlayer { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Combat_Live_Fighter_MaxHp"></a> MaxHp

```csharp
public int MaxHp { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Combat_Live_Fighter_Name"></a> Name

```csharp
public string Name { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Combat_Live_Fighter_PlayerName"></a> PlayerName

```csharp
public string? PlayerName { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_Combat_Live_Fighter_TempHp"></a> TempHp

```csharp
public int TempHp { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

