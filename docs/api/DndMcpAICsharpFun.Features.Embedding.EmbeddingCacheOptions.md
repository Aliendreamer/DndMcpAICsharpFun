# <a id="DndMcpAICsharpFun_Features_Embedding_EmbeddingCacheOptions"></a> Class EmbeddingCacheOptions

Namespace: [DndMcpAICsharpFun.Features.Embedding](DndMcpAICsharpFun.Features.Embedding.md)  
Assembly: DndMcpAICsharpFun.dll  

Query-time embedding cache (in memory). Bound from <code>Embeddings:Cache</code>.

```csharp
public sealed class EmbeddingCacheOptions
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[EmbeddingCacheOptions](DndMcpAICsharpFun.Features.Embedding.EmbeddingCacheOptions.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Properties

### <a id="DndMcpAICsharpFun_Features_Embedding_EmbeddingCacheOptions_Duration"></a> Duration

```csharp
public TimeSpan Duration { get; set; }
```

#### Property Value

 [TimeSpan](https://learn.microsoft.com/dotnet/api/system.timespan)

### <a id="DndMcpAICsharpFun_Features_Embedding_EmbeddingCacheOptions_MaxEntries"></a> MaxEntries

Maximum cached query vectors (each entry has size 1).

```csharp
public int MaxEntries { get; set; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

