# <a id="DndMcpAICsharpFun_Infrastructure_Ollama_OllamaClientKeys"></a> Class OllamaClientKeys

Namespace: [DndMcpAICsharpFun.Infrastructure.Ollama](DndMcpAICsharpFun.Infrastructure.Ollama.md)  
Assembly: DndMcpAICsharpFun.dll  

Name of the HTTP client (and key of the <code>OllamaApiClient</code>) used only by ingestion and extraction. It has its
own circuit breaker, so a bulk-ingest failure storm cannot cut off the player-facing "ollama" client.

```csharp
public static class OllamaClientKeys
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[OllamaClientKeys](DndMcpAICsharpFun.Infrastructure.Ollama.OllamaClientKeys.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Fields

### <a id="DndMcpAICsharpFun_Infrastructure_Ollama_OllamaClientKeys_Ingest"></a> Ingest

```csharp
public const string Ingest = "ollama-ingest"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

