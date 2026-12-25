# <a id="DndMcpAICsharpFun_Features_Dice_RollBonuses"></a> Class RollBonuses

Namespace: [DndMcpAICsharpFun.Features.Dice](DndMcpAICsharpFun.Features.Dice.md)  
Assembly: DndMcpAICsharpFun.dll  

Works out the bonus a hero adds to a roll from the sheet. Pure: no I/O.

```csharp
public static class RollBonuses
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[RollBonuses](DndMcpAICsharpFun.Features.Dice.RollBonuses.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_Features_Dice_RollBonuses_AbilityOf_System_String_"></a> AbilityOf\(string\)

The ability a skill is based on. Throws for a name that is not one of the 18 skills.

```csharp
public static Ability AbilityOf(string skill)
```

#### Parameters

`skill` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [Ability](DndMcpAICsharpFun.Features.Dice.Ability.md)

### <a id="DndMcpAICsharpFun_Features_Dice_RollBonuses_AbilityUsed_DndMcpAICsharpFun_Domain_CharacterSheet_DndMcpAICsharpFun_Features_Dice_RollPurpose_DndMcpAICsharpFun_Features_Dice_WeaponInfo_"></a> AbilityUsed\(CharacterSheet, RollPurpose, WeaponInfo?\)

The ability a check, save or weapon attack uses; null for every other roll and when it can't be known.

```csharp
public static Ability? AbilityUsed(CharacterSheet sheet, RollPurpose purpose, WeaponInfo? weapon)
```

#### Parameters

`sheet` [CharacterSheet](DndMcpAICsharpFun.Domain.CharacterSheet.md)

`purpose` [RollPurpose](DndMcpAICsharpFun.Features.Dice.RollPurpose.md)

`weapon` [WeaponInfo](DndMcpAICsharpFun.Features.Dice.WeaponInfo.md)?

#### Returns

 [Ability](DndMcpAICsharpFun.Features.Dice.Ability.md)?

### <a id="DndMcpAICsharpFun_Features_Dice_RollBonuses_AsksDueling_DndMcpAICsharpFun_Domain_CharacterSheet_DndMcpAICsharpFun_Features_Dice_WeaponInfo_"></a> AsksDueling\(CharacterSheet, WeaponInfo?\)

Whether the hero has Dueling and the weapon is a melee weapon that is not two-handed: the only damage
roll that asks whether the other hand is free.

```csharp
public static bool AsksDueling(CharacterSheet sheet, WeaponInfo? weapon)
```

#### Parameters

`sheet` [CharacterSheet](DndMcpAICsharpFun.Domain.CharacterSheet.md)

`weapon` [WeaponInfo](DndMcpAICsharpFun.Features.Dice.WeaponInfo.md)?

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Dice_RollBonuses_Choices_DndMcpAICsharpFun_Domain_CharacterSheet_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Dice_WeaponInfo__"></a> Choices\(CharacterSheet, IReadOnlyList<WeaponInfo\>\)

```csharp
public static IReadOnlyList<RollPurpose> Choices(CharacterSheet sheet, IReadOnlyList<WeaponInfo> knownWeapons)
```

#### Parameters

`sheet` [CharacterSheet](DndMcpAICsharpFun.Domain.CharacterSheet.md)

`knownWeapons` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[WeaponInfo](DndMcpAICsharpFun.Features.Dice.WeaponInfo.md)\>

#### Returns

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[RollPurpose](DndMcpAICsharpFun.Features.Dice.RollPurpose.md)\>

### <a id="DndMcpAICsharpFun_Features_Dice_RollBonuses_For_DndMcpAICsharpFun_Domain_CharacterSheet_DndMcpAICsharpFun_Domain_DndVersion_DndMcpAICsharpFun_Features_Dice_RollPurpose_DndMcpAICsharpFun_Features_Dice_WeaponInfo_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Dice_ItemBonus__DndMcpAICsharpFun_Features_Dice_AuraSource_System_Nullable_System_Boolean__"></a> For\(CharacterSheet, DndVersion, RollPurpose, WeaponInfo?, IReadOnlyList<ItemBonus\>?, AuraSource?, bool?\)

```csharp
public static RollBonus For(CharacterSheet sheet, DndVersion edition, RollPurpose purpose, WeaponInfo? weapon, IReadOnlyList<ItemBonus>? items = null, AuraSource? aura = null, bool? oneWeaponInHand = null)
```

#### Parameters

`sheet` [CharacterSheet](DndMcpAICsharpFun.Domain.CharacterSheet.md)

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`purpose` [RollPurpose](DndMcpAICsharpFun.Features.Dice.RollPurpose.md)

`weapon` [WeaponInfo](DndMcpAICsharpFun.Features.Dice.WeaponInfo.md)?

`items` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[ItemBonus](DndMcpAICsharpFun.Features.Dice.ItemBonus.md)\>?

The hero's items that add to saves or checks (attuned when they need it), looked up when the roll
is a save, a skill or an ability check; null = not known, which makes those rolls "unknown" when the hero is attuned to
anything.

`aura` [AuraSource](DndMcpAICsharpFun.Features.Dice.AuraSource.md)?

`oneWeaponInHand` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)?

#### Returns

 [RollBonus](DndMcpAICsharpFun.Features.Dice.RollBonus.md)

### <a id="DndMcpAICsharpFun_Features_Dice_RollBonuses_HasKnownName_DndMcpAICsharpFun_Features_Dice_RollPurpose_"></a> HasKnownName\(RollPurpose\)

Whether a hero's roll names something real: one of the 18 skills, an ability for a save or check, and
any non-blank name for a weapon (a weapon the app has no data for still rolls, with "bonus unknown").
Initiative, spell attack and a free roll need no name. A DM roll is never a hero's.

```csharp
public static bool HasKnownName(RollPurpose purpose)
```

#### Parameters

`purpose` [RollPurpose](DndMcpAICsharpFun.Features.Dice.RollPurpose.md)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

