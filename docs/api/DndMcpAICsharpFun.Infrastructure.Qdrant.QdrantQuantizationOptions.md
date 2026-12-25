# <a id="DndMcpAICsharpFun_Infrastructure_Qdrant_QdrantQuantizationOptions"></a> Class QdrantQuantizationOptions

Namespace: [DndMcpAICsharpFun.Infrastructure.Qdrant](DndMcpAICsharpFun.Infrastructure.Qdrant.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed class QdrantQuantizationOptions
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[QdrantQuantizationOptions](DndMcpAICsharpFun.Infrastructure.Qdrant.QdrantQuantizationOptions.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Properties

### <a id="DndMcpAICsharpFun_Infrastructure_Qdrant_QdrantQuantizationOptions_AlwaysRam"></a> AlwaysRam

Keep the quantized vectors in RAM for fast traversal (originals stay for rescoring).

```csharp
public bool AlwaysRam { get; set; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Infrastructure_Qdrant_QdrantQuantizationOptions_Enabled"></a> Enabled

When false, collections are created/left without quantization (prior behaviour).

```csharp
public bool Enabled { get; set; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Infrastructure_Qdrant_QdrantQuantizationOptions_Oversampling"></a> Oversampling

Candidate oversampling factor for rescoring (higher = better recall, slower).

```csharp
public double Oversampling { get; set; }
```

#### Property Value

 [double](https://learn.microsoft.com/dotnet/api/system.double)

### <a id="DndMcpAICsharpFun_Infrastructure_Qdrant_QdrantQuantizationOptions_Quantile"></a> Quantile

Quantile used to clip outliers when computing the int8 scale.

```csharp
public float Quantile { get; set; }
```

#### Property Value

 [float](https://learn.microsoft.com/dotnet/api/system.single)

### <a id="DndMcpAICsharpFun_Infrastructure_Qdrant_QdrantQuantizationOptions_Rescore"></a> Rescore

Rescore an oversampled candidate set against the original vectors to preserve recall.

```csharp
public bool Rescore { get; set; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

