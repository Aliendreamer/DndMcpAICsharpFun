# <a id="DndMcpAICsharpFun_Features_Retrieval_Entities_Dedup_BookTypeLookup"></a> Class BookTypeLookup

Namespace: [DndMcpAICsharpFun.Features.Retrieval.Entities.Dedup](DndMcpAICsharpFun.Features.Retrieval.Entities.Dedup.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed class BookTypeLookup : IBookTypeLookup
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[BookTypeLookup](DndMcpAICsharpFun.Features.Retrieval.Entities.Dedup.BookTypeLookup.md)

#### Implements

[IBookTypeLookup](DndMcpAICsharpFun.Features.Retrieval.Entities.Dedup.IBookTypeLookup.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Retrieval_Entities_Dedup_BookTypeLookup__ctor_DndMcpAICsharpFun_Features_Ingestion_Tracking_IIngestionTracker_"></a> BookTypeLookup\(IIngestionTracker\)

```csharp
public BookTypeLookup(IIngestionTracker tracker)
```

#### Parameters

`tracker` [IIngestionTracker](DndMcpAICsharpFun.Features.Ingestion.Tracking.IIngestionTracker.md)

## Methods

### <a id="DndMcpAICsharpFun_Features_Retrieval_Entities_Dedup_BookTypeLookup_Build_System_Collections_Generic_IEnumerable_DndMcpAICsharpFun_Domain_IngestionRecord__"></a> Build\(IEnumerable<IngestionRecord\>\)

```csharp
public static IReadOnlyDictionary<string, BookType> Build(IEnumerable<IngestionRecord> records)
```

#### Parameters

`records` [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable\-1)<[IngestionRecord](DndMcpAICsharpFun.Domain.IngestionRecord.md)\>

#### Returns

 [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary\-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [BookType](DndMcpAICsharpFun.Domain.BookType.md)\>

### <a id="DndMcpAICsharpFun_Features_Retrieval_Entities_Dedup_BookTypeLookup_BuildAsync_System_Threading_CancellationToken_"></a> BuildAsync\(CancellationToken\)

```csharp
public Task<IReadOnlyDictionary<string, BookType>> BuildAsync(CancellationToken ct = default)
```

#### Parameters

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary\-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [BookType](DndMcpAICsharpFun.Domain.BookType.md)\>\>

