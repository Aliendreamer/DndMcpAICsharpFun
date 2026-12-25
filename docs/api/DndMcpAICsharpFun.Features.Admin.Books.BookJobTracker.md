# <a id="DndMcpAICsharpFun_Features_Admin_Books_BookJobTracker"></a> Class BookJobTracker

Namespace: [DndMcpAICsharpFun.Features.Admin.Books](DndMcpAICsharpFun.Features.Admin.Books.md)  
Assembly: DndMcpAICsharpFun.dll  

Live per-book job state (singleton, thread-safe: called from background workers and Blazor circuits) plus
persistence of each book's last outcome. Complete/Fail always persist, even when no job is held here
(a queue job started by an HTTP route); they also clear the running state if there is one.

```csharp
public sealed class BookJobTracker
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[BookJobTracker](DndMcpAICsharpFun.Features.Admin.Books.BookJobTracker.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Admin_Books_BookJobTracker__ctor_Microsoft_Extensions_DependencyInjection_IServiceScopeFactory_System_TimeProvider_Microsoft_Extensions_Logging_ILogger_DndMcpAICsharpFun_Features_Admin_Books_BookJobTracker__"></a> BookJobTracker\(IServiceScopeFactory, TimeProvider, ILogger<BookJobTracker\>\)

Live per-book job state (singleton, thread-safe: called from background workers and Blazor circuits) plus
persistence of each book's last outcome. Complete/Fail always persist, even when no job is held here
(a queue job started by an HTTP route); they also clear the running state if there is one.

```csharp
public BookJobTracker(IServiceScopeFactory scopeFactory, TimeProvider time, ILogger<BookJobTracker> logger)
```

#### Parameters

`scopeFactory` [IServiceScopeFactory](https://learn.microsoft.com/dotnet/api/microsoft.extensions.dependencyinjection.iservicescopefactory)

`time` [TimeProvider](https://learn.microsoft.com/dotnet/api/system.timeprovider)

`logger` [ILogger](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.ilogger\-1)<[BookJobTracker](DndMcpAICsharpFun.Features.Admin.Books.BookJobTracker.md)\>

## Properties

### <a id="DndMcpAICsharpFun_Features_Admin_Books_BookJobTracker_LastRenderAll"></a> LastRenderAll

How the most recent render-all job ended (since the app started), or null.

```csharp
public RenderAllOutcome? LastRenderAll { get; }
```

#### Property Value

 [RenderAllOutcome](DndMcpAICsharpFun.Features.Admin.Books.RenderAllOutcome.md)?

### <a id="DndMcpAICsharpFun_Features_Admin_Books_BookJobTracker_RenderAll"></a> RenderAll

The running app-wide render-all job, or null.

```csharp
public RenderAllState? RenderAll { get; }
```

#### Property Value

 [RenderAllState](DndMcpAICsharpFun.Features.Admin.Books.RenderAllState.md)?

## Methods

### <a id="DndMcpAICsharpFun_Features_Admin_Books_BookJobTracker_CompleteAsync_System_Int32_System_String_System_Threading_CancellationToken_"></a> CompleteAsync\(int, string, CancellationToken\)

Ends the held job successfully. Logs a warning and does nothing when no job is held (the action is unknown).

```csharp
public Task CompleteAsync(int bookId, string summary, CancellationToken ct = default)
```

#### Parameters

`bookId` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`summary` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_Features_Admin_Books_BookJobTracker_CompleteAsync_System_Int32_DndMcpAICsharpFun_Domain_BookAction_System_String_System_Threading_CancellationToken_"></a> CompleteAsync\(int, BookAction, string, CancellationToken\)

Persists the outcome of <code class="paramref">action</code>, whether or not a job is held for the book.

```csharp
public Task CompleteAsync(int bookId, BookAction action, string summary, CancellationToken ct = default)
```

#### Parameters

`bookId` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`action` [BookAction](DndMcpAICsharpFun.Domain.BookAction.md)

`summary` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_Features_Admin_Books_BookJobTracker_EndRenderAll_System_Boolean_System_String_"></a> EndRenderAll\(bool, string\)

Frees the render-all slot and records the outcome; does nothing when the slot is not held.

```csharp
public void EndRenderAll(bool ok, string message)
```

#### Parameters

`ok` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`message` [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Admin_Books_BookJobTracker_FailAsync_System_Int32_System_String_System_Threading_CancellationToken_"></a> FailAsync\(int, string, CancellationToken\)

Ends the held job as failed. Logs a warning and does nothing when no job is held (the action is unknown).

```csharp
public Task FailAsync(int bookId, string error, CancellationToken ct = default)
```

#### Parameters

`bookId` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`error` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_Features_Admin_Books_BookJobTracker_FailAsync_System_Int32_DndMcpAICsharpFun_Domain_BookAction_System_String_System_Threading_CancellationToken_"></a> FailAsync\(int, BookAction, string, CancellationToken\)

Persists the failure of <code class="paramref">action</code>, whether or not a job is held for the book.

```csharp
public Task FailAsync(int bookId, BookAction action, string error, CancellationToken ct = default)
```

#### Parameters

`bookId` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`action` [BookAction](DndMcpAICsharpFun.Domain.BookAction.md)

`error` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_Features_Admin_Books_BookJobTracker_Queued_System_Int32_DndMcpAICsharpFun_Domain_BookAction_"></a> Queued\(int, BookAction\)

Work was put in a queue: call before the worker can take it.

```csharp
public void Queued(int bookId, BookAction action)
```

#### Parameters

`bookId` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`action` [BookAction](DndMcpAICsharpFun.Domain.BookAction.md)

### <a id="DndMcpAICsharpFun_Features_Admin_Books_BookJobTracker_Report_System_Int32_System_Int32_System_Int32_System_String_"></a> Report\(int, int, int, string?\)

```csharp
public void Report(int bookId, int done, int total, string? note)
```

#### Parameters

`bookId` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`done` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`total` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`note` [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_Admin_Books_BookJobTracker_ReportRenderAll_System_Int32_System_Int32_System_String_"></a> ReportRenderAll\(int, int, string?\)

Updates the render-all progress; does nothing when the slot is not held.

```csharp
public void ReportRenderAll(int booksDone, int booksTotal, string? currentBook)
```

#### Parameters

`booksDone` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`booksTotal` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`currentBook` [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_Admin_Books_BookJobTracker_Snapshot"></a> Snapshot\(\)

```csharp
public IReadOnlyDictionary<int, BookJobState> Snapshot()
```

#### Returns

 [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary\-2)<[int](https://learn.microsoft.com/dotnet/api/system.int32), [BookJobState](DndMcpAICsharpFun.Features.Admin.Books.BookJobState.md)\>

### <a id="DndMcpAICsharpFun_Features_Admin_Books_BookJobTracker_StartedAsync_System_Int32_DndMcpAICsharpFun_Domain_BookAction_"></a> StartedAsync\(int, BookAction\)

A queue took the work (or refused it): it no longer waits.

```csharp
public Task StartedAsync(int bookId, BookAction action)
```

#### Parameters

`bookId` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`action` [BookAction](DndMcpAICsharpFun.Domain.BookAction.md)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_Features_Admin_Books_BookJobTracker_TryStart_System_Int32_DndMcpAICsharpFun_Domain_BookAction_"></a> TryStart\(int, BookAction\)

Starts a job; false when one is already running for that book.

```csharp
public bool TryStart(int bookId, BookAction action)
```

#### Parameters

`bookId` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`action` [BookAction](DndMcpAICsharpFun.Domain.BookAction.md)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Admin_Books_BookJobTracker_TryStartRenderAll"></a> TryStartRenderAll\(\)

Takes the render-all slot; false when it is already held.

```csharp
public bool TryStartRenderAll()
```

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Admin_Books_BookJobTracker_Changed"></a> Changed

Raised after a job starts, reports progress or ends. Handlers run on the caller's thread.

```csharp
public event Action? Changed
```

#### Event Type

 [Action](https://learn.microsoft.com/dotnet/api/system.action)?

### <a id="DndMcpAICsharpFun_Features_Admin_Books_BookJobTracker_Ended"></a> Ended

Raised after a job's outcome was persisted (Complete/Fail), i.e. after a book record changed.

```csharp
public event Action? Ended
```

#### Event Type

 [Action](https://learn.microsoft.com/dotnet/api/system.action)?

