# <a id="DndMcpAICsharpFun_Features_Encounters_EncounterLibraryRepository"></a> Class EncounterLibraryRepository

Namespace: [DndMcpAICsharpFun.Features.Encounters](DndMcpAICsharpFun.Features.Encounters.md)  
Assembly: DndMcpAICsharpFun.dll  

The user's saved encounters and the copies kept in campaigns. Row-level security decides who reads and writes (a
user's own encounters; a campaign's copies for its Owner and Co-DMs while it is live); a refusal reads as a message,
never as an error. A change to what a campaign shows is announced after it commits.

```csharp
public sealed class EncounterLibraryRepository
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[EncounterLibraryRepository](DndMcpAICsharpFun.Features.Encounters.EncounterLibraryRepository.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Encounters_EncounterLibraryRepository__ctor_Microsoft_EntityFrameworkCore_IDbContextFactory_DndMcpAICsharpFun_Infrastructure_Persistence_AppDbContext__System_TimeProvider_DndMcpAICsharpFun_Features_Live_ILiveAnnouncer_"></a> EncounterLibraryRepository\(IDbContextFactory<AppDbContext\>, TimeProvider, ILiveAnnouncer?\)

The user's saved encounters and the copies kept in campaigns. Row-level security decides who reads and writes (a
user's own encounters; a campaign's copies for its Owner and Co-DMs while it is live); a refusal reads as a message,
never as an error. A change to what a campaign shows is announced after it commits.

```csharp
public EncounterLibraryRepository(IDbContextFactory<AppDbContext> dbf, TimeProvider time, ILiveAnnouncer? live = null)
```

#### Parameters

`dbf` [IDbContextFactory](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.idbcontextfactory\-1)<[AppDbContext](DndMcpAICsharpFun.Infrastructure.Persistence.AppDbContext.md)\>

`time` [TimeProvider](https://learn.microsoft.com/dotnet/api/system.timeprovider)

`live` [ILiveAnnouncer](DndMcpAICsharpFun.Features.Live.ILiveAnnouncer.md)?

## Fields

### <a id="DndMcpAICsharpFun_Features_Encounters_EncounterLibraryRepository_BadMonster"></a> BadMonster

```csharp
public const string BadMonster = "A monster line needs a name and a count from 1 to 100."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Encounters_EncounterLibraryRepository_BadParty"></a> BadParty

```csharp
public const string BadParty = "The party needs 1 to 10 heroes of level 1 to 20."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Encounters_EncounterLibraryRepository_CampaignNotAllowed"></a> CampaignNotAllowed

```csharp
public const string CampaignNotAllowed = "Only a campaign's Owner or Co-DM can use an encounter there, and not in an archived campaign."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Encounters_EncounterLibraryRepository_MaxCountPerLine"></a> MaxCountPerLine

```csharp
public const int MaxCountPerLine = 100
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Encounters_EncounterLibraryRepository_MaxEncountersPerUser"></a> MaxEncountersPerUser

```csharp
public const int MaxEncountersPerUser = 200
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Encounters_EncounterLibraryRepository_MaxMonsterLines"></a> MaxMonsterLines

```csharp
public const int MaxMonsterLines = 30
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Encounters_EncounterLibraryRepository_MaxNameLength"></a> MaxNameLength

```csharp
public const int MaxNameLength = 80
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Encounters_EncounterLibraryRepository_MaxPartySize"></a> MaxPartySize

```csharp
public const int MaxPartySize = 10
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Encounters_EncounterLibraryRepository_MaxPerCampaign"></a> MaxPerCampaign

```csharp
public const int MaxPerCampaign = 100
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Encounters_EncounterLibraryRepository_NameRequired"></a> NameRequired

```csharp
public const string NameRequired = "Give the encounter a name."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Encounters_EncounterLibraryRepository_NameTaken"></a> NameTaken

```csharp
public const string NameTaken = "You already have an encounter with that name."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Encounters_EncounterLibraryRepository_NameTooLong"></a> NameTooLong

```csharp
public const string NameTooLong = "An encounter name is at most 80 characters."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Encounters_EncounterLibraryRepository_NoMonsters"></a> NoMonsters

```csharp
public const string NoMonsters = "An encounter needs at least one monster."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Encounters_EncounterLibraryRepository_NotAllowed"></a> NotAllowed

