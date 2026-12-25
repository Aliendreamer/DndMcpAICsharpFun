# <a id="DndMcpAICsharpFun_Features_Lore_CitedPassage"></a> Class CitedPassage

Namespace: [DndMcpAICsharpFun.Features.Lore](DndMcpAICsharpFun.Features.Lore.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed record CitedPassage : IEquatable<CitedPassage>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[CitedPassage](DndMcpAICsharpFun.Features.Lore.CitedPassage.md)

#### Implements

[IEquatable<CitedPassage\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Lore_CitedPassage__ctor_System_String_System_String_System_String_System_Double_System_Nullable_System_Int32__"></a> CitedPassage\(string, string, string?, double, int?\)

```csharp
public CitedPassage(string Text, string SourceBook, string? Section, double Score, int? Page = null)
```

#### Parameters

`Text` [string](https://learn.microsoft.com/dotnet/api/system.string)

`SourceBook` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Section` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`Score` [double](https://learn.microsoft.com/dotnet/api/system.double)

`Page` [int](https://learn.microsoft.com/dotnet/api/system.int32)?

The printed page the passage starts on; null when it is not known.

## Properties

### <a id="DndMcpAICsharpFun_Features_Lore_CitedPassage_Page"></a> Page

The printed page the passage starts on; null when it is not known.

```csharp
public int? Page { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)?

### <a id="DndMcpAICsharpFun_Features_Lore_CitedPassage_Score"></a> Score

```csharp
public double Score { get; init; }
```

#### Property Value

 [double](https://learn.microsoft.com/dotnet/api/system.double)

### <a id="DndMcpAICsharpFun_Features_Lore_CitedPassage_Section"></a> Section

```csharp
public string? Section { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_Lore_CitedPassage_SourceBook"></a> SourceBook

```csharp
public string SourceBook { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Lore_CitedPassage_Text"></a> Text

```csharp
public string Text { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Methods

### <a id="DndMcpAICsharpFun_Features_Lore_CitedPassage_From_DndMcpAICsharpFun_Features_Retrieval_RetrievalResult_"></a> From\(RetrievalResult\)

```csharp
public static CitedPassage From(RetrievalResult r)
```

#### Parameters

`r` [RetrievalResult](DndMcpAICsharpFun.Features.Retrieval.RetrievalResult.md)

#### Returns

 [CitedPassage](DndMcpAICsharpFun.Features.Lore.CitedPassage.md)

