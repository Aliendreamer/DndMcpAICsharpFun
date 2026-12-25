# <a id="DndMcpAICsharpFun_Features_Chat_EntryCard"></a> Class EntryCard

Namespace: [DndMcpAICsharpFun.Features.Chat](DndMcpAICsharpFun.Features.Chat.md)  
Assembly: DndMcpAICsharpFun.dll  

What a chat card shows for one stored entry; built only from the entry's own stored values.

```csharp
public sealed record EntryCard : IEquatable<EntryCard>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[EntryCard](DndMcpAICsharpFun.Features.Chat.EntryCard.md)

#### Implements

[IEquatable<EntryCard\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Chat_EntryCard__ctor_System_String_System_String_System_String_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Chat_CardFact__System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Chat_CardAbility__System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Chat_CardFact__System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Chat_CardSection__DndMcpAICsharpFun_Features_Chat_ChatSource_"></a> EntryCard\(string, string, string, IReadOnlyList<CardFact\>, IReadOnlyList<CardAbility\>, IReadOnlyList<CardFact\>, IReadOnlyList<CardSection\>, ChatSource?\)

What a chat card shows for one stored entry; built only from the entry's own stored values.

```csharp
public EntryCard(string Id, string Name, string Kind, IReadOnlyList<CardFact> Facts, IReadOnlyList<CardAbility> Abilities, IReadOnlyList<CardFact> Details, IReadOnlyList<CardSection> Sections, ChatSource? Source)
```

#### Parameters

`Id` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Kind` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Facts` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[CardFact](DndMcpAICsharpFun.Features.Chat.CardFact.md)\>

`Abilities` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[CardAbility](DndMcpAICsharpFun.Features.Chat.CardAbility.md)\>

`Details` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[CardFact](DndMcpAICsharpFun.Features.Chat.CardFact.md)\>

`Sections` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[CardSection](DndMcpAICsharpFun.Features.Chat.CardSection.md)\>

`Source` [ChatSource](DndMcpAICsharpFun.Features.Chat.ChatSource.md)?

## Properties

### <a id="DndMcpAICsharpFun_Features_Chat_EntryCard_Abilities"></a> Abilities

```csharp
public IReadOnlyList<CardAbility> Abilities { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[CardAbility](DndMcpAICsharpFun.Features.Chat.CardAbility.md)\>

### <a id="DndMcpAICsharpFun_Features_Chat_EntryCard_Details"></a> Details

```csharp
public IReadOnlyList<CardFact> Details { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[CardFact](DndMcpAICsharpFun.Features.Chat.CardFact.md)\>

### <a id="DndMcpAICsharpFun_Features_Chat_EntryCard_Facts"></a> Facts

```csharp
public IReadOnlyList<CardFact> Facts { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[CardFact](DndMcpAICsharpFun.Features.Chat.CardFact.md)\>

### <a id="DndMcpAICsharpFun_Features_Chat_EntryCard_Id"></a> Id

```csharp
public string Id { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Chat_EntryCard_Kind"></a> Kind

```csharp
public string Kind { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Chat_EntryCard_Name"></a> Name

```csharp
public string Name { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Chat_EntryCard_Sections"></a> Sections

```csharp
public IReadOnlyList<CardSection> Sections { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[CardSection](DndMcpAICsharpFun.Features.Chat.CardSection.md)\>

### <a id="DndMcpAICsharpFun_Features_Chat_EntryCard_Source"></a> Source

```csharp
public ChatSource? Source { get; init; }
```

#### Property Value

 [ChatSource](DndMcpAICsharpFun.Features.Chat.ChatSource.md)?

