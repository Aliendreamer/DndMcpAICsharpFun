# <a id="DndMcpAICsharpFun_Features_Chat_ChatSources"></a> Class ChatSources

Namespace: [DndMcpAICsharpFun.Features.Chat](DndMcpAICsharpFun.Features.Chat.md)  
Assembly: DndMcpAICsharpFun.dll  

Picks the book pages to link under a chat answer from the turn's tool results.

```csharp
public static class ChatSources
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[ChatSources](DndMcpAICsharpFun.Features.Chat.ChatSources.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Fields

### <a id="DndMcpAICsharpFun_Features_Chat_ChatSources_SourcesKey"></a> SourcesKey

The `AdditionalProperties` key holding a message's sources.

```csharp
public const string SourcesKey = "sources"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Methods

### <a id="DndMcpAICsharpFun_Features_Chat_ChatSources_Label_DndMcpAICsharpFun_Features_Chat_ChatSource_"></a> Label\(ChatSource\)

```csharp
public static string Label(ChatSource s)
```

#### Parameters

`s` [ChatSource](DndMcpAICsharpFun.Features.Chat.ChatSource.md)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Chat_ChatSources_Of_Microsoft_Extensions_AI_ChatMessage_"></a> Of\(ChatMessage\)

```csharp
public static IReadOnlyList<ChatSource> Of(ChatMessage m)
```

#### Parameters

`m` ChatMessage

#### Returns

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[ChatSource](DndMcpAICsharpFun.Features.Chat.ChatSource.md)\>

### <a id="DndMcpAICsharpFun_Features_Chat_ChatSources_PdfPage_DndMcpAICsharpFun_Features_Chat_ChatSource_"></a> PdfPage\(ChatSource\)

```csharp
public static int? PdfPage(ChatSource s)
```

#### Parameters

`s` [ChatSource](DndMcpAICsharpFun.Features.Chat.ChatSource.md)

#### Returns

 [int](https://learn.microsoft.com/dotnet/api/system.int32)?

### <a id="DndMcpAICsharpFun_Features_Chat_ChatSources_Pick_System_String_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Chat_ToolCallTrace__"></a> Pick\(string, IReadOnlyList<ToolCallTrace\>\)

```csharp
public static IReadOnlyList<ChatSource> Pick(string answer, IReadOnlyList<ToolCallTrace> toolCalls)
```

#### Parameters

`answer` [string](https://learn.microsoft.com/dotnet/api/system.string)

`toolCalls` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[ToolCallTrace](DndMcpAICsharpFun.Features.Chat.ToolCallTrace.md)\>

#### Returns

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[ChatSource](DndMcpAICsharpFun.Features.Chat.ChatSource.md)\>

