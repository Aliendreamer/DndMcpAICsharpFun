# <a id="DndMcpAICsharpFun_Features_Chat_Routing_IExemplarIndex"></a> Interface IExemplarIndex

Namespace: [DndMcpAICsharpFun.Features.Chat.Routing](DndMcpAICsharpFun.Features.Chat.Routing.md)  
Assembly: DndMcpAICsharpFun.dll  

The embedding backstop: argmax-cosine group for a query vector, with the cosine as confidence.

```csharp
public interface IExemplarIndex
```

## Methods

### <a id="DndMcpAICsharpFun_Features_Chat_Routing_IExemplarIndex_ClassifyAsync_System_Single___System_Threading_CancellationToken_"></a> ClassifyAsync\(float\[\], CancellationToken\)

```csharp
Task<(string? Group, double Confidence)> ClassifyAsync(float[] queryVector, CancellationToken ct)
```

#### Parameters

`queryVector` [float](https://learn.microsoft.com/dotnet/api/system.single)\[\]

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<\([string](https://learn.microsoft.com/dotnet/api/system.string)? [Group](https://learn.microsoft.com/dotnet/api/system.valuetuple\-system.string,system.double\-.group), [double](https://learn.microsoft.com/dotnet/api/system.double) [Confidence](https://learn.microsoft.com/dotnet/api/system.valuetuple\-system.string,system.double\-.confidence)\)\>

