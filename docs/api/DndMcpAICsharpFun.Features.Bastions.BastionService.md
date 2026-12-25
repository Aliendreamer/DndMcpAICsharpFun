# <a id="DndMcpAICsharpFun_Features_Bastions_BastionService"></a> Class BastionService

Namespace: [DndMcpAICsharpFun.Features.Bastions](DndMcpAICsharpFun.Features.Bastions.md)  
Assembly: DndMcpAICsharpFun.dll  

The one thing the Bastion pages call: loads a Bastion with its linked heroes and the book data, edits a
working copy with the engine's rules checked first (an error string comes back when refused), and saves.

```csharp
public sealed class BastionService
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[BastionService](DndMcpAICsharpFun.Features.Bastions.BastionService.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionService__ctor_DndMcpAICsharpFun_Features_Bastions_BastionRepository_DndMcpAICsharpFun_Features_Campaigns_HeroRepository_DndMcpAICsharpFun_Features_Campaigns_CampaignRepository_DndMcpAICsharpFun_Features_Bastions_IBastionDataSource_System_TimeProvider_DndMcpAICsharpFun_Features_Dice_IRandomSource_Microsoft_Extensions_Logging_ILogger_DndMcpAICsharpFun_Features_Bastions_BastionService__"></a> BastionService\(BastionRepository, HeroRepository, CampaignRepository, IBastionDataSource, TimeProvider, IRandomSource, ILogger<BastionService\>?\)

The one thing the Bastion pages call: loads a Bastion with its linked heroes and the book data, edits a
working copy with the engine's rules checked first (an error string comes back when refused), and saves.

```csharp
public BastionService(BastionRepository bastions, HeroRepository heroes, CampaignRepository campaigns, IBastionDataSource data, TimeProvider time, IRandomSource rng, ILogger<BastionService>? log = null)
```

#### Parameters

`bastions` [BastionRepository](DndMcpAICsharpFun.Features.Bastions.BastionRepository.md)

`heroes` [HeroRepository](DndMcpAICsharpFun.Features.Campaigns.HeroRepository.md)

`campaigns` [CampaignRepository](DndMcpAICsharpFun.Features.Campaigns.CampaignRepository.md)

`data` [IBastionDataSource](DndMcpAICsharpFun.Features.Bastions.IBastionDataSource.md)

`time` [TimeProvider](https://learn.microsoft.com/dotnet/api/system.timeprovider)

`rng` [IRandomSource](DndMcpAICsharpFun.Features.Dice.IRandomSource.md)

`log` [ILogger](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.ilogger\-1)<[BastionService](DndMcpAICsharpFun.Features.Bastions.BastionService.md)\>?

## Fields

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionService_MaxFunLevel"></a> MaxFunLevel

```csharp
public const int MaxFunLevel = 20
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionService_MaxNameLength"></a> MaxNameLength

```csharp
public const int MaxNameLength = 80
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionService_MaxTurnDays"></a> MaxTurnDays

```csharp
public const int MaxTurnDays = 28
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionService_MinFunLevel"></a> MinFunLevel

```csharp
public const int MinFunLevel = 5
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionService_MinHeroLevel"></a> MinHeroLevel

```csharp
public const int MinHeroLevel = 5
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionService_MinTurnDays"></a> MinTurnDays

```csharp
public const int MinTurnDays = 1
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Methods

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionService_AddBasic_DndMcpAICsharpFun_Features_Bastions_BastionContext_System_String_DndMcpAICsharpFun_Features_Bastions_FacilitySpace_System_Boolean_"></a> AddBasic\(BastionContext, string, FacilitySpace, bool\)

Adds a basic facility; <code class="paramref">free</code> marks it as one of the two free starting ones.

```csharp
public string? AddBasic(BastionContext ctx, string facility, FacilitySpace space, bool free)
```

#### Parameters

`ctx` [BastionContext](DndMcpAICsharpFun.Features.Bastions.BastionContext.md)

`facility` [string](https://learn.microsoft.com/dotnet/api/system.string)

`space` [FacilitySpace](DndMcpAICsharpFun.Features.Bastions.FacilitySpace.md)

`free` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionService_AddSpecial_DndMcpAICsharpFun_Features_Bastions_BastionContext_System_Nullable_System_Int64__System_String_System_Nullable_DndMcpAICsharpFun_Features_Bastions_FacilitySpace__"></a> AddSpecial\(BastionContext, long?, string, FacilitySpace?\)

Adds a special facility for a contributor (null hero = fun mode). Refused with the engine's reason.

```csharp
public string? AddSpecial(BastionContext ctx, long? heroId, string facility, FacilitySpace? space)
```

#### Parameters

`ctx` [BastionContext](DndMcpAICsharpFun.Features.Bastions.BastionContext.md)

`heroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)?

