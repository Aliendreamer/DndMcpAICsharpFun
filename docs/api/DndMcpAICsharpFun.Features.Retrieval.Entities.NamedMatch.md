# <a id="DndMcpAICsharpFun_Features_Retrieval_Entities_NamedMatch"></a> Class NamedMatch

Namespace: [DndMcpAICsharpFun.Features.Retrieval.Entities](DndMcpAICsharpFun.Features.Retrieval.Entities.md)  
Assembly: DndMcpAICsharpFun.dll  

A named-entity match: the entity's rank, and the feature phrase it heads in its text (null for a name match or a
mention). <code class="paramref">Mention</code>: the entry only prints the phrase inside a run of capitalised words, neither
as its name nor as a heading ("What Quirk Does It Have?" for "what does it cost").

```csharp
public sealed record NamedMatch : IEquatable<NamedMatch>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[NamedMatch](DndMcpAICsharpFun.Features.Retrieval.Entities.NamedMatch.md)

#### Implements

[IEquatable<NamedMatch\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Retrieval_Entities_NamedMatch__ctor_System_String_System_Int32_System_String_System_Boolean_"></a> NamedMatch\(string, int, string?, bool\)

A named-entity match: the entity's rank, and the feature phrase it heads in its text (null for a name match or a
mention). <code class="paramref">Mention</code>: the entry only prints the phrase inside a run of capitalised words, neither
as its name nor as a heading ("What Quirk Does It Have?" for "what does it cost").

```csharp
public NamedMatch(string Id, int Rank, string? Heading, bool Mention = false)
```

#### Parameters

`Id` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Rank` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Heading` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`Mention` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

## Properties

### <a id="DndMcpAICsharpFun_Features_Retrieval_Entities_NamedMatch_Heading"></a> Heading

```csharp
public string? Heading { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_Retrieval_Entities_NamedMatch_Id"></a> Id

```csharp
public string Id { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Retrieval_Entities_NamedMatch_Mention"></a> Mention

```csharp
public bool Mention { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Retrieval_Entities_NamedMatch_Rank"></a> Rank

```csharp
public int Rank { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

