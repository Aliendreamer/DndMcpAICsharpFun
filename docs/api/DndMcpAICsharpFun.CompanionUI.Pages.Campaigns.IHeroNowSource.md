# <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_IHeroNowSource"></a> Interface IHeroNowSource

Namespace: [DndMcpAICsharpFun.CompanionUI.Pages.Campaigns](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.md)  
Assembly: DndMcpAICsharpFun.dll  

A hero's current state, read and changed; what the hero page and the Game table share.

```csharp
public interface IHeroNowSource
```

## Methods

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_IHeroNowSource_FightRunsAsync_System_Int64_System_Int64_"></a> FightRunsAsync\(long, long\)

A fight of the campaign is running with heroes in it: nobody is marked then.

```csharp
Task<bool> FightRunsAsync(long campaignId, long userId)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[bool](https://learn.microsoft.com/dotnet/api/system.boolean)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_IHeroNowSource_MarkAsync_System_Int64_System_Int64_System_Boolean_System_Threading_CancellationToken_"></a> MarkAsync\(long, long, bool, CancellationToken\)

For the Owner and Co-DMs: marks a hero of the campaign dead or alive.

```csharp
Task<HeroChangeResult> MarkAsync(long campaignId, long heroId, bool alive, CancellationToken ct)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`heroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`alive` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[HeroChangeResult](DndMcpAICsharpFun.Features.Campaigns.HeroChangeResult.md)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_IHeroNowSource_NowAsync_System_Int64_System_Int64_System_Threading_CancellationToken_"></a> NowAsync\(long, long, CancellationToken\)

The hero's hit points (the fight's own while it is in one), slots, Hit Dice and exhaustion. Null: hidden or gone.

```csharp
Task<HeroNowRead?> NowAsync(long heroId, long userId, CancellationToken ct)
```

#### Parameters

`heroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[HeroNowRead](DndMcpAICsharpFun.Features.Campaigns.State.HeroNowRead.md)?\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_IHeroNowSource_StepAsync_System_Int64_DndMcpAICsharpFun_Features_Campaigns_State_HeroStep_System_Threading_CancellationToken_"></a> StepAsync\(long, HeroStep, CancellationToken\)

```csharp
Task<HeroStepResult> StepAsync(long heroId, HeroStep step, CancellationToken ct)
```

#### Parameters

`heroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`step` [HeroStep](DndMcpAICsharpFun.Features.Campaigns.State.HeroStep.md)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[HeroStepResult](DndMcpAICsharpFun.Features.Campaigns.State.HeroStepResult.md)\>

