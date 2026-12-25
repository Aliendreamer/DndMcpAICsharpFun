# <a id="DndMcpAICsharpFun_Features_Chat_ChatTurnTraceBuilder"></a> Class ChatTurnTraceBuilder

Namespace: [DndMcpAICsharpFun.Features.Chat](DndMcpAICsharpFun.Features.Chat.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public static class ChatTurnTraceBuilder
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[ChatTurnTraceBuilder](DndMcpAICsharpFun.Features.Chat.ChatTurnTraceBuilder.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_Features_Chat_ChatTurnTraceBuilder_Build_Microsoft_Extensions_AI_ChatResponse_System_Collections_Generic_IReadOnlyList_Microsoft_Extensions_AI_ChatMessage__"></a> Build\(ChatResponse, IReadOnlyList<ChatMessage\>?\)

```csharp
public static IReadOnlyList<ToolCallTrace> Build(ChatResponse response, IReadOnlyList<ChatMessage>? byApp = null)
```

#### Parameters

`response` ChatResponse

`byApp` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<ChatMessage\>?

#### Returns

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[ToolCallTrace](DndMcpAICsharpFun.Features.Chat.ToolCallTrace.md)\>