```csharp
public const string NotAllowed = "You cannot change that."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Encounters_EncounterLibraryRepository_NotFound"></a> NotFound

```csharp
public const string NotFound = "That encounter does not exist."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Encounters_EncounterLibraryRepository_PageSize"></a> PageSize

The page size the library and pickers use.

```csharp
public const int PageSize = 20
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Encounters_EncounterLibraryRepository_RewardGiven"></a> RewardGiven

```csharp
public const string RewardGiven = "That reward has already been given."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Encounters_EncounterLibraryRepository_RewardInFight"></a> RewardInFight

```csharp
public const string RewardInFight = "A fight of this encounter is running."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Encounters_EncounterLibraryRepository_TooManyEncounters"></a> TooManyEncounters

```csharp
public const string TooManyEncounters = "You can keep at most 200 encounters."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Encounters_EncounterLibraryRepository_TooManyInCampaign"></a> TooManyInCampaign

```csharp
public const string TooManyInCampaign = "A campaign can keep at most 100 encounters."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Encounters_EncounterLibraryRepository_TooManyLines"></a> TooManyLines

```csharp
public const string TooManyLines = "An encounter can hold at most 30 different monsters."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Methods

### <a id="DndMcpAICsharpFun_Features_Encounters_EncounterLibraryRepository_DeleteAsync_System_Int64_System_Threading_CancellationToken_"></a> DeleteAsync\(long, CancellationToken\)

Deletes an encounter. The copies kept in campaigns stay; their link to it is cleared.

```csharp
public Task<EncounterResult> DeleteAsync(long encounterId, CancellationToken ct)
```

#### Parameters

`encounterId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[EncounterResult](DndMcpAICsharpFun.Features.Encounters.EncounterResult.md)\>

### <a id="DndMcpAICsharpFun_Features_Encounters_EncounterLibraryRepository_DmCampaignsAsync_System_Int64_System_Threading_CancellationToken_"></a> DmCampaignsAsync\(long, CancellationToken\)

The campaigns the user may add encounters to: Owner or Co-DM, not archived.

```csharp
public Task<IReadOnlyList<CampaignChoice>> DmCampaignsAsync(long userId, CancellationToken ct)
```

#### Parameters

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[CampaignChoice](DndMcpAICsharpFun.Features.Encounters.CampaignChoice.md)\>\>

### <a id="DndMcpAICsharpFun_Features_Encounters_EncounterLibraryRepository_ListForCampaignAsync_System_Int64_System_Threading_CancellationToken_"></a> ListForCampaignAsync\(long, CancellationToken\)

The encounters kept in a campaign, newest first; empty for anyone but its Owner and Co-DMs.

```csharp
public Task<IReadOnlyList<CampaignEncounterView>> ListForCampaignAsync(long campaignId, CancellationToken ct)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[CampaignEncounterView](DndMcpAICsharpFun.Features.Encounters.CampaignEncounterView.md)\>\>

### <a id="DndMcpAICsharpFun_Features_Encounters_EncounterLibraryRepository_ListPageAsync_System_Int64_System_String_System_Int32_System_Int32_System_Threading_CancellationToken_System_String_"></a> ListPageAsync\(long, string?, int, int, CancellationToken, string?\)

One page of the user's encounters, newest change first, optionally those whose name or theme contains the search
text (case ignored; % and _ are plain characters) and those made for one environment. Only this page's encounters get their "used in" campaigns, in one query.
A page past the end is empty; `Total` counts every match.

```csharp
public Task<EncounterPage> ListPageAsync(long userId, string? search, int page, int pageSize, CancellationToken ct, string? environment = null)
```

#### Parameters

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`search` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`page` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`pageSize` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

