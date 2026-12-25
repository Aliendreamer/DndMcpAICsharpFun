# <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_CanonicalBookLocks"></a> Class CanonicalBookLocks

Namespace: [DndMcpAICsharpFun.Features.Ingestion.Programmatic](DndMcpAICsharpFun.Features.Ingestion.Programmatic.md)  
Assembly: DndMcpAICsharpFun.dll  

One writer per book's canonical data (canonical file, overrides, dnd_entities points). Shared by the programmatic
extraction run (around the file swap and ingest) and the review page's saves, so neither can lose the other's write.
Register as a singleton; bounded by the number of registered books.

```csharp
public sealed class CanonicalBookLocks
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[CanonicalBookLocks](DndMcpAICsharpFun.Features.Ingestion.Programmatic.CanonicalBookLocks.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_CanonicalBookLocks_AcquireAsync_System_String_System_Threading_CancellationToken_"></a> AcquireAsync\(string, CancellationToken\)

Waits for the book's lock; dispose the result to release it.

```csharp
public Task<IDisposable> AcquireAsync(string bookSlug, CancellationToken ct)
```

#### Parameters

`bookSlug` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IDisposable](https://learn.microsoft.com/dotnet/api/system.idisposable)\>

