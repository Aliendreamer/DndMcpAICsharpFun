# <a id="DndMcpAICsharpFun_Features_Chat_CardBlock"></a> Class CardBlock

Namespace: [DndMcpAICsharpFun.Features.Chat](DndMcpAICsharpFun.Features.Chat.md)  
Assembly: DndMcpAICsharpFun.dll  

A paragraph of an entry, optionally under its own name.

```csharp
public sealed record CardBlock : IEquatable<CardBlock>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[CardBlock](DndMcpAICsharpFun.Features.Chat.CardBlock.md)

#### Implements

[IEquatable<CardBlock\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Chat_CardBlock__ctor_System_String_System_String_"></a> CardBlock\(string?, string\)

A paragraph of an entry, optionally under its own name.

```csharp
public CardBlock(string? Name, string Text)
```

#### Parameters

`Name` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`Text` [string](https://learn.microsoft.com/dotnet/api/system.string)

## Properties

### <a id="DndMcpAICsharpFun_Features_Chat_CardBlock_Name"></a> Name

```csharp
public string? Name { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_Chat_CardBlock_Text"></a> Text

```csharp
public string Text { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

