# <a id="DndMcpAICsharpFun_Infrastructure_Ollama_OllamaOptions"></a> Class OllamaOptions

Namespace: [DndMcpAICsharpFun.Infrastructure.Ollama](DndMcpAICsharpFun.Infrastructure.Ollama.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed class OllamaOptions
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[OllamaOptions](DndMcpAICsharpFun.Infrastructure.Ollama.OllamaOptions.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Properties

### <a id="DndMcpAICsharpFun_Infrastructure_Ollama_OllamaOptions_BaseUrl"></a> BaseUrl

```csharp
[Required]
public string BaseUrl { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Infrastructure_Ollama_OllamaOptions_ChatContextTokens"></a> ChatContextTokens

The chat model's context (num_ctx): persona, tools, history, tool results and the answer. Ollama's own default on
an 8 GB GPU is 4096, which five long search results fill alone.

```csharp
[Range(2048, 131072)]
public int ChatContextTokens { get; set; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Infrastructure_Ollama_OllamaOptions_ChatModel"></a> ChatModel

```csharp
[Required]
public string ChatModel { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Infrastructure_Ollama_OllamaOptions_ChatTimeoutSeconds"></a> ChatTimeoutSeconds

Per-call timeout (seconds) for a single chat generation (the chat client's resilience pipeline).
Chat-only: the LLM entity-extraction path that once shared it was removed. Generous by default
so a cold model load or a long answer is not cut off.

```csharp
[Range(30, 3600)]
public int ChatTimeoutSeconds { get; set; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Infrastructure_Ollama_OllamaOptions_EmbeddingModel"></a> EmbeddingModel

```csharp
[Required]
public string EmbeddingModel { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

