# <a id="DndMcpAICsharpFun_Features_Chat_Routing_QueryRouter"></a> Class QueryRouter

Namespace: [DndMcpAICsharpFun.Features.Chat.Routing](DndMcpAICsharpFun.Features.Chat.Routing.md)  
Assembly: DndMcpAICsharpFun.dll  

Pre-LLM query router (chat-query-router). Classifies a chat query to a tool group and returns the
narrowed tool set (that group's tools ∪ the always-safe core) when confident, else the full set
(the pre-router behavior). It only ever shapes the offered tool list — the LLM turn is unchanged.
A wrong/uncertain classification degrades safely: the always-safe core is always present, so the
model is never stranded.

```csharp
public sealed class QueryRouter
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[QueryRouter](DndMcpAICsharpFun.Features.Chat.Routing.QueryRouter.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Chat_Routing_QueryRouter__ctor_DndMcpAICsharpFun_Features_Embedding_IEmbeddingService_DndMcpAICsharpFun_Features_Chat_Routing_IExemplarIndex_Microsoft_Extensions_Options_IOptions_DndMcpAICsharpFun_Features_Chat_Routing_QueryRouterOptions__Microsoft_Extensions_Logging_ILogger_DndMcpAICsharpFun_Features_Chat_Routing_QueryRouter__"></a> QueryRouter\(IEmbeddingService, IExemplarIndex, IOptions<QueryRouterOptions\>, ILogger<QueryRouter\>\)

Pre-LLM query router (chat-query-router). Classifies a chat query to a tool group and returns the
narrowed tool set (that group's tools ∪ the always-safe core) when confident, else the full set
(the pre-router behavior). It only ever shapes the offered tool list — the LLM turn is unchanged.
A wrong/uncertain classification degrades safely: the always-safe core is always present, so the
model is never stranded.

```csharp
public QueryRouter(IEmbeddingService embeddings, IExemplarIndex exemplars, IOptions<QueryRouterOptions> options, ILogger<QueryRouter> logger)
```

#### Parameters

`embeddings` [IEmbeddingService](DndMcpAICsharpFun.Features.Embedding.IEmbeddingService.md)

`exemplars` [IExemplarIndex](DndMcpAICsharpFun.Features.Chat.Routing.IExemplarIndex.md)

`options` [IOptions](https://learn.microsoft.com/dotnet/api/microsoft.extensions.options.ioptions\-1)<[QueryRouterOptions](DndMcpAICsharpFun.Features.Chat.Routing.QueryRouterOptions.md)\>

`logger` [ILogger](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.ilogger\-1)<[QueryRouter](DndMcpAICsharpFun.Features.Chat.Routing.QueryRouter.md)\>

## Methods

### <a id="DndMcpAICsharpFun_Features_Chat_Routing_QueryRouter_RouteAsync_System_String_System_Collections_Generic_IReadOnlyList_Microsoft_Extensions_AI_AITool__System_Threading_CancellationToken_"></a> RouteAsync\(string, IReadOnlyList<AITool\>, CancellationToken\)

```csharp
public Task<IReadOnlyList<AITool>> RouteAsync(string query, IReadOnlyList<AITool> tools, CancellationToken ct)
```

#### Parameters

`query` [string](https://learn.microsoft.com/dotnet/api/system.string)

`tools` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<AITool\>

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<AITool\>\>

