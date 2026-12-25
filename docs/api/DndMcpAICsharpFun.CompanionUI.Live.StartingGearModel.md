# <a id="DndMcpAICsharpFun_CompanionUI_Live_StartingGearModel"></a> Class StartingGearModel

Namespace: [DndMcpAICsharpFun.CompanionUI.Live](DndMcpAICsharpFun.CompanionUI.Live.md)  
Assembly: DndMcpAICsharpFun.dll  

The "Equipment" part of the New hero page: what the books give the class and background picked, what was chosen
of it, the gold and the basket. The rules are `StartingEquipmentRules`.

```csharp
public sealed class StartingGearModel
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[StartingGearModel](DndMcpAICsharpFun.CompanionUI.Live.StartingGearModel.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_CompanionUI_Live_StartingGearModel__ctor_DndMcpAICsharpFun_Features_StartingGear_IStartingGearSource_DndMcpAICsharpFun_Features_Equipment_IEquipmentCatalog_DndMcpAICsharpFun_Features_Dice_IRandomSource_Microsoft_Extensions_Logging_ILogger_"></a> StartingGearModel\(IStartingGearSource, IEquipmentCatalog, IRandomSource, ILogger\)

The "Equipment" part of the New hero page: what the books give the class and background picked, what was chosen
of it, the gold and the basket. The rules are `StartingEquipmentRules`.

```csharp
public StartingGearModel(IStartingGearSource books, IEquipmentCatalog catalog, IRandomSource random, ILogger log)
```

#### Parameters

`books` [IStartingGearSource](DndMcpAICsharpFun.Features.StartingGear.IStartingGearSource.md)

`catalog` [IEquipmentCatalog](DndMcpAICsharpFun.Features.Equipment.IEquipmentCatalog.md)

`random` [IRandomSource](DndMcpAICsharpFun.Features.Dice.IRandomSource.md)

`log` [ILogger](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.ilogger)

## Fields

### <a id="DndMcpAICsharpFun_CompanionUI_Live_StartingGearModel_BackgroundText"></a> BackgroundText

```csharp
public const string BackgroundText = "Pick a background to see what it adds."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_StartingGearModel_GoldText"></a> GoldText

```csharp
public const string GoldText = "Roll gold and buy"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_StartingGearModel_LaterHint"></a> LaterHint

```csharp
public const string LaterHint = "The hero starts with nothing. Add equipment on the hero's page."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_StartingGearModel_LaterText"></a> LaterText

```csharp
public const string LaterText = "Decide later"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_StartingGearModel_NothingText"></a> NothingText

```csharp
public const string NothingText = "The books on file have no starting equipment for this class and background."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_StartingGearModel_PackageText"></a> PackageText

```csharp
public const string PackageText = "The books' package"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_StartingGearModel_ShopFailedText"></a> ShopFailedText

```csharp
public const string ShopFailedText = "The shop can't be read right now. You can buy things later."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Properties

### <a id="DndMcpAICsharpFun_CompanionUI_Live_StartingGearModel_Basket"></a> Basket

