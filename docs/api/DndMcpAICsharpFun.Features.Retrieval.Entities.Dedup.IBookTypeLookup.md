# <a id="DndMcpAICsharpFun_Features_Retrieval_Entities_Dedup_IBookTypeLookup"></a> Interface IBookTypeLookup

Namespace: [DndMcpAICsharpFun.Features.Retrieval.Entities.Dedup](DndMcpAICsharpFun.Features.Retrieval.Entities.Dedup.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public interface IBookTypeLookup
```

## Methods

### <a id="DndMcpAICsharpFun_Features_Retrieval_Entities_Dedup_IBookTypeLookup_BuildAsync_System_Threading_CancellationToken_"></a> BuildAsync\(CancellationToken\)

```csharp
Task<IReadOnlyDictionary<string, BookType>> BuildAsync(CancellationToken ct = default)
```

#### Parameters

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary\-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [BookType](DndMcpAICsharpFun.Domain.BookType.md)\>\>

