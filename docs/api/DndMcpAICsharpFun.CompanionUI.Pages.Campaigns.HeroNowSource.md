# <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroNowSource"></a> Class HeroNowSource

Namespace: [DndMcpAICsharpFun.CompanionUI.Pages.Campaigns](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public class HeroNowSource : IHeroNowSource
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[HeroNowSource](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.HeroNowSource.md)

#### Derived

[HeroPageSource](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.HeroPageSource.md)

#### Implements

[IHeroNowSource](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.IHeroNowSource.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroNowSource__ctor_DndMcpAICsharpFun_Features_Campaigns_State_HeroStateRepository_DndMcpAICsharpFun_Features_Combat_Live_IFightHeroHp_DndMcpAICsharpFun_Features_Campaigns_HeroPlaceRepository_"></a> HeroNowSource\(HeroStateRepository, IFightHeroHp, HeroPlaceRepository\)

```csharp
public HeroNowSource(HeroStateRepository states, IFightHeroHp fightHp, HeroPlaceRepository places)
```

#### Parameters

`states` [HeroStateRepository](DndMcpAICsharpFun.Features.Campaigns.State.HeroStateRepository.md)

`fightHp` [IFightHeroHp](DndMcpAICsharpFun.Features.Combat.Live.IFightHeroHp.md)

`places` [HeroPlaceRepository](DndMcpAICsharpFun.Features.Campaigns.HeroPlaceRepository.md)

## Methods

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroNowSource_FightRunsAsync_System_Int64_System_Int64_"></a> FightRunsAsync\(long, long\)

A fight of the campaign is running with heroes in it: nobody is marked then.

```csharp
public Task<bool> FightRunsAsync(long campaignId, long userId)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[bool](https://learn.microsoft.com/dotnet/api/system.boolean)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroNowSource_MarkAsync_System_Int64_System_Int64_System_Boolean_System_Threading_CancellationToken_"></a> MarkAsync\(long, long, bool, CancellationToken\)

For the Owner and Co-DMs: marks a hero of the campaign dead or alive.

```csharp
public Task<HeroChangeResult> MarkAsync(long campaignId, long heroId, bool alive, CancellationToken ct)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`heroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`alive` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[HeroChangeResult](DndMcpAICsharpFun.Features.Campaigns.HeroChangeResult.md)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroNowSource_NowAsync_System_Int64_System_Int64_System_Threading_CancellationToken_"></a> NowAsync\(long, long, CancellationToken\)

The hero's hit points (the fight's own while it is in one), slots, Hit Dice and exhaustion. Null: hidden or gone.

```csharp
public Task<HeroNowRead?> NowAsync(long heroId, long userId, CancellationToken ct)
```

#### Parameters

`heroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[HeroNowRead](DndMcpAICsharpFun.Features.Campaigns.State.HeroNowRead.md)?\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroNowSource_StepAsync_System_Int64_DndMcpAICsharpFun_Features_Campaigns_State_HeroStep_System_Threading_CancellationToken_"></a> StepAsync\(long, HeroStep, CancellationToken\)

```csharp
public Task<HeroStepResult> StepAsync(long heroId, HeroStep step, CancellationToken ct)
```

#### Parameters

`heroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`step` [HeroStep](DndMcpAICsharpFun.Features.Campaigns.State.HeroStep.md)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[HeroStepResult](DndMcpAICsharpFun.Features.Campaigns.State.HeroStepResult.md)\>