`facility` [string](https://learn.microsoft.com/dotnet/api/system.string)

`space` [FacilitySpace](DndMcpAICsharpFun.Features.Bastions.FacilitySpace.md)?

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionService_AttachToCampaignAsync_System_Int64_System_Int64_System_Int64_"></a> AttachToCampaignAsync\(long, long, long\)

Ties a free Bastion to one of the user's 2024 campaigns. The repository enforces ownership, edition and
that every linked hero is in the campaign.

```csharp
public Task<string?> AttachToCampaignAsync(long bastionId, long campaignId, long userId)
```

#### Parameters

`bastionId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)?\>

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionService_CampaignChoicesAsync_System_Int64_"></a> CampaignChoicesAsync\(long\)

```csharp
public Task<List<CampaignChoice>> CampaignChoicesAsync(long userId)
```

#### Parameters

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list\-1)<[CampaignChoice](DndMcpAICsharpFun.Features.Bastions.CampaignChoice.md)\>\>

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionService_CreateAsync_System_Int64_System_String_"></a> CreateAsync\(long, string\)

Creates a Bastion in fun mode at level 5 with nothing picked yet; null when the name is blank.

```csharp
public Task<Bastion?> CreateAsync(long userId, string name)
```

#### Parameters

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`name` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[Bastion](DndMcpAICsharpFun.Domain.Bastion.md)?\>

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionService_CreateForCampaignAsync_System_Int64_System_String_System_Int64_"></a> CreateForCampaignAsync\(long, string, long\)

Creates a Bastion already tied to the user's 2024 campaign.

```csharp
public Task<(Bastion? Bastion, string? Error)> CreateForCampaignAsync(long userId, string name, long campaignId)
```

#### Parameters

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<\([Bastion](DndMcpAICsharpFun.Domain.Bastion.md)? [Bastion](https://learn.microsoft.com/dotnet/api/system.valuetuple\-dndmcpaicsharpfun.domain.bastion,system.string\-.bastion), [string](https://learn.microsoft.com/dotnet/api/system.string)? [Error](https://learn.microsoft.com/dotnet/api/system.valuetuple\-dndmcpaicsharpfun.domain.bastion,system.string\-.error)\)\>

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionService_DeleteAsync_System_Int64_System_Int64_"></a> DeleteAsync\(long, long\)

```csharp
public Task DeleteAsync(long id, long userId)
```

#### Parameters

`id` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionService_DetachFromCampaignAsync_System_Int64_System_Int64_System_Nullable_System_UInt32__"></a> DetachFromCampaignAsync\(long, long, uint?\)

Unties a Bastion from its campaign; heroes, Stores and turns are kept. <code class="paramref">expectedVersion</code>
is the version the page showed (stale pages are refused).

```csharp
public Task<string?> DetachFromCampaignAsync(long bastionId, long userId, uint? expectedVersion = null)
```

#### Parameters

`bastionId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`expectedVersion` [uint](https://learn.microsoft.com/dotnet/api/system.uint32)?

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)?\>

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionService_EnlargeBasic_DndMcpAICsharpFun_Features_Bastions_BastionContext_System_String_"></a> EnlargeBasic\(BastionContext, string\)

Enlarges a basic facility one step (Cramped to Roomy, Roomy to Vast) using the book's enlarge table.

```csharp
public string? EnlargeBasic(BastionContext ctx, string facility)
```

#### Parameters

`ctx` [BastionContext](DndMcpAICsharpFun.Features.Bastions.BastionContext.md)

`facility` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionService_GiveToHeroAsync_DndMcpAICsharpFun_Features_Bastions_BastionContext_System_String_System_Int64_System_Int64_"></a> GiveToHeroAsync\(BastionContext, string, long, long\)

Moves ONE unit of a stored item into a linked hero's Equipment (a new snapshot of the hero) and takes it
out of the Stores. Refused (error string, nothing changed) when the hero is not linked to this Bastion or not the
user's, or the item is not in the Stores.

```csharp
public Task<string?> GiveToHeroAsync(BastionContext ctx, string itemName, long heroId, long userId)
```

#### Parameters

`ctx` [BastionContext](DndMcpAICsharpFun.Features.Bastions.BastionContext.md)

`itemName` [string](https://learn.microsoft.com/dotnet/api/system.string)

`heroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)?\>

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionService_LinkHeroAsync_DndMcpAICsharpFun_Features_Bastions_BastionContext_System_Int64_System_Int64_"></a> LinkHeroAsync\(BastionContext, long, long\)

```csharp
public Task<string?> LinkHeroAsync(BastionContext ctx, long heroId, long userId)
```

#### Parameters

`ctx` [BastionContext](DndMcpAICsharpFun.Features.Bastions.BastionContext.md)

`heroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)?\>

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionService_LinkableHeroesAsync_DndMcpAICsharpFun_Features_Bastions_BastionContext_System_Int64_"></a> LinkableHeroesAsync\(BastionContext, long\)

The user's heroes that can be linked now: 2024, level 5 or more, not yet linked, and in the Bastion's
campaign when it has one.

```csharp
public Task<List<LinkableHero>> LinkableHeroesAsync(BastionContext ctx, long userId)
```

#### Parameters

`ctx` [BastionContext](DndMcpAICsharpFun.Features.Bastions.BastionContext.md)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list\-1)<[LinkableHero](DndMcpAICsharpFun.Features.Bastions.LinkableHero.md)\>\>

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionService_ListAsync_System_Int64_System_Threading_CancellationToken_"></a> ListAsync\(long, CancellationToken\)

