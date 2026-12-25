# <a id="DndMcpAICsharpFun_Features_Encounters_Treasure_ITreasureSource"></a> Interface ITreasureSource

Namespace: [DndMcpAICsharpFun.Features.Encounters.Treasure](DndMcpAICsharpFun.Features.Encounters.Treasure.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public interface ITreasureSource
```

## Methods

### <a id="DndMcpAICsharpFun_Features_Encounters_Treasure_ITreasureSource_GetAsync_System_Threading_CancellationToken_"></a> GetAsync\(CancellationToken\)

```csharp
Task<TreasureBook> GetAsync(CancellationToken ct)
```

#### Parameters

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[TreasureBook](DndMcpAICsharpFun.Features.Encounters.Treasure.TreasureBook.md)\>

