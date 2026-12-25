# <a id="DndMcpAICsharpFun_Features_Chat_CardSection"></a> Class CardSection

Namespace: [DndMcpAICsharpFun.Features.Chat](DndMcpAICsharpFun.Features.Chat.md)  
Assembly: DndMcpAICsharpFun.dll  

A titled (or untitled) run of paragraphs on the open card.

```csharp
public sealed record CardSection : IEquatable<CardSection>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[CardSection](DndMcpAICsharpFun.Features.Chat.CardSection.md)

#### Implements

[IEquatable<CardSection\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Chat_CardSection__ctor_System_String_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Chat_CardBlock__"></a> CardSection\(string?, IReadOnlyList<CardBlock\>\)

A titled (or untitled) run of paragraphs on the open card.

```csharp
public CardSection(string? Title, IReadOnlyList<CardBlock> Blocks)
```

#### Parameters

`Title` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`Blocks` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[CardBlock](DndMcpAICsharpFun.Features.Chat.CardBlock.md)\>

## Properties

### <a id="DndMcpAICsharpFun_Features_Chat_CardSection_Blocks"></a> Blocks

```csharp
public IReadOnlyList<CardBlock> Blocks { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[CardBlock](DndMcpAICsharpFun.Features.Chat.CardBlock.md)\>

### <a id="DndMcpAICsharpFun_Features_Chat_CardSection_Title"></a> Title

```csharp
public string? Title { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

