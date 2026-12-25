# <a id="DndMcpAICsharpFun_Features_Campaigns_CampaignRepository"></a> Class CampaignRepository

Namespace: [DndMcpAICsharpFun.Features.Campaigns](DndMcpAICsharpFun.Features.Campaigns.md)  
Assembly: DndMcpAICsharpFun.dll  

Campaigns behind the access gate. Row-level security hides what the caller may not see (reads as not found) and
refuses what they may not change; every write here answers <code>false</code> for "not found or not allowed".

```csharp
public sealed class CampaignRepository
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[CampaignRepository](DndMcpAICsharpFun.Features.Campaigns.CampaignRepository.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Campaigns_CampaignRepository__ctor_Microsoft_EntityFrameworkCore_IDbContextFactory_DndMcpAICsharpFun_Infrastructure_Persistence_AppDbContext__System_TimeProvider_DndMcpAICsharpFun_Features_Campaigns_Access_CampaignAccess_DndMcpAICsharpFun_Infrastructure_Persistence_DbSession_DbSessionContext_Microsoft_Extensions_Logging_ILogger_DndMcpAICsharpFun_Features_Campaigns_CampaignRepository__DndMcpAICsharpFun_Features_Live_ILiveAnnouncer_"></a> CampaignRepository\(IDbContextFactory<AppDbContext\>, TimeProvider, CampaignAccess, DbSessionContext?, ILogger<CampaignRepository\>?, ILiveAnnouncer?\)

Campaigns behind the access gate. Row-level security hides what the caller may not see (reads as not found) and
refuses what they may not change; every write here answers <code>false</code> for "not found or not allowed".

```csharp
public CampaignRepository(IDbContextFactory<AppDbContext> dbf, TimeProvider time, CampaignAccess access, DbSessionContext? session = null, ILogger<CampaignRepository>? log = null, ILiveAnnouncer? live = null)
```

#### Parameters

`dbf` [IDbContextFactory](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.idbcontextfactory\-1)<[AppDbContext](DndMcpAICsharpFun.Infrastructure.Persistence.AppDbContext.md)\>

`time` [TimeProvider](https://learn.microsoft.com/dotnet/api/system.timeprovider)

`access` [CampaignAccess](DndMcpAICsharpFun.Features.Campaigns.Access.CampaignAccess.md)

`session` [DbSessionContext](DndMcpAICsharpFun.Infrastructure.Persistence.DbSession.DbSessionContext.md)?

`log` [ILogger](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.ilogger\-1)<[CampaignRepository](DndMcpAICsharpFun.Features.Campaigns.CampaignRepository.md)\>?

`live` [ILiveAnnouncer](DndMcpAICsharpFun.Features.Live.ILiveAnnouncer.md)?

## Methods

### <a id="DndMcpAICsharpFun_Features_Campaigns_CampaignRepository_AdminDeleteArchivedAsync_System_Int64_System_Int64_"></a> AdminDeleteArchivedAsync\(long, long\)

Admin deletes a campaign that has been archived for more than a year, through <code>app_delete_campaign</code> in system
mode. The caller must be the signed-in admin (<code>dnd-admin</code>); false for anyone else, a live campaign or one
archived less than a year ago.

```csharp
public Task<bool> AdminDeleteArchivedAsync(long campaignId, long adminUserId)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`adminUserId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[bool](https://learn.microsoft.com/dotnet/api/system.boolean)\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_CampaignRepository_CreateAsync_System_Int64_System_String_System_String_System_String_DndMcpAICsharpFun_Domain_DndVersion_System_Collections_Generic_IReadOnlyList_System_String__"></a> CreateAsync\(long, string, string, string?, DndVersion, IReadOnlyList<string\>?\)

```csharp
public Task<long> CreateAsync(long userId, string name, string description, string? setting = null, DndVersion edition = DndVersion.Edition2014, IReadOnlyList<string>? allowedBookKeys = null)
```

#### Parameters

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`description` [string](https://learn.microsoft.com/dotnet/api/system.string)

`setting` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`allowedBookKeys` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>?

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[long](https://learn.microsoft.com/dotnet/api/system.int64)\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_CampaignRepository_DeleteAsync_System_Int64_System_Int64_"></a> DeleteAsync\(long, long\)

Deletes the campaign through <code>app_delete_campaign</code>: other members' heroes return to them as practice
heroes, their Bastions are unassigned, the rest goes. Owner of a live campaign only; false otherwise.

```csharp
public Task<bool> DeleteAsync(long id, long userId)
```

#### Parameters

`id` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[bool](https://learn.microsoft.com/dotnet/api/system.boolean)\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_CampaignRepository_Describe_DndMcpAICsharpFun_Features_Campaigns_OwnerEditResult_"></a> Describe\(OwnerEditResult\)

The Settings-tab line for a refused owner edit; null for `Ok`.

```csharp
public static string? Describe(OwnerEditResult result)
```

#### Parameters

`result` [OwnerEditResult](DndMcpAICsharpFun.Features.Campaigns.OwnerEditResult.md)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_Campaigns_CampaignRepository_GetByIdAsync_System_Int64_System_Int64_"></a> GetByIdAsync\(long, long\)

The campaign when the user holds any role in it (a public watcher counts) or is admin; else null.

```csharp
public Task<Campaign?> GetByIdAsync(long id, long userId)
```

#### Parameters

`id` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[Campaign](DndMcpAICsharpFun.Domain.Campaign.md)?\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_CampaignRepository_GetForChatAsync_System_Int64_System_Int64_"></a> GetForChatAsync\(long, long\)

The campaign when the user may use it in chat or MCP tools (Owner, Co-DM or Player); null for a Viewer,
a public watcher, an admin without a role, or no access.

```csharp
public Task<Campaign?> GetForChatAsync(long id, long userId)
```

#### Parameters

`id` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[Campaign](DndMcpAICsharpFun.Domain.Campaign.md)?\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_CampaignRepository_GetForSessionPrepAsync_System_Int64_System_Int64_"></a> GetForSessionPrepAsync\(long, long\)

The campaign when the user may run session prep in it (Owner or Co-DM); else null.

```csharp
public Task<Campaign?> GetForSessionPrepAsync(long id, long userId)
```

#### Parameters

`id` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[Campaign](DndMcpAICsharpFun.Domain.Campaign.md)?\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_CampaignRepository_GetMineAsync_System_Int64_"></a> GetMineAsync\(long\)

The campaigns the user belongs to (accepted memberships, any role), newest first.

```csharp
public Task<List<CampaignSummary>> GetMineAsync(long userId)
```

#### Parameters

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list\-1)<[CampaignSummary](DndMcpAICsharpFun.Domain.CampaignSummary.md)\>\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_CampaignRepository_GetMineFullAsync_System_Int64_"></a> GetMineFullAsync\(long\)

The whole rows of the campaigns `GetMineAsync` lists, in one query.

```csharp
public Task<List<Campaign>> GetMineFullAsync(long userId)
```

#### Parameters

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list\-1)<[Campaign](DndMcpAICsharpFun.Domain.Campaign.md)\>\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_CampaignRepository_GetMineWithRoleAsync_System_Int64_"></a> GetMineWithRoleAsync\(long\)

The campaigns the user belongs to with their role in each (accepted memberships), newest first, in one query.

```csharp
public Task<List<MyCampaign>> GetMineWithRoleAsync(long userId)
```

#### Parameters

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list\-1)<[MyCampaign](DndMcpAICsharpFun.Features.Campaigns.MyCampaign.md)\>\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_CampaignRepository_GetMovableTargetsAsync_System_Int64_DndMcpAICsharpFun_Domain_DndVersion_"></a> GetMovableTargetsAsync\(long, DndVersion\)

Live campaigns of one edition where the user may bring a hero (Owner, Co-DM or Player), in one query.

```csharp
public Task<List<CampaignSummary>> GetMovableTargetsAsync(long userId, DndVersion edition)
```

#### Parameters

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list\-1)<[CampaignSummary](DndMcpAICsharpFun.Domain.CampaignSummary.md)\>\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_CampaignRepository_GetPublicAsync_System_Int64_System_Int32_System_Int32_"></a> GetPublicAsync\(long, int, int\)

Public campaigns the user is not a member of: live ones first, then archived ones (still viewable), each newest first.

```csharp
public Task<List<PublicCampaign>> GetPublicAsync(long userId, int skip, int take)
```

#### Parameters

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`skip` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`take` [int](https://learn.microsoft.com/dotnet/api/system.int32)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list\-1)<[PublicCampaign](DndMcpAICsharpFun.Features.Campaigns.PublicCampaign.md)\>\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_CampaignRepository_SetBooksAsync_System_Int64_System_Int64_DndMcpAICsharpFun_Domain_DndVersion_System_Collections_Generic_IReadOnlyList_System_String__"></a> SetBooksAsync\(long, long, DndVersion, IReadOnlyList<string\>\)

Sets the edition and books. Owner of a live campaign only; the edition cannot change while other
members' heroes are in the campaign. False when nothing was changed.

```csharp
public Task<bool> SetBooksAsync(long id, long userId, DndVersion edition, IReadOnlyList<string> allowedBookKeys)
```

#### Parameters

`id` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`allowedBookKeys` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[bool](https://learn.microsoft.com/dotnet/api/system.boolean)\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_CampaignRepository_SetPublicAsync_System_Int64_System_Int64_System_Boolean_"></a> SetPublicAsync\(long, long, bool\)

Makes the campaign public or private. Owner of a live campaign only; false otherwise. Members see the
public notice for as long as the flag is set (derived from `IsPublic`, nothing stored).

```csharp
public Task<bool> SetPublicAsync(long id, long ownerId, bool isPublic)
```

#### Parameters

`id` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ownerId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`isPublic` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[bool](https://learn.microsoft.com/dotnet/api/system.boolean)\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_CampaignRepository_SetSettingAsync_System_Int64_System_Int64_System_String_"></a> SetSettingAsync\(long, long, string?\)

Sets the setting text. Owner of a live campaign only; false when nothing was changed.

```csharp
public Task<bool> SetSettingAsync(long id, long userId, string? setting)
```

#### Parameters

`id` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`setting` [string](https://learn.microsoft.com/dotnet/api/system.string)?

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[bool](https://learn.microsoft.com/dotnet/api/system.boolean)\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_CampaignRepository_SetUsesBastionsAsync_System_Int64_System_Int64_System_Boolean_"></a> SetUsesBastionsAsync\(long, long, bool\)

Ticks or clears "this campaign uses Bastions". Only the Owner's live 2024 campaign can be changed, and
it cannot be switched off while other members' Bastions are in it; false (nothing written) otherwise.

```csharp
public Task<bool> SetUsesBastionsAsync(long id, long userId, bool uses)
```

#### Parameters

`id` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`uses` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[bool](https://learn.microsoft.com/dotnet/api/system.boolean)\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_CampaignRepository_TrySetBooksAsync_System_Int64_System_Int64_DndMcpAICsharpFun_Domain_DndVersion_System_Collections_Generic_IReadOnlyList_System_String__"></a> TrySetBooksAsync\(long, long, DndVersion, IReadOnlyList<string\>\)

`SetBooksAsync` with the reason when nothing was changed, so the Settings tab can say why.

```csharp
public Task<OwnerEditResult> TrySetBooksAsync(long id, long userId, DndVersion edition, IReadOnlyList<string> allowedBookKeys)
```

#### Parameters

`id` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`allowedBookKeys` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[OwnerEditResult](DndMcpAICsharpFun.Features.Campaigns.OwnerEditResult.md)\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_CampaignRepository_TrySetUsesBastionsAsync_System_Int64_System_Int64_System_Boolean_"></a> TrySetUsesBastionsAsync\(long, long, bool\)

`SetUsesBastionsAsync` with the reason when nothing was changed.

```csharp
public Task<OwnerEditResult> TrySetUsesBastionsAsync(long id, long userId, bool uses)
```

#### Parameters

`id` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`uses` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[OwnerEditResult](DndMcpAICsharpFun.Features.Campaigns.OwnerEditResult.md)\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_CampaignRepository_TrySetUsesEncumbranceAsync_System_Int64_System_Int64_System_Boolean_"></a> TrySetUsesEncumbranceAsync\(long, long, bool\)

Switches the variant Encumbrance. Only the Owner's live 2014 campaign can be changed, and not during a fight.

```csharp
public Task<OwnerEditResult> TrySetUsesEncumbranceAsync(long id, long userId, bool uses)
```

#### Parameters

`id` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`uses` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[OwnerEditResult](DndMcpAICsharpFun.Features.Campaigns.OwnerEditResult.md)\>

