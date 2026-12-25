# <a id="DndMcpAICsharpFun_Features_BookPages_BookFileLocator"></a> Class BookFileLocator

Namespace: [DndMcpAICsharpFun.Features.BookPages](DndMcpAICsharpFun.Features.BookPages.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed class BookFileLocator : IBookFileLocator
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[BookFileLocator](DndMcpAICsharpFun.Features.BookPages.BookFileLocator.md)

#### Implements

[IBookFileLocator](DndMcpAICsharpFun.Features.BookPages.IBookFileLocator.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_BookPages_BookFileLocator__ctor_DndMcpAICsharpFun_Features_Ingestion_Tracking_IIngestionTracker_"></a> BookFileLocator\(IIngestionTracker\)

```csharp
public BookFileLocator(IIngestionTracker tracker)
```

#### Parameters

`tracker` [IIngestionTracker](DndMcpAICsharpFun.Features.Ingestion.Tracking.IIngestionTracker.md)

## Methods

### <a id="DndMcpAICsharpFun_Features_BookPages_BookFileLocator_FindPdfAsync_System_String_System_Threading_CancellationToken_"></a> FindPdfAsync\(string, CancellationToken\)

Absolute path of an existing PDF for <code class="paramref">key</code>, or null.

```csharp
public Task<string?> FindPdfAsync(string key, CancellationToken ct)
```

#### Parameters

`key` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)?\>

### <a id="DndMcpAICsharpFun_Features_BookPages_BookFileLocator_IsRecordOf_DndMcpAICsharpFun_Domain_IngestionRecord_System_String_"></a> IsRecordOf\(IngestionRecord, string\)

Whether a readable ingestion record (`IsReadable`) is the book with catalog key <code class="paramref">key</code>.

```csharp
public static bool IsRecordOf(IngestionRecord r, string key)
```

#### Parameters

`r` [IngestionRecord](DndMcpAICsharpFun.Domain.IngestionRecord.md)

`key` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

