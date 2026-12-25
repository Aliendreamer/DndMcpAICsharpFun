# <a id="DndMcpAICsharpFun_Features_Auth_Admin_UserCampaignLookup"></a> Class UserCampaignLookup

Namespace: [DndMcpAICsharpFun.Features.Auth.Admin](DndMcpAICsharpFun.Features.Auth.Admin.md)  
Assembly: DndMcpAICsharpFun.dll  

Lists the campaigns a user is a member of (any status), so open pages can be told when an account is deleted or restored.
Administration has no signed-in user inside those campaigns, so the read runs in system mode (named and logged).

```csharp
public sealed class UserCampaignLookup
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[UserCampaignLookup](DndMcpAICsharpFun.Features.Auth.Admin.UserCampaignLookup.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Auth_Admin_UserCampaignLookup__ctor_Microsoft_EntityFrameworkCore_IDbContextFactory_DndMcpAICsharpFun_Infrastructure_Persistence_AppDbContext__DndMcpAICsharpFun_Infrastructure_Persistence_DbSession_DbSessionContext_"></a> UserCampaignLookup\(IDbContextFactory<AppDbContext\>, DbSessionContext\)

Lists the campaigns a user is a member of (any status), so open pages can be told when an account is deleted or restored.
Administration has no signed-in user inside those campaigns, so the read runs in system mode (named and logged).

```csharp
public UserCampaignLookup(IDbContextFactory<AppDbContext> dbf, DbSessionContext session)
```

#### Parameters

`dbf` [IDbContextFactory](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.idbcontextfactory\-1)<[AppDbContext](DndMcpAICsharpFun.Infrastructure.Persistence.AppDbContext.md)\>

`session` [DbSessionContext](DndMcpAICsharpFun.Infrastructure.Persistence.DbSession.DbSessionContext.md)

## Methods

### <a id="DndMcpAICsharpFun_Features_Auth_Admin_UserCampaignLookup_CampaignIdsAsync_System_Int64_System_Threading_CancellationToken_"></a> CampaignIdsAsync\(long, CancellationToken\)

```csharp
public Task<List<long>> CampaignIdsAsync(long userId, CancellationToken ct)
```

#### Parameters

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list\-1)<[long](https://learn.microsoft.com/dotnet/api/system.int64)\>\>

