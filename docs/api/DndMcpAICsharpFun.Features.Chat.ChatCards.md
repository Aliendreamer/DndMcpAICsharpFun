# <a id="DndMcpAICsharpFun_Features_Chat_ChatCards"></a> Class ChatCards

Namespace: [DndMcpAICsharpFun.Features.Chat](DndMcpAICsharpFun.Features.Chat.md)  
Assembly: DndMcpAICsharpFun.dll  

Picks the looked-up entries an answer shows as cards: the ones it names, three at most.

```csharp
public static class ChatCards
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[ChatCards](DndMcpAICsharpFun.Features.Chat.ChatCards.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Fields

### <a id="DndMcpAICsharpFun_Features_Chat_ChatCards_CardsKey"></a> CardsKey

The `AdditionalProperties` key holding a message's card entry ids.

```csharp
public const string CardsKey = "cards"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Chat_ChatCards_MaxCards"></a> MaxCards

```csharp
public const int MaxCards = 3
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Methods

### <a id="DndMcpAICsharpFun_Features_Chat_ChatCards_HasCard_DndMcpAICsharpFun_Domain_Entities_EntityType_"></a> HasCard\(EntityType\)

```csharp
public static bool HasCard(EntityType type)
```

#### Parameters

`type` [EntityType](DndMcpAICsharpFun.Domain.Entities.EntityType.md)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Chat_ChatCards_Of_Microsoft_Extensions_AI_ChatMessage_"></a> Of\(ChatMessage\)

```csharp
public static IReadOnlyList<string> Of(ChatMessage m)
```

#### Parameters

`m` ChatMessage

#### Returns

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Features_Chat_ChatCards_Pick_System_String_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Chat_ToolCallTrace__DndMcpAICsharpFun_Domain_DndVersion_"></a> Pick\(string?, IReadOnlyList<ToolCallTrace\>, DndVersion\)

```csharp
public static IReadOnlyList<string> Pick(string? answer, IReadOnlyList<ToolCallTrace> toolCalls, DndVersion edition)
```

#### Parameters

`answer` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`toolCalls` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[ToolCallTrace](DndMcpAICsharpFun.Features.Chat.ToolCallTrace.md)\>

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

#### Returns

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

