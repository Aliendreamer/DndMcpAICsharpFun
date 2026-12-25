# <a id="DndMcpAICsharpFun_Features_Chat_LoreQuestions"></a> Class LoreQuestions

Namespace: [DndMcpAICsharpFun.Features.Chat](DndMcpAICsharpFun.Features.Chat.md)  
Assembly: DndMcpAICsharpFun.dll  

Reads whether a player's message asks about a creature's or place's lore (behaviour, history, ecology, society)
rather than its numbers. The one list of phrases; the named-entity backstop asks get_entity for the lore on a match.

```csharp
public static class LoreQuestions
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[LoreQuestions](DndMcpAICsharpFun.Features.Chat.LoreQuestions.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_Features_Chat_LoreQuestions_IsLoreQuestion_System_String_"></a> IsLoreQuestion\(string?\)

```csharp
public static bool IsLoreQuestion(string? message)
```

#### Parameters

`message` [string](https://learn.microsoft.com/dotnet/api/system.string)?

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

