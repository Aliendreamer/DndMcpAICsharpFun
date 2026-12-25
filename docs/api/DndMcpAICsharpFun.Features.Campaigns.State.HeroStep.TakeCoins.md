# <a id="DndMcpAICsharpFun_Features_Campaigns_State_HeroStep_TakeCoins"></a> Class HeroStep.TakeCoins

Namespace: [DndMcpAICsharpFun.Features.Campaigns.State](DndMcpAICsharpFun.Features.Campaigns.State.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed record HeroStep.TakeCoins : HeroStep, IEquatable<HeroStep>, IEquatable<HeroStep.TakeCoins>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[HeroStep](DndMcpAICsharpFun.Features.Campaigns.State.HeroStep.md) ← 
[HeroStep.TakeCoins](DndMcpAICsharpFun.Features.Campaigns.State.HeroStep.TakeCoins.md)

#### Implements

[IEquatable<HeroStep\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1), 
[IEquatable<HeroStep.TakeCoins\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[HeroStep.WaitsForFight](DndMcpAICsharpFun.Features.Campaigns.State.HeroStep.md\#DndMcpAICsharpFun\_Features\_Campaigns\_State\_HeroStep\_WaitsForFight), 
[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_HeroStep_TakeCoins__ctor_DndMcpAICsharpFun_Domain_Coin_System_Int32_"></a> TakeCoins\(Coin, int\)

```csharp
public TakeCoins(Coin Coin, int Amount)
```

#### Parameters

`Coin` [Coin](DndMcpAICsharpFun.Domain.Coin.md)

`Amount` [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Properties

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_HeroStep_TakeCoins_Amount"></a> Amount

```csharp
public int Amount { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_HeroStep_TakeCoins_Coin"></a> Coin

```csharp
public Coin Coin { get; init; }
```

#### Property Value

 [Coin](DndMcpAICsharpFun.Domain.Coin.md)

