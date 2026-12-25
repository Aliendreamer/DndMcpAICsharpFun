# <a id="DndMcpAICsharpFun_Features_LevelUp_MagicItemBonuses"></a> Class MagicItemBonuses

Namespace: [DndMcpAICsharpFun.Features.LevelUp](DndMcpAICsharpFun.Features.LevelUp.md)  
Assembly: DndMcpAICsharpFun.dll  

What a magic item adds to its wearer, read from the item's own record (the 5etools bonus fields the field-fill
copies onto the entity): <code>bonusAc</code>, <code>bonusSpellAttack</code>, <code>bonusSpellSaveDc</code>, <code>bonusProficiencyBonus</code>,
<code>ability</code>, <code>modifySpeed</code>, <code>bonusSavingThrow</code> and <code>bonusAbilityCheck</code> (those two read by the dice box).
<code>reqAttune</code> says whether the bonuses count only while attuned. Weapon and resistance fields are not read: the sheet
has nowhere to put them yet.

```csharp
public sealed record MagicItemBonuses : IEquatable<MagicItemBonuses>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[MagicItemBonuses](DndMcpAICsharpFun.Features.LevelUp.MagicItemBonuses.md)

#### Implements

[IEquatable<MagicItemBonuses\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_LevelUp_MagicItemBonuses__ctor_System_String_System_Boolean_System_Boolean_System_Int32_System_Int32_System_Int32_System_Int32_System_Collections_Generic_IReadOnlyDictionary_System_String_System_Int32__System_Collections_Generic_IReadOnlyDictionary_System_String_System_Int32__System_Int32_System_Nullable_System_Int32__System_Int32_System_Int32_"></a> MagicItemBonuses\(string, bool, bool, int, int, int, int, IReadOnlyDictionary<string, int\>, IReadOnlyDictionary<string, int\>, int, int?, int, int\)

What a magic item adds to its wearer, read from the item's own record (the 5etools bonus fields the field-fill
copies onto the entity): <code>bonusAc</code>, <code>bonusSpellAttack</code>, <code>bonusSpellSaveDc</code>, <code>bonusProficiencyBonus</code>,
<code>ability</code>, <code>modifySpeed</code>, <code>bonusSavingThrow</code> and <code>bonusAbilityCheck</code> (those two read by the dice box).
<code>reqAttune</code> says whether the bonuses count only while attuned. Weapon and resistance fields are not read: the sheet
has nowhere to put them yet.

```csharp
public MagicItemBonuses(string Name, bool RequiresAttunement, bool WornGear, int Ac, int SpellAttack, int SpellSaveDc, int Proficiency, IReadOnlyDictionary<string, int> AbilitySets, IReadOnlyDictionary<string, int> AbilityAdds, int AbilityMax, int? WalkSet, int WalkAdd, int WalkMultiply)
```

#### Parameters

`Name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`RequiresAttunement` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`WornGear` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

An armour or shield: its AC is the worn armour's business (<code>WornArmor.MagicBonus</code>), not an item bonus.