`environment` [string](https://learn.microsoft.com/dotnet/api/system.string)?

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[EncounterPage](DndMcpAICsharpFun.Features.Encounters.EncounterPage.md)\>

### <a id="DndMcpAICsharpFun_Features_Encounters_EncounterLibraryRepository_RemoveFromCampaignAsync_System_Int64_System_Threading_CancellationToken_"></a> RemoveFromCampaignAsync\(long, CancellationToken\)

Removes a copy from its campaign (the source encounter is not touched).

```csharp
public Task<EncounterResult> RemoveFromCampaignAsync(long campaignEncounterId, CancellationToken ct)
```

#### Parameters

`campaignEncounterId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[EncounterResult](DndMcpAICsharpFun.Features.Encounters.EncounterResult.md)\>

### <a id="DndMcpAICsharpFun_Features_Encounters_EncounterLibraryRepository_RenameAsync_System_Int64_System_String_System_Threading_CancellationToken_"></a> RenameAsync\(long, string, CancellationToken\)

```csharp
public Task<EncounterResult> RenameAsync(long encounterId, string name, CancellationToken ct)
```

#### Parameters

`encounterId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[EncounterResult](DndMcpAICsharpFun.Features.Encounters.EncounterResult.md)\>

### <a id="DndMcpAICsharpFun_Features_Encounters_EncounterLibraryRepository_SaveAsync_System_Int64_DndMcpAICsharpFun_Features_Encounters_EncounterDraft_System_Threading_CancellationToken_"></a> SaveAsync\(long, EncounterDraft, CancellationToken\)

```csharp
public Task<EncounterResult> SaveAsync(long userId, EncounterDraft draft, CancellationToken ct)
```

#### Parameters

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`draft` [EncounterDraft](DndMcpAICsharpFun.Features.Encounters.EncounterDraft.md)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[EncounterResult](DndMcpAICsharpFun.Features.Encounters.EncounterResult.md)\>

### <a id="DndMcpAICsharpFun_Features_Encounters_EncounterLibraryRepository_SetCampaignRewardAsync_System_Int64_DndMcpAICsharpFun_Features_Encounters_Treasure_EncounterReward_System_Threading_CancellationToken_"></a> SetCampaignRewardAsync\(long, EncounterReward, CancellationToken\)

Changes a copy's reward, which only the checked database function can: the Owner or a Co-DM of a live campaign,
while it is not given and no fight of it runs.

```csharp
public Task<EncounterResult> SetCampaignRewardAsync(long campaignEncounterId, EncounterReward reward, CancellationToken ct)
```

#### Parameters

`campaignEncounterId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`reward` [EncounterReward](DndMcpAICsharpFun.Features.Encounters.Treasure.EncounterReward.md)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[EncounterResult](DndMcpAICsharpFun.Features.Encounters.EncounterResult.md)\>

### <a id="DndMcpAICsharpFun_Features_Encounters_EncounterLibraryRepository_SetNotUsedAsync_System_Int64_System_Threading_CancellationToken_"></a> SetNotUsedAsync\(long, CancellationToken\)

Makes a defeated encounter "not used" again.

```csharp
public Task<EncounterResult> SetNotUsedAsync(long campaignEncounterId, CancellationToken ct)
```

#### Parameters

`campaignEncounterId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[EncounterResult](DndMcpAICsharpFun.Features.Encounters.EncounterResult.md)\>

### <a id="DndMcpAICsharpFun_Features_Encounters_EncounterLibraryRepository_UpdateAsync_System_Int64_DndMcpAICsharpFun_Features_Encounters_EncounterDraft_System_Threading_CancellationToken_"></a> UpdateAsync\(long, EncounterDraft, CancellationToken\)

Replaces an encounter's name, monsters and rating. The copies kept in campaigns do not change.

```csharp
public Task<EncounterResult> UpdateAsync(long encounterId, EncounterDraft draft, CancellationToken ct)
```

#### Parameters

`encounterId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`draft` [EncounterDraft](DndMcpAICsharpFun.Features.Encounters.EncounterDraft.md)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[EncounterResult](DndMcpAICsharpFun.Features.Encounters.EncounterResult.md)\>

### <a id="DndMcpAICsharpFun_Features_Encounters_EncounterLibraryRepository_UseInCampaignAsync_System_Int64_System_Int64_System_Int64_System_Threading_CancellationToken_"></a> UseInCampaignAsync\(long, long, long, CancellationToken\)

Copies one of the user's encounters into a campaign they run. The copy never follows the source.

```csharp
public Task<EncounterResult> UseInCampaignAsync(long userId, long encounterId, long campaignId, CancellationToken ct)
```

#### Parameters

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`encounterId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[EncounterResult](DndMcpAICsharpFun.Features.Encounters.EncounterResult.md)\>

