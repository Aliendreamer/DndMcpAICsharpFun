# <a id="DndMcpAICsharpFun_Features_Campaigns_State_HeroNowRead"></a> Class HeroNowRead

Namespace: [DndMcpAICsharpFun.Features.Campaigns.State](DndMcpAICsharpFun.Features.Campaigns.State.md)  
Assembly: DndMcpAICsharpFun.dll  

A hero's state as read; `CampaignId` is null for a practice hero. In a fight the stored hit points are those
from before it; `HpFromFight` says that the ones here are the fight's own, and
`FightMaxHalved` that exhaustion halved the fight's maximum.

```csharp
public sealed record HeroNowRead : IEquatable<HeroNowRead>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[HeroNowRead](DndMcpAICsharpFun.Features.Campaigns.State.HeroNowRead.md)

#### Implements

[IEquatable<HeroNowRead\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_HeroNowRead__ctor_DndMcpAICsharpFun_Features_Campaigns_State_HeroNow_System_Boolean_System_Nullable_System_Int64__System_Boolean_DndMcpAICsharpFun_Features_Campaigns_Rests_HeroRestRead_System_Boolean_DndMcpAICsharpFun_Features_Resolution_WeightBook_"></a> HeroNowRead\(HeroNow, bool, long?, bool, HeroRestRead?, bool, WeightBook?\)

A hero's state as read; `CampaignId` is null for a practice hero. In a fight the stored hit points are those
from before it; `HpFromFight` says that the ones here are the fight's own, and
`FightMaxHalved` that exhaustion halved the fight's maximum.

```csharp
public HeroNowRead(HeroNow Now, bool InFight, long? CampaignId, bool HpFromFight = false, HeroRestRead? Rest = null, bool FightMaxHalved = false, WeightBook? Weights = null)
```

#### Parameters

`Now` [HeroNow](DndMcpAICsharpFun.Features.Campaigns.State.HeroNow.md)

`InFight` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`CampaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)?

`HpFromFight` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`Rest` [HeroRestRead](DndMcpAICsharpFun.Features.Campaigns.Rests.HeroRestRead.md)?

`FightMaxHalved` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`Weights` [WeightBook](DndMcpAICsharpFun.Features.Resolution.WeightBook.md)?

## Properties

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_HeroNowRead_CampaignId"></a> CampaignId

```csharp
public long? CampaignId { get; init; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)?

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_HeroNowRead_FightMaxHalved"></a> FightMaxHalved

```csharp
public bool FightMaxHalved { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_HeroNowRead_HpFromFight"></a> HpFromFight

```csharp
public bool HpFromFight { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_HeroNowRead_InFight"></a> InFight

```csharp
public bool InFight { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_HeroNowRead_Now"></a> Now

```csharp
public HeroNow Now { get; init; }
```

#### Property Value

 [HeroNow](DndMcpAICsharpFun.Features.Campaigns.State.HeroNow.md)

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_HeroNowRead_Rest"></a> Rest

```csharp
public HeroRestRead? Rest { get; init; }
```

#### Property Value

 [HeroRestRead](DndMcpAICsharpFun.Features.Campaigns.Rests.HeroRestRead.md)?

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_HeroNowRead_Weights"></a> Weights

```csharp
public WeightBook? Weights { get; init; }
```

#### Property Value

 [WeightBook](DndMcpAICsharpFun.Features.Resolution.WeightBook.md)?

