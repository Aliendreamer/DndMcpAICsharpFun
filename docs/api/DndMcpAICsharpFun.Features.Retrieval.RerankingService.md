# <a id="DndMcpAICsharpFun_Features_Retrieval_RerankingService"></a> Class RerankingService

Namespace: [DndMcpAICsharpFun.Features.Retrieval](DndMcpAICsharpFun.Features.Retrieval.md)  
Assembly: DndMcpAICsharpFun.dll  

Generic shared reranking service. Wraps `IReranker` so all retrieval paths
(prose, entity, fused) share one code path. When reranking is unavailable (globally
disabled, per-channel disabled, or model not loaded) returns the first N candidates
unchanged.

```csharp
public sealed class RerankingService
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[RerankingService](DndMcpAICsharpFun.Features.Retrieval.RerankingService.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Retrieval_RerankingService__ctor_DndMcpAICsharpFun_Features_Retrieval_IReranker_Microsoft_Extensions_Options_IOptions_DndMcpAICsharpFun_Features_Retrieval_RerankerOptions__"></a> RerankingService\(IReranker, IOptions<RerankerOptions\>\)

Generic shared reranking service. Wraps `IReranker` so all retrieval paths
(prose, entity, fused) share one code path. When reranking is unavailable (globally
disabled, per-channel disabled, or model not loaded) returns the first N candidates
unchanged.

```csharp
public RerankingService(IReranker reranker, IOptions<RerankerOptions> options)
```

#### Parameters

`reranker` [IReranker](DndMcpAICsharpFun.Features.Retrieval.IReranker.md)

`options` [IOptions](https://learn.microsoft.com/dotnet/api/microsoft.extensions.options.ioptions\-1)<[RerankerOptions](DndMcpAICsharpFun.Features.Retrieval.RerankerOptions.md)\>

## Methods

### <a id="DndMcpAICsharpFun_Features_Retrieval_RerankingService_RerankAsync__1_System_String_System_Collections_Generic_IReadOnlyList___0__System_Func___0_System_String__System_Int32_System_Threading_CancellationToken_"></a> RerankAsync<T\>\(string, IReadOnlyList<T\>, Func<T, string\>, int, CancellationToken\)

Reranks <code class="paramref">candidates</code> for <code class="paramref">query</code> using
<code class="paramref">getText</code> to extract passage text, then returns the top
<code class="paramref">finalTopN</code> by cross-encoder score.
When reranking is disabled the first <code class="paramref">finalTopN</code> candidates
are returned in their original order without any model invocation.

```csharp
public Task<IReadOnlyList<T>> RerankAsync<T>(string query, IReadOnlyList<T> candidates, Func<T, string> getText, int finalTopN, CancellationToken ct)
```

#### Parameters

`query` [string](https://learn.microsoft.com/dotnet/api/system.string)

`candidates` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<T\>

`getText` [Func](https://learn.microsoft.com/dotnet/api/system.func\-2)<T, [string](https://learn.microsoft.com/dotnet/api/system.string)\>

`finalTopN` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<T\>\>

#### Type Parameters

`T` 

### <a id="DndMcpAICsharpFun_Features_Retrieval_RerankingService_RerankByPieceAsync__1_System_String_System_Collections_Generic_IReadOnlyList___0__System_Func___0_System_String__System_Int32_System_Threading_CancellationToken_"></a> RerankByPieceAsync<T\>\(string, IReadOnlyList<T\>, Func<T, string\>, int, CancellationToken\)

Reranks candidates whose text is longer than the cross-encoder reads: each is scored by its best piece. At most
`MaxPiecesScored` pieces per candidate are scored: the first, and those holding the most query words.
Without a reranker the original order stays and the piece with the most query words is the best one.

```csharp
public Task<IReadOnlyList<(T Candidate, TextPiece Best)>> RerankByPieceAsync<T>(string query, IReadOnlyList<T> candidates, Func<T, string> getText, int finalTopN, CancellationToken ct)
```

#### Parameters

`query` [string](https://learn.microsoft.com/dotnet/api/system.string)

`candidates` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<T\>

`getText` [Func](https://learn.microsoft.com/dotnet/api/system.func\-2)<T, [string](https://learn.microsoft.com/dotnet/api/system.string)\>

`finalTopN` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<\(T [Candidate](https://learn.microsoft.com/dotnet/api/system.valuetuple\-\-\-0,dndmcpaicsharpfun.features.entities.canonicaltext.textpiece\-.candidate), [TextPiece](DndMcpAICsharpFun.Features.Entities.CanonicalText.TextPiece.md) [Best](https://learn.microsoft.com/dotnet/api/system.valuetuple\-\-\-0,dndmcpaicsharpfun.features.entities.canonicaltext.textpiece\-.best)\)\>\>

#### Type Parameters

`T` 

