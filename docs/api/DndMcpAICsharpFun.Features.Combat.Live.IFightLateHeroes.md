# <a id="DndMcpAICsharpFun_Features_Combat_Live_IFightLateHeroes"></a> Interface IFightLateHeroes

Namespace: [DndMcpAICsharpFun.Features.Combat.Live](DndMcpAICsharpFun.Features.Combat.Live.md)  
Assembly: DndMcpAICsharpFun.dll  

Tells the running fight that heroes came into the session.

```csharp
public interface IFightLateHeroes
```

## Methods

### <a id="DndMcpAICsharpFun_Features_Combat_Live_IFightLateHeroes_AddAsync_System_Int64_System_Collections_Generic_IReadOnlyCollection_System_Int64__"></a> AddAsync\(long, IReadOnlyCollection<long\>\)

They join the campaign's running fight. Nothing happens without one, or for a hero already in it or no
longer in the session. Never throws: what was saved stays saved.

```csharp
Task AddAsync(long campaignId, IReadOnlyCollection<long> heroIds)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`heroIds` [IReadOnlyCollection](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection\-1)<[long](https://learn.microsoft.com/dotnet/api/system.int64)\>

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

