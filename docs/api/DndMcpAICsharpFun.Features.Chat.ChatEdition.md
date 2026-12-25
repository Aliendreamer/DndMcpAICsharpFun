# <a id="DndMcpAICsharpFun_Features_Chat_ChatEdition"></a> Class ChatEdition

Namespace: [DndMcpAICsharpFun.Features.Chat](DndMcpAICsharpFun.Features.Chat.md)  
Assembly: DndMcpAICsharpFun.dll  

Works out which edition of the rules a conversation uses (the newest player message that names
one wins, 2014 when none does) and writes the system note that tells the model.

```csharp
public static class ChatEdition
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[ChatEdition](DndMcpAICsharpFun.Features.Chat.ChatEdition.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_Features_Chat_ChatEdition_Named_System_String_"></a> Named\(string\)

The edition one message names; null when it names none. 2024 wins when both appear.

```csharp
public static DndVersion? Named(string text)
```

#### Parameters

`text` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)?

### <a id="DndMcpAICsharpFun_Features_Chat_ChatEdition_Note_DndMcpAICsharpFun_Domain_DndVersion_"></a> Note\(DndVersion\)

```csharp
public static string Note(DndVersion edition)
```

#### Parameters

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Chat_ChatEdition_Parse_System_String_"></a> Parse\(string?\)

```csharp
public static DndVersion? Parse(string? value)
```

#### Parameters

`value` [string](https://learn.microsoft.com/dotnet/api/system.string)?

#### Returns

 [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)?

### <a id="DndMcpAICsharpFun_Features_Chat_ChatEdition_Resolve_System_Collections_Generic_IReadOnlyList_Microsoft_Extensions_AI_ChatMessage__"></a> Resolve\(IReadOnlyList<ChatMessage\>\)

```csharp
public static DndVersion Resolve(IReadOnlyList<ChatMessage> conversation)
```

#### Parameters

`conversation` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<ChatMessage\>

#### Returns

 [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

### <a id="DndMcpAICsharpFun_Features_Chat_ChatEdition_Year_DndMcpAICsharpFun_Domain_DndVersion_"></a> Year\(DndVersion\)

```csharp
public static string Year(DndVersion edition)
```

#### Parameters

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

