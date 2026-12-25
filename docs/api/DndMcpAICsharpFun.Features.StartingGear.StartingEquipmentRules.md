# <a id="DndMcpAICsharpFun_Features_StartingGear_StartingEquipmentRules"></a> Class StartingEquipmentRules

Namespace: [DndMcpAICsharpFun.Features.StartingGear](DndMcpAICsharpFun.Features.StartingGear.md)  
Assembly: DndMcpAICsharpFun.dll  

A new hero's equipment: what the packages give, what the gold buys and what is worn. Pure; the New hero page
and the service that saves the hero ask the same methods.

```csharp
public static class StartingEquipmentRules
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[StartingEquipmentRules](DndMcpAICsharpFun.Features.StartingGear.StartingEquipmentRules.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_Features_StartingGear_StartingEquipmentRules_ChoiceTitle_DndMcpAICsharpFun_Domain_Entities_CanonicalStartingEquipment_System_Int32_"></a> ChoiceTitle\(CanonicalStartingEquipment, int\)

"Choice 2" of a package that lets the hero choose more than once; null when there is nothing to tell apart.

```csharp
public static string? ChoiceTitle(CanonicalStartingEquipment package, int choiceAt)
```

#### Parameters

`package` [CanonicalStartingEquipment](DndMcpAICsharpFun.Domain.Entities.CanonicalStartingEquipment.md)

`choiceAt` [int](https://learn.microsoft.com/dotnet/api/system.int32)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_StartingGear_StartingEquipmentRules_Cost_System_Decimal_System_Int32_"></a> Cost\(decimal, int\)

What an item costs; a part of a copper piece costs a whole one.

```csharp
public static long Cost(decimal price, int quantity)
```

#### Parameters

`price` [decimal](https://learn.microsoft.com/dotnet/api/system.decimal)

`quantity` [int](https://learn.microsoft.com/dotnet/api/system.int32)

#### Returns

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="DndMcpAICsharpFun_Features_StartingGear_StartingEquipmentRules_Dress_DndMcpAICsharpFun_Domain_CharacterSheet_"></a> Dress\(CharacterSheet\)

What a trained hero wears of what it has: the armour with the best armour class, unless it is better off
without, and a shield. Changes nothing on the sheet.

```csharp
public static WornArmor Dress(CharacterSheet sheet)
```

#### Parameters

`sheet` [CharacterSheet](DndMcpAICsharpFun.Domain.CharacterSheet.md)

#### Returns

 [WornArmor](DndMcpAICsharpFun.Domain.WornArmor.md)

### <a id="DndMcpAICsharpFun_Features_StartingGear_StartingEquipmentRules_OptionText_DndMcpAICsharpFun_Domain_Entities_PackageOption_"></a> OptionText\(PackageOption\)

What an option holds in one line; a dot between the items, because names have commas ("Crossbow, light").

```csharp
public static string OptionText(PackageOption option)
```

#### Parameters

`option` [PackageOption](DndMcpAICsharpFun.Domain.Entities.PackageOption.md)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_StartingGear_StartingEquipmentRules_PickText_DndMcpAICsharpFun_Domain_Entities_PackagePick_"></a> PickText\(PackagePick\)

"Martial weapon", "2 × Simple weapon".

```csharp
public static string PickText(PackagePick pick)
```

#### Parameters

`pick` [PackagePick](DndMcpAICsharpFun.Domain.Entities.PackagePick.md)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_StartingGear_StartingEquipmentRules_Shop_System_Collections_Generic_IEnumerable_DndMcpAICsharpFun_Features_Equipment_CatalogItem__DndMcpAICsharpFun_Domain_DndVersion_"></a> Shop\(IEnumerable<CatalogItem\>, DndVersion\)

The ordinary gear of the edition's core book that has a price.

```csharp
public static IReadOnlyList<CatalogItem> Shop(IEnumerable<CatalogItem> catalog, DndVersion edition)
```

#### Parameters

`catalog` [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable\-1)<[CatalogItem](DndMcpAICsharpFun.Features.Equipment.CatalogItem.md)\>

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

#### Returns

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[CatalogItem](DndMcpAICsharpFun.Features.Equipment.CatalogItem.md)\>

### <a id="DndMcpAICsharpFun_Features_StartingGear_StartingEquipmentRules_Taken_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Domain_Entities_PackageOption__DndMcpAICsharpFun_Features_StartingGear_GearPart_System_Int32_DndMcpAICsharpFun_Features_StartingGear_GearChoice_"></a> Taken\(IReadOnlyList<PackageOption\>, GearPart, int, GearChoice\)

The option taken of a choice: the only one, or the one with the chosen key; null when none is.

```csharp
public static PackageOption? Taken(IReadOnlyList<PackageOption> options, GearPart part, int choiceAt, GearChoice choice)
```

#### Parameters

`options` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[PackageOption](DndMcpAICsharpFun.Domain.Entities.PackageOption.md)\>

`part` [GearPart](DndMcpAICsharpFun.Features.StartingGear.GearPart.md)

`choiceAt` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`choice` [GearChoice](DndMcpAICsharpFun.Features.StartingGear.GearChoice.md)

#### Returns

 [PackageOption](DndMcpAICsharpFun.Domain.Entities.PackageOption.md)?

### <a id="DndMcpAICsharpFun_Features_StartingGear_StartingEquipmentRules_Text_System_Decimal_"></a> Text\(decimal\)

"12 gp 5 sp"; "0 gp" for nothing.

```csharp
public static string Text(decimal copper)
```

#### Parameters

`copper` [decimal](https://learn.microsoft.com/dotnet/api/system.decimal)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_StartingGear_StartingEquipmentRules_Work_DndMcpAICsharpFun_Features_StartingGear_StartingPackages_DndMcpAICsharpFun_Features_StartingGear_GearChoice_System_Func_System_String_System_Nullable_System_Decimal___"></a> Work\(StartingPackages, GearChoice, Func<string, decimal?\>\)

```csharp
public static StartingGearResult Work(StartingPackages books, GearChoice choice, Func<string, decimal?> price)
```

#### Parameters

`books` [StartingPackages](DndMcpAICsharpFun.Features.StartingGear.StartingPackages.md)

`choice` [GearChoice](DndMcpAICsharpFun.Features.StartingGear.GearChoice.md)

`price` [Func](https://learn.microsoft.com/dotnet/api/system.func\-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [decimal](https://learn.microsoft.com/dotnet/api/system.decimal)?\>

#### Returns

 [StartingGearResult](DndMcpAICsharpFun.Features.StartingGear.StartingGearResult.md)

