# <a id="DndMcpAICsharpFun_Features_Chat_ChatCardLoader"></a> Class ChatCardLoader

Namespace: [DndMcpAICsharpFun.Features.Chat](DndMcpAICsharpFun.Features.Chat.md)  
Assembly: DndMcpAICsharpFun.dll  

Loads the cards for the entries an answer shows. A slow or failing lookup costs the cards, never the answer:
it gives an empty result and a warning. Only the caller cancelling throws.

```csharp
public sealed class ChatCardLoader
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[ChatCardLoader](DndMcpAICsharpFun.Features.Chat.ChatCardLoader.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Chat_ChatCardLoader__ctor_DndMcpAICsharpFun_Features_Retrieval_Entities_IEntityRetrievalService_Microsoft_Extensions_Logging_ILogger_DndMcpAICsharpFun_Features_Chat_ChatCardLoader__"></a> ChatCardLoader\(IEntityRetrievalService, ILogger<ChatCardLoader\>\)

Loads the cards for the entries an answer shows. A slow or failing lookup costs the cards, never the answer:
it gives an empty result and a warning. Only the caller cancelling throws.

```csharp
public ChatCardLoader(IEntityRetrievalService entities, ILogger<ChatCardLoader> logger)
```

#### Parameters

`entities` [IEntityRetrievalService](DndMcpAICsharpFun.Features.Retrieval.Entities.IEntityRetrievalService.md)

`logger` [ILogger](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.ilogger\-1)<[ChatCardLoader](DndMcpAICsharpFun.Features.Chat.ChatCardLoader.md)\>

## Properties

### <a id="DndMcpAICsharpFun_Features_Chat_ChatCardLoader_Timeout"></a> Timeout

How long to wait for the lookup before giving up.

```csharp
public TimeSpan Timeout { get; init; }
```

#### Property Value

 [TimeSpan](https://learn.microsoft.com/dotnet/api/system.timespan)

## Methods

### <a id="DndMcpAICsharpFun_Features_Chat_ChatCardLoader_LoadAsync_System_Collections_Generic_IReadOnlyCollection_System_String__System_Threading_CancellationToken_"></a> LoadAsync\(IReadOnlyCollection<string\>, CancellationToken\)

```csharp
public Task<IReadOnlyDictionary<string, EntryCard>> LoadAsync(IReadOnlyCollection<string> ids, CancellationToken ct)
```

#### Parameters

`ids` [IReadOnlyCollection](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary\-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [EntryCard](DndMcpAICsharpFun.Features.Chat.EntryCard.md)\>\>

