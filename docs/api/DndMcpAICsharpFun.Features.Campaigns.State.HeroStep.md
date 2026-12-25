# <a id="DndMcpAICsharpFun_Features_Campaigns_State_HeroStep"></a> Class HeroStep

Namespace: [DndMcpAICsharpFun.Features.Campaigns.State](DndMcpAICsharpFun.Features.Campaigns.State.md)  
Assembly: DndMcpAICsharpFun.dll  

One change of a hero's state, such as "spend one level 3 slot". Closed: a new one does not build until
`HeroStateRules` takes it.

```csharp
public abstract record HeroStep : IEquatable<HeroStep>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[HeroStep](DndMcpAICsharpFun.Features.Campaigns.State.HeroStep.md)

#### Derived

[HeroStep.AddCoins](DndMcpAICsharpFun.Features.Campaigns.State.HeroStep.AddCoins.md), 
[HeroStep.AddOwnCounter](DndMcpAICsharpFun.Features.Campaigns.State.HeroStep.AddOwnCounter.md), 
[HeroStep.ChangeOwnCounter](DndMcpAICsharpFun.Features.Campaigns.State.HeroStep.ChangeOwnCounter.md), 
[HeroStep.Damage](DndMcpAICsharpFun.Features.Campaigns.State.HeroStep.Damage.md), 
[HeroStep.GainTempHp](DndMcpAICsharpFun.Features.Campaigns.State.HeroStep.GainTempHp.md), 
[HeroStep.Heal](DndMcpAICsharpFun.Features.Campaigns.State.HeroStep.Heal.md), 
[HeroStep.LowerExhaustion](DndMcpAICsharpFun.Features.Campaigns.State.HeroStep.LowerExhaustion.md), 
[HeroStep.RaiseExhaustion](DndMcpAICsharpFun.Features.Campaigns.State.HeroStep.RaiseExhaustion.md), 
[HeroStep.RemoveOwnCounter](DndMcpAICsharpFun.Features.Campaigns.State.HeroStep.RemoveOwnCounter.md), 
[HeroStep.RestoreHitDie](DndMcpAICsharpFun.Features.Campaigns.State.HeroStep.RestoreHitDie.md), 
[HeroStep.RestorePactSlot](DndMcpAICsharpFun.Features.Campaigns.State.HeroStep.RestorePactSlot.md), 
[HeroStep.RestoreSlot](DndMcpAICsharpFun.Features.Campaigns.State.HeroStep.RestoreSlot.md), 
[HeroStep.RestoreUse](DndMcpAICsharpFun.Features.Campaigns.State.HeroStep.RestoreUse.md), 
[HeroStep.SetCondition](DndMcpAICsharpFun.Features.Campaigns.State.HeroStep.SetCondition.md), 
[HeroStep.SetExhaustion](DndMcpAICsharpFun.Features.Campaigns.State.HeroStep.SetExhaustion.md), 
[HeroStep.SpendHitDie](DndMcpAICsharpFun.Features.Campaigns.State.HeroStep.SpendHitDie.md), 
[HeroStep.SpendPactSlot](DndMcpAICsharpFun.Features.Campaigns.State.HeroStep.SpendPactSlot.md), 
[HeroStep.SpendSlot](DndMcpAICsharpFun.Features.Campaigns.State.HeroStep.SpendSlot.md), 
[HeroStep.SpendUse](DndMcpAICsharpFun.Features.Campaigns.State.HeroStep.SpendUse.md), 
[HeroStep.StartWait](DndMcpAICsharpFun.Features.Campaigns.State.HeroStep.StartWait.md), 
[HeroStep.TakeCoins](DndMcpAICsharpFun.Features.Campaigns.State.HeroStep.TakeCoins.md)

#### Implements

[IEquatable<HeroStep\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Properties

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_HeroStep_WaitsForFight"></a> WaitsForFight

A running fight holds the hit points and the conditions, and nothing it does not use up itself changes
during it, so these steps wait for its end.

```csharp
public bool WaitsForFight { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

