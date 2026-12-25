# <a id="DndMcpAICsharpFun_Features_Retrieval_QdrantPayloadMapper"></a> Class QdrantPayloadMapper

Namespace: [DndMcpAICsharpFun.Features.Retrieval](DndMcpAICsharpFun.Features.Retrieval.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public static class QdrantPayloadMapper
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[QdrantPayloadMapper](DndMcpAICsharpFun.Features.Retrieval.QdrantPayloadMapper.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_Features_Retrieval_QdrantPayloadMapper_GetText_System_Collections_Generic_IReadOnlyDictionary_System_String_Qdrant_Client_Grpc_Value__"></a> GetText\(IReadOnlyDictionary<string, Value\>\)

```csharp
public static string GetText(IReadOnlyDictionary<string, Value> payload)
```

#### Parameters

`payload` [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary\-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [Value](https://github.com/qdrant/qdrant\-dotnet/blob/999e0ab444c4b92f3bd3edb7ce35bd93613b9ee1/src/Qdrant.Client/Grpc/Value.cs)\>

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Retrieval_QdrantPayloadMapper_ToChunkMetadata_System_Collections_Generic_IReadOnlyDictionary_System_String_Qdrant_Client_Grpc_Value__"></a> ToChunkMetadata\(IReadOnlyDictionary<string, Value\>\)

```csharp
public static ChunkMetadata ToChunkMetadata(IReadOnlyDictionary<string, Value> payload)
```

#### Parameters

`payload` [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary\-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [Value](https://github.com/qdrant/qdrant\-dotnet/blob/999e0ab444c4b92f3bd3edb7ce35bd93613b9ee1/src/Qdrant.Client/Grpc/Value.cs)\>

#### Returns

 [ChunkMetadata](DndMcpAICsharpFun.Domain.ChunkMetadata.md)

