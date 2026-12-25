# <a id="DndMcpAICsharpFun_Infrastructure_Qdrant_QdrantOptions"></a> Class QdrantOptions

Namespace: [DndMcpAICsharpFun.Infrastructure.Qdrant](DndMcpAICsharpFun.Infrastructure.Qdrant.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed class QdrantOptions
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[QdrantOptions](DndMcpAICsharpFun.Infrastructure.Qdrant.QdrantOptions.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Properties

### <a id="DndMcpAICsharpFun_Infrastructure_Qdrant_QdrantOptions_BlocksCollectionName"></a> BlocksCollectionName

```csharp
public string BlocksCollectionName { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Infrastructure_Qdrant_QdrantOptions_EntitiesCollectionName"></a> EntitiesCollectionName

```csharp
public string EntitiesCollectionName { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Infrastructure_Qdrant_QdrantOptions_Host"></a> Host

```csharp
[Required]
public string Host { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Infrastructure_Qdrant_QdrantOptions_HybridAlpha"></a> HybridAlpha

```csharp
public float HybridAlpha { get; set; }
```

#### Property Value

 [float](https://learn.microsoft.com/dotnet/api/system.single)

### <a id="DndMcpAICsharpFun_Infrastructure_Qdrant_QdrantOptions_Port"></a> Port

```csharp
public int Port { get; set; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Infrastructure_Qdrant_QdrantOptions_Quantization"></a> Quantization

Scalar int8 quantization of the dense vectors (memory ~4x smaller, faster search;
rescoring preserves recall). See the <code>qdrant-scalar-quantization</code> change.

```csharp
public QdrantQuantizationOptions Quantization { get; set; }
```

#### Property Value

 [QdrantQuantizationOptions](DndMcpAICsharpFun.Infrastructure.Qdrant.QdrantQuantizationOptions.md)

### <a id="DndMcpAICsharpFun_Infrastructure_Qdrant_QdrantOptions_VectorSize"></a> VectorSize

```csharp
public int VectorSize { get; set; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