`Ac` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`SpellAttack` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`SpellSaveDc` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Proficiency` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`AbilitySets` [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary\-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [int](https://learn.microsoft.com/dotnet/api/system.int32)\>

"Becomes N if higher" (Gauntlets of Ogre Power), by ability key STR..CHA.

`AbilityAdds` [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary\-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [int](https://learn.microsoft.com/dotnet/api/system.int32)\>

Plain additions to an ability score, by ability key.

`AbilityMax` [int](https://learn.microsoft.com/dotnet/api/system.int32)

The score cap the item names for its additions; 0 = the usual 20.

`WalkSet` [int](https://learn.microsoft.com/dotnet/api/system.int32)?

`WalkAdd` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`WalkMultiply` [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Properties

### <a id="DndMcpAICsharpFun_Features_LevelUp_MagicItemBonuses_AbilityAdds"></a> AbilityAdds

Plain additions to an ability score, by ability key.

```csharp
public IReadOnlyDictionary<string, int> AbilityAdds { get; init; }
```

#### Property Value

 [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary\-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [int](https://learn.microsoft.com/dotnet/api/system.int32)\>

### <a id="DndMcpAICsharpFun_Features_LevelUp_MagicItemBonuses_AbilityCheck"></a> AbilityCheck

The bonus to every ability check, skills included (<code>bonusAbilityCheck</code>: Luckstone); 0 = none.

```csharp
public int AbilityCheck { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_LevelUp_MagicItemBonuses_AbilityMax"></a> AbilityMax

The score cap the item names for its additions; 0 = the usual 20.

```csharp
public int AbilityMax { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_LevelUp_MagicItemBonuses_AbilitySets"></a> AbilitySets

"Becomes N if higher" (Gauntlets of Ogre Power), by ability key STR..CHA.

```csharp
public IReadOnlyDictionary<string, int> AbilitySets { get; init; }
```

#### Property Value

 [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary\-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [int](https://learn.microsoft.com/dotnet/api/system.int32)\>

### <a id="DndMcpAICsharpFun_Features_LevelUp_MagicItemBonuses_Ac"></a> Ac

```csharp
public int Ac { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_LevelUp_MagicItemBonuses_AttuneClasses"></a> AttuneClasses

The classes that may attune to the item (from <code>reqAttuneTags</code> <code>{"class": ...}</code>); empty = any class.

```csharp
public IReadOnlyList<string> AttuneClasses { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Features_LevelUp_MagicItemBonuses_AttuneNeedsSpellcasting"></a> AttuneNeedsSpellcasting

True when only a spellcaster may attune (<code>reqAttuneTags</code> <code>{"spellcasting": true}</code>).

```csharp
public bool AttuneNeedsSpellcasting { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_LevelUp_MagicItemBonuses_HasEffect"></a> HasEffect

True when the item changes anything the engine works out.

```csharp
public bool HasEffect { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_LevelUp_MagicItemBonuses_Name"></a> Name

```csharp
public string Name { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_LevelUp_MagicItemBonuses_Proficiency"></a> Proficiency

```csharp
public int Proficiency { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_LevelUp_MagicItemBonuses_RequiresAttunement"></a> RequiresAttunement

```csharp
public bool RequiresAttunement { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_LevelUp_MagicItemBonuses_SavingThrow"></a> SavingThrow

The bonus to every saving throw (<code>bonusSavingThrow</code>: Cloak and Ring of Protection); 0 = none.

```csharp
public int SavingThrow { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_LevelUp_MagicItemBonuses_SpellAttack"></a> SpellAttack

```csharp
public int SpellAttack { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_LevelUp_MagicItemBonuses_SpellSaveDc"></a> SpellSaveDc

```csharp
public int SpellSaveDc { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_LevelUp_MagicItemBonuses_WalkAdd"></a> WalkAdd

```csharp
public int WalkAdd { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_LevelUp_MagicItemBonuses_WalkMultiply"></a> WalkMultiply

```csharp
public int WalkMultiply { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_LevelUp_MagicItemBonuses_WalkSet"></a> WalkSet

```csharp
public int? WalkSet { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)?

### <a id="DndMcpAICsharpFun_Features_LevelUp_MagicItemBonuses_WornGear"></a> WornGear

An armour or shield: its AC is the worn armour's business (<code>WornArmor.MagicBonus</code>), not an item bonus.

```csharp
public bool WornGear { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

## Methods

### <a id="DndMcpAICsharpFun_Features_LevelUp_MagicItemBonuses_AttuneRestriction_System_Collections_Generic_IEnumerable_System_String__System_Boolean_"></a> AttuneRestriction\(IEnumerable<string\>, bool\)

Why a hero with these classes cannot attune to the item; null when it can. Only the class and spellcasting
requirements are checked (alignment, species and the like are left to the table).

```csharp
public string? AttuneRestriction(IEnumerable<string> heroClasses, bool isSpellcaster)
```

#### Parameters

`heroClasses` [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

`isSpellcaster` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_LevelUp_MagicItemBonuses_From_System_String_System_Text_Json_JsonElement_"></a> From\(string, JsonElement\)

Reads the bonuses from a magic item entity's fields; never null (an item without bonuses has none).

```csharp
public static MagicItemBonuses From(string name, JsonElement fields)
```

#### Parameters

`name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`fields` [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)

#### Returns

 [MagicItemBonuses](DndMcpAICsharpFun.Features.LevelUp.MagicItemBonuses.md)

