# <a id="DndMcpAICsharpFun_Domain_Bm25CorpusStat"></a> Class Bm25CorpusStat

Namespace: [DndMcpAICsharpFun.Domain](DndMcpAICsharpFun.Domain.md)  
Assembly: DndMcpAICsharpFun.dll  

Global corpus totals (single row, Id = 1). avgDocLen = TotalTokenLength / max(DocumentCount,1).

```csharp
public sealed class Bm25CorpusStat
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[Bm25CorpusStat](DndMcpAICsharpFun.Domain.Bm25CorpusStat.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Properties

### <a id="DndMcpAICsharpFun_Domain_Bm25CorpusStat_DocumentCount"></a> DocumentCount

```csharp
public long DocumentCount { get; set; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="DndMcpAICsharpFun_Domain_Bm25CorpusStat_Id"></a> Id

```csharp
public int Id { get; set; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Domain_Bm25CorpusStat_TotalTokenLength"></a> TotalTokenLength

```csharp
public long TotalTokenLength { get; set; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

