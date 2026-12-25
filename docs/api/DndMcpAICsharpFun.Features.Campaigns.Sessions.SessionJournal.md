# <a id="DndMcpAICsharpFun_Features_Campaigns_Sessions_SessionJournal"></a> Class SessionJournal

Namespace: [DndMcpAICsharpFun.Features.Campaigns.Sessions](DndMcpAICsharpFun.Features.Campaigns.Sessions.md)  
Assembly: DndMcpAICsharpFun.dll  

What happened in a session, in order. Every source is read as the caller, so each keeps its own rule, and nothing
says how much the caller cannot see.

```csharp
public sealed class SessionJournal
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[SessionJournal](DndMcpAICsharpFun.Features.Campaigns.Sessions.SessionJournal.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Campaigns_Sessions_SessionJournal__ctor_Microsoft_EntityFrameworkCore_IDbContextFactory_DndMcpAICsharpFun_Infrastructure_Persistence_AppDbContext__DndMcpAICsharpFun_Features_Campaigns_Access_CampaignAccess_"></a> SessionJournal\(IDbContextFactory<AppDbContext\>, CampaignAccess\)

What happened in a session, in order. Every source is read as the caller, so each keeps its own rule, and nothing
says how much the caller cannot see.

```csharp
public SessionJournal(IDbContextFactory<AppDbContext> dbf, CampaignAccess access)
```

#### Parameters

`dbf` [IDbContextFactory](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.idbcontextfactory\-1)<[AppDbContext](DndMcpAICsharpFun.Infrastructure.Persistence.AppDbContext.md)\>

`access` [CampaignAccess](DndMcpAICsharpFun.Features.Campaigns.Access.CampaignAccess.md)

## Methods

### <a id="DndMcpAICsharpFun_Features_Campaigns_Sessions_SessionJournal_ReadAsync_System_Int64_System_Int64_System_Int64_System_Threading_CancellationToken_"></a> ReadAsync\(long, long, long, CancellationToken\)

Null when the session is gone or the caller may not read it.

```csharp
public Task<IReadOnlyList<JournalItem>?> ReadAsync(long userId, long campaignId, long sessionId, CancellationToken ct)
```

#### Parameters

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`sessionId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[JournalItem](DndMcpAICsharpFun.Features.Campaigns.Sessions.JournalItem.md)\>?\>

