# <a id="DndMcpAICsharpFun_Features_Encounters_ProposalResolver"></a> Class ProposalResolver

Namespace: [DndMcpAICsharpFun.Features.Encounters](DndMcpAICsharpFun.Features.Encounters.md)  
Assembly: DndMcpAICsharpFun.dll  

Turns the model's proposals into checked ones. Pure: names are matched against the current list and the filtered
monster list only (an unknown name is dropped, never invented), counts are clamped, and the rating comes from
`LiveRating`, never from the model.

```csharp
public static class ProposalResolver
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[ProposalResolver](DndMcpAICsharpFun.Features.Encounters.ProposalResolver.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Fields

### <a id="DndMcpAICsharpFun_Features_Encounters_ProposalResolver_MaxCount"></a> MaxCount

```csharp
public const int MaxCount = 50
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Encounters_ProposalResolver_MaxProposals"></a> MaxProposals

```csharp
public const int MaxProposals = 3
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Methods

### <a id="DndMcpAICsharpFun_Features_Encounters_ProposalResolver_Resolve_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Encounters_RawProposal__System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Encounters_EncounterMonster__System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Encounters_MonsterRef__System_Collections_Generic_IReadOnlyList_System_Int32__DndMcpAICsharpFun_Domain_DndVersion_DndMcpAICsharpFun_Features_Encounters_Difficulty_"></a> Resolve\(IReadOnlyList<RawProposal\>, IReadOnlyList<EncounterMonster\>, IReadOnlyList<MonsterRef\>, IReadOnlyList<int\>, DndVersion, Difficulty\)

```csharp
public static IReadOnlyList<EncounterProposal> Resolve(IReadOnlyList<RawProposal> raw, IReadOnlyList<EncounterMonster> current, IReadOnlyList<MonsterRef> pool, IReadOnlyList<int> party, DndVersion ed, Difficulty target)
```

#### Parameters

`raw` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[RawProposal](DndMcpAICsharpFun.Features.Encounters.RawProposal.md)\>

`current` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[EncounterMonster](DndMcpAICsharpFun.Features.Encounters.EncounterMonster.md)\>

`pool` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[MonsterRef](DndMcpAICsharpFun.Features.Encounters.MonsterRef.md)\>

`party` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[int](https://learn.microsoft.com/dotnet/api/system.int32)\>

`ed` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`target` [Difficulty](DndMcpAICsharpFun.Features.Encounters.Difficulty.md)

#### Returns

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[EncounterProposal](DndMcpAICsharpFun.Features.Encounters.EncounterProposal.md)\>

