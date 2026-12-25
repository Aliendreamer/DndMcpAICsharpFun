# <a id="DndMcpAICsharpFun_Features_Chat_NamedEntityBackstopChatClient"></a> Class NamedEntityBackstopChatClient

Namespace: [DndMcpAICsharpFun.Features.Chat](DndMcpAICsharpFun.Features.Chat.md)  
Assembly: DndMcpAICsharpFun.dll  

When a request ends in tool results and none of them holds the entry the player's last message names, adds that
entry as an app-made <code>get_entity</code> call and result. ministral rewrote "Devour Intellect" into a spell question
and never saw the Intellect Devourer entry; the player's own words name it. The function-invocation loop keeps its
own message list, so the pair is re-added to every request while the model's results still miss the entry; the
fetch is cached so a turn fetches once. Only the request sent to the model changes.

```csharp
public sealed class NamedEntityBackstopChatClient : DelegatingChatClient, IChatClient, IDisposable
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
DelegatingChatClient ← 
[NamedEntityBackstopChatClient](DndMcpAICsharpFun.Features.Chat.NamedEntityBackstopChatClient.md)

#### Implements

IChatClient, 
[IDisposable](https://learn.microsoft.com/dotnet/api/system.idisposable)

#### Inherited Members

DelegatingChatClient.Dispose\(\), 
DelegatingChatClient.GetResponseAsync\(IEnumerable<ChatMessage\>, ChatOptions?, CancellationToken\), 
DelegatingChatClient.GetStreamingResponseAsync\(IEnumerable<ChatMessage\>, ChatOptions?, CancellationToken\), 
DelegatingChatClient.GetService\(Type, object?\), 
[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Chat_NamedEntityBackstopChatClient__ctor_Microsoft_Extensions_AI_IChatClient_System_Func_System_String_System_Threading_CancellationToken_System_Threading_Tasks_Task_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Retrieval_Entities_NamedMatch____System_Int32_Microsoft_Extensions_Logging_ILogger_DndMcpAICsharpFun_Features_Chat_NamedEntityBackstopChatClient__System_Boolean_"></a> NamedEntityBackstopChatClient\(IChatClient, Func<string, CancellationToken, Task<IReadOnlyList<NamedMatch\>\>\>, int, ILogger<NamedEntityBackstopChatClient\>?, bool\)

When a request ends in tool results and none of them holds the entry the player's last message names, adds that
entry as an app-made <code>get_entity</code> call and result. ministral rewrote "Devour Intellect" into a spell question
and never saw the Intellect Devourer entry; the player's own words name it. The function-invocation loop keeps its
own message list, so the pair is re-added to every request while the model's results still miss the entry; the
fetch is cached so a turn fetches once. Only the request sent to the model changes.

```csharp
public NamedEntityBackstopChatClient(IChatClient inner, Func<string, CancellationToken, Task<IReadOnlyList<NamedMatch>>> namedEntityIds, int maxChars = 14000, ILogger<NamedEntityBackstopChatClient>? logger = null, bool sensitiveData = false)
```

#### Parameters

`inner` IChatClient

`namedEntityIds` [Func](https://learn.microsoft.com/dotnet/api/system.func\-3)<[string](https://learn.microsoft.com/dotnet/api/system.string), [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken), [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[NamedMatch](DndMcpAICsharpFun.Features.Retrieval.Entities.NamedMatch.md)\>\>\>

`maxChars` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`logger` [ILogger](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.ilogger\-1)<[NamedEntityBackstopChatClient](DndMcpAICsharpFun.Features.Chat.NamedEntityBackstopChatClient.md)\>?

`sensitiveData` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

## Fields

### <a id="DndMcpAICsharpFun_Features_Chat_NamedEntityBackstopChatClient_EditionKey"></a> EditionKey

ChatOptions.AdditionalProperties key holding the chat's `DndVersion`; tied matches from that edition come first.

```csharp
public const string EditionKey = "dnd.edition"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Methods

### <a id="DndMcpAICsharpFun_Features_Chat_NamedEntityBackstopChatClient_GetResponseAsync_System_Collections_Generic_IEnumerable_Microsoft_Extensions_AI_ChatMessage__Microsoft_Extensions_AI_ChatOptions_System_Threading_CancellationToken_"></a> GetResponseAsync\(IEnumerable<ChatMessage\>, ChatOptions?, CancellationToken\)

Sends chat messages and returns the response.

```csharp
public override Task<ChatResponse> GetResponseAsync(IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default)
```

#### Parameters

`messages` [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable\-1)<ChatMessage\>

The sequence of chat messages to send.

`options` ChatOptions?

The chat options with which to configure the request.

`cancellationToken` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

The `CancellationToken` to monitor for cancellation requests. The default is `None`.

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<ChatResponse\>

The response messages generated by the client.

#### Exceptions

 [ArgumentNullException](https://learn.microsoft.com/dotnet/api/system.argumentnullexception)

<code class="paramref">messages</code> is <a href="https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null">null</a>.

### <a id="DndMcpAICsharpFun_Features_Chat_NamedEntityBackstopChatClient_GetStreamingResponseAsync_System_Collections_Generic_IEnumerable_Microsoft_Extensions_AI_ChatMessage__Microsoft_Extensions_AI_ChatOptions_System_Threading_CancellationToken_"></a> GetStreamingResponseAsync\(IEnumerable<ChatMessage\>, ChatOptions?, CancellationToken\)

Sends chat messages and streams the response.

```csharp
public override IAsyncEnumerable<ChatResponseUpdate> GetStreamingResponseAsync(IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default)
```

#### Parameters

`messages` [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable\-1)<ChatMessage\>

The sequence of chat messages to send.

`options` ChatOptions?

The chat options with which to configure the request.

`cancellationToken` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

The `CancellationToken` to monitor for cancellation requests. The default is `None`.

#### Returns

 [IAsyncEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.iasyncenumerable\-1)<ChatResponseUpdate\>

The response messages generated by the client.

#### Exceptions

 [ArgumentNullException](https://learn.microsoft.com/dotnet/api/system.argumentnullexception)

<code class="paramref">messages</code> is <a href="https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null">null</a>.

