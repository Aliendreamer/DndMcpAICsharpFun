# <a id="DndMcpAICsharpFun_Features_Embedding_FusionEmbeddingCache"></a> Class FusionEmbeddingCache

Namespace: [DndMcpAICsharpFun.Features.Embedding](DndMcpAICsharpFun.Features.Embedding.md)  
Assembly: DndMcpAICsharpFun.dll  

MEAI's caching embedding generator backed by FusionCache. The key is <code>emb:{model}:{sha256(text)}</code>; the text is
already truncated by the caller, so equal prompts share an entry. A cache failure is logged and the model is called:
it must never fail a search.

```csharp
public sealed class FusionEmbeddingCache : CachingEmbeddingGenerator<string, Embedding<float>>, IEmbeddingGenerator<string, Embedding<float>>, IEmbeddingGenerator, IDisposable
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
DelegatingEmbeddingGenerator<string, Embedding<float\>\> ← 
CachingEmbeddingGenerator<string, Embedding<float\>\> ← 
[FusionEmbeddingCache](DndMcpAICsharpFun.Features.Embedding.FusionEmbeddingCache.md)

#### Implements

IEmbeddingGenerator<string, Embedding<float\>\>, 
IEmbeddingGenerator, 
[IDisposable](https://learn.microsoft.com/dotnet/api/system.idisposable)

#### Inherited Members

CachingEmbeddingGenerator<string, Embedding<float\>\>.GenerateAsync\(IEnumerable<string\>, EmbeddingGenerationOptions?, CancellationToken\), 
DelegatingEmbeddingGenerator<string, Embedding<float\>\>.Dispose\(\), 
DelegatingEmbeddingGenerator<string, Embedding<float\>\>.GenerateAsync\(IEnumerable<string\>, EmbeddingGenerationOptions?, CancellationToken\), 
DelegatingEmbeddingGenerator<string, Embedding<float\>\>.GetService\(Type, object?\), 
[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Embedding_FusionEmbeddingCache__ctor_Microsoft_Extensions_AI_IEmbeddingGenerator_System_String_Microsoft_Extensions_AI_Embedding_System_Single___ZiggyCreatures_Caching_Fusion_IFusionCache_System_String_System_TimeSpan_Microsoft_Extensions_Logging_ILogger_"></a> FusionEmbeddingCache\(IEmbeddingGenerator<string, Embedding<float\>\>, IFusionCache, string, TimeSpan, ILogger\)

MEAI's caching embedding generator backed by FusionCache. The key is <code>emb:{model}:{sha256(text)}</code>; the text is
already truncated by the caller, so equal prompts share an entry. A cache failure is logged and the model is called:
it must never fail a search.

```csharp
public FusionEmbeddingCache(IEmbeddingGenerator<string, Embedding<float>> inner, IFusionCache cache, string model, TimeSpan duration, ILogger logger)
```

#### Parameters

`inner` IEmbeddingGenerator<[string](https://learn.microsoft.com/dotnet/api/system.string), Embedding<[float](https://learn.microsoft.com/dotnet/api/system.single)\>\>

`cache` IFusionCache

`model` [string](https://learn.microsoft.com/dotnet/api/system.string)

`duration` [TimeSpan](https://learn.microsoft.com/dotnet/api/system.timespan)

`logger` [ILogger](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.ilogger)

## Methods

### <a id="DndMcpAICsharpFun_Features_Embedding_FusionEmbeddingCache_GetCacheKey_System_ReadOnlySpan_System_Object__"></a> GetCacheKey\(params ReadOnlySpan<object?\>\)

Computes a cache key for the specified values.

```csharp
protected override string GetCacheKey(params ReadOnlySpan<object?> values)
```

#### Parameters

`values` [ReadOnlySpan](https://learn.microsoft.com/dotnet/api/system.readonlyspan\-1)<[object](https://learn.microsoft.com/dotnet/api/system.object)?\>

The values to inform the key.

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

The computed key.

### <a id="DndMcpAICsharpFun_Features_Embedding_FusionEmbeddingCache_ReadCacheAsync_System_String_System_Threading_CancellationToken_"></a> ReadCacheAsync\(string, CancellationToken\)

Returns a previously cached `Embedding`, if available.

```csharp
protected override Task<Embedding<float>?> ReadCacheAsync(string key, CancellationToken cancellationToken)
```

#### Parameters

`key` [string](https://learn.microsoft.com/dotnet/api/system.string)

The cache key.

`cancellationToken` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

The `CancellationToken` to monitor for cancellation requests.

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<Embedding<[float](https://learn.microsoft.com/dotnet/api/system.single)\>?\>

The previously cached data, if available, otherwise <a href="https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null">null</a>.

### <a id="DndMcpAICsharpFun_Features_Embedding_FusionEmbeddingCache_WriteCacheAsync_System_String_Microsoft_Extensions_AI_Embedding_System_Single__System_Threading_CancellationToken_"></a> WriteCacheAsync\(string, Embedding<float\>, CancellationToken\)

Stores a `Single}` in the underlying cache.

```csharp
protected override Task WriteCacheAsync(string key, Embedding<float> value, CancellationToken cancellationToken)
```

#### Parameters

`key` [string](https://learn.microsoft.com/dotnet/api/system.string)

The cache key.

`value` Embedding<[float](https://learn.microsoft.com/dotnet/api/system.single)\>

The `Single}` to be stored.

`cancellationToken` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

The `CancellationToken` to monitor for cancellation requests.

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

A `Task` representing the completion of the operation.

