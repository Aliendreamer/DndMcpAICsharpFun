# <a id="DndMcpAICsharpFun_Infrastructure_Ollama_IOllamaModels"></a> Interface IOllamaModels

Namespace: [DndMcpAICsharpFun.Infrastructure.Ollama](DndMcpAICsharpFun.Infrastructure.Ollama.md)  
Assembly: DndMcpAICsharpFun.dll  

The models Ollama holds on the graphics card.

```csharp
public interface IOllamaModels
```

## Methods

### <a id="DndMcpAICsharpFun_Infrastructure_Ollama_IOllamaModels_UnloadAllAsync_System_Threading_CancellationToken_"></a> UnloadAllAsync\(CancellationToken\)

Returns when Ollama has no model loaded. <code class="paramref">ct</code> bounds the wait.

```csharp
Task UnloadAllAsync(CancellationToken ct)
```

#### Parameters

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

