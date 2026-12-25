# <a id="DndMcpAICsharpFun_Features_Retrieval_Bm25GlobalStats"></a> Class Bm25GlobalStats

Namespace: [DndMcpAICsharpFun.Features.Retrieval](DndMcpAICsharpFun.Features.Retrieval.md)  
Assembly: DndMcpAICsharpFun.dll  

A snapshot of the corpus-global BM25 statistics: how many documents make up the corpus,
the mean document length, and each term's global document frequency.

```csharp
public sealed record Bm25GlobalStats : IEquatable<Bm25GlobalStats>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[Bm25GlobalStats](DndMcpAICsharpFun.Features.Retrieval.Bm25GlobalStats.md)

#### Implements

[IEquatable<Bm25GlobalStats\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Retrieval_Bm25GlobalStats__ctor_System_Int64_System_Double_System_Collections_Generic_IReadOnlyDictionary_System_String_System_Int64__"></a> Bm25GlobalStats\(long, double, IReadOnlyDictionary<string, long\>\)

A snapshot of the corpus-global BM25 statistics: how many documents make up the corpus,
the mean document length, and each term's global document frequency.

```csharp
public Bm25GlobalStats(long DocumentCount, double AvgDocLength, IReadOnlyDictionary<string, long> DocFrequencies)
```

#### Parameters

`DocumentCount` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`AvgDocLength` [double](https://learn.microsoft.com/dotnet/api/system.double)

`DocFrequencies` [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary\-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [long](https://learn.microsoft.com/dotnet/api/system.int64)\>

## Properties

### <a id="DndMcpAICsharpFun_Features_Retrieval_Bm25GlobalStats_AvgDocLength"></a> AvgDocLength

```csharp
public double AvgDocLength { get; init; }
```

#### Property Value

 [double](https://learn.microsoft.com/dotnet/api/system.double)

### <a id="DndMcpAICsharpFun_Features_Retrieval_Bm25GlobalStats_DocFrequencies"></a> DocFrequencies

```csharp
public IReadOnlyDictionary<string, long> DocFrequencies { get; init; }
```

#### Property Value

 [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary\-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [long](https://learn.microsoft.com/dotnet/api/system.int64)\>

### <a id="DndMcpAICsharpFun_Features_Retrieval_Bm25GlobalStats_DocumentCount"></a> DocumentCount

```csharp
public long DocumentCount { get; init; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

