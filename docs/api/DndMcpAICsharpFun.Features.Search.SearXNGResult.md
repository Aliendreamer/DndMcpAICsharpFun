# <a id="DndMcpAICsharpFun_Features_Search_SearXNGResult"></a> Class SearXNGResult

Namespace: [DndMcpAICsharpFun.Features.Search](DndMcpAICsharpFun.Features.Search.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed record SearXNGResult : IEquatable<SearXNGResult>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[SearXNGResult](DndMcpAICsharpFun.Features.Search.SearXNGResult.md)

#### Implements

[IEquatable<SearXNGResult\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Search_SearXNGResult__ctor_System_String_System_String_System_String_"></a> SearXNGResult\(string, string, string\)

```csharp
public SearXNGResult(string Title, string Url, string Snippet)
```

#### Parameters

`Title` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Url` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Snippet` [string](https://learn.microsoft.com/dotnet/api/system.string)

## Properties

### <a id="DndMcpAICsharpFun_Features_Search_SearXNGResult_Snippet"></a> Snippet

```csharp
public string Snippet { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Search_SearXNGResult_Title"></a> Title

```csharp
public string Title { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Search_SearXNGResult_Url"></a> Url

```csharp
public string Url { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

