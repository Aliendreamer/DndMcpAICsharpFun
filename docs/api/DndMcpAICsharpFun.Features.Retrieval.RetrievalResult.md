# <a id="DndMcpAICsharpFun_Features_Retrieval_RetrievalResult"></a> Class RetrievalResult

Namespace: [DndMcpAICsharpFun.Features.Retrieval](DndMcpAICsharpFun.Features.Retrieval.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public record RetrievalResult : IEquatable<RetrievalResult>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[RetrievalResult](DndMcpAICsharpFun.Features.Retrieval.RetrievalResult.md)

#### Derived

[RetrievalDiagnosticResult](DndMcpAICsharpFun.Features.Retrieval.RetrievalDiagnosticResult.md)

#### Implements

[IEquatable<RetrievalResult\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Retrieval_RetrievalResult__ctor_System_String_DndMcpAICsharpFun_Domain_ChunkMetadata_System_Single_"></a> RetrievalResult\(string, ChunkMetadata, float\)

```csharp
public RetrievalResult(string Text, ChunkMetadata Metadata, float Score)
```

#### Parameters

`Text` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Metadata` [ChunkMetadata](DndMcpAICsharpFun.Domain.ChunkMetadata.md)

`Score` [float](https://learn.microsoft.com/dotnet/api/system.single)

## Properties

### <a id="DndMcpAICsharpFun_Features_Retrieval_RetrievalResult_Metadata"></a> Metadata

```csharp
public ChunkMetadata Metadata { get; init; }
```

#### Property Value

 [ChunkMetadata](DndMcpAICsharpFun.Domain.ChunkMetadata.md)

### <a id="DndMcpAICsharpFun_Features_Retrieval_RetrievalResult_Score"></a> Score

```csharp
public float Score { get; init; }
```

#### Property Value

 [float](https://learn.microsoft.com/dotnet/api/system.single)

### <a id="DndMcpAICsharpFun_Features_Retrieval_RetrievalResult_Text"></a> Text

```csharp
public string Text { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

