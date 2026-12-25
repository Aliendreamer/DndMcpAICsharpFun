# <a id="DndMcpAICsharpFun_Features_Admin_EvalTurnResponse"></a> Class EvalTurnResponse

Namespace: [DndMcpAICsharpFun.Features.Admin](DndMcpAICsharpFun.Features.Admin.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed record EvalTurnResponse : IEquatable<EvalTurnResponse>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[EvalTurnResponse](DndMcpAICsharpFun.Features.Admin.EvalTurnResponse.md)

#### Implements

[IEquatable<EvalTurnResponse\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Admin_EvalTurnResponse__ctor_System_String_System_String_System_Collections_Generic_IReadOnlyList_System_String__System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Chat_ToolCallTrace__System_Int64_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Chat_AskedBook__System_String_"></a> EvalTurnResponse\(string, string, IReadOnlyList<string\>, IReadOnlyList<ToolCallTrace\>, long, IReadOnlyList<AskedBook\>?, string?\)

```csharp
public EvalTurnResponse(string Model, string Text, IReadOnlyList<string> OfferedTools, IReadOnlyList<ToolCallTrace> ToolCalls, long LatencyMs, IReadOnlyList<AskedBook>? AskedBooks = null, string? TraceId = null)
```

#### Parameters

`Model` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Text` [string](https://learn.microsoft.com/dotnet/api/system.string)

`OfferedTools` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

`ToolCalls` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[ToolCallTrace](DndMcpAICsharpFun.Features.Chat.ToolCallTrace.md)\>

`LatencyMs` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`AskedBooks` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[AskedBook](DndMcpAICsharpFun.Features.Chat.AskedBook.md)\>?

`TraceId` [string](https://learn.microsoft.com/dotnet/api/system.string)?

## Properties

### <a id="DndMcpAICsharpFun_Features_Admin_EvalTurnResponse_AskedBooks"></a> AskedBooks

```csharp
public IReadOnlyList<AskedBook>? AskedBooks { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[AskedBook](DndMcpAICsharpFun.Features.Chat.AskedBook.md)\>?

### <a id="DndMcpAICsharpFun_Features_Admin_EvalTurnResponse_LatencyMs"></a> LatencyMs

```csharp
public long LatencyMs { get; init; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="DndMcpAICsharpFun_Features_Admin_EvalTurnResponse_Model"></a> Model

```csharp
public string Model { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Admin_EvalTurnResponse_OfferedTools"></a> OfferedTools

```csharp
public IReadOnlyList<string> OfferedTools { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Features_Admin_EvalTurnResponse_Text"></a> Text

```csharp
public string Text { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Admin_EvalTurnResponse_ToolCalls"></a> ToolCalls

```csharp
public IReadOnlyList<ToolCallTrace> ToolCalls { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[ToolCallTrace](DndMcpAICsharpFun.Features.Chat.ToolCallTrace.md)\>

### <a id="DndMcpAICsharpFun_Features_Admin_EvalTurnResponse_TraceId"></a> TraceId

```csharp
public string? TraceId { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

