# <a id="DndMcpAICsharpFun_Features_Chat_ConversationNotesWriter"></a> Class ConversationNotesWriter

Namespace: [DndMcpAICsharpFun.Features.Chat](DndMcpAICsharpFun.Features.Chat.md)  
Assembly: DndMcpAICsharpFun.dll  

Folds new conversation turns into a short running set of notes with one think-off model call.

```csharp
public sealed class ConversationNotesWriter
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[ConversationNotesWriter](DndMcpAICsharpFun.Features.Chat.ConversationNotesWriter.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Chat_ConversationNotesWriter__ctor_Microsoft_Extensions_AI_IChatClient_Microsoft_Extensions_Options_IOptions_DndMcpAICsharpFun_Infrastructure_Chat_ChatModelOptions__"></a> ConversationNotesWriter\(IChatClient, IOptions<ChatModelOptions\>?\)

Folds new conversation turns into a short running set of notes with one think-off model call.

```csharp
public ConversationNotesWriter(IChatClient chatClient, IOptions<ChatModelOptions>? chatModel = null)
```

#### Parameters

`chatClient` IChatClient

`chatModel` [IOptions](https://learn.microsoft.com/dotnet/api/microsoft.extensions.options.ioptions\-1)<[ChatModelOptions](DndMcpAICsharpFun.Infrastructure.Chat.ChatModelOptions.md)\>?

## Methods

### <a id="DndMcpAICsharpFun_Features_Chat_ConversationNotesWriter_WriteAsync_System_String_System_Collections_Generic_IReadOnlyList_Microsoft_Extensions_AI_ChatMessage__System_Threading_CancellationToken_"></a> WriteAsync\(string?, IReadOnlyList<ChatMessage\>, CancellationToken\)

```csharp
public Task<string> WriteAsync(string? previousNotes, IReadOnlyList<ChatMessage> newMessages, CancellationToken ct)
```

#### Parameters

`previousNotes` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`newMessages` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<ChatMessage\>

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

