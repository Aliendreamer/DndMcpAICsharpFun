# <a id="DndMcpAICsharpFun_Features_Langfuse_TraceLinks"></a> Class TraceLinks

Namespace: [DndMcpAICsharpFun.Features.Langfuse](DndMcpAICsharpFun.Features.Langfuse.md)  
Assembly: DndMcpAICsharpFun.dll  

Decides the Langfuse trace link a page may show; null means show nothing.

```csharp
public static class TraceLinks
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[TraceLinks](DndMcpAICsharpFun.Features.Langfuse.TraceLinks.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_Features_Langfuse_TraceLinks_For_DndMcpAICsharpFun_Infrastructure_Langfuse_LangfuseOptions_System_String_"></a> For\(LangfuseOptions, string?\)

```csharp
public static string? For(LangfuseOptions options, string? traceId)
```

#### Parameters

`options` [LangfuseOptions](DndMcpAICsharpFun.Infrastructure.Langfuse.LangfuseOptions.md)

`traceId` [string](https://learn.microsoft.com/dotnet/api/system.string)?

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_Langfuse_TraceLinks_ForMessage_DndMcpAICsharpFun_Infrastructure_Langfuse_LangfuseOptions_Microsoft_Extensions_AI_ChatMessage_"></a> ForMessage\(LangfuseOptions, ChatMessage\)

The link for a chat message that carries a trace id (live or reloaded).

```csharp
public static string? ForMessage(LangfuseOptions options, ChatMessage message)
```

#### Parameters

`options` [LangfuseOptions](DndMcpAICsharpFun.Infrastructure.Langfuse.LangfuseOptions.md)

`message` ChatMessage

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

