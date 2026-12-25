# <a id="DndMcpAICsharpFun_Features_Encounters_Treasure_RewardOffer"></a> Class RewardOffer

Namespace: [DndMcpAICsharpFun.Features.Encounters.Treasure](DndMcpAICsharpFun.Features.Encounters.Treasure.md)  
Assembly: DndMcpAICsharpFun.dll  

A reward that waits to be given.

```csharp
public sealed record RewardOffer : IEquatable<RewardOffer>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[RewardOffer](DndMcpAICsharpFun.Features.Encounters.Treasure.RewardOffer.md)

#### Implements

[IEquatable<RewardOffer\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Encounters_Treasure_RewardOffer__ctor_System_Int64_System_Int64_System_String_DndMcpAICsharpFun_Features_Encounters_Treasure_EncounterReward_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Encounters_Treasure_RewardHero__System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Domain_Coins__DndMcpAICsharpFun_Domain_DndVersion_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Encounters_EncounterMonster__"></a> RewardOffer\(long, long, string, EncounterReward, IReadOnlyList<RewardHero\>, IReadOnlyList<Coins\>, DndVersion, IReadOnlyList<EncounterMonster\>\)

A reward that waits to be given.

```csharp
public RewardOffer(long CampaignEncounterId, long CampaignId, string Encounter, EncounterReward Reward, IReadOnlyList<RewardHero> Heroes, IReadOnlyList<Coins> Split, DndVersion Edition, IReadOnlyList<EncounterMonster> Monsters)
```

#### Parameters

`CampaignEncounterId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`CampaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`Encounter` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Reward` [EncounterReward](DndMcpAICsharpFun.Features.Encounters.Treasure.EncounterReward.md)

Its items are marked against what can be given now.

`Heroes` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[RewardHero](DndMcpAICsharpFun.Features.Encounters.Treasure.RewardHero.md)\>

The active heroes of the encounter's newest ended fight.

`Split` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[Coins](DndMcpAICsharpFun.Domain.Coins.md)\>

The coins proposed for each of <code class="paramref">Heroes</code>, in their order.

`Edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

With <code class="paramref">Monsters</code>, what a reward that can't be read is rolled anew for.

`Monsters` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[EncounterMonster](DndMcpAICsharpFun.Features.Encounters.EncounterMonster.md)\>

## Properties

### <a id="DndMcpAICsharpFun_Features_Encounters_Treasure_RewardOffer_CampaignEncounterId"></a> CampaignEncounterId

```csharp
public long CampaignEncounterId { get; init; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="DndMcpAICsharpFun_Features_Encounters_Treasure_RewardOffer_CampaignId"></a> CampaignId

```csharp
public long CampaignId { get; init; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="DndMcpAICsharpFun_Features_Encounters_Treasure_RewardOffer_Edition"></a> Edition

With <code class="paramref">Monsters</code>, what a reward that can't be read is rolled anew for.

```csharp
public DndVersion Edition { get; init; }
```

#### Property Value

 [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

### <a id="DndMcpAICsharpFun_Features_Encounters_Treasure_RewardOffer_Encounter"></a> Encounter

```csharp
public string Encounter { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Encounters_Treasure_RewardOffer_Heroes"></a> Heroes

The active heroes of the encounter's newest ended fight.

```csharp
public IReadOnlyList<RewardHero> Heroes { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[RewardHero](DndMcpAICsharpFun.Features.Encounters.Treasure.RewardHero.md)\>

### <a id="DndMcpAICsharpFun_Features_Encounters_Treasure_RewardOffer_Monsters"></a> Monsters

```csharp
public IReadOnlyList<EncounterMonster> Monsters { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[EncounterMonster](DndMcpAICsharpFun.Features.Encounters.EncounterMonster.md)\>

### <a id="DndMcpAICsharpFun_Features_Encounters_Treasure_RewardOffer_Reward"></a> Reward

Its items are marked against what can be given now.

```csharp
public EncounterReward Reward { get; init; }
```

#### Property Value

 [EncounterReward](DndMcpAICsharpFun.Features.Encounters.Treasure.EncounterReward.md)

### <a id="DndMcpAICsharpFun_Features_Encounters_Treasure_RewardOffer_Split"></a> Split

The coins proposed for each of <code class="paramref">Heroes</code>, in their order.

```csharp
public IReadOnlyList<Coins> Split { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[Coins](DndMcpAICsharpFun.Domain.Coins.md)\>

