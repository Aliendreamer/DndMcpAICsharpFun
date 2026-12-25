# <a id="DndMcpAICsharpFun_Features_Campaigns_HeroJson"></a> Class HeroJson

Namespace: [DndMcpAICsharpFun.Features.Campaigns](DndMcpAICsharpFun.Features.Campaigns.md)  
Assembly: DndMcpAICsharpFun.dll  

The hero file format (<code>dnd-hero</code> version 1): writing, and reading with every check. Never logs content.

```csharp
public static class HeroJson
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[HeroJson](DndMcpAICsharpFun.Features.Campaigns.HeroJson.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Fields

### <a id="DndMcpAICsharpFun_Features_Campaigns_HeroJson_AbilityError"></a> AbilityError

```csharp
public const string AbilityError = "Ability scores must be between 1 and 30."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Campaigns_HeroJson_ArmorClassError"></a> ArmorClassError

```csharp
public const string ArmorClassError = "Armor class must be between 1 and 40."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Campaigns_HeroJson_BrokenListError"></a> BrokenListError

```csharp
public const string BrokenListError = "The sheet has an empty or broken list: "
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Campaigns_HeroJson_ClassLevelError"></a> ClassLevelError

```csharp
public const string ClassLevelError = "Every class level must be at least 1."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Campaigns_HeroJson_EditionError"></a> EditionError

```csharp
public const string EditionError = "The edition must be exactly \"2014\" or \"2024\"."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Campaigns_HeroJson_EquipmentError"></a> EquipmentError

```csharp
public const string EquipmentError = "Every equipment quantity must be a whole number from 1 to 9999, and every weight from 0 to 100000 pounds."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Campaigns_HeroJson_FormatName"></a> FormatName

```csharp
public const string FormatName = "dnd-hero"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Campaigns_HeroJson_FormatVersion"></a> FormatVersion

```csharp
public const int FormatVersion = 1
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Campaigns_HeroJson_HitPointsError"></a> HitPointsError

```csharp
public const string HitPointsError = "Max hit points must be at least 1."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Campaigns_HeroJson_LevelError"></a> LevelError

```csharp
public const string LevelError = "The total level must be between 1 and 20."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Campaigns_HeroJson_MaxAbility"></a> MaxAbility

```csharp
public const int MaxAbility = 30
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Campaigns_HeroJson_MaxArmorClass"></a> MaxArmorClass

```csharp
public const int MaxArmorClass = 40
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Campaigns_HeroJson_MaxFileBytes"></a> MaxFileBytes

```csharp
public const int MaxFileBytes = 262144
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Campaigns_HeroJson_MaxJsonDepth"></a> MaxJsonDepth

```csharp
public const int MaxJsonDepth = 32
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Campaigns_HeroJson_MaxLevel"></a> MaxLevel

```csharp
public const int MaxLevel = 20
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Campaigns_HeroJson_MaxNameLength"></a> MaxNameLength

```csharp
public const int MaxNameLength = 100
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Campaigns_HeroJson_MaxSlots"></a> MaxSlots

```csharp
public const int MaxSlots = 99
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Campaigns_HeroJson_MinAbility"></a> MinAbility

```csharp
public const int MinAbility = 1
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Campaigns_HeroJson_MinArmorClass"></a> MinArmorClass

```csharp
public const int MinArmorClass = 1
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Campaigns_HeroJson_MinClassLevel"></a> MinClassLevel

```csharp
public const int MinClassLevel = 1
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Campaigns_HeroJson_MinLevel"></a> MinLevel

```csharp
public const int MinLevel = 1
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Campaigns_HeroJson_MinMaxHitPoints"></a> MinMaxHitPoints

```csharp
public const int MinMaxHitPoints = 1
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Campaigns_HeroJson_NameError"></a> NameError

```csharp
public const string NameError = "The hero needs a name of 1 to 100 characters."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Campaigns_HeroJson_NotJsonError"></a> NotJsonError

```csharp
public const string NotJsonError = "The file is not valid JSON."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Campaigns_HeroJson_NulError"></a> NulError

```csharp
public const string NulError = "The file holds a character that cannot be saved."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Campaigns_HeroJson_SheetBadError"></a> SheetBadError

```csharp
public const string SheetBadError = "The character sheet could not be read."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Campaigns_HeroJson_SheetMissingError"></a> SheetMissingError

```csharp
public const string SheetMissingError = "The file has no character sheet."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Campaigns_HeroJson_SlotCount"></a> SlotCount

```csharp
public const int SlotCount = 9
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Campaigns_HeroJson_SlotsError"></a> SlotsError

```csharp
public const string SlotsError = "Spell slots must be 9 values from 0 to 99 (adjustments from -99 to 99)."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Campaigns_HeroJson_StateError"></a> StateError

```csharp
public const string StateError = "The hero's current state in the file could not be read, or a value in it is out of range."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Campaigns_HeroJson_TooBigError"></a> TooBigError

```csharp
public const string TooBigError = "The file is larger than 256 KB."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Campaigns_HeroJson_WrongFormatError"></a> WrongFormatError

```csharp
public const string WrongFormatError = "This is not a hero file (format must be \"dnd-hero\")."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Campaigns_HeroJson_WrongVersionError"></a> WrongVersionError

```csharp
public const string WrongVersionError = "This hero file has a version this app cannot read (expected 1)."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Methods

### <a id="DndMcpAICsharpFun_Features_Campaigns_HeroJson_Read_System_String_"></a> Read\(string\)

```csharp
public static HeroImport Read(string json)
```

#### Parameters

`json` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [HeroImport](DndMcpAICsharpFun.Features.Campaigns.HeroImport.md)

### <a id="DndMcpAICsharpFun_Features_Campaigns_HeroJson_Write_System_String_DndMcpAICsharpFun_Domain_DndVersion_DndMcpAICsharpFun_Domain_CharacterSheet_DndMcpAICsharpFun_Domain_HeroState_"></a> Write\(string, DndVersion, CharacterSheet, HeroState?\)

With a <code class="paramref">state</code>, the sheet in the file carries its current hit points (at most the maximum)
and the rest goes into the optional <code>state</code> object, so the format reads both ways.

```csharp
public static string Write(string name, DndVersion edition, CharacterSheet sheet, HeroState? state = null)
```

#### Parameters

`name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`sheet` [CharacterSheet](DndMcpAICsharpFun.Domain.CharacterSheet.md)

`state` [HeroState](DndMcpAICsharpFun.Domain.HeroState.md)?

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

