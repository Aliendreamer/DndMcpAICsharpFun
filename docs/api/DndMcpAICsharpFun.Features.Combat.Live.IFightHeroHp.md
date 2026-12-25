# <a id="DndMcpAICsharpFun_Features_Combat_Live_IFightHeroHp"></a> Interface IFightHeroHp

Namespace: [DndMcpAICsharpFun.Features.Combat.Live](DndMcpAICsharpFun.Features.Combat.Live.md)  
Assembly: DndMcpAICsharpFun.dll  

The hit points of a campaign's heroes in its running fight, for the pages that show a hero: the hero's own row follows
only when the fight ends.

```csharp
public interface IFightHeroHp
```

## Methods

### <a id="DndMcpAICsharpFun_Features_Combat_Live_IFightHeroHp_ReadAsync_System_Int64_System_Int64_"></a> ReadAsync\(long, long\)

By hero id, as this user may see them. Never throws: empty without a fight or when it does not answer.

```csharp
Task<IReadOnlyDictionary<long, FightHp>> ReadAsync(long campaignId, long userId)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary\-2)<[long](https://learn.microsoft.com/dotnet/api/system.int64), [FightHp](DndMcpAICsharpFun.Features.Combat.Live.FightHp.md)\>\>

