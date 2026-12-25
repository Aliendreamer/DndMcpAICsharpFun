# <a id="DndMcpAICsharpFun_Features_Combat_Combatant"></a> Class Combatant

Namespace: [DndMcpAICsharpFun.Features.Combat](DndMcpAICsharpFun.Features.Combat.md)  
Assembly: DndMcpAICsharpFun.dll  

One participant in a `Combat`. `HeroId` is set only when the combatant
was drafted from a campaign hero (enabling DM-approved HP write-back). Conditions persist as a
JSON array of `ConditionTimer` objects in `ConditionsJson` (legacy rows
written as a plain array of enum names are still readable); the `Conditions` helper
is not mapped. Storing a scalar JSON string (rather than a value-converted collection) avoids the
EF collection-comparer warning that warnings-as-errors would turn into a build failure.

```csharp
public sealed class Combatant
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[Combatant](DndMcpAICsharpFun.Features.Combat.Combatant.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Properties

### <a id="DndMcpAICsharpFun_Features_Combat_Combatant_Ac"></a> Ac

```csharp
public int? Ac { get; set; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)?

### <a id="DndMcpAICsharpFun_Features_Combat_Combatant_AddedOrder"></a> AddedOrder

```csharp
public int AddedOrder { get; set; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Combat_Combatant_CombatId"></a> CombatId

```csharp
public long CombatId { get; set; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="DndMcpAICsharpFun_Features_Combat_Combatant_Concentration"></a> Concentration

The spell this combatant concentrates on, if any (at most 100 characters).

```csharp
public string? Concentration { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_Combat_Combatant_Conditions"></a> Conditions

```csharp
[NotMapped]
public IReadOnlyList<ConditionTimer> Conditions { get; set; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[ConditionTimer](DndMcpAICsharpFun.Features.Combat.ConditionTimer.md)\>

### <a id="DndMcpAICsharpFun_Features_Combat_Combatant_ConditionsJson"></a> ConditionsJson

```csharp
public string ConditionsJson { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Combat_Combatant_CurrentHp"></a> CurrentHp

```csharp
public int CurrentHp { get; set; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Combat_Combatant_DeathFailures"></a> DeathFailures

```csharp
public int DeathFailures { get; set; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Combat_Combatant_DeathSaveRound"></a> DeathSaveRound

The round in which the last death save was taken; null when none was.

```csharp
public int? DeathSaveRound { get; set; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)?

### <a id="DndMcpAICsharpFun_Features_Combat_Combatant_DeathSuccesses"></a> DeathSuccesses

A hero's death saves at 0 hit points, 0 to 3 each; three successes are stable.

```csharp
public int DeathSuccesses { get; set; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Combat_Combatant_HeroId"></a> HeroId

```csharp
public long? HeroId { get; set; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)?

### <a id="DndMcpAICsharpFun_Features_Combat_Combatant_HeroMaxHp"></a> HeroMaxHp

The hero's own maximum when it joined, before exhaustion halved it; null once the DM typed another maximum,
and for fighters that are no hero.

```csharp
public int? HeroMaxHp { get; set; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)?

### <a id="DndMcpAICsharpFun_Features_Combat_Combatant_Hidden"></a> Hidden

Kept from players until the DM shows it.

```csharp
public bool Hidden { get; set; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Combat_Combatant_Id"></a> Id

```csharp
public long Id { get; set; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="DndMcpAICsharpFun_Features_Combat_Combatant_InitiativeModifier"></a> InitiativeModifier

```csharp
public int InitiativeModifier { get; set; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Combat_Combatant_InitiativeRoll"></a> InitiativeRoll

```csharp
public int? InitiativeRoll { get; set; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)?

### <a id="DndMcpAICsharpFun_Features_Combat_Combatant_IsPlayer"></a> IsPlayer

```csharp
public bool IsPlayer { get; set; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Combat_Combatant_MaxHp"></a> MaxHp

```csharp
public int MaxHp { get; set; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Combat_Combatant_Name"></a> Name

```csharp
public string Name { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Combat_Combatant_PlayerName"></a> PlayerName

The name players see instead of `Name`; null means the stat block's name.

```csharp
public string? PlayerName { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_Combat_Combatant_TempHp"></a> TempHp

Temporary hit points of a hero's fighter; other fighters have none.

```csharp
public int TempHp { get; set; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

