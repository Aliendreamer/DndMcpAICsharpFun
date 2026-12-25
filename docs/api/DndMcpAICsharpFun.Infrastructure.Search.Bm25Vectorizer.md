# <a id="DndMcpAICsharpFun_Infrastructure_Search_Bm25Vectorizer"></a> Class Bm25Vectorizer

Namespace: [DndMcpAICsharpFun.Infrastructure.Search](DndMcpAICsharpFun.Infrastructure.Search.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public static class Bm25Vectorizer
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[Bm25Vectorizer](DndMcpAICsharpFun.Infrastructure.Search.Bm25Vectorizer.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_Infrastructure_Search_Bm25Vectorizer_ComputeDocVectors_System_Collections_Generic_IReadOnlyList_System_String__DndMcpAICsharpFun_Features_Retrieval_Bm25GlobalStats_"></a> ComputeDocVectors\(IReadOnlyList<string\>, Bm25GlobalStats\)

```csharp
public static SparseVector[] ComputeDocVectors(IReadOnlyList<string> texts, Bm25GlobalStats stats)
```

#### Parameters

`texts` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

`stats` [Bm25GlobalStats](DndMcpAICsharpFun.Features.Retrieval.Bm25GlobalStats.md)

#### Returns

 [SparseVector](DndMcpAICsharpFun.Infrastructure.Search.SparseVector.md)\[\]

### <a id="DndMcpAICsharpFun_Infrastructure_Search_Bm25Vectorizer_ComputeQueryVector_System_String_"></a> ComputeQueryVector\(string\)

```csharp
public static SparseVector ComputeQueryVector(string text)
```

#### Parameters

`text` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [SparseVector](DndMcpAICsharpFun.Infrastructure.Search.SparseVector.md)

### <a id="DndMcpAICsharpFun_Infrastructure_Search_Bm25Vectorizer_StableIndex_System_String_"></a> StableIndex\(string\)

```csharp
public static int StableIndex(string term)
```

#### Parameters

`term` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Infrastructure_Search_Bm25Vectorizer_Tokenize_System_String_"></a> Tokenize\(string\)

```csharp
public static IReadOnlyList<string> Tokenize(string text)
```

#### Parameters

`text` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