```csharp
public Task<List<BastionSummary>> ListAsync(long userId, CancellationToken ct = default)
```

#### Parameters

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list\-1)<[BastionSummary](DndMcpAICsharpFun.Features.Bastions.BastionSummary.md)\>\>

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionService_ListAttachableAsync_System_Int64_System_Int64_"></a> ListAttachableAsync\(long, long\)

The user's Bastions that are tied to no campaign, for a live campaign that uses Bastions (else none). One whose linked heroes are not all in the campaign
carries the reason it cannot be attached (the same rule `AttachToCampaignAsync` enforces).

```csharp
public Task<List<AttachableBastion>> ListAttachableAsync(long campaignId, long userId)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list\-1)<[AttachableBastion](DndMcpAICsharpFun.Features.Bastions.AttachableBastion.md)\>\>

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionService_ListForCampaignAsync_System_Int64_System_Int64_"></a> ListForCampaignAsync\(long, long\)

The user's Bastions tied to a campaign, for the campaign page's card.

```csharp
public Task<List<BastionLink>> ListForCampaignAsync(long campaignId, long userId)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list\-1)<[BastionLink](DndMcpAICsharpFun.Features.Bastions.BastionLink.md)\>\>

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionService_ListForCampaignSummariesAsync_System_Int64_System_Int64_System_Threading_CancellationToken_"></a> ListForCampaignSummariesAsync\(long, long, CancellationToken\)

The list-page summaries of the user's Bastions tied to one campaign (empty when it is not the user's).

