# <a id="DndMcpAICsharpFun_Features_Encounters_EncounterDesignService"></a> Class EncounterDesignService

Namespace: [DndMcpAICsharpFun.Features.Encounters](DndMcpAICsharpFun.Features.Encounters.md)  
Assembly: DndMcpAICsharpFun.dll  

The encounter-design surface's entry point: rates or builds an encounter for the caller's
party, where the party is either an explicit level list or the heroes of a campaign the caller plays in.
Campaign access is role-checked here (mirrors
`ResolveForUserAsync`'s SEC-08 pattern) so a
caller can never rate or build against another user's campaign.

```csharp
public sealed class EncounterDesignService
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[EncounterDesignService](DndMcpAICsharpFun.Features.Encounters.EncounterDesignService.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Encounters_EncounterDesignService__ctor_DndMcpAICsharpFun_Features_Encounters_EncounterAssessor_DndMcpAICsharpFun_Features_Encounters_EncounterGenerator_DndMcpAICsharpFun_Features_Campaigns_HeroRepository_DndMcpAICsharpFun_Features_Campaigns_CampaignRepository_DndMcpAICsharpFun_Features_Retrieval_Entities_IEntityRetrievalService_"></a> EncounterDesignService\(EncounterAssessor, EncounterGenerator, HeroRepository, CampaignRepository, IEntityRetrievalService\)

The encounter-design surface's entry point: rates or builds an encounter for the caller's
party, where the party is either an explicit level list or the heroes of a campaign the caller plays in.
Campaign access is role-checked here (mirrors
`ResolveForUserAsync`'s SEC-08 pattern) so a
caller can never rate or build against another user's campaign.

```csharp
public EncounterDesignService(EncounterAssessor assessor, EncounterGenerator generator, HeroRepository heroes, CampaignRepository campaigns, IEntityRetrievalService search)
```

#### Parameters

`assessor` [EncounterAssessor](DndMcpAICsharpFun.Features.Encounters.EncounterAssessor.md)

`generator` [EncounterGenerator](DndMcpAICsharpFun.Features.Encounters.EncounterGenerator.md)

`heroes` [HeroRepository](DndMcpAICsharpFun.Features.Campaigns.HeroRepository.md)

`campaigns` [CampaignRepository](DndMcpAICsharpFun.Features.Campaigns.CampaignRepository.md)

`search` [IEntityRetrievalService](DndMcpAICsharpFun.Features.Retrieval.Entities.IEntityRetrievalService.md)

## Methods

### <a id="DndMcpAICsharpFun_Features_Encounters_EncounterDesignService_BuildForUserAsync_System_Int64_System_Nullable_System_Int64__System_Collections_Generic_IReadOnlyList_System_Int32__DndMcpAICsharpFun_Features_Encounters_Difficulty_DndMcpAICsharpFun_Domain_DndVersion_System_String_System_Nullable_System_Double__System_Nullable_System_Double__System_Threading_CancellationToken_System_String_System_Boolean_"></a> BuildForUserAsync\(long, long?, IReadOnlyList<int\>?, Difficulty, DndVersion, string?, double?, double?, CancellationToken, string?, bool\)

```csharp
public Task<BuiltEncounter> BuildForUserAsync(long userId, long? campaignId, IReadOnlyList<int>? partyLevels, Difficulty target, DndVersion ed, string? theme, double? crLte, double? crGte, CancellationToken ct, string? environment = null, bool variety = false)
```

#### Parameters

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)?

`partyLevels` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[int](https://learn.microsoft.com/dotnet/api/system.int32)\>?

`target` [Difficulty](DndMcpAICsharpFun.Features.Encounters.Difficulty.md)

`ed` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`theme` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`crLte` [double](https://learn.microsoft.com/dotnet/api/system.double)?

`crGte` [double](https://learn.microsoft.com/dotnet/api/system.double)?

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

`environment` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`variety` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[BuiltEncounter](DndMcpAICsharpFun.Features.Encounters.BuiltEncounter.md)\>

### <a id="DndMcpAICsharpFun_Features_Encounters_EncounterDesignService_RateForUserAsync_System_Int64_System_Nullable_System_Int64__System_Collections_Generic_IReadOnlyList_System_Int32__System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Encounters_MonsterQuantity__DndMcpAICsharpFun_Domain_DndVersion_System_Threading_CancellationToken_"></a> RateForUserAsync\(long, long?, IReadOnlyList<int\>?, IReadOnlyList<MonsterQuantity\>, DndVersion, CancellationToken\)

```csharp
public Task<EncounterAssessment> RateForUserAsync(long userId, long? campaignId, IReadOnlyList<int>? partyLevels, IReadOnlyList<MonsterQuantity> monsters, DndVersion ed, CancellationToken ct)
```

#### Parameters

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)?

`partyLevels` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[int](https://learn.microsoft.com/dotnet/api/system.int32)\>?

`monsters` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[MonsterQuantity](DndMcpAICsharpFun.Features.Encounters.MonsterQuantity.md)\>

`ed` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[EncounterAssessment](DndMcpAICsharpFun.Features.Encounters.EncounterAssessment.md)\>

### <a id="DndMcpAICsharpFun_Features_Encounters_EncounterDesignService_ResolvePartyForUserAsync_System_Int64_System_Nullable_System_Int64__System_Collections_Generic_IReadOnlyList_System_Int32__System_Threading_CancellationToken_"></a> ResolvePartyForUserAsync\(long, long?, IReadOnlyList<int\>?, CancellationToken\)

Resolves the party's levels: an explicit <code class="paramref">partyLevels</code> list always wins;
otherwise the caller's own <code class="paramref">campaignId</code> is used, ownership-checked so a
mismatched or absent campaign never reveals another user's heroes; otherwise a clear
`ArgumentException` tells the caller to supply one or the other.

```csharp
public Task<IReadOnlyList<int>> ResolvePartyForUserAsync(long userId, long? campaignId, IReadOnlyList<int>? partyLevels, CancellationToken ct)
```

#### Parameters

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)?

`partyLevels` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[int](https://learn.microsoft.com/dotnet/api/system.int32)\>?

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[int](https://learn.microsoft.com/dotnet/api/system.int32)\>\>

