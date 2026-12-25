# <a id="DndMcpAICsharpFun_Features_Combat_Live_IFightHeroMax"></a> Interface IFightHeroMax

Namespace: [DndMcpAICsharpFun.Features.Combat.Live](DndMcpAICsharpFun.Features.Combat.Live.md)  
Assembly: DndMcpAICsharpFun.dll  

Tells the running fight that a hero's exhaustion halves its hit point maximum, or no longer does.

```csharp
public interface IFightHeroMax
```

## Methods

### <a id="DndMcpAICsharpFun_Features_Combat_Live_IFightHeroMax_FollowAsync_System_Int64_System_Int64_DndMcpAICsharpFun_Features_Combat_Live_HeroMaxChange_"></a> FollowAsync\(long, long, HeroMaxChange\)

The hero's fighter follows. Nothing happens without a fight, when the hero is not in it, when the DM typed
its fighter's maximum, or when a later change arrived first. Never throws: what was saved stays saved. False when
the fight did not answer, so it may still hold the old maximum.

```csharp
Task<bool> FollowAsync(long campaignId, long heroId, HeroMaxChange change)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`heroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`change` [HeroMaxChange](DndMcpAICsharpFun.Features.Combat.Live.HeroMaxChange.md)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[bool](https://learn.microsoft.com/dotnet/api/system.boolean)\>

