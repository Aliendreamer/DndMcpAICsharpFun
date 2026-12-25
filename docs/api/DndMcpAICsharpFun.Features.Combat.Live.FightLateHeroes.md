# <a id="DndMcpAICsharpFun_Features_Combat_Live_FightLateHeroes"></a> Class FightLateHeroes

Namespace: [DndMcpAICsharpFun.Features.Combat.Live](DndMcpAICsharpFun.Features.Combat.Live.md)  
Assembly: DndMcpAICsharpFun.dll  

Asks the table actors alone, so the attendance and session repositories can use it without a cycle.

```csharp
public sealed class FightLateHeroes : IFightLateHeroes
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[FightLateHeroes](DndMcpAICsharpFun.Features.Combat.Live.FightLateHeroes.md)

#### Implements

[IFightLateHeroes](DndMcpAICsharpFun.Features.Combat.Live.IFightLateHeroes.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FightLateHeroes__ctor_Akka_Hosting_IRequiredActor_DndMcpAICsharpFun_Features_Combat_Live_TablesActor__Microsoft_Extensions_Logging_ILogger_DndMcpAICsharpFun_Features_Combat_Live_FightLateHeroes__DndMcpAICsharpFun_Features_Combat_Live_FightTimings_"></a> FightLateHeroes\(IRequiredActor<TablesActor\>, ILogger<FightLateHeroes\>, FightTimings?\)

Asks the table actors alone, so the attendance and session repositories can use it without a cycle.

```csharp
public FightLateHeroes(IRequiredActor<TablesActor> tables, ILogger<FightLateHeroes> logger, FightTimings? timings = null)
```

#### Parameters

`tables` IRequiredActor<[TablesActor](DndMcpAICsharpFun.Features.Combat.Live.TablesActor.md)\>

`logger` [ILogger](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.ilogger\-1)<[FightLateHeroes](DndMcpAICsharpFun.Features.Combat.Live.FightLateHeroes.md)\>

`timings` [FightTimings](DndMcpAICsharpFun.Features.Combat.Live.FightTimings.md)?

## Methods

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FightLateHeroes_AddAsync_System_Int64_System_Collections_Generic_IReadOnlyCollection_System_Int64__"></a> AddAsync\(long, IReadOnlyCollection<long\>\)

They join the campaign's running fight. Nothing happens without one, or for a hero already in it or no
longer in the session. Never throws: what was saved stays saved.

```csharp
public Task AddAsync(long campaignId, IReadOnlyCollection<long> heroIds)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`heroIds` [IReadOnlyCollection](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection\-1)<[long](https://learn.microsoft.com/dotnet/api/system.int64)\>

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

