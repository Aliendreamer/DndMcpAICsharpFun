# <a id="DndMcpAICsharpFun_Features_Retrieval_IReranker"></a> Interface IReranker

Namespace: [DndMcpAICsharpFun.Features.Retrieval](DndMcpAICsharpFun.Features.Retrieval.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public interface IReranker
```

## Properties

### <a id="DndMcpAICsharpFun_Features_Retrieval_IReranker_Enabled"></a> Enabled

```csharp
bool Enabled { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

## Methods

### <a id="DndMcpAICsharpFun_Features_Retrieval_IReranker_RerankAsync_System_String_System_Collections_Generic_IReadOnlyList_System_String__System_Threading_CancellationToken_"></a> RerankAsync\(string, IReadOnlyList<string\>, CancellationToken\)

```csharp
Task<float[]> RerankAsync(string query, IReadOnlyList<string> passages, CancellationToken ct)
```

#### Parameters

`query` [string](https://learn.microsoft.com/dotnet/api/system.string)

`passages` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[float](https://learn.microsoft.com/dotnet/api/system.single)\[\]\>

