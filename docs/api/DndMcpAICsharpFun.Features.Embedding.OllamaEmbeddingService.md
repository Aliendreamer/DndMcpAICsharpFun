# <a id="DndMcpAICsharpFun_Features_Embedding_OllamaEmbeddingService"></a> Class OllamaEmbeddingService

Namespace: [DndMcpAICsharpFun.Features.Embedding](DndMcpAICsharpFun.Features.Embedding.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed class OllamaEmbeddingService : IEmbeddingService
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[OllamaEmbeddingService](DndMcpAICsharpFun.Features.Embedding.OllamaEmbeddingService.md)

#### Implements

[IEmbeddingService](DndMcpAICsharpFun.Features.Embedding.IEmbeddingService.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Embedding_OllamaEmbeddingService__ctor_Microsoft_Extensions_AI_IEmbeddingGenerator_System_String_Microsoft_Extensions_AI_Embedding_System_Single___Microsoft_Extensions_Options_IOptions_DndMcpAICsharpFun_Infrastructure_Ollama_OllamaOptions__Microsoft_Extensions_Logging_ILogger_DndMcpAICsharpFun_Features_Embedding_OllamaEmbeddingService__"></a> OllamaEmbeddingService\(IEmbeddingGenerator<string, Embedding<float\>\>, IOptions<OllamaOptions\>, ILogger<OllamaEmbeddingService\>\)

```csharp
public OllamaEmbeddingService(IEmbeddingGenerator<string, Embedding<float>> generator, IOptions<OllamaOptions> options, ILogger<OllamaEmbeddingService> logger)
```

#### Parameters

`generator` IEmbeddingGenerator<[string](https://learn.microsoft.com/dotnet/api/system.string), Embedding<[float](https://learn.microsoft.com/dotnet/api/system.single)\>\>

`options` [IOptions](https://learn.microsoft.com/dotnet/api/microsoft.extensions.options.ioptions\-1)<[OllamaOptions](DndMcpAICsharpFun.Infrastructure.Ollama.OllamaOptions.md)\>

`logger` [ILogger](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.ilogger\-1)<[OllamaEmbeddingService](DndMcpAICsharpFun.Features.Embedding.OllamaEmbeddingService.md)\>

## Methods

### <a id="DndMcpAICsharpFun_Features_Embedding_OllamaEmbeddingService_EmbedAsync_System_Collections_Generic_IList_System_String__System_Threading_CancellationToken_"></a> EmbedAsync\(IList<string\>, CancellationToken\)

```csharp
public Task<IList<float[]>> EmbedAsync(IList<string> texts, CancellationToken ct = default)
```

#### Parameters

`texts` [IList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ilist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ilist\-1)<[float](https://learn.microsoft.com/dotnet/api/system.single)\[\]\>\>

