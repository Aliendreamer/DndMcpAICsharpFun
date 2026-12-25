# <a id="DndMcpAICsharpFun_Features_Campaigns_Writes_CampaignWriter"></a> Class CampaignWriter

Namespace: [DndMcpAICsharpFun.Features.Campaigns.Writes](DndMcpAICsharpFun.Features.Campaigns.Writes.md)  
Assembly: DndMcpAICsharpFun.dll  

The steps every campaign write takes: run the change, read a database refusal as a result, and tell open pages about
a saved change once, after it is stored. Anything else (<code>LookOnlyException</code>, cancellation, other database errors)
reaches the caller unchanged.

```csharp
public sealed class CampaignWriter
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[CampaignWriter](DndMcpAICsharpFun.Features.Campaigns.Writes.CampaignWriter.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Campaigns_Writes_CampaignWriter__ctor_Microsoft_EntityFrameworkCore_IDbContextFactory_DndMcpAICsharpFun_Infrastructure_Persistence_AppDbContext__DndMcpAICsharpFun_Features_Live_ILiveAnnouncer_"></a> CampaignWriter\(IDbContextFactory<AppDbContext\>, ILiveAnnouncer?\)

The steps every campaign write takes: run the change, read a database refusal as a result, and tell open pages about
a saved change once, after it is stored. Anything else (<code>LookOnlyException</code>, cancellation, other database errors)
reaches the caller unchanged.

```csharp
public CampaignWriter(IDbContextFactory<AppDbContext> dbf, ILiveAnnouncer? live)
```

#### Parameters

`dbf` [IDbContextFactory](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.idbcontextfactory\-1)<[AppDbContext](DndMcpAICsharpFun.Infrastructure.Persistence.AppDbContext.md)\>

`live` [ILiveAnnouncer](DndMcpAICsharpFun.Features.Live.ILiveAnnouncer.md)?

## Methods

### <a id="DndMcpAICsharpFun_Features_Campaigns_Writes_CampaignWriter_RunAsync__1_System_Func_DndMcpAICsharpFun_Infrastructure_Persistence_AppDbContext_System_Threading_Tasks_Task_DndMcpAICsharpFun_Features_Campaigns_Writes_Change___0____System_Func___0_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Campaigns_Writes_LiveSignal___System_Threading_CancellationToken_"></a> RunAsync<T\>\(Func<AppDbContext, Task<Change<T\>\>\>, Func<T, IReadOnlyList<LiveSignal\>\>, CancellationToken\)

For a change that is one statement or one <code>SaveChangesAsync</code>.

```csharp
public Task<WriteResult<T>> RunAsync<T>(Func<AppDbContext, Task<Change<T>>> change, Func<T, IReadOnlyList<LiveSignal>> announce, CancellationToken ct)
```

#### Parameters

`change` [Func](https://learn.microsoft.com/dotnet/api/system.func\-2)<[AppDbContext](DndMcpAICsharpFun.Infrastructure.Persistence.AppDbContext.md), [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[Change](DndMcpAICsharpFun.Features.Campaigns.Writes.Change\-1.md)<T\>\>\>

`announce` [Func](https://learn.microsoft.com/dotnet/api/system.func\-2)<T, [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[LiveSignal](DndMcpAICsharpFun.Features.Campaigns.Writes.LiveSignal.md)\>\>

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[WriteResult](DndMcpAICsharpFun.Features.Campaigns.Writes.WriteResult\-1.md)<T\>\>

#### Type Parameters

`T` 

### <a id="DndMcpAICsharpFun_Features_Campaigns_Writes_CampaignWriter_RunInTransactionAsync__1_System_Func_DndMcpAICsharpFun_Infrastructure_Persistence_AppDbContext_System_Threading_Tasks_Task_DndMcpAICsharpFun_Features_Campaigns_Writes_Change___0____System_Func___0_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Campaigns_Writes_LiveSignal___System_Threading_CancellationToken_"></a> RunInTransactionAsync<T\>\(Func<AppDbContext, Task<Change<T\>\>\>, Func<T, IReadOnlyList<LiveSignal\>\>, CancellationToken\)

For a change of several statements: they run in one transaction, committed only for a change that is done. After a
lost connection <code class="paramref">change</code> runs again from the start (with an empty change tracker), so it must not
keep state from an earlier try.

```csharp
public Task<WriteResult<T>> RunInTransactionAsync<T>(Func<AppDbContext, Task<Change<T>>> change, Func<T, IReadOnlyList<LiveSignal>> announce, CancellationToken ct)
```

#### Parameters

`change` [Func](https://learn.microsoft.com/dotnet/api/system.func\-2)<[AppDbContext](DndMcpAICsharpFun.Infrastructure.Persistence.AppDbContext.md), [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[Change](DndMcpAICsharpFun.Features.Campaigns.Writes.Change\-1.md)<T\>\>\>

`announce` [Func](https://learn.microsoft.com/dotnet/api/system.func\-2)<T, [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[LiveSignal](DndMcpAICsharpFun.Features.Campaigns.Writes.LiveSignal.md)\>\>

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[WriteResult](DndMcpAICsharpFun.Features.Campaigns.Writes.WriteResult\-1.md)<T\>\>

#### Type Parameters

`T` 

