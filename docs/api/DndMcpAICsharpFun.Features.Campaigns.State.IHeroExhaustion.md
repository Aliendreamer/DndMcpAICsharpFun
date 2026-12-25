# <a id="DndMcpAICsharpFun_Features_Campaigns_State_IHeroExhaustion"></a> Interface IHeroExhaustion

Namespace: [DndMcpAICsharpFun.Features.Campaigns.State](DndMcpAICsharpFun.Features.Campaigns.State.md)  
Assembly: DndMcpAICsharpFun.dll  

The heroes' exhaustion for the fight panels. The level lives on the hero's state alone, never in the fight.

```csharp
public interface IHeroExhaustion
```

## Methods

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_IHeroExhaustion_ReadAsync_System_Collections_Generic_IReadOnlyCollection_System_Int64__"></a> ReadAsync\(IReadOnlyCollection<long\>\)

By hero id, as the current user may read them; only levels above 0. Never throws: a failed read is empty.

```csharp
Task<IReadOnlyDictionary<long, int>> ReadAsync(IReadOnlyCollection<long> heroIds)
```

#### Parameters

`heroIds` [IReadOnlyCollection](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection\-1)<[long](https://learn.microsoft.com/dotnet/api/system.int64)\>

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary\-2)<[long](https://learn.microsoft.com/dotnet/api/system.int64), [int](https://learn.microsoft.com/dotnet/api/system.int32)\>\>

