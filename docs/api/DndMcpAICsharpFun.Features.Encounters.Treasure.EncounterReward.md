# <a id="DndMcpAICsharpFun_Features_Encounters_Treasure_EncounterReward"></a> Class EncounterReward

Namespace: [DndMcpAICsharpFun.Features.Encounters.Treasure](DndMcpAICsharpFun.Features.Encounters.Treasure.md)  
Assembly: DndMcpAICsharpFun.dll  

An encounter's reward.

```csharp
public sealed record EncounterReward : IEquatable<EncounterReward>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[EncounterReward](DndMcpAICsharpFun.Features.Encounters.Treasure.EncounterReward.md)

#### Implements

[IEquatable<EncounterReward\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Encounters_Treasure_EncounterReward__ctor_DndMcpAICsharpFun_Features_Encounters_Treasure_RewardKind_DndMcpAICsharpFun_Domain_Coins_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Encounters_Treasure_RewardValuable__System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Encounters_Treasure_RewardItem__System_String_System_Boolean_"></a> EncounterReward\(RewardKind, Coins, IReadOnlyList<RewardValuable\>, IReadOnlyList<RewardItem\>, string?, bool\)

An encounter's reward.

```csharp
public EncounterReward(RewardKind Kind, Coins Coins, IReadOnlyList<RewardValuable> Valuables, IReadOnlyList<RewardItem> Items, string? ForMonsters, bool Edited = false)
```

#### Parameters

`Kind` [RewardKind](DndMcpAICsharpFun.Features.Encounters.Treasure.RewardKind.md)

`Coins` [Coins](DndMcpAICsharpFun.Domain.Coins.md)

`Valuables` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[RewardValuable](DndMcpAICsharpFun.Features.Encounters.Treasure.RewardValuable.md)\>

`Items` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[RewardItem](DndMcpAICsharpFun.Features.Encounters.Treasure.RewardItem.md)\>

`ForMonsters` [string](https://learn.microsoft.com/dotnet/api/system.string)?

The monsters and edition it was rolled for (`Key`).

`Edited` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

The DM changed it, so it is not rolled again by itself.

## Properties

### <a id="DndMcpAICsharpFun_Features_Encounters_Treasure_EncounterReward_Coins"></a> Coins

```csharp
public Coins Coins { get; init; }
```

#### Property Value

 [Coins](DndMcpAICsharpFun.Domain.Coins.md)

### <a id="DndMcpAICsharpFun_Features_Encounters_Treasure_EncounterReward_Edited"></a> Edited

The DM changed it, so it is not rolled again by itself.

```csharp
public bool Edited { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Encounters_Treasure_EncounterReward_Empty"></a> Empty

```csharp
public static EncounterReward Empty { get; }
```

#### Property Value

 [EncounterReward](DndMcpAICsharpFun.Features.Encounters.Treasure.EncounterReward.md)

### <a id="DndMcpAICsharpFun_Features_Encounters_Treasure_EncounterReward_ForMonsters"></a> ForMonsters

The monsters and edition it was rolled for (`Key`).

```csharp
public string? ForMonsters { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_Encounters_Treasure_EncounterReward_IsEmpty"></a> IsEmpty

```csharp
[JsonIgnore]
public bool IsEmpty { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Encounters_Treasure_EncounterReward_IsUnreadable"></a> IsUnreadable

```csharp
[JsonIgnore]
public bool IsUnreadable { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Encounters_Treasure_EncounterReward_Items"></a> Items

```csharp
public IReadOnlyList<RewardItem> Items { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[RewardItem](DndMcpAICsharpFun.Features.Encounters.Treasure.RewardItem.md)\>

### <a id="DndMcpAICsharpFun_Features_Encounters_Treasure_EncounterReward_Kind"></a> Kind

```csharp
public RewardKind Kind { get; init; }
```

#### Property Value

 [RewardKind](DndMcpAICsharpFun.Features.Encounters.Treasure.RewardKind.md)

### <a id="DndMcpAICsharpFun_Features_Encounters_Treasure_EncounterReward_Unreadable"></a> Unreadable

Stands for a stored reward that can't be read. It is not "No reward" and nobody can give it.

```csharp
public static EncounterReward Unreadable { get; }
```

#### Property Value

 [EncounterReward](DndMcpAICsharpFun.Features.Encounters.Treasure.EncounterReward.md)

### <a id="DndMcpAICsharpFun_Features_Encounters_Treasure_EncounterReward_Valuables"></a> Valuables

```csharp
public IReadOnlyList<RewardValuable> Valuables { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[RewardValuable](DndMcpAICsharpFun.Features.Encounters.Treasure.RewardValuable.md)\>

