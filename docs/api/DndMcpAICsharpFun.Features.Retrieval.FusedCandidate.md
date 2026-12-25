# <a id="DndMcpAICsharpFun_Features_Retrieval_FusedCandidate"></a> Class FusedCandidate

Namespace: [DndMcpAICsharpFun.Features.Retrieval](DndMcpAICsharpFun.Features.Retrieval.md)  
Assembly: DndMcpAICsharpFun.dll  

A candidate produced by fused cross-channel retrieval, carrying its source
("prose" from dnd_blocks, or "entity" from dnd_entities) plus enough
data for the caller (MCP tool, re-ranker, etc.) to use it.

```csharp
public sealed record FusedCandidate : IEquatable<FusedCandidate>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[FusedCandidate](DndMcpAICsharpFun.Features.Retrieval.FusedCandidate.md)

#### Implements

[IEquatable<FusedCandidate\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Retrieval_FusedCandidate__ctor_System_String_System_String_System_String_System_String_System_Double_System_String_System_Nullable_System_Int32__System_Collections_Generic_IReadOnlyList_System_String__"></a> FusedCandidate\(string, string, string, string, double, string?, int?, IReadOnlyList<string\>?\)

A candidate produced by fused cross-channel retrieval, carrying its source
("prose" from dnd_blocks, or "entity" from dnd_entities) plus enough
data for the caller (MCP tool, re-ranker, etc.) to use it.

```csharp
public FusedCandidate(string Source, string Id, string Title, string Text, double Score, string? SourceBook = null, int? Page = null, IReadOnlyList<string>? RelatedLore = null)
```

#### Parameters

`Source` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Id` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Title` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Text` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Score` [double](https://learn.microsoft.com/dotnet/api/system.double)

`SourceBook` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`Page` [int](https://learn.microsoft.com/dotnet/api/system.int32)?

`RelatedLore` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>?

## Properties

### <a id="DndMcpAICsharpFun_Features_Retrieval_FusedCandidate_Id"></a> Id

```csharp
public string Id { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Retrieval_FusedCandidate_Page"></a> Page

```csharp
public int? Page { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)?

### <a id="DndMcpAICsharpFun_Features_Retrieval_FusedCandidate_RelatedLore"></a> RelatedLore

```csharp
public IReadOnlyList<string>? RelatedLore { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>?

### <a id="DndMcpAICsharpFun_Features_Retrieval_FusedCandidate_Score"></a> Score

```csharp
public double Score { get; init; }
```

#### Property Value

 [double](https://learn.microsoft.com/dotnet/api/system.double)

### <a id="DndMcpAICsharpFun_Features_Retrieval_FusedCandidate_Source"></a> Source

```csharp
public string Source { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Retrieval_FusedCandidate_SourceBook"></a> SourceBook

```csharp
public string? SourceBook { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_Retrieval_FusedCandidate_Text"></a> Text

```csharp
public string Text { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Retrieval_FusedCandidate_Title"></a> Title

```csharp
public string Title { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

