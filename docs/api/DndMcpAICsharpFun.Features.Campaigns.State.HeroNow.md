# <a id="DndMcpAICsharpFun_Features_Campaigns_State_HeroNow"></a> Class HeroNow

Namespace: [DndMcpAICsharpFun.Features.Campaigns.State](DndMcpAICsharpFun.Features.Campaigns.State.md)  
Assembly: DndMcpAICsharpFun.dll  

A hero as it is now: the sheet's limits with what the state says is used.

```csharp
public sealed record HeroNow : IEquatable<HeroNow>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[HeroNow](DndMcpAICsharpFun.Features.Campaigns.State.HeroNow.md)

#### Implements

[IEquatable<HeroNow\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_HeroNow__ctor_System_Int32_System_Int32_System_Int32_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Campaigns_State_SlotsLeft__DndMcpAICsharpFun_Features_Campaigns_State_SlotsLeft_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Campaigns_State_HitDiceLeft__System_Collections_Generic_IReadOnlyList_System_String__System_Int32_DndMcpAICsharpFun_Features_Campaigns_State_HeroFeatures_"></a> HeroNow\(int, int, int, IReadOnlyList<SlotsLeft\>, SlotsLeft?, IReadOnlyList<HitDiceLeft\>, IReadOnlyList<string\>, int, HeroFeatures\)

A hero as it is now: the sheet's limits with what the state says is used.

```csharp
public HeroNow(int CurrentHp, int MaxHp, int TempHp, IReadOnlyList<SlotsLeft> Slots, SlotsLeft? Pact, IReadOnlyList<HitDiceLeft> HitDice, IReadOnlyList<string> ClassesWithoutHitDie, int Exhaustion, HeroFeatures Features)
```

#### Parameters

`CurrentHp` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`MaxHp` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`TempHp` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Slots` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[SlotsLeft](DndMcpAICsharpFun.Features.Campaigns.State.SlotsLeft.md)\>

`Pact` [SlotsLeft](DndMcpAICsharpFun.Features.Campaigns.State.SlotsLeft.md)?

`HitDice` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[HitDiceLeft](DndMcpAICsharpFun.Features.Campaigns.State.HitDiceLeft.md)\>

`ClassesWithoutHitDie` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

`Exhaustion` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Features` [HeroFeatures](DndMcpAICsharpFun.Features.Campaigns.State.HeroFeatures.md)

## Properties

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_HeroNow_ClassesWithoutHitDie"></a> ClassesWithoutHitDie

```csharp
public IReadOnlyList<string> ClassesWithoutHitDie { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_HeroNow_Coins"></a> Coins

```csharp
public Coins Coins { get; init; }
```

#### Property Value

 [Coins](DndMcpAICsharpFun.Domain.Coins.md)

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_HeroNow_Conditions"></a> Conditions

The marked conditions.

```csharp
public IReadOnlyList<Condition> Conditions { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[Condition](DndMcpAICsharpFun.Features.Combat.Condition.md)\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_HeroNow_CurrentHp"></a> CurrentHp

```csharp
public int CurrentHp { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_HeroNow_Exhaustion"></a> Exhaustion

```csharp
public int Exhaustion { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_HeroNow_Features"></a> Features

```csharp
public HeroFeatures Features { get; init; }
```

#### Property Value

 [HeroFeatures](DndMcpAICsharpFun.Features.Campaigns.State.HeroFeatures.md)

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_HeroNow_HitDice"></a> HitDice

```csharp
public IReadOnlyList<HitDiceLeft> HitDice { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[HitDiceLeft](DndMcpAICsharpFun.Features.Campaigns.State.HitDiceLeft.md)\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_HeroNow_MaxHp"></a> MaxHp

```csharp
public int MaxHp { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_HeroNow_Pact"></a> Pact

```csharp
public SlotsLeft? Pact { get; init; }
```

#### Property Value

 [SlotsLeft](DndMcpAICsharpFun.Features.Campaigns.State.SlotsLeft.md)?

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_HeroNow_Slots"></a> Slots

```csharp
public IReadOnlyList<SlotsLeft> Slots { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[SlotsLeft](DndMcpAICsharpFun.Features.Campaigns.State.SlotsLeft.md)\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_HeroNow_TempHp"></a> TempHp

```csharp
public int TempHp { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

