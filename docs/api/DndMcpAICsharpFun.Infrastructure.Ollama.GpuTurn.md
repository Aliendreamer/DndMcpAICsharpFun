# <a id="DndMcpAICsharpFun_Infrastructure_Ollama_GpuTurn"></a> Class GpuTurn

Namespace: [DndMcpAICsharpFun.Infrastructure.Ollama](DndMcpAICsharpFun.Infrastructure.Ollama.md)  
Assembly: DndMcpAICsharpFun.dll  

One per app. Many requests share the graphics card; a drawing has it alone.

```csharp
public sealed class GpuTurn
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[GpuTurn](DndMcpAICsharpFun.Infrastructure.Ollama.GpuTurn.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_Infrastructure_Ollama_GpuTurn_CloseAsync_System_Threading_CancellationToken_"></a> CloseAsync\(CancellationToken\)

Holds back new requests at once, then waits for those already sent. Cancelled: opens again and throws.

```csharp
public Task<IDisposable> CloseAsync(CancellationToken ct)
```

#### Parameters

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IDisposable](https://learn.microsoft.com/dotnet/api/system.idisposable)\>

### <a id="DndMcpAICsharpFun_Infrastructure_Ollama_GpuTurn_EnterAsync_System_Threading_CancellationToken_"></a> EnterAsync\(CancellationToken\)

Waits while a drawing has the card. Dispose when the answer's headers are there.

```csharp
public ValueTask<IDisposable> EnterAsync(CancellationToken ct)
```

#### Parameters

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [ValueTask](https://learn.microsoft.com/dotnet/api/system.threading.tasks.valuetask\-1)<[IDisposable](https://learn.microsoft.com/dotnet/api/system.idisposable)\>

