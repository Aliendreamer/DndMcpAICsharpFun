# <a id="DndMcpAICsharpFun_CompanionUI_Live_RewardGiveModel"></a> Class RewardGiveModel

Namespace: [DndMcpAICsharpFun.CompanionUI.Live](DndMcpAICsharpFun.CompanionUI.Live.md)  
Assembly: DndMcpAICsharpFun.dll  

Who gets what of one reward while the DM decides. The database judges the give again.

```csharp
public sealed class RewardGiveModel
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[RewardGiveModel](DndMcpAICsharpFun.CompanionUI.Live.RewardGiveModel.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_CompanionUI_Live_RewardGiveModel__ctor_DndMcpAICsharpFun_Features_Encounters_Treasure_RewardOffer_"></a> RewardGiveModel\(RewardOffer\)

```csharp
public RewardGiveModel(RewardOffer offer)
```

#### Parameters

`offer` [RewardOffer](DndMcpAICsharpFun.Features.Encounters.Treasure.RewardOffer.md)

## Properties

### <a id="DndMcpAICsharpFun_CompanionUI_Live_RewardGiveModel_Confirmation"></a> Confirmation

What to ask before the give: what no hero gets, or that nobody gets anything. Null when all is handed out.

```csharp
public string? Confirmation { get; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_CompanionUI_Live_RewardGiveModel_Kinds"></a> Kinds

The kinds of coin the reward has or a hero still gets, the most worth first.

```csharp
public IReadOnlyList<Coin> Kinds { get; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[Coin](DndMcpAICsharpFun.Domain.Coin.md)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Live_RewardGiveModel_Offer"></a> Offer

```csharp
public RewardOffer Offer { get; }
```

#### Property Value

 [RewardOffer](DndMcpAICsharpFun.Features.Encounters.Treasure.RewardOffer.md)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_RewardGiveModel_Problem"></a> Problem

```csharp
public string? Problem { get; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

## Methods

### <a id="DndMcpAICsharpFun_CompanionUI_Live_RewardGiveModel_CoinsOf_System_Int64_DndMcpAICsharpFun_Domain_Coin_"></a> CoinsOf\(long, Coin\)

```csharp
public int CoinsOf(long heroId, Coin coin)
```

#### Parameters

`heroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`coin` [Coin](DndMcpAICsharpFun.Domain.Coin.md)

#### Returns

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_RewardGiveModel_Give_System_Int32_System_Nullable_System_Int64__"></a> Give\(int, long?\)

Null gives the item to nobody. An open item can't be given: the exact one is picked first.

```csharp
public void Give(int item, long? heroId)
```

#### Parameters

`item` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`heroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)?

### <a id="DndMcpAICsharpFun_CompanionUI_Live_RewardGiveModel_HolderOf_System_Int32_"></a> HolderOf\(int\)

```csharp
public long? HolderOf(int item)
```

#### Parameters

`item` [int](https://learn.microsoft.com/dotnet/api/system.int32)

#### Returns

 [long](https://learn.microsoft.com/dotnet/api/system.int64)?

### <a id="DndMcpAICsharpFun_CompanionUI_Live_RewardGiveModel_IsSecret_System_Int32_"></a> IsSecret\(int\)

```csharp
public bool IsSecret(int item)
```

#### Parameters

`item` [int](https://learn.microsoft.com/dotnet/api/system.int32)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_RewardGiveModel_Left_DndMcpAICsharpFun_Domain_Coin_"></a> Left\(Coin\)

What no hero has of the kind; negative when more is handed out than there is.

```csharp
public int Left(Coin coin)
```

#### Parameters

`coin` [Coin](DndMcpAICsharpFun.Domain.Coin.md)

#### Returns

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_RewardGiveModel_SetCoins_System_Int64_DndMcpAICsharpFun_Domain_Coin_System_Int32_"></a> SetCoins\(long, Coin, int\)

```csharp
public void SetCoins(long heroId, Coin coin, int number)
```

#### Parameters

`heroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`coin` [Coin](DndMcpAICsharpFun.Domain.Coin.md)

`number` [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_RewardGiveModel_SetSecret_System_Int32_System_Boolean_"></a> SetSecret\(int, bool\)

```csharp
public void SetSecret(int item, bool secret)
```

#### Parameters

`item` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`secret` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_RewardGiveModel_Shares"></a> Shares\(\)

```csharp
public IReadOnlyList<HeroShare> Shares()
```

#### Returns

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[HeroShare](DndMcpAICsharpFun.Features.Encounters.Treasure.HeroShare.md)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Live_RewardGiveModel_Update_DndMcpAICsharpFun_Features_Encounters_Treasure_RewardOffer_"></a> Update\(RewardOffer\)

A reload of the reward. What was typed and ticked stays, unless what it was typed about changed.

```csharp
public void Update(RewardOffer offer)
```

#### Parameters

`offer` [RewardOffer](DndMcpAICsharpFun.Features.Encounters.Treasure.RewardOffer.md)

