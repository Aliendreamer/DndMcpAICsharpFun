# <a id="DndMcpAICsharpFun_Features_Embedding_EmbeddingServiceKeys"></a> Class EmbeddingServiceKeys

Namespace: [DndMcpAICsharpFun.Features.Embedding](DndMcpAICsharpFun.Features.Embedding.md)  
Assembly: DndMcpAICsharpFun.dll  

Keys for `IEmbeddingService`. The unkeyed service is the bulk (ingestion) one; retrieval and routing
consumers ask for `Query`, which caches vectors.

```csharp
public static class EmbeddingServiceKeys
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[EmbeddingServiceKeys](DndMcpAICsharpFun.Features.Embedding.EmbeddingServiceKeys.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Fields

### <a id="DndMcpAICsharpFun_Features_Embedding_EmbeddingServiceKeys_Bulk"></a> Bulk

```csharp
public const string Bulk = "bulk"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Embedding_EmbeddingServiceKeys_CacheName"></a> CacheName

```csharp
public const string CacheName = "embeddings"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Embedding_EmbeddingServiceKeys_Query"></a> Query

```csharp
public const string Query = "query"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

