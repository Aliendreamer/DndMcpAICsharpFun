# <a id="DndMcpAICsharpFun_Infrastructure_Qdrant_QdrantQuantization"></a> Class QdrantQuantization

Namespace: [DndMcpAICsharpFun.Infrastructure.Qdrant](DndMcpAICsharpFun.Infrastructure.Qdrant.md)  
Assembly: DndMcpAICsharpFun.dll  

Pure builders that map `QdrantQuantizationOptions` onto Qdrant gRPC types:
the scalar int8 `QuantizationConfig` for collection setup, and the
rescoring `SearchParams` for queries. Kept side-effect-free so the mapping is
unit-tested independently of the (coverage-excluded) client wiring.

```csharp
public static class QdrantQuantization
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[QdrantQuantization](DndMcpAICsharpFun.Infrastructure.Qdrant.QdrantQuantization.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_Infrastructure_Qdrant_QdrantQuantization_ConfigFor_DndMcpAICsharpFun_Infrastructure_Qdrant_QdrantQuantizationOptions_"></a> ConfigFor\(QdrantQuantizationOptions\)

The scalar int8 quantization config, or <code>null</code> when quantization is disabled.

```csharp
public static QuantizationConfig? ConfigFor(QdrantQuantizationOptions o)
```

#### Parameters

`o` [QdrantQuantizationOptions](DndMcpAICsharpFun.Infrastructure.Qdrant.QdrantQuantizationOptions.md)

#### Returns

 [QuantizationConfig](https://github.com/qdrant/qdrant\-dotnet/blob/999e0ab444c4b92f3bd3edb7ce35bd93613b9ee1/src/Qdrant.Client/obj/Release/net6.0/Collections.cs)?

### <a id="DndMcpAICsharpFun_Infrastructure_Qdrant_QdrantQuantization_DiffFor_DndMcpAICsharpFun_Infrastructure_Qdrant_QdrantQuantizationOptions_"></a> DiffFor\(QdrantQuantizationOptions\)

The update-collection diff that adds scalar int8 quantization in place.

```csharp
public static QuantizationConfigDiff? DiffFor(QdrantQuantizationOptions o)
```

#### Parameters

`o` [QdrantQuantizationOptions](DndMcpAICsharpFun.Infrastructure.Qdrant.QdrantQuantizationOptions.md)

#### Returns

 [QuantizationConfigDiff](https://github.com/qdrant/qdrant\-dotnet/blob/999e0ab444c4b92f3bd3edb7ce35bd93613b9ee1/src/Qdrant.Client/obj/Release/net6.0/Collections.cs)?

### <a id="DndMcpAICsharpFun_Infrastructure_Qdrant_QdrantQuantization_SearchParamsFor_DndMcpAICsharpFun_Infrastructure_Qdrant_QdrantQuantizationOptions_"></a> SearchParamsFor\(QdrantQuantizationOptions\)

Search params that rescore an oversampled candidate set against the original
vectors, or <code>null</code> when quantization/rescoring is off (plain search).

```csharp
public static SearchParams? SearchParamsFor(QdrantQuantizationOptions o)
```

#### Parameters

`o` [QdrantQuantizationOptions](DndMcpAICsharpFun.Infrastructure.Qdrant.QdrantQuantizationOptions.md)

#### Returns

 [SearchParams](https://github.com/qdrant/qdrant\-dotnet/blob/999e0ab444c4b92f3bd3edb7ce35bd93613b9ee1/src/Qdrant.Client/obj/Release/net6.0/Points.cs)?

