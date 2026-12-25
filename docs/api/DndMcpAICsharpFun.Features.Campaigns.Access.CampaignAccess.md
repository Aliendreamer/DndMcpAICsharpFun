# <a id="DndMcpAICsharpFun_Features_Campaigns_Access_CampaignAccess"></a> Class CampaignAccess

Namespace: [DndMcpAICsharpFun.Features.Campaigns.Access](DndMcpAICsharpFun.Features.Campaigns.Access.md)  
Assembly: DndMcpAICsharpFun.dll  

The gate pages, repositories, chat and MCP ask "what may this user do in this campaign?". The role is read on every
call (no cache), so a removed member loses access at once.

```csharp
public sealed class CampaignAccess
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[CampaignAccess](DndMcpAICsharpFun.Features.Campaigns.Access.CampaignAccess.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Campaigns_Access_CampaignAccess__ctor_Microsoft_EntityFrameworkCore_IDbContextFactory_DndMcpAICsharpFun_Infrastructure_Persistence_AppDbContext__DndMcpAICsharpFun_Infrastructure_Persistence_DbSession_DbSessionContext_Microsoft_Extensions_Logging_ILogger_DndMcpAICsharpFun_Features_Campaigns_Access_CampaignAccess__"></a> CampaignAccess\(IDbContextFactory<AppDbContext\>, DbSessionContext, ILogger<CampaignAccess\>\)

The gate pages, repositories, chat and MCP ask "what may this user do in this campaign?". The role is read on every
call (no cache), so a removed member loses access at once.

```csharp
public CampaignAccess(IDbContextFactory<AppDbContext> dbf, DbSessionContext session, ILogger<CampaignAccess> log)
```

#### Parameters

`dbf` [IDbContextFactory](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.idbcontextfactory\-1)<[AppDbContext](DndMcpAICsharpFun.Infrastructure.Persistence.AppDbContext.md)\>

`session` [DbSessionContext](DndMcpAICsharpFun.Infrastructure.Persistence.DbSession.DbSessionContext.md)

`log` [ILogger](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.ilogger\-1)<[CampaignAccess](DndMcpAICsharpFun.Features.Campaigns.Access.CampaignAccess.md)\>

## Methods

### <a id="DndMcpAICsharpFun_Features_Campaigns_Access_CampaignAccess_CanUseHeroSnapshotAsync_System_Int64_System_Int64_System_Threading_CancellationToken_"></a> CanUseHeroSnapshotAsync\(long, long, CancellationToken\)

The snapshot's hero is the caller's own, or the caller is Owner or Co-DM of the hero's campaign.

```csharp
public Task<bool> CanUseHeroSnapshotAsync(long snapshotId, long userId, CancellationToken ct = default)
```

#### Parameters

`snapshotId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[bool](https://learn.microsoft.com/dotnet/api/system.boolean)\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_Access_CampaignAccess_ForAsync_System_Int64_System_Int64_System_Threading_CancellationToken_"></a> ForAsync\(long, long, CancellationToken\)

Null when the campaign does not exist or is hidden from the caller (row-level security reads as not found).

```csharp
public Task<CampaignAccessInfo?> ForAsync(long campaignId, long userId, CancellationToken ct = default)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[CampaignAccessInfo](DndMcpAICsharpFun.Features.Campaigns.Access.CampaignAccessInfo.md)?\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_Access_CampaignAccess_IsSessionUser_System_Int64_"></a> IsSessionUser\(long\)

The gate answers only for the session's own user: row-level security and the admin flag come from the ambient
session, so asking about anyone else (or with no session scope, where the database shows nothing) would mix identities.

```csharp
public bool IsSessionUser(long userId)
```

#### Parameters

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

