# <a id="DndMcpAICsharpFun_Features_Auth_ViewAs_ViewAsRepository"></a> Class ViewAsRepository

Namespace: [DndMcpAICsharpFun.Features.Auth.ViewAs](DndMcpAICsharpFun.Features.Auth.ViewAs.md)  
Assembly: DndMcpAICsharpFun.dll  

The records of look-only views, and the viewed user's one-line notice about them.

```csharp
public sealed class ViewAsRepository
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[ViewAsRepository](DndMcpAICsharpFun.Features.Auth.ViewAs.ViewAsRepository.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Auth_ViewAs_ViewAsRepository__ctor_Microsoft_EntityFrameworkCore_IDbContextFactory_DndMcpAICsharpFun_Infrastructure_Persistence_AppDbContext__DndMcpAICsharpFun_Infrastructure_Persistence_DbSession_DbSessionContext_System_TimeProvider_ZiggyCreatures_Caching_Fusion_IFusionCache_"></a> ViewAsRepository\(IDbContextFactory<AppDbContext\>, DbSessionContext, TimeProvider, IFusionCache\)

The records of look-only views, and the viewed user's one-line notice about them.

```csharp
public ViewAsRepository(IDbContextFactory<AppDbContext> dbf, DbSessionContext session, TimeProvider clock, IFusionCache cache)
```

#### Parameters

`dbf` [IDbContextFactory](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.idbcontextfactory\-1)<[AppDbContext](DndMcpAICsharpFun.Infrastructure.Persistence.AppDbContext.md)\>

`session` [DbSessionContext](DndMcpAICsharpFun.Infrastructure.Persistence.DbSession.DbSessionContext.md)

`clock` [TimeProvider](https://learn.microsoft.com/dotnet/api/system.timeprovider)

`cache` IFusionCache

## Fields

### <a id="DndMcpAICsharpFun_Features_Auth_ViewAs_ViewAsRepository_CacheName"></a> CacheName

```csharp
public const string CacheName = "view-open"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Methods

### <a id="DndMcpAICsharpFun_Features_Auth_ViewAs_ViewAsRepository_DismissNoticesAsync_System_DateTimeOffset_System_Threading_CancellationToken_"></a> DismissNoticesAsync\(DateTimeOffset, CancellationToken\)

Marks the current user's finished views that started on or before <code class="paramref">shown</code> (the date the notice
showed) as seen; a view that finished after that stays pending.

```csharp
public Task DismissNoticesAsync(DateTimeOffset shown, CancellationToken ct)
```

#### Parameters

`shown` [DateTimeOffset](https://learn.microsoft.com/dotnet/api/system.datetimeoffset)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_Features_Auth_ViewAs_ViewAsRepository_EndAsync_System_Int64_DndMcpAICsharpFun_Domain_ViewEndReason_System_Threading_CancellationToken_"></a> EndAsync\(long, ViewEndReason, CancellationToken\)

Ends a view; nothing changes when it already ended. The one write allowed inside a look-only session, because the
viewing session itself is read-only.

```csharp
public Task EndAsync(long viewId, ViewEndReason reason, CancellationToken ct)
```

#### Parameters

`viewId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`reason` [ViewEndReason](DndMcpAICsharpFun.Domain.ViewEndReason.md)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_Features_Auth_ViewAs_ViewAsRepository_IsOpenAsync_System_Int64_System_Int64_System_Int64_System_Threading_CancellationToken_"></a> IsOpenAsync\(long, long, long, CancellationToken\)

Whether the record exists for this admin and target and has not ended. Cached for 30 seconds; `EndAsync`
removes the entry, so an end made through this process counts at once.

```csharp
public Task<bool> IsOpenAsync(long viewId, long adminId, long targetId, CancellationToken ct)
```

#### Parameters

`viewId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`adminId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`targetId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[bool](https://learn.microsoft.com/dotnet/api/system.boolean)\>

### <a id="DndMcpAICsharpFun_Features_Auth_ViewAs_ViewAsRepository_PendingNoticeAsync_System_Threading_CancellationToken_"></a> PendingNoticeAsync\(CancellationToken\)

The start date of the latest finished view of the current user that they have not dismissed, or null.

```csharp
public Task<DateTimeOffset?> PendingNoticeAsync(CancellationToken ct)
```

#### Parameters

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[DateTimeOffset](https://learn.microsoft.com/dotnet/api/system.datetimeoffset)?\>

### <a id="DndMcpAICsharpFun_Features_Auth_ViewAs_ViewAsRepository_RecentAsync_System_Int32_System_Threading_CancellationToken_"></a> RecentAsync\(int, CancellationToken\)

The latest views, newest first. Only admins see rows (row-level security).

```csharp
public Task<IReadOnlyList<ViewAsListItem>> RecentAsync(int count, CancellationToken ct)
```

#### Parameters

`count` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[ViewAsListItem](DndMcpAICsharpFun.Features.Auth.ViewAs.ViewAsListItem.md)\>\>

### <a id="DndMcpAICsharpFun_Features_Auth_ViewAs_ViewAsRepository_StartAsync_System_Int64_System_Int64_System_Threading_CancellationToken_"></a> StartAsync\(long, long, CancellationToken\)

Records the start of a view. Runs as the admin: row-level security refuses anyone else.

```csharp
public Task<long> StartAsync(long adminId, long targetId, CancellationToken ct)
```

#### Parameters

`adminId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`targetId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[long](https://learn.microsoft.com/dotnet/api/system.int64)\>