```csharp
public Task<List<BastionSummary>> ListForCampaignSummariesAsync(long campaignId, long userId, CancellationToken ct = default)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list\-1)<[BastionSummary](DndMcpAICsharpFun.Features.Bastions.BastionSummary.md)\>\>

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionService_ListForHeroAsync_System_Int64_System_Int64_"></a> ListForHeroAsync\(long, long\)

The user's Bastions a hero is linked to, for the hero page's links.

```csharp
public Task<List<BastionLink>> ListForHeroAsync(long heroId, long userId)
```

#### Parameters

`heroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list\-1)<[BastionLink](DndMcpAICsharpFun.Features.Bastions.BastionLink.md)\>\>

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionService_LoadAsync_System_Int64_System_Int64_System_Threading_CancellationToken_"></a> LoadAsync\(long, long, CancellationToken\)

The Bastion with its heroes, book data and plan; null when it is not the user's.

```csharp
public Task<BastionContext?> LoadAsync(long id, long userId, CancellationToken ct = default)
```

#### Parameters

`id` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[BastionContext](DndMcpAICsharpFun.Features.Bastions.BastionContext.md)?\>

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionService_N_System_Int32_"></a> N\(int\)

"1,234 GP"-style number for the pages.

```csharp
public static string N(int value)
```

#### Parameters

`value` [int](https://learn.microsoft.com/dotnet/api/system.int32)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionService_ReassignSpecial_DndMcpAICsharpFun_Features_Bastions_BastionContext_System_Nullable_System_Int64__System_String_System_Int64_"></a> ReassignSpecial\(BastionContext, long?, string, long\)

Gives a special pick to a linked hero (for a pick whose contributor is gone): refused with the engine's reason
when that hero does not qualify or has no free slot. The space and busy day of the pick are kept.

```csharp
public string? ReassignSpecial(BastionContext ctx, long? fromHeroId, string facility, long toHeroId)
```

#### Parameters

`ctx` [BastionContext](DndMcpAICsharpFun.Features.Bastions.BastionContext.md)

`fromHeroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)?

`facility` [string](https://learn.microsoft.com/dotnet/api/system.string)

`toHeroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionService_RemoveBasic_DndMcpAICsharpFun_Features_Bastions_BastionContext_System_String_"></a> RemoveBasic\(BastionContext, string\)

```csharp
public string? RemoveBasic(BastionContext ctx, string facility)
```

#### Parameters

`ctx` [BastionContext](DndMcpAICsharpFun.Features.Bastions.BastionContext.md)

`facility` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionService_RemoveSpecial_DndMcpAICsharpFun_Features_Bastions_BastionContext_System_Nullable_System_Int64__System_String_"></a> RemoveSpecial\(BastionContext, long?, string\)

```csharp
public string? RemoveSpecial(BastionContext ctx, long? heroId, string facility)
```

#### Parameters

`ctx` [BastionContext](DndMcpAICsharpFun.Features.Bastions.BastionContext.md)

`heroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)?

`facility` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionService_SaveAsync_DndMcpAICsharpFun_Features_Bastions_BastionContext_System_Int64_"></a> SaveAsync\(BastionContext, long\)

Saves the working copy: picks of unlinked heroes are dropped, and one History entry lists what changed.
Returns an error string, or null on success (the context is then in step with the database).

```csharp
public Task<string?> SaveAsync(BastionContext ctx, long userId)
```

#### Parameters

`ctx` [BastionContext](DndMcpAICsharpFun.Features.Bastions.BastionContext.md)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)?\>

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionService_SetCampaignAsync_DndMcpAICsharpFun_Features_Bastions_BastionContext_System_Nullable_System_Int64__System_Int64_"></a> SetCampaignAsync\(BastionContext, long?, long\)

Ties the Bastion to one of the user's 2024 campaigns, or to none (null).

```csharp
public Task<string?> SetCampaignAsync(BastionContext ctx, long? campaignId, long userId)
```

#### Parameters

`ctx` [BastionContext](DndMcpAICsharpFun.Features.Bastions.BastionContext.md)

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)?

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)?\>

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionService_SetFun_DndMcpAICsharpFun_Features_Bastions_BastionContext_System_Int32_DndMcpAICsharpFun_Domain_FocusTicks_"></a> SetFun\(BastionContext, int, FocusTicks\)

Fun mode only: the level and the focus ticks that stand in for a hero.

```csharp
public string? SetFun(BastionContext ctx, int level, FocusTicks ticks)
```

#### Parameters

`ctx` [BastionContext](DndMcpAICsharpFun.Features.Bastions.BastionContext.md)

`level` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`ticks` [FocusTicks](DndMcpAICsharpFun.Domain.FocusTicks.md)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionService_SetSpecialSpace_DndMcpAICsharpFun_Features_Bastions_BastionContext_System_Nullable_System_Int64__System_String_DndMcpAICsharpFun_Features_Bastions_FacilitySpace_"></a> SetSpecialSpace\(BastionContext, long?, string, FacilitySpace\)

```csharp
public string? SetSpecialSpace(BastionContext ctx, long? heroId, string facility, FacilitySpace space)
```

#### Parameters

`ctx` [BastionContext](DndMcpAICsharpFun.Features.Bastions.BastionContext.md)

`heroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)?

