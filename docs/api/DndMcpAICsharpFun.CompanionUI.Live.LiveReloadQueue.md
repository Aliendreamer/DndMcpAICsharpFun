# <a id="DndMcpAICsharpFun_CompanionUI_Live_LiveReloadQueue"></a> Class LiveReloadQueue

Namespace: [DndMcpAICsharpFun.CompanionUI.Live](DndMcpAICsharpFun.CompanionUI.Live.md)  
Assembly: DndMcpAICsharpFun.dll  

Runs a page's live reloads one at a time. Messages that arrive during a reload wait: repeats of a part become one,
and a catch-up replaces everything waiting. The reload runs inside the caller's own call, so it keeps the page's user.

```csharp
public sealed class LiveReloadQueue : IDisposable
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[LiveReloadQueue](DndMcpAICsharpFun.CompanionUI.Live.LiveReloadQueue.md)

#### Implements

[IDisposable](https://learn.microsoft.com/dotnet/api/system.idisposable)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_CompanionUI_Live_LiveReloadQueue__ctor_Microsoft_Extensions_Logging_ILogger_"></a> LiveReloadQueue\(ILogger?\)

Runs a page's live reloads one at a time. Messages that arrive during a reload wait: repeats of a part become one,
and a catch-up replaces everything waiting. The reload runs inside the caller's own call, so it keeps the page's user.

```csharp
public LiveReloadQueue(ILogger? logger = null)
```

#### Parameters

`logger` [ILogger](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.ilogger)?

## Methods

### <a id="DndMcpAICsharpFun_CompanionUI_Live_LiveReloadQueue_Dispose"></a> Dispose\(\)

Performs application-defined tasks associated with freeing, releasing, or resetting unmanaged resources.

```csharp
public void Dispose()
```

### <a id="DndMcpAICsharpFun_CompanionUI_Live_LiveReloadQueue_PostAsync_DndMcpAICsharpFun_CompanionUI_Live_LiveChange_System_Func_DndMcpAICsharpFun_CompanionUI_Live_LiveChange_System_Threading_Tasks_Task__"></a> PostAsync\(LiveChange, Func<LiveChange, Task\>\)

Returns when this call's reload, and any that waited behind it, are done. A call that arrives during a reload
returns at once: the reload already running takes its change.

```csharp
public Task PostAsync(LiveChange change, Func<LiveChange, Task> reload)
```

#### Parameters

`change` [LiveChange](DndMcpAICsharpFun.CompanionUI.Live.LiveChange.md)

`reload` [Func](https://learn.microsoft.com/dotnet/api/system.func\-2)<[LiveChange](DndMcpAICsharpFun.CompanionUI.Live.LiveChange.md), [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)\>

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

