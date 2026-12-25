# <a id="DndMcpAICsharpFun_Features_Encounters_Treasure_RewardRoll"></a> Class RewardRoll

Namespace: [DndMcpAICsharpFun.Features.Encounters.Treasure](DndMcpAICsharpFun.Features.Encounters.Treasure.md)  
Assembly: DndMcpAICsharpFun.dll  

A rolled reward, or what the books lack to roll it.

```csharp
public sealed record RewardRoll : IEquatable<RewardRoll>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[RewardRoll](DndMcpAICsharpFun.Features.Encounters.Treasure.RewardRoll.md)

#### Implements

[IEquatable<RewardRoll\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Encounters_Treasure_RewardRoll__ctor_DndMcpAICsharpFun_Features_Encounters_Treasure_EncounterReward_System_String_"></a> RewardRoll\(EncounterReward?, string?\)

A rolled reward, or what the books lack to roll it.

```csharp
public RewardRoll(EncounterReward? Reward, string? Missing)
```

#### Parameters

`Reward` [EncounterReward](DndMcpAICsharpFun.Features.Encounters.Treasure.EncounterReward.md)?

`Missing` [string](https://learn.microsoft.com/dotnet/api/system.string)?

## Properties

### <a id="DndMcpAICsharpFun_Features_Encounters_Treasure_RewardRoll_Missing"></a> Missing

```csharp
public string? Missing { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_Encounters_Treasure_RewardRoll_Reward"></a> Reward

```csharp
public EncounterReward? Reward { get; init; }
```

#### Property Value

 [EncounterReward](DndMcpAICsharpFun.Features.Encounters.Treasure.EncounterReward.md)?

