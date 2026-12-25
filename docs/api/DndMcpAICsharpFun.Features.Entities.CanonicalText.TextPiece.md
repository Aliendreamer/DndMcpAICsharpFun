# <a id="DndMcpAICsharpFun_Features_Entities_CanonicalText_TextPiece"></a> Class TextPiece

Namespace: [DndMcpAICsharpFun.Features.Entities.CanonicalText](DndMcpAICsharpFun.Features.Entities.CanonicalText.md)  
Assembly: DndMcpAICsharpFun.dll  

A run of a text: its start offset and its characters.

```csharp
public sealed record TextPiece : IEquatable<TextPiece>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[TextPiece](DndMcpAICsharpFun.Features.Entities.CanonicalText.TextPiece.md)

#### Implements

[IEquatable<TextPiece\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Entities_CanonicalText_TextPiece__ctor_System_Int32_System_String_"></a> TextPiece\(int, string\)

A run of a text: its start offset and its characters.

```csharp
public TextPiece(int Start, string Text)
```

#### Parameters

`Start` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Text` [string](https://learn.microsoft.com/dotnet/api/system.string)

## Properties

### <a id="DndMcpAICsharpFun_Features_Entities_CanonicalText_TextPiece_Start"></a> Start

```csharp
public int Start { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Entities_CanonicalText_TextPiece_Text"></a> Text

```csharp
public string Text { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

