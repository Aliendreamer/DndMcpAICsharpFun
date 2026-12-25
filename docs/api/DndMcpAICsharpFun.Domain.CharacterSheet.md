# <a id="DndMcpAICsharpFun_Domain_CharacterSheet"></a> Class CharacterSheet

Namespace: [DndMcpAICsharpFun.Domain](DndMcpAICsharpFun.Domain.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed class CharacterSheet : IJsonOnDeserialized
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[CharacterSheet](DndMcpAICsharpFun.Domain.CharacterSheet.md)

#### Implements

[IJsonOnDeserialized](https://learn.microsoft.com/dotnet/api/system.text.json.serialization.ijsonondeserialized)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Fields

### <a id="DndMcpAICsharpFun_Domain_CharacterSheet_MaxAttunedItems"></a> MaxAttunedItems

```csharp
public const int MaxAttunedItems = 3
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Properties

### <a id="DndMcpAICsharpFun_Domain_CharacterSheet_Alignment"></a> Alignment

```csharp
public string Alignment { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Domain_CharacterSheet_ArmorClass"></a> ArmorClass

```csharp
public int ArmorClass { get; set; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Domain_CharacterSheet_ArmorClassAdjustment"></a> ArmorClassAdjustment

Armour class, speed and initiative a player typed on a hero the app works them out for, as the difference
from the worked-out number (like `MaxHpAdjustment`); the replay adds it back.

```csharp
public int ArmorClassAdjustment { get; set; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Domain_CharacterSheet_ArmorProficiencies"></a> ArmorProficiencies

```csharp
public List<string> ArmorProficiencies { get; set; }
```

#### Property Value

 [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Domain_CharacterSheet_AttunedItems"></a> AttunedItems

The names of the equipment items the hero is attuned to (at most `MaxAttunedItems`); a magic item
that needs attunement gives its bonuses only while it is listed here.

```csharp
public List<string> AttunedItems { get; set; }
```

#### Property Value

 [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Domain_CharacterSheet_Background"></a> Background

```csharp
public string Background { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Domain_CharacterSheet_BaseScores"></a> BaseScores

Scores before origin and level-up increases (practice heroes); null for older heroes.

```csharp
[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
public AbilityScores? BaseScores { get; set; }
```

#### Property Value

 [AbilityScores](DndMcpAICsharpFun.Domain.AbilityScores.md)?

### <a id="DndMcpAICsharpFun_Domain_CharacterSheet_Baseline"></a> Baseline

Frozen sheet an imported hero started from; null for practice heroes. Never nested further.

```csharp
[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
public CharacterSheet? Baseline { get; set; }
```

#### Property Value

 [CharacterSheet](DndMcpAICsharpFun.Domain.CharacterSheet.md)?

### <a id="DndMcpAICsharpFun_Domain_CharacterSheet_Charisma"></a> Charisma

```csharp
public int Charisma { get; set; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Domain_CharacterSheet_Class"></a> Class

```csharp
[JsonIgnore]
public string Class { get; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Domain_CharacterSheet_Classes"></a> Classes

Source of truth for the character's class(es). One entry per class taken.

```csharp
public List<ClassLevel> Classes { get; set; }
```

#### Property Value

 [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list\-1)<[ClassLevel](DndMcpAICsharpFun.Domain.ClassLevel.md)\>

### <a id="DndMcpAICsharpFun_Domain_CharacterSheet_Constitution"></a> Constitution

```csharp
public int Constitution { get; set; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Domain_CharacterSheet_CurrentHitPoints"></a> CurrentHitPoints

```csharp
public int CurrentHitPoints { get; set; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Domain_CharacterSheet_Derived"></a> Derived

The values the level-up engine last wrote; the hand-edit check compares the saved sheet with it.

```csharp
[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
public DerivedValues? Derived { get; set; }
```

#### Property Value

 [DerivedValues](DndMcpAICsharpFun.Domain.DerivedValues.md)?

### <a id="DndMcpAICsharpFun_Domain_CharacterSheet_Dexterity"></a> Dexterity

```csharp
public int Dexterity { get; set; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Domain_CharacterSheet_Equipment"></a> Equipment

```csharp
[JsonConverter(typeof(EquipmentLinesConverter))]
public List<EquipmentLine> Equipment { get; set; }
```

#### Property Value

 [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list\-1)<[EquipmentLine](DndMcpAICsharpFun.Domain.EquipmentLine.md)\>

### <a id="DndMcpAICsharpFun_Domain_CharacterSheet_EquipmentNames"></a> EquipmentNames

The equipment names for what needs no quantity: trimmed, without blanks, each once.

```csharp
[JsonIgnore]
public IReadOnlyList<string> EquipmentNames { get; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Domain_CharacterSheet_ExperiencePoints"></a> ExperiencePoints

```csharp
public int ExperiencePoints { get; set; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Domain_CharacterSheet_Features"></a> Features

```csharp
public List<CharacterFeature> Features { get; set; }
```

#### Property Value

 [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list\-1)<[CharacterFeature](DndMcpAICsharpFun.Domain.CharacterFeature.md)\>

### <a id="DndMcpAICsharpFun_Domain_CharacterSheet_Filtered"></a> Filtered

Secret items were taken out for someone who may not see them, so it must never be saved over the hero.
A copy made through JSON loses the mark.

```csharp
[JsonIgnore]
public bool Filtered { get; set; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Domain_CharacterSheet_HandEdits"></a> HandEdits

List items the player added or removed by hand on a hero the level-up engine rebuilds; the replay lays
them over the rebuilt lists.

```csharp
[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
public HandEditedLists? HandEdits { get; set; }
```

#### Property Value

 [HandEditedLists](DndMcpAICsharpFun.Domain.HandEditedLists.md)?

### <a id="DndMcpAICsharpFun_Domain_CharacterSheet_Initiative"></a> Initiative

```csharp
public int Initiative { get; set; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Domain_CharacterSheet_InitiativeAdjustment"></a> InitiativeAdjustment

```csharp
public int InitiativeAdjustment { get; set; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Domain_CharacterSheet_Intelligence"></a> Intelligence

```csharp
public int Intelligence { get; set; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Domain_CharacterSheet_ItemProficiencyBonus"></a> ItemProficiencyBonus

What attuned magic items add to the proficiency bonus (the level-up engine writes it on every replay).

```csharp
public int ItemProficiencyBonus { get; set; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Domain_CharacterSheet_Languages"></a> Languages

```csharp
public List<string> Languages { get; set; }
```

#### Property Value

 [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Domain_CharacterSheet_Level"></a> Level

```csharp
[JsonIgnore]
public int Level { get; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Domain_CharacterSheet_LevelHistory"></a> LevelHistory

One entry per level taken; replayed by the engine. Empty for older heroes.

```csharp
public List<LevelStep> LevelHistory { get; set; }
```

#### Property Value

 [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list\-1)<[LevelStep](DndMcpAICsharpFun.Domain.LevelStep.md)\>

### <a id="DndMcpAICsharpFun_Domain_CharacterSheet_MaxHitPoints"></a> MaxHitPoints

```csharp
public int MaxHitPoints { get; set; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Domain_CharacterSheet_MaxHpAdjustment"></a> MaxHpAdjustment

Hit points a player added or removed by hand on a hero the level-up engine rebuilds; the replay adds
it to the computed maximum so the hand edit survives the next level.

```csharp
public int MaxHpAdjustment { get; set; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Domain_CharacterSheet_Origin"></a> Origin

Species, background and how the scores were set; null for older heroes.

```csharp
[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
public HeroOrigin? Origin { get; set; }
```

#### Property Value

 [HeroOrigin](DndMcpAICsharpFun.Domain.HeroOrigin.md)?

### <a id="DndMcpAICsharpFun_Domain_CharacterSheet_ProficiencyBonus"></a> ProficiencyBonus

```csharp
[JsonIgnore]
public int ProficiencyBonus { get; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Domain_CharacterSheet_Race"></a> Race

```csharp
public string Race { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Domain_CharacterSheet_ResolvedChoices"></a> ResolvedChoices

```csharp
public Dictionary<string, string> ResolvedChoices { get; set; }
```

#### Property Value

 [Dictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.dictionary\-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Domain_CharacterSheet_SkillProficiencies"></a> SkillProficiencies

```csharp
public List<string> SkillProficiencies { get; set; }
```

#### Property Value

 [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Domain_CharacterSheet_Speed"></a> Speed

```csharp
public int Speed { get; set; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Domain_CharacterSheet_SpeedAdjustment"></a> SpeedAdjustment

```csharp
public int SpeedAdjustment { get; set; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Domain_CharacterSheet_SpellAttackAdjustment"></a> SpellAttackAdjustment

```csharp
public int SpellAttackAdjustment { get; set; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Domain_CharacterSheet_SpellAttackBonus"></a> SpellAttackBonus

```csharp
public int SpellAttackBonus { get; set; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Domain_CharacterSheet_SpellSaveDC"></a> SpellSaveDC

```csharp
public int SpellSaveDC { get; set; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Domain_CharacterSheet_SpellSaveDcAdjustment"></a> SpellSaveDcAdjustment

Spell save DC, attack bonus and slots a player typed on a hero the level-up engine rebuilds, as the
difference from what the engine computes (like `MaxHpAdjustment`); the replay adds them back so a
+1 from an item survives the next level.

```csharp
public int SpellSaveDcAdjustment { get; set; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Domain_CharacterSheet_SpellSlotAdjustment"></a> SpellSlotAdjustment

```csharp
public int[] SpellSlotAdjustment { get; set; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)\[\]

### <a id="DndMcpAICsharpFun_Domain_CharacterSheet_SpellSlots"></a> SpellSlots

```csharp
public int[] SpellSlots { get; set; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)\[\]

### <a id="DndMcpAICsharpFun_Domain_CharacterSheet_SpellcastingAbility"></a> SpellcastingAbility

```csharp
public string SpellcastingAbility { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Domain_CharacterSheet_SpellsKnown"></a> SpellsKnown

```csharp
public List<string> SpellsKnown { get; set; }
```

#### Property Value

 [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Domain_CharacterSheet_Strength"></a> Strength

```csharp
public int Strength { get; set; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Domain_CharacterSheet_Subclass"></a> Subclass

```csharp
[JsonIgnore]
public string Subclass { get; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Domain_CharacterSheet_ToolProficiencies"></a> ToolProficiencies

```csharp
public List<string> ToolProficiencies { get; set; }
```

#### Property Value

 [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Domain_CharacterSheet_Unreadable"></a> Unreadable

The stored sheet can't be read, so this empty one stands in for it. It must never be saved over the hero.
A copy made through JSON loses the mark.

```csharp
[JsonIgnore]
public bool Unreadable { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Domain_CharacterSheet_UsedSpellSlots"></a> UsedSpellSlots

```csharp
public int[] UsedSpellSlots { get; set; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)\[\]

### <a id="DndMcpAICsharpFun_Domain_CharacterSheet_WeaponProficiencies"></a> WeaponProficiencies

```csharp
public List<string> WeaponProficiencies { get; set; }
```

#### Property Value

 [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Domain_CharacterSheet_Wisdom"></a> Wisdom

```csharp
public int Wisdom { get; set; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Domain_CharacterSheet_WornArmor"></a> WornArmor

```csharp
public WornArmor WornArmor { get; set; }
```

#### Property Value

 [WornArmor](DndMcpAICsharpFun.Domain.WornArmor.md)

## Methods

### <a id="DndMcpAICsharpFun_Domain_CharacterSheet_AttunementLimit_DndMcpAICsharpFun_Domain_DndVersion_"></a> AttunementLimit\(DndVersion\)

How many items the hero may be attuned to: three, more for an Artificer of level 10 (four), 14 (five) or
18 (six), and four for a 2024 Thief from level 13 (Use Magic Device).

```csharp
public int AttunementLimit(DndVersion edition)
```

#### Parameters

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

#### Returns

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Domain_CharacterSheet_Modifier_System_Int32_"></a> Modifier\(int\)

```csharp
public static int Modifier(int score)
```

#### Parameters

`score` [int](https://learn.microsoft.com/dotnet/api/system.int32)

#### Returns

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Domain_CharacterSheet_ModifierStr_System_Int32_"></a> ModifierStr\(int\)

```csharp
public static string ModifierStr(int score)
```

#### Parameters

`score` [int](https://learn.microsoft.com/dotnet/api/system.int32)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Domain_CharacterSheet_ProficiencyBonusForLevel_System_Int32_"></a> ProficiencyBonusForLevel\(int\)

```csharp
public static int ProficiencyBonusForLevel(int level)
```

#### Parameters

`level` [int](https://learn.microsoft.com/dotnet/api/system.int32)

#### Returns

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Domain_CharacterSheet_SetSingleClass_System_String_System_String_System_Int32_"></a> SetSingleClass\(string, string, int\)

Sets the character to a single class (the common non-multiclass path).

```csharp
public void SetSingleClass(string @class, string subclass, int level)
```

#### Parameters

`class` [string](https://learn.microsoft.com/dotnet/api/system.string)

`subclass` [string](https://learn.microsoft.com/dotnet/api/system.string)

`level` [int](https://learn.microsoft.com/dotnet/api/system.int32)