`facility` [string](https://learn.microsoft.com/dotnet/api/system.string)

`space` [FacilitySpace](DndMcpAICsharpFun.Features.Bastions.FacilitySpace.md)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionService_SpendFromStoresAsync_DndMcpAICsharpFun_Features_Bastions_BastionContext_System_Int32_System_Int64_"></a> SpendFromStoresAsync\(BastionContext, int, long\)

Takes <code class="paramref">amount</code> GP out of the Stores (a hero's sheet has no gold to move it to), recorded
in History. Refused for a stale page, an amount below 1 or more than the Stores hold.

```csharp
public Task<string?> SpendFromStoresAsync(BastionContext ctx, int amount, long userId)
```

#### Parameters

`ctx` [BastionContext](DndMcpAICsharpFun.Features.Bastions.BastionContext.md)

`amount` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)?\>

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionService_TakeTurnAsync_DndMcpAICsharpFun_Features_Bastions_BastionContext_DndMcpAICsharpFun_Features_Bastions_BastionTurnRequest_System_Int64_"></a> TakeTurnAsync\(BastionContext, BastionTurnRequest, long\)

Takes one turn on the saved Bastion: refused (error string, nothing saved) when the Bastion has no
campaign or the campaign is not ticked "uses Bastions", when there are unsaved edits, or when the engine refuses
an order. On success the turn and the new state (day, busy facilities, stores, gold) are saved together.

```csharp
public Task<string?> TakeTurnAsync(BastionContext ctx, BastionTurnRequest request, long userId)
```

#### Parameters

`ctx` [BastionContext](DndMcpAICsharpFun.Features.Bastions.BastionContext.md)

`request` [BastionTurnRequest](DndMcpAICsharpFun.Features.Bastions.BastionTurnRequest.md)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)?\>

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionService_TurnsAsync_DndMcpAICsharpFun_Features_Bastions_BastionContext_System_Int64_"></a> TurnsAsync\(BastionContext, long\)

The turn log, newest first.

```csharp
public Task<List<BastionTurn>> TurnsAsync(BastionContext ctx, long userId)
```

#### Parameters

`ctx` [BastionContext](DndMcpAICsharpFun.Features.Bastions.BastionContext.md)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list\-1)<[BastionTurn](DndMcpAICsharpFun.Domain.BastionTurn.md)\>\>

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionService_UnlinkHeroAsync_DndMcpAICsharpFun_Features_Bastions_BastionContext_System_Int64_System_Int64_"></a> UnlinkHeroAsync\(BastionContext, long, long\)

```csharp
public Task<string?> UnlinkHeroAsync(BastionContext ctx, long heroId, long userId)
```

#### Parameters

`ctx` [BastionContext](DndMcpAICsharpFun.Features.Bastions.BastionContext.md)

`heroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)?\>

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionService_ValidateName_System_String_"></a> ValidateName\(string?\)

Why a Bastion name is refused (blank or over 80 characters), or null when it is fine.

```csharp
public static string? ValidateName(string? name)
```

#### Parameters

`name` [string](https://learn.microsoft.com/dotnet/api/system.string)?

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

