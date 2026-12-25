# <a id="DndMcpAICsharpFun_Features_Live_CampaignAccessCheck"></a> Class CampaignAccessCheck

Namespace: [DndMcpAICsharpFun.Features.Live](DndMcpAICsharpFun.Features.Live.md)  
Assembly: DndMcpAICsharpFun.dll  

The campaign access gate, run as the connection's user so row-level security answers for that user.

```csharp
public sealed class CampaignAccessCheck : ILiveAccessCheck
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[CampaignAccessCheck](DndMcpAICsharpFun.Features.Live.CampaignAccessCheck.md)

#### Implements

[ILiveAccessCheck](DndMcpAICsharpFun.Features.Live.ILiveAccessCheck.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Live_CampaignAccessCheck__ctor_DndMcpAICsharpFun_Features_Campaigns_Access_CampaignAccess_DndMcpAICsharpFun_Infrastructure_Persistence_DbSession_DbSessionContext_"></a> CampaignAccessCheck\(CampaignAccess, DbSessionContext\)

The campaign access gate, run as the connection's user so row-level security answers for that user.

```csharp
public CampaignAccessCheck(CampaignAccess access, DbSessionContext session)
```

#### Parameters

`access` [CampaignAccess](DndMcpAICsharpFun.Features.Campaigns.Access.CampaignAccess.md)

`session` [DbSessionContext](DndMcpAICsharpFun.Infrastructure.Persistence.DbSession.DbSessionContext.md)

## Methods

### <a id="DndMcpAICsharpFun_Features_Live_CampaignAccessCheck_CanSeeAsync_System_Int64_System_Boolean_System_Int64_System_Threading_CancellationToken_"></a> CanSeeAsync\(long, bool, long, CancellationToken\)

```csharp
public Task<bool> CanSeeAsync(long userId, bool isAdmin, long campaignId, CancellationToken ct)
```

#### Parameters

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`isAdmin` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[bool](https://learn.microsoft.com/dotnet/api/system.boolean)\>

