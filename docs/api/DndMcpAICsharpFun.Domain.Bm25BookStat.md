# <a id="DndMcpAICsharpFun_Domain_Bm25BookStat"></a> Class Bm25BookStat

Namespace: [DndMcpAICsharpFun.Domain](DndMcpAICsharpFun.Domain.md)  
Assembly: DndMcpAICsharpFun.dll  

One row per ingested book (keyed by FileHash): the book's contribution to the global stats,
so re-ingest/delete can subtract it exactly. TermDfJson = { term: dfInThisBook }.

```csharp
public sealed class Bm25BookStat
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[Bm25BookStat](DndMcpAICsharpFun.Domain.Bm25BookStat.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Properties

### <a id="DndMcpAICsharpFun_Domain_Bm25BookStat_DocumentCount"></a> DocumentCount

```csharp
public long DocumentCount { get; set; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="DndMcpAICsharpFun_Domain_Bm25BookStat_FileHash"></a> FileHash

```csharp
public string FileHash { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Domain_Bm25BookStat_TermDfJson"></a> TermDfJson

```csharp
public string TermDfJson { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Domain_Bm25BookStat_TotalTokenLength"></a> TotalTokenLength

```csharp
public long TotalTokenLength { get; set; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

