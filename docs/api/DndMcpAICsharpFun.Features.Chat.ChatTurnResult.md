# <a id="DndMcpAICsharpFun_Features_Chat_ChatTurnResult"></a> Class ChatTurnResult

Namespace: [DndMcpAICsharpFun.Features.Chat](DndMcpAICsharpFun.Features.Chat.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed record ChatTurnResult : IEquatable<ChatTurnResult>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[ChatTurnResult](DndMcpAICsharpFun.Features.Chat.ChatTurnResult.md)

#### Implements

[IEquatable<ChatTurnResult\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Chat_ChatTurnResult__ctor_System_String_System_Collections_Generic_IReadOnlyList_System_String__System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Chat_ToolCallTrace__System_Int64_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Chat_AskedBook__System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Chat_ChatSource__System_Collections_Generic_IReadOnlyList_System_String__System_String_System_String_"></a> ChatTurnResult\(string, IReadOnlyList<string\>, IReadOnlyList<ToolCallTrace\>, long, IReadOnlyList<AskedBook\>?, IReadOnlyList<ChatSource\>?, IReadOnlyList<string\>?, string?, string?\)

```csharp
public ChatTurnResult(string Text, IReadOnlyList<string> OfferedTools, IReadOnlyList<ToolCallTrace> ToolCalls, long LatencyMs, IReadOnlyList<AskedBook>? AskedBooks = null, IReadOnlyList<ChatSource>? Sources = null, IReadOnlyList<string>? Cards = null, string? TraceId = null, string? RootSpanId = null)
```

#### Parameters

`Text` [string](https://learn.microsoft.com/dotnet/api/system.string)

`OfferedTools` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

`ToolCalls` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[ToolCallTrace](DndMcpAICsharpFun.Features.Chat.ToolCallTrace.md)\>

`LatencyMs` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`AskedBooks` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[AskedBook](DndMcpAICsharpFun.Features.Chat.AskedBook.md)\>?

`Sources` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[ChatSource](DndMcpAICsharpFun.Features.Chat.ChatSource.md)\>?

`Cards` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>?

`TraceId` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`RootSpanId` [string](https://learn.microsoft.com/dotnet/api/system.string)?

## Properties

### <a id="DndMcpAICsharpFun_Features_Chat_ChatTurnResult_AskedBooks"></a> AskedBooks

```csharp
public IReadOnlyList<AskedBook>? AskedBooks { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[AskedBook](DndMcpAICsharpFun.Features.Chat.AskedBook.md)\>?

### <a id="DndMcpAICsharpFun_Features_Chat_ChatTurnResult_Cards"></a> Cards

```csharp
public IReadOnlyList<string>? Cards { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>?

### <a id="DndMcpAICsharpFun_Features_Chat_ChatTurnResult_LatencyMs"></a> LatencyMs

```csharp
public long LatencyMs { get; init; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="DndMcpAICsharpFun_Features_Chat_ChatTurnResult_OfferedTools"></a> OfferedTools

```csharp
public IReadOnlyList<string> OfferedTools { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Features_Chat_ChatTurnResult_RootSpanId"></a> RootSpanId

```csharp
public string? RootSpanId { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_Chat_ChatTurnResult_Sources"></a> Sources

```csharp
public IReadOnlyList<ChatSource>? Sources { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[ChatSource](DndMcpAICsharpFun.Features.Chat.ChatSource.md)\>?

### <a id="DndMcpAICsharpFun_Features_Chat_ChatTurnResult_Text"></a> Text

```csharp
public string Text { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Chat_ChatTurnResult_ToolCalls"></a> ToolCalls

```csharp
public IReadOnlyList<ToolCallTrace> ToolCalls { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[ToolCallTrace](DndMcpAICsharpFun.Features.Chat.ToolCallTrace.md)\>

### <a id="DndMcpAICsharpFun_Features_Chat_ChatTurnResult_TraceId"></a> TraceId

```csharp
public string? TraceId { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

