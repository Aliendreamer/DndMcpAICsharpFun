# <a id="DndMcpAICsharpFun_Features_Admin_Books_BookJobProgressReporter"></a> Class BookJobProgressReporter

Namespace: [DndMcpAICsharpFun.Features.Admin.Books](DndMcpAICsharpFun.Features.Admin.Books.md)  
Assembly: DndMcpAICsharpFun.dll  

Forwards a job's progress to `BookJobTracker` synchronously (not <code>Progress&lt;T&gt;</code>, which posts).

```csharp
public sealed class BookJobProgressReporter : IProgress<BookJobProgress>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[BookJobProgressReporter](DndMcpAICsharpFun.Features.Admin.Books.BookJobProgressReporter.md)

#### Implements

[IProgress<BookJobProgress\>](https://learn.microsoft.com/dotnet/api/system.iprogress\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Admin_Books_BookJobProgressReporter__ctor_DndMcpAICsharpFun_Features_Admin_Books_BookJobTracker_System_Int32_"></a> BookJobProgressReporter\(BookJobTracker, int\)

Forwards a job's progress to `BookJobTracker` synchronously (not <code>Progress&lt;T&gt;</code>, which posts).

```csharp
public BookJobProgressReporter(BookJobTracker jobs, int bookId)
```

#### Parameters

`jobs` [BookJobTracker](DndMcpAICsharpFun.Features.Admin.Books.BookJobTracker.md)

`bookId` [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Methods

### <a id="DndMcpAICsharpFun_Features_Admin_Books_BookJobProgressReporter_Report_DndMcpAICsharpFun_Features_Ingestion_BookJobProgress_"></a> Report\(BookJobProgress\)

Reports a progress update.

```csharp
public void Report(BookJobProgress p)
```

#### Parameters

`p` [BookJobProgress](DndMcpAICsharpFun.Features.Ingestion.BookJobProgress.md)