```csharp
public IReadOnlyList<PackageItem> Basket { get; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[PackageItem](DndMcpAICsharpFun.Domain.Entities.PackageItem.md)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Live_StartingGearModel_Books"></a> Books

```csharp
public StartingPackages Books { get; }
```

#### Property Value

 [StartingPackages](DndMcpAICsharpFun.Features.StartingGear.StartingPackages.md)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_StartingGearModel_CanRollGold"></a> CanRollGold

```csharp
public bool CanRollGold { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_StartingGearModel_Categories"></a> Categories

```csharp
public IReadOnlyList<string> Categories { get; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Live_StartingGearModel_Category"></a> Category

```csharp
public string Category { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_StartingGearModel_Choice"></a> Choice

```csharp
public GearChoice Choice { get; }
```

#### Property Value

 [GearChoice](DndMcpAICsharpFun.Features.StartingGear.GearChoice.md)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_StartingGearModel_Mode"></a> Mode

The packages unless something else was wanted and is possible; nothing yet when the books have none.

```csharp
public GearMode Mode { get; }
```

#### Property Value

 [GearMode](DndMcpAICsharpFun.Features.StartingGear.GearMode.md)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_StartingGearModel_Offers"></a> Offers

```csharp
public IReadOnlyList<CatalogItem> Offers { get; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[CatalogItem](DndMcpAICsharpFun.Features.Equipment.CatalogItem.md)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Live_StartingGearModel_Result"></a> Result

```csharp
public StartingGearResult Result { get; }
```

#### Property Value

 [StartingGearResult](DndMcpAICsharpFun.Features.StartingGear.StartingGearResult.md)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_StartingGearModel_RolledGold"></a> RolledGold

```csharp
public int? RolledGold { get; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)?

### <a id="DndMcpAICsharpFun_CompanionUI_Live_StartingGearModel_Search"></a> Search

```csharp
public string Search { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_StartingGearModel_Shop"></a> Shop

```csharp
public IReadOnlyList<CatalogItem> Shop { get; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[CatalogItem](DndMcpAICsharpFun.Features.Equipment.CatalogItem.md)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Live_StartingGearModel_ShopFailed"></a> ShopFailed

```csharp
public bool ShopFailed { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

## Methods

### <a id="DndMcpAICsharpFun_CompanionUI_Live_StartingGearModel_Buy_System_String_"></a> Buy\(string\)

```csharp
public void Buy(string name)
```

#### Parameters

`name` [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_StartingGearModel_CanBuy_System_String_"></a> CanBuy\(string\)

One more fits the money left.

```csharp
public bool CanBuy(string name)
```

#### Parameters

`name` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_StartingGearModel_Pick_DndMcpAICsharpFun_Features_StartingGear_PickSlot_System_Int32_System_Int32_System_String_"></a> Pick\(PickSlot, int, int, string?\)

```csharp
public void Pick(PickSlot slot, int count, int at, string? name)
```

#### Parameters

`slot` [PickSlot](DndMcpAICsharpFun.Features.StartingGear.PickSlot.md)

`count` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`at` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`name` [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_CompanionUI_Live_StartingGearModel_Picked_DndMcpAICsharpFun_Features_StartingGear_PickSlot_System_Int32_"></a> Picked\(PickSlot, int\)

```csharp
public string Picked(PickSlot slot, int at)
```

#### Parameters

`slot` [PickSlot](DndMcpAICsharpFun.Features.StartingGear.PickSlot.md)

`at` [int](https://learn.microsoft.com/dotnet/api/system.int32)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_StartingGearModel_PriceOf_System_String_"></a> PriceOf\(string\)

```csharp
public decimal? PriceOf(string name)
```

#### Parameters

`name` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [decimal](https://learn.microsoft.com/dotnet/api/system.decimal)?

### <a id="DndMcpAICsharpFun_CompanionUI_Live_StartingGearModel_PutBack_System_String_"></a> PutBack\(string\)

```csharp
public void PutBack(string name)
```

#### Parameters

`name` [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_StartingGearModel_RollGold"></a> RollGold\(\)

```csharp
public void RollGold()
```

### <a id="DndMcpAICsharpFun_CompanionUI_Live_StartingGearModel_ShowAsync_DndMcpAICsharpFun_Domain_DndVersion_System_String_System_String_System_String_System_Threading_CancellationToken_"></a> ShowAsync\(DndVersion, string, string, string?, CancellationToken\)

Takes the class and background the page shows now. What was chosen of another one is dropped.

```csharp
public Task ShowAsync(DndVersion edition, string className, string background, string? backgroundSource, CancellationToken ct = default)
```

#### Parameters

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`className` [string](https://learn.microsoft.com/dotnet/api/system.string)

`background` [string](https://learn.microsoft.com/dotnet/api/system.string)

`backgroundSource` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_StartingGearModel_TakeOption_DndMcpAICsharpFun_Features_StartingGear_GearPart_System_Int32_System_String_"></a> TakeOption\(GearPart, int, string\)

```csharp
public void TakeOption(GearPart part, int choice, string key)
```

#### Parameters

`part` [GearPart](DndMcpAICsharpFun.Features.StartingGear.GearPart.md)

`choice` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`key` [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_StartingGearModel_Taken_DndMcpAICsharpFun_Features_StartingGear_GearPart_System_Int32_"></a> Taken\(GearPart, int\)

```csharp
public PackageOption? Taken(GearPart part, int choice)
```

#### Parameters

`part` [GearPart](DndMcpAICsharpFun.Features.StartingGear.GearPart.md)

`choice` [int](https://learn.microsoft.com/dotnet/api/system.int32)

#### Returns

 [PackageOption](DndMcpAICsharpFun.Domain.Entities.PackageOption.md)?

### <a id="DndMcpAICsharpFun_CompanionUI_Live_StartingGearModel_Want_DndMcpAICsharpFun_Features_StartingGear_GearMode_"></a> Want\(GearMode\)

```csharp
public void Want(GearMode mode)
```

#### Parameters

`mode` [GearMode](DndMcpAICsharpFun.Features.StartingGear.GearMode.md)

