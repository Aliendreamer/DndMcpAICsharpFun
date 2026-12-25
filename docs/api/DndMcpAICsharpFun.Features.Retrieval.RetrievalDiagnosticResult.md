# <a id="DndMcpAICsharpFun_Features_Retrieval_RetrievalDiagnosticResult"></a> Class RetrievalDiagnosticResult

Namespace: [DndMcpAICsharpFun.Features.Retrieval](DndMcpAICsharpFun.Features.Retrieval.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed record RetrievalDiagnosticResult : RetrievalResult, IEquatable<RetrievalResult>, IEquatable<RetrievalDiagnosticResult>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[RetrievalResult](DndMcpAICsharpFun.Features.Retrieval.RetrievalResult.md) ← 
[RetrievalDiagnosticResult](DndMcpAICsharpFun.Features.Retrieval.RetrievalDiagnosticResult.md)

#### Implements

[IEquatable<RetrievalResult\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1), 
[IEquatable<RetrievalDiagnosticResult\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[RetrievalResult.Text](DndMcpAICsharpFun.Features.Retrieval.RetrievalResult.md\#DndMcpAICsharpFun\_Features\_Retrieval\_RetrievalResult\_Text), 
[RetrievalResult.Metadata](DndMcpAICsharpFun.Features.Retrieval.RetrievalResult.md\#DndMcpAICsharpFun\_Features\_Retrieval\_RetrievalResult\_Metadata), 
[RetrievalResult.Score](DndMcpAICsharpFun.Features.Retrieval.RetrievalResult.md\#DndMcpAICsharpFun\_Features\_Retrieval\_RetrievalResult\_Score), 
[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Retrieval_RetrievalDiagnosticResult__ctor_System_String_DndMcpAICsharpFun_Domain_ChunkMetadata_System_Single_System_String_"></a> RetrievalDiagnosticResult\(string, ChunkMetadata, float, string\)

```csharp
public RetrievalDiagnosticResult(string Text, ChunkMetadata Metadata, float Score, string PointId)
```

#### Parameters

`Text` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Metadata` [ChunkMetadata](DndMcpAICsharpFun.Domain.ChunkMetadata.md)

`Score` [float](https://learn.microsoft.com/dotnet/api/system.single)

`PointId` [string](https://learn.microsoft.com/dotnet/api/system.string)

## Properties

### <a id="DndMcpAICsharpFun_Features_Retrieval_RetrievalDiagnosticResult_PointId"></a> PointId

```csharp
public string PointId { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

