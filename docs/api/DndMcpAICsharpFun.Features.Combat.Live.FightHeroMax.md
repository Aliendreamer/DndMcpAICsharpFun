# <a id="DndMcpAICsharpFun_Features_Combat_Live_FightHeroMax"></a> Class FightHeroMax

Namespace: [DndMcpAICsharpFun.Features.Combat.Live](DndMcpAICsharpFun.Features.Combat.Live.md)  
Assembly: DndMcpAICsharpFun.dll  

Asks the table actors alone, so the state's repository can use it without a cycle.

```csharp
public sealed class FightHeroMax : IFightHeroMax
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[FightHeroMax](DndMcpAICsharpFun.Features.Combat.Live.FightHeroMax.md)

#### Implements

[IFightHeroMax](DndMcpAICsharpFun.Features.Combat.Live.IFightHeroMax.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FightHeroMax__ctor_Akka_Hosting_IRequiredActor_DndMcpAICsharpFun_Features_Combat_Live_TablesActor__Microsoft_Extensions_Logging_ILogger_DndMcpAICsharpFun_Features_Combat_Live_FightHeroMax__DndMcpAICsharpFun_Features_Combat_Live_FightTimings_"></a> FightHeroMax\(IRequiredActor<TablesActor\>, ILogger<FightHeroMax\>, FightTimings?\)

Asks the table actors alone, so the state's repository can use it without a cycle.

```csharp
public FightHeroMax(IRequiredActor<TablesActor> tables, ILogger<FightHeroMax> logger, FightTimings? timings = null)
```

#### Parameters

`tables` IRequiredActor<[TablesActor](DndMcpAICsharpFun.Features.Combat.Live.TablesActor.md)\>

`logger` [ILogger](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.ilogger\-1)<[FightHeroMax](DndMcpAICsharpFun.Features.Combat.Live.FightHeroMax.md)\>

`timings` [FightTimings](DndMcpAICsharpFun.Features.Combat.Live.FightTimings.md)?

## Methods

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FightHeroMax_FollowAsync_System_Int64_System_Int64_DndMcpAICsharpFun_Features_Combat_Live_HeroMaxChange_"></a> FollowAsync\(long, long, HeroMaxChange\)

The hero's fighter follows. Nothing happens without a fight, when the hero is not in it, when the DM typed
its fighter's maximum, or when a later change arrived first. Never throws: what was saved stays saved. False when
the fight did not answer, so it may still hold the old maximum.

```csharp
public Task<bool> FollowAsync(long campaignId, long heroId, HeroMaxChange change)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`heroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`change` [HeroMaxChange](DndMcpAICsharpFun.Features.Combat.Live.HeroMaxChange.md)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[bool](https://learn.microsoft.com/dotnet/api/system.boolean)\>

