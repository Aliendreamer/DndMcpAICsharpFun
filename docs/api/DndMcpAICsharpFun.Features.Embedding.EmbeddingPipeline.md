# <a id="DndMcpAICsharpFun_Features_Embedding_EmbeddingPipeline"></a> Class EmbeddingPipeline

Namespace: [DndMcpAICsharpFun.Features.Embedding](DndMcpAICsharpFun.Features.Embedding.md)  
Assembly: DndMcpAICsharpFun.dll  

The MEAI embedding pipelines over the Ollama client. Telemetry and logging wrap the model call, so every real call
is a span; bulk ingestion embeds are only traced when asked (thousands of calls per book).

```csharp
public static class EmbeddingPipeline
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[EmbeddingPipeline](DndMcpAICsharpFun.Features.Embedding.EmbeddingPipeline.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_Features_Embedding_EmbeddingPipeline_Build_Microsoft_Extensions_AI_IEmbeddingGenerator_System_String_Microsoft_Extensions_AI_Embedding_System_Single___Microsoft_Extensions_Logging_ILoggerFactory_System_Boolean_"></a> Build\(IEmbeddingGenerator<string, Embedding<float\>\>, ILoggerFactory?, bool\)

```csharp
public static IEmbeddingGenerator<string, Embedding<float>> Build(IEmbeddingGenerator<string, Embedding<float>> inner, ILoggerFactory? loggerFactory, bool traced)
```

#### Parameters

`inner` IEmbeddingGenerator<[string](https://learn.microsoft.com/dotnet/api/system.string), Embedding<[float](https://learn.microsoft.com/dotnet/api/system.single)\>\>

`loggerFactory` [ILoggerFactory](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.iloggerfactory)?

`traced` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

#### Returns

 IEmbeddingGenerator<[string](https://learn.microsoft.com/dotnet/api/system.string), Embedding<[float](https://learn.microsoft.com/dotnet/api/system.single)\>\>

### <a id="DndMcpAICsharpFun_Features_Embedding_EmbeddingPipeline_BuildQuery_Microsoft_Extensions_AI_IEmbeddingGenerator_System_String_Microsoft_Extensions_AI_Embedding_System_Single___Microsoft_Extensions_Logging_ILoggerFactory_ZiggyCreatures_Caching_Fusion_IFusionCache_System_String_System_TimeSpan_Microsoft_Extensions_Logging_ILogger_"></a> BuildQuery\(IEmbeddingGenerator<string, Embedding<float\>\>, ILoggerFactory?, IFusionCache, string, TimeSpan, ILogger\)

The query-time pipeline: always traced, with the cache OUTSIDE telemetry so a hit makes no model span.

```csharp
public static IEmbeddingGenerator<string, Embedding<float>> BuildQuery(IEmbeddingGenerator<string, Embedding<float>> inner, ILoggerFactory? loggerFactory, IFusionCache cache, string model, TimeSpan duration, ILogger logger)
```

#### Parameters

`inner` IEmbeddingGenerator<[string](https://learn.microsoft.com/dotnet/api/system.string), Embedding<[float](https://learn.microsoft.com/dotnet/api/system.single)\>\>

`loggerFactory` [ILoggerFactory](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.iloggerfactory)?

`cache` IFusionCache

`model` [string](https://learn.microsoft.com/dotnet/api/system.string)

`duration` [TimeSpan](https://learn.microsoft.com/dotnet/api/system.timespan)

`logger` [ILogger](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.ilogger)

#### Returns

 IEmbeddingGenerator<[string](https://learn.microsoft.com/dotnet/api/system.string), Embedding<[float](https://learn.microsoft.com/dotnet/api/system.single)\>\>

