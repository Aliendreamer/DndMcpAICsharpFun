# <a id="DndMcpAICsharpFun_Features_Campaigns_State_CarryingRules"></a> Class CarryingRules

Namespace: [DndMcpAICsharpFun.Features.Campaigns.State](DndMcpAICsharpFun.Features.Campaigns.State.md)  
Assembly: DndMcpAICsharpFun.dll  

The carrying rules of both editions, pure: at most Strength times 15 pounds, above that a speed of at most 5 feet, and
with the 2014 variant slower from Strength times 5 and hindered from Strength times 10. A trait that counts as one
size larger doubles all of them. An item without a known weight is named and never counted.

```csharp
public static class CarryingRules
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[CarryingRules](DndMcpAICsharpFun.Features.Campaigns.State.CarryingRules.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Fields

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_CarryingRules_DoublingTraits"></a> DoublingTraits

The traits of the books that double what a hero can carry, as a sheet names them.

```csharp
public static readonly IReadOnlyList<string> DoublingTraits
```

#### Field Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_CarryingRules_EncumberedPerStrength"></a> EncumberedPerStrength

```csharp
public const int EncumberedPerStrength = 5
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_CarryingRules_EncumberedSlow"></a> EncumberedSlow

```csharp
public const int EncumberedSlow = 10
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_CarryingRules_HeavyPerStrength"></a> HeavyPerStrength

```csharp
public const int HeavyPerStrength = 10
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_CarryingRules_HeavySlow"></a> HeavySlow

```csharp
public const int HeavySlow = 20
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_CarryingRules_HeavyText"></a> HeavyText

How a roll names the weight as a reason for its disadvantage.

```csharp
public const string HeavyText = "Heavily encumbered"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_CarryingRules_OverLimitSpeed"></a> OverLimitSpeed

```csharp
public const int OverLimitSpeed = 5
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_CarryingRules_PerStrength"></a> PerStrength

```csharp
public const int PerStrength = 15
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Methods

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_CarryingRules_For_DndMcpAICsharpFun_Domain_CharacterSheet_DndMcpAICsharpFun_Domain_Coins_DndMcpAICsharpFun_Features_Resolution_WeightBook_DndMcpAICsharpFun_Domain_DndVersion_System_Boolean_"></a> For\(CharacterSheet, Coins, WeightBook, DndVersion, bool\)

Null without a Strength: then there is no limit. <code class="paramref">variant</code> counts only in 2014.

```csharp
public static CarriedLoad? For(CharacterSheet sheet, Coins coins, WeightBook weights, DndVersion edition, bool variant)
```

#### Parameters

`sheet` [CharacterSheet](DndMcpAICsharpFun.Domain.CharacterSheet.md)

`coins` [Coins](DndMcpAICsharpFun.Domain.Coins.md)

`weights` [WeightBook](DndMcpAICsharpFun.Features.Resolution.WeightBook.md)

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`variant` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

#### Returns

 [CarriedLoad](DndMcpAICsharpFun.Features.Campaigns.State.CarriedLoad.md)?

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_CarryingRules_Hinders_DndMcpAICsharpFun_Features_Campaigns_State_CarriedLoad_System_Nullable_DndMcpAICsharpFun_Features_Dice_Ability__"></a> Hinders\(CarriedLoad?, Ability?\)

Whether the weight gives disadvantage on a check, attack or save of that ability.

```csharp
public static bool Hinders(CarriedLoad? load, Ability? ability)
```

#### Parameters

`load` [CarriedLoad](DndMcpAICsharpFun.Features.Campaigns.State.CarriedLoad.md)?

`ability` [Ability](DndMcpAICsharpFun.Features.Dice.Ability.md)?

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_CarryingRules_Speed_DndMcpAICsharpFun_Domain_DndVersion_System_Int32_System_Int32_DndMcpAICsharpFun_Features_Campaigns_State_CarriedLoad_"></a> Speed\(DndVersion, int, int, CarriedLoad?\)

The sheet's speed less the variant, then what exhaustion leaves, and at most 5 feet over the limit.
<code>Slowed</code> says that the weight took something off.

```csharp
public static (int Speed, bool Slowed) Speed(DndVersion edition, int sheetSpeed, int exhaustion, CarriedLoad? load)
```

#### Parameters

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`sheetSpeed` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`exhaustion` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`load` [CarriedLoad](DndMcpAICsharpFun.Features.Campaigns.State.CarriedLoad.md)?

#### Returns

 \([int](https://learn.microsoft.com/dotnet/api/system.int32) [Speed](https://learn.microsoft.com/dotnet/api/system.valuetuple\-system.int32,system.boolean\-.speed), [bool](https://learn.microsoft.com/dotnet/api/system.boolean) [Slowed](https://learn.microsoft.com/dotnet/api/system.valuetuple\-system.int32,system.boolean\-.slowed)\)

